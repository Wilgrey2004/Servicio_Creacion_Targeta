using Model.Domain.Entidades.Usuario_Info;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Model.Domain.Entidades
{
    public class Usuario
    {
        [Key]
        public Guid ID_Usuario { get; set; } = Guid.NewGuid();

        [Required]
        public string? Name { get; set; }

        [Required]
        public string? Last_Name { get; set; }

        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Required]
        [PasswordPropertyText(true)]
        public required string Password { get; set; }

        public Type_Of_Document Type_Of_Document { get; set; } = Type_Of_Document.Cedula;

        [Required]
        [MinLength(8)]
        [MaxLength(11)]
        public required string Document_Number { get; set; } 

        [Required]
        public DateTime Created_At { get; set; } = DateTime.Now;

    }
}
