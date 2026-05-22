using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Model.Domain.Entidades;
using Model.Domain.Entidades.Movements;
using Model.Repositories;

namespace Prueba_Cliente_Emizor_Transferencias.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class Movements_AccountController : ControllerBase
    {
        private readonly IRepository<Movements_Account> _movementRepository;
        private readonly IRepository<Account> _accountRepository;
        private readonly IRepository<Transacction> _transacctionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public class CreateMovementRequest
        {
            public Guid ID_Account { get; set; }
            public Guid ID_Transacction { get; set; }
            public Type_Movements Type_Movements { get; set; }
            public decimal Amount { get; set; }
        }

        public class UpdateMovementRequest
        {
            public Type_Movements? Type_Movements { get; set; }
            public decimal? Amount { get; set; }
        }

        public Movements_AccountController(
            IRepository<Movements_Account> movementRepository,
            IRepository<Account> accountRepository,
            IRepository<Transacction> transacctionRepository,
            IUnitOfWork unitOfWork)
        {
            _movementRepository = movementRepository;
            _accountRepository = accountRepository;
            _transacctionRepository = transacctionRepository;
            _unitOfWork = unitOfWork;
        }

        

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {

            try
            {
                var lista_Movimientos = await _movementRepository.Query()
                    .Select(movimiento => new
                    {
                        movimiento.ID_Movements,
                        movimiento.ID_Account,
                        movimiento.Type_Movements,
                        movimiento.Amount,
                    }).ToListAsync();

                return StatusCode(200, lista_Movimientos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error:\n {ex.Message}");
            }
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAcount(Guid id)
        {
            try
            {
                var movimiento = await _movementRepository.Query()
                    .Where(m => m.ID_Account == id)
                    .Select(m => new
                    {
                        m.ID_Movements,
                        m.Type_Movements,
                        m.Amount,
                    }).ToListAsync();
                if (movimiento == null || movimiento.Count == 0)
                {
                    return NotFound($"Movimiento con ID {id} no encontrado.");
                }
                return StatusCode(200, movimiento);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpGet("by-movement/{id}")]
        public async Task<IActionResult> GetByIdMovement(Guid id)
        {
            try
            {
                var movimiento = await _movementRepository.Query()
                    .Where(m => m.ID_Movements == id)
                    .Select(m => new
                    {
                        m.ID_Movements,
                        m.Type_Movements,
                        m.Amount,
                    })
                    .FirstOrDefaultAsync(); 

                if (movimiento == null)
                {
                    return NotFound($"Movimiento con ID {id} no encontrado.");
                }

                return StatusCode(200, movimiento);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMovementRequest request)
        {
            try
            {
                if (request is null)
                {
                    return BadRequest("El cuerpo de la solicitud es requerido.");
                }

                if (request.Amount <= 0)
                {
                    return BadRequest("Amount must be greater than zero.");
                }

                var account = await _accountRepository.FirstOrDefaultAsync(
                    a => a.ID_Account == request.ID_Account,
                    asNoTracking: false);

                if (account is null)
                {
                    return NotFound($"Cuenta con ID {request.ID_Account} no encontrada.");
                }

                var transacction = await _transacctionRepository.FirstOrDefaultAsync(
                    t => t.ID_Transacction == request.ID_Transacction,
                    asNoTracking: false);

                if (transacction is null)
                {
                    return NotFound($"Transacción con ID {request.ID_Transacction} no encontrada.");
                }

                if (request.Type_Movements == Type_Movements.Retiro && account.Balance < request.Amount)
                {
                    return BadRequest("Saldo insuficiente para realizar el retiro.");
                }

                using var dbTransaction = await _unitOfWork.BeginTransactionAsync();

                var movimiento = new Movements_Account
                {
                    ID_Movements = Guid.NewGuid(),
                    ID_Account = request.ID_Account,
                    ID_Transacction = request.ID_Transacction,
                    Type_Movements = request.Type_Movements,
                    Amount = request.Amount,
                    Account = account,
                    Transacction = transacction
                };

                if (request.Type_Movements == Type_Movements.Ingreso)
                {
                    account.Balance += request.Amount;
                }
                else
                {
                    account.Balance -= request.Amount;
                }

                await _movementRepository.AddAsync(movimiento);
                await _unitOfWork.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return CreatedAtAction(nameof(GetByIdMovement), new { id = movimiento.ID_Movements }, new
                {
                    movimiento.ID_Movements,
                    movimiento.ID_Account,
                    movimiento.ID_Transacction,
                    movimiento.Type_Movements,
                    movimiento.Amount
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("by-movement/{id}")]
        public async Task<IActionResult> UpdateByMovementId(Guid id, [FromBody] UpdateMovementRequest request)
        {
            try
            {
                if (request is null)
                {
                    return BadRequest("El cuerpo de la solicitud es requerido.");
                }

                if (!request.Amount.HasValue && !request.Type_Movements.HasValue)
                {
                    return BadRequest("Debe enviar al menos un campo para actualizar.");
                }

                if (request.Amount.HasValue && request.Amount.Value <= 0)
                {
                    return BadRequest("Amount must be greater than zero.");
                }

                var movimiento = await _movementRepository.Query(asNoTracking: false)
                    .Include(m => m.Account)
                    .FirstOrDefaultAsync(m => m.ID_Movements == id);

                if (movimiento is null)
                {
                    return NotFound($"Movimiento con ID {id} no encontrado.");
                }

                var oldAmount = movimiento.Amount;
                var oldType = movimiento.Type_Movements;

                var newAmount = request.Amount ?? oldAmount;
                var newType = request.Type_Movements ?? oldType;

                var oldImpact = oldType == Type_Movements.Ingreso ? oldAmount : -oldAmount;
                var newImpact = newType == Type_Movements.Ingreso ? newAmount : -newAmount;
                var deltaImpact = newImpact - oldImpact;

                var newBalance = movimiento.Account.Balance + deltaImpact;
                if (newBalance < 0)
                {
                    return BadRequest("La actualización dejaría la cuenta con saldo negativo.");
                }

                using var dbTransaction = await _unitOfWork.BeginTransactionAsync();

                movimiento.Amount = newAmount;
                movimiento.Type_Movements = newType;
                movimiento.Account.Balance = newBalance;

                await _unitOfWork.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return StatusCode(200, new
                {
                    movimiento.ID_Movements,
                    movimiento.ID_Account,
                    movimiento.ID_Transacction,
                    movimiento.Type_Movements,
                    movimiento.Amount
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("by-movement/{id}")]
        public async Task<IActionResult> DeleteByMovementId(Guid id)
        {
            try
            {
                var movimiento = await _movementRepository.Query(asNoTracking: false)
                    .Include(m => m.Account)
                    .FirstOrDefaultAsync(m => m.ID_Movements == id);

                if (movimiento is null)
                {
                    return NotFound($"Movimiento con ID {id} no encontrado.");
                }

                var impact = movimiento.Type_Movements == Type_Movements.Ingreso
                    ? movimiento.Amount
                    : -movimiento.Amount;

                var newBalance = movimiento.Account.Balance - impact;
                if (newBalance < 0)
                {
                    return BadRequest("La eliminación dejaría la cuenta con saldo negativo.");
                }

                using var dbTransaction = await _unitOfWork.BeginTransactionAsync();

                movimiento.Account.Balance = newBalance;
                _movementRepository.Delete(movimiento);

                await _unitOfWork.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


    }
}
