using Model.Domain.Entidades.Acound;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Model.Domain.Entidades
{
    public class Account
    {
        [Key]

        public Guid ID_Account { get; set; } = Guid.NewGuid();

        
        public required Account_Number Account_Number { get; set; } = new Account_Number();

        [Column(TypeName = "decimal(18,4)")]
        public decimal Balance { get; set; }

        public virtual ICollection<Transacction>? Transacctions { get; set; }

        [ForeignKey("ID_Usuario")]
        public Guid ID_Usuario { get; set; }

        public virtual required Usuario Usuario { get; set; }
        
        public virtual ICollection<Card>? Cards { get; set; }
    }
}
