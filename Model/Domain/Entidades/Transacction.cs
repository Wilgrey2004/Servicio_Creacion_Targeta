using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Model.Domain.Entidades
{
    public class Transacction
    {
        [Key]
        public Guid ID_Transacction { get; set; } = Guid.NewGuid();

        public DateTime Created_At { get; set; }

        [MinLength(1)]
        [MaxLength(255)]
        public string? ReferceConcept { get; set; } = "No concepto agrgeado";

        public virtual required ICollection<Movements_Account> Movements { get; set; }
    }
}
