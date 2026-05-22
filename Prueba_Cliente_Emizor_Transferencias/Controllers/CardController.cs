using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Model.Domain.Entidades;
using Model.Domain.Entidades.Cards.CVV_Card;
using Model.Domain.Entidades.Cards.MMAA;
using Model.Domain.Entidades.Cards.PAM_Card;
using Model.Repositories;

namespace Prueba_Cliente_Emizor_Transferencias.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class CardController : ControllerBase
    {
        private readonly IRepository<Card> _cardRepository;
        private readonly IRepository<Usuario> _usuarioRepository;
        private readonly IRepository<Account> _accountRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CardController(
            IRepository<Card> cardRepository,
            IRepository<Usuario> usuarioRepository,
            IRepository<Account> accountRepository,
            IUnitOfWork unitOfWork)
        {
            _cardRepository = cardRepository;
            _usuarioRepository = usuarioRepository;
            _accountRepository = accountRepository;
            _unitOfWork = unitOfWork;
        }

        public class CreateCardRequest
        {
            public Guid ID_Account { get; set; }
            public string Acound_Linked_Info { get; set; } = string.Empty;
            public Bank_Entity_Enum Bank_Entity_Emiter { get; set; } = Bank_Entity_Enum.CoopHispanica;
            public Bank_BIN Bank_Bin_Emiter { get; set; } = Bank_BIN.CoopHispanica;
        }

        public class UpdateCardRequest
        {
            public Guid? ID_Account { get; set; }
            public string? Acound_Linked_Info { get; set; }
            public Bank_Entity_Enum? Bank_Entity_Emiter { get; set; }
            public Bank_BIN? Bank_Bin_Emiter { get; set; }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var cards = await _cardRepository.Query()
                    .Select(card => new
                    {
                        card.ID_Card,
                        card.ID_Account,
                        card.Created_At,
                        PAM = card.PAM_Card.ToString(),
                        Expiration = card.Expiration_Date.ToString(),
                        CVV = card.CVV_Card.CVV_Number
                    })
                    .ToListAsync();

                return StatusCode(200, cards);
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
                var card = await _cardRepository.Query()
                    .Where(c => c.ID_Card == id)
                    .Select(c => new
                    {
                        c.ID_Card,
                        c.ID_Account,
                        c.Created_At,
                        PAM = c.PAM_Card.ToString(),
                        Expiration = c.Expiration_Date.ToString(),
                        CVV = c.CVV_Card.CVV_Number
                    })
                    .FirstOrDefaultAsync();

                if (card is null)
                {
                    return NotFound($"Tarjeta con ID {id} no encontrada.");
                }

                return StatusCode(200, card);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("by-user/{userId}")]
        public async Task<IActionResult> GetAllByUser(Guid userId)
        {
            try
            {
                var userExists = await _usuarioRepository.ExistsAsync(u => u.ID_Usuario == userId);

                if (!userExists)
                {
                    return NotFound($"Usuario con ID {userId} no encontrado.");
                }

                var cards = await _cardRepository.Query()
                    .Where(c => c.Account.ID_Usuario == userId)
                    .Select(c => new
                    {
                        c.ID_Card,
                        c.ID_Account,
                        c.Created_At,
                        PAM = c.PAM_Card.ToString(),
                        Expiration = c.Expiration_Date.ToString(),
                        CVV = c.CVV_Card.CVV_Number
                    })
                    .ToListAsync();

                return StatusCode(200, cards);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCardRequest request)
        {
            try
            {
                if (request is null)
                {
                    return BadRequest("El cuerpo de la solicitud es requerido.");
                }

                if (string.IsNullOrWhiteSpace(request.Acound_Linked_Info) || request.Acound_Linked_Info.Length is < 8 or > 9)
                {
                    return BadRequest("Acound_Linked_Info debe tener entre 8 y 9 caracteres.");
                }

                var account = await _accountRepository.FirstOrDefaultAsync(
                    a => a.ID_Account == request.ID_Account,
                    asNoTracking: false);

                if (account is null)
                {
                    return NotFound($"Cuenta con ID {request.ID_Account} no encontrada.");
                }

                var card = new Card
                {
                    ID_Card = Guid.NewGuid(),
                    ID_Account = request.ID_Account,
                    Account = account,
                    Created_At = DateTime.UtcNow,
                    PAM_Card = new PAM(request.Bank_Entity_Emiter, request.Bank_Bin_Emiter, request.Acound_Linked_Info),
                    Expiration_Date = new MM_YY(),
                    CVV_Card = new CVV()
                };

                await _cardRepository.AddAsync(card);
                await _unitOfWork.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = card.ID_Card }, new
                {
                    card.ID_Card,
                    card.ID_Account,
                    card.Created_At,
                    PAM = card.PAM_Card.ToString(),
                    Expiration = card.Expiration_Date.ToString(),
                    CVV = card.CVV_Card.CVV_Number
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCardRequest request)
        {
            try
            {
                if (request is null)
                {
                    return BadRequest("El cuerpo de la solicitud es requerido.");
                }

                var card = await _cardRepository.Query(asNoTracking: false)
                    .Include(c => c.Account)
                    .FirstOrDefaultAsync(c => c.ID_Card == id);

                if (card is null)
                {
                    return NotFound($"Tarjeta con ID {id} no encontrada.");
                }

                if (request.ID_Account.HasValue)
                {
                    var newAccount = await _accountRepository.FirstOrDefaultAsync(
                        a => a.ID_Account == request.ID_Account.Value,
                        asNoTracking: false);

                    if (newAccount is null)
                    {
                        return NotFound($"Cuenta con ID {request.ID_Account.Value} no encontrada.");
                    }

                    card.ID_Account = newAccount.ID_Account;
                    card.Account = newAccount;
                }

                var linkedInfo = request.Acound_Linked_Info ?? card.PAM_Card.Acound_Linked_Info;
                if (linkedInfo.Length is < 8 or > 9)
                {
                    return BadRequest("Acound_Linked_Info debe tener entre 8 y 9 caracteres.");
                }

                card.PAM_Card = new PAM(
                    request.Bank_Entity_Emiter ?? card.PAM_Card.Bank_Entity_Emiter,
                    request.Bank_Bin_Emiter ?? card.PAM_Card.Bank_Bin_Emiter,
                    linkedInfo);

                await _unitOfWork.SaveChangesAsync();

                return StatusCode(200, new
                {
                    card.ID_Card,
                    card.ID_Account,
                    card.Created_At,
                    PAM = card.PAM_Card.ToString(),
                    Expiration = card.Expiration_Date.ToString(),
                    CVV = card.CVV_Card.CVV_Number
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("{id}/replace")]
        public async Task<IActionResult> ReplaceCard(Guid id)
        {
            try
            {
                var existingCard = await _cardRepository.Query(asNoTracking: false)
                    .Include(c => c.Account)
                    .FirstOrDefaultAsync(c => c.ID_Card == id);

                if (existingCard is null)
                {
                    return NotFound($"Tarjeta con ID {id} no encontrada.");
                }

                using var dbTransaction = await _unitOfWork.BeginTransactionAsync();

                var newCard = new Card
                {
                    ID_Card = Guid.NewGuid(),
                    ID_Account = existingCard.ID_Account,
                    Account = existingCard.Account,
                    Created_At = DateTime.UtcNow,
                    PAM_Card = new PAM(
                        existingCard.PAM_Card.Bank_Entity_Emiter,
                        existingCard.PAM_Card.Bank_Bin_Emiter,
                        existingCard.PAM_Card.Acound_Linked_Info),
                    Expiration_Date = new MM_YY(),
                    CVV_Card = new CVV()
                };

                await _cardRepository.AddAsync(newCard);
                _cardRepository.Delete(existingCard);

                await _unitOfWork.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return CreatedAtAction(nameof(GetById), new { id = newCard.ID_Card }, new
                {
                    OldCardId = id,
                    NewCardId = newCard.ID_Card,
                    newCard.ID_Account,
                    newCard.Created_At,
                    PAM = newCard.PAM_Card.ToString(),
                    Expiration = newCard.Expiration_Date.ToString(),
                    CVV = newCard.CVV_Card.CVV_Number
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
                var card = await _cardRepository.FirstOrDefaultAsync(
                    c => c.ID_Card == id,
                    asNoTracking: false);

                if (card is null)
                {
                    return NotFound($"Tarjeta con ID {id} no encontrada.");
                }

                _cardRepository.Delete(card);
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
