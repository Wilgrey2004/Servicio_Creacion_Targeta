using Microsoft.EntityFrameworkCore;
using Model.Domain.Entidades.Movements;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace Model.Domain.Entidades
{
    public class Movements_Account
    {
        [Key]
        public Guid ID_Movements { get; set; } = Guid.NewGuid();

        public Type_Movements Type_Movements { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal Amount { get; set; }

        [ForeignKey("ID_Account")]
        public Guid ID_Account { get; set; }

        public virtual required Account Account { get; set; }

        [ForeignKey("ID_Transacction")]
        public Guid ID_Transacction { get; set; }

        
        public virtual required Transacction Transacction { get; set; }


    }
}
