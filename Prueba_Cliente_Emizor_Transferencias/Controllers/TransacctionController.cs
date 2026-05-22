using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Model.Domain.Entidades;
using Model.Domain.Entidades.Movements;
using Model.Repositories;
using static Prueba_Cliente_Emizor_Transferencias.Controllers.Movements_AccountController;

namespace Prueba_Cliente_Emizor_Transferencias.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TransacctionController : ControllerBase
    {
        private readonly IRepository<Transacction> _transacctionRepository;
        private readonly IRepository<Account> _accountRepository;
        private readonly IUnitOfWork _unitOfWork;

        public TransacctionController(
            IRepository<Transacction> transacctionRepository,
            IRepository<Account> accountRepository,
            IUnitOfWork unitOfWork)
        {
            _transacctionRepository = transacctionRepository;
            _accountRepository = accountRepository;
            _unitOfWork = unitOfWork;
        }

        public class CreateTransacctionRequest
        {
            public Guid ID_Account_Origin { get; set; }
            public Guid ID_Account_Destination { get; set; }
            public decimal Amount { get; set; }
            public string? ReferenceConcept { get; set; }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var lista_transacciones = await _transacctionRepository.Query()
                    .Select(t => new
                    {
                        t.ID_Transacction,
                        t.Created_At,
                        t.ReferceConcept,
                        Movements = t.Movements.Select(m => new
                        {
                            m.ID_Movements,
                            m.Type_Movements,
                            m.Amount,
                            m.ID_Account,

                        }).ToList()
                    })
                    .ToListAsync();

                return StatusCode(200, lista_transacciones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        public class Find_By_Two_Acounds
        {
            public Guid ID_Account_Origin { get; set; }
            public Guid ID_Account_Destination { get; set; }
        }

        [HttpGet("find-by-two-accounts")]
        public async Task<IActionResult> GetByTwoAccounts([FromQuery] Find_By_Two_Acounds accounts)
        {
            try
            {
                var lista_transacciones = await _transacctionRepository.Query()
                    .Where(TransacctionWhere => TransacctionWhere.Movements
                    .Any(m => m.ID_Account == accounts.ID_Account_Origin && m.ID_Account == accounts.ID_Account_Destination))
                    .Select(t => new
                    {
                        t.ID_Transacction,
                        t.Created_At,
                        t.ReferceConcept,
                        Movements = t.Movements.Select(m => new
                        {

                            m.ID_Movements,
                            m.Type_Movements,
                            m.Amount,
                            m.ID_Account,

                        }).ToList()
                    })
                    .ToListAsync();

                return StatusCode(200);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByID(Guid id)
        {
            try
            {
                var transaccion = await _transacctionRepository.Query()
                    .Where(t => t.ID_Transacction == id)
                    .Select(t => new
                    {
                        t.ID_Transacction,
                        t.Created_At,
                        t.ReferceConcept,
                        Movements = t.Movements.Select(m => new
                        {
                            m.ID_Movements,
                            m.Type_Movements,
                            m.Amount,
                            m.ID_Account,

                        })
                    })
                    .ToListAsync();

                if (transaccion == null)
                {
                    return StatusCode(404, $"Transacction with ID {id} not found.");
                }

                if (transaccion.Count > 1)
                {
                    return StatusCode(404, $"Multiple transacctions found with ID {id}.");
                }

                return StatusCode(200, transaccion);

            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }

        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTransacctionRequest request)
        {
            try
            {
                if (request.Amount <= 0)
                {
                    return BadRequest("Amount must be greater than zero.");
                }

                if (request.ID_Account_Origin == request.ID_Account_Destination)
                {
                    return BadRequest("Origin and destination accounts must be different.");
                }

                var accountOrigin = await _accountRepository.FirstOrDefaultAsync(
                    a => a.ID_Account == request.ID_Account_Origin,
                    asNoTracking: false);

                var accountDestination = await _accountRepository.FirstOrDefaultAsync(
                    a => a.ID_Account == request.ID_Account_Destination,
                    asNoTracking: false);

                if (accountOrigin is null || accountDestination is null)
                {
                    return NotFound("Origin or destination account was not found.");
                }

                if (accountOrigin.Balance < request.Amount)
                {
                    return BadRequest("Insufficient balance in origin account.");
                }

                using var dbTransaction = await _unitOfWork.BeginTransactionAsync();

                var transacction = new Transacction
                {

                    ID_Transacction = Guid.NewGuid(),
                    Created_At = DateTime.UtcNow,
                    ReferceConcept = string.IsNullOrWhiteSpace(request.ReferenceConcept)
                        ? "Transferencia entre cuentas"
                        : request.ReferenceConcept,
                    
                    Movements = new List<Movements_Account>()
                };

                var movementOrigin = new Movements_Account
                {
                    ID_Movements = Guid.NewGuid(),
                    Type_Movements = Type_Movements.Retiro,
                    Amount = request.Amount,
                    ID_Account = accountOrigin.ID_Account,
                    Account = accountOrigin,
                    ID_Transacction = transacction.ID_Transacction,
                    Transacction = transacction
                };

                var movementDestination = new Movements_Account
                {
                    ID_Movements = Guid.NewGuid(),
                    Type_Movements = Type_Movements.Ingreso,
                    Amount = request.Amount,
                    ID_Account = accountDestination.ID_Account,
                    Account = accountDestination,
                    ID_Transacction = transacction.ID_Transacction,
                    Transacction = transacction
                };

                transacction.Movements.Add(movementOrigin);
                transacction.Movements.Add(movementDestination);

                accountOrigin.Balance -= request.Amount;
                accountDestination.Balance += request.Amount;

                await _transacctionRepository.AddAsync(transacction);

                await _unitOfWork.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return StatusCode(201, new
                {
                    transacction.ID_Transacction,
                    transacction.Created_At,
                    transacction.ReferceConcept,
                    Message = "Transacction created successfully with 2 movements."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
