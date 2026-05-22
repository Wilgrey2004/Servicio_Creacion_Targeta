using Model.Domain.Entidades.Cards.CVV_Card;
using Model.Domain.Entidades.Cards.MMAA;
using Model.Domain.Entidades.Cards.PAM_Card;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Model.Domain.Entidades
{
    public class Card
    {
        [Key]
        public Guid ID_Card { get; set; } = Guid.NewGuid();

        [Required]
        public required PAM PAM_Card { get; set; }

        [Required]
        public required MM_YY Expiration_Date { get; set; }

        [Required]
        public required CVV CVV_Card { get; set; }

        [Required]
        [ForeignKey("ID_Account")]
        public Guid ID_Account { get; set; }

        public virtual required Account Account { get; set; }
        public DateTime Created_At { get; set; } = DateTime.Now;


    }
}
