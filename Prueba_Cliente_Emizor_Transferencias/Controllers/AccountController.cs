using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Model.Domain.Entidades;
using Model.Domain.Entidades.Acound;
using Model.Repositories;

namespace Prueba_Cliente_Emizor_Transferencias.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IRepository<Account> _accountRepository;
        private readonly IRepository<Usuario> _usuarioRepository;
        private readonly IRepository<Card> _cardRepository;
        private readonly IRepository<Movements_Account> _movementRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AccountController(
            IRepository<Account> accountRepository,
            IRepository<Usuario> usuarioRepository,
            IRepository<Card> cardRepository,
            IRepository<Movements_Account> movementRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _usuarioRepository = usuarioRepository;
            _cardRepository = cardRepository;
            _movementRepository = movementRepository;
            _unitOfWork = unitOfWork;
        }

        public record CreateAccountRequest(Guid ID_Usuario, decimal InitialBalance);

        public record UpdateAccountRequest(decimal? Balance, Guid? ID_Usuario);

        [Authorize(Roles = "admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var accounts = await _accountRepository.Query()
                    .Select(account => new
                    {
                        account.ID_Account,
                        account.ID_Usuario,
                        account.Balance,
                        Number = account.Account_Number.ToString()
                    })
                    .ToListAsync();

                return StatusCode(200, accounts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var account = await _accountRepository.Query()
                    .Where(a => a.ID_Account == id)
                    .Select(a => new
                    {
                        a.ID_Account,
                        a.ID_Usuario,
                        a.Balance,
                        Number = a.Account_Number.ToString()
                    })
                    .FirstOrDefaultAsync();

                if (account is null)
                {
                    return NotFound($"Cuenta con ID {id} no encontrada.");
                }

                return StatusCode(200, account);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("by-user/{userId}")]
        public async Task<IActionResult> GetByUserId(Guid userId)
        {
            try
            {
                var userExists = await _usuarioRepository.ExistsAsync(u => u.ID_Usuario == userId);

                if (!userExists)
                {
                    return NotFound($"Usuario con ID {userId} no encontrado.");
                }

                var accounts = await _accountRepository.Query()
                    .Where(a => a.ID_Usuario == userId)
                    .Select(a => new
                    {
                        a.ID_Account,
                        a.ID_Usuario,
                        a.Balance,
                        Number = a.Account_Number.ToString()
                    })
                    .ToListAsync();

                return StatusCode(200, accounts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAccountRequest request)
        {
            try
            {
                if (request.InitialBalance < 0)
                {
                    return BadRequest("El balance inicial no puede ser negativo.");
                }

                var user = await _usuarioRepository.FirstOrDefaultAsync(
                    u => u.ID_Usuario == request.ID_Usuario,
                    asNoTracking: false);

                if (user is null)
                {
                    return NotFound($"Usuario con ID {request.ID_Usuario} no encontrado.");
                }

                var account = new Account
                {
                    ID_Account = Guid.NewGuid(),
                    ID_Usuario = request.ID_Usuario,
                    Usuario = user,
                    Balance = request.InitialBalance,
                    Account_Number = new Account_Number()
                };

                await _accountRepository.AddAsync(account);
                await _unitOfWork.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = account.ID_Account }, new
                {
                    account.ID_Account,
                    account.ID_Usuario,
                    account.Balance,
                    Number = account.Account_Number.ToString()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAccountRequest request)
        {
            try
            {
                if (!request.Balance.HasValue && !request.ID_Usuario.HasValue)
                {
                    return BadRequest("Debe enviar al menos un campo para actualizar.");
                }

                if (request.Balance.HasValue && request.Balance.Value < 0)
                {
                    return BadRequest("El balance no puede ser negativo.");
                }

                var account = await _accountRepository.Query(asNoTracking: false)
                    .Include(a => a.Usuario)
                    .FirstOrDefaultAsync(a => a.ID_Account == id);

                if (account is null)
                {
                    return NotFound($"Cuenta con ID {id} no encontrada.");
                }

                if (request.ID_Usuario.HasValue)
                {
                    var newUser = await _usuarioRepository.FirstOrDefaultAsync(
                        u => u.ID_Usuario == request.ID_Usuario.Value,
                        asNoTracking: false);

                    if (newUser is null)
                    {
                        return NotFound($"Usuario con ID {request.ID_Usuario.Value} no encontrado.");
                    }

                    account.ID_Usuario = newUser.ID_Usuario;
                    account.Usuario = newUser;
                }

                if (request.Balance.HasValue)
                {
                    account.Balance = request.Balance.Value;
                }

                await _unitOfWork.SaveChangesAsync();

                return StatusCode(200, new
                {
                    account.ID_Account,
                    account.ID_Usuario,
                    account.Balance,
                    Number = account.Account_Number.ToString()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("{id}/regenerate-number")]
        public async Task<IActionResult> RegenerateAccountNumber(Guid id)
        {
            try
            {
                var account = await _accountRepository.FirstOrDefaultAsync(
                    a => a.ID_Account == id,
                    asNoTracking: false);

                if (account is null)
                {
                    return NotFound($"Cuenta con ID {id} no encontrada.");
                }

                account.Account_Number = new Account_Number();
                await _unitOfWork.SaveChangesAsync();

                return StatusCode(200, new
                {
                    account.ID_Account,
                    account.ID_Usuario,
                    account.Balance,
                    Number = account.Account_Number.ToString()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var account = await _accountRepository.FirstOrDefaultAsync(
                    a => a.ID_Account == id,
                    asNoTracking: false);

                if (account is null)
                {
                    return NotFound($"Cuenta con ID {id} no encontrada.");
                }

                var hasCards = await _cardRepository.ExistsAsync(c => c.ID_Account == id);

                var hasMovements = await _movementRepository.ExistsAsync(m => m.ID_Account == id);

                if (hasCards || hasMovements)
                {
                    return Conflict("No se puede eliminar la cuenta porque tiene tarjetas o movimientos asociados.");
                }

                _accountRepository.Delete(account);
                await _unitOfWork.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
