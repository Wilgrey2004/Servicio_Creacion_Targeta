using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Model.Domain.Entidades.Acound
{
    [Owned]
    public class Account_Number
    {
        public Account_Number()
        {
            Number_Of_Account = Make_Number_Of_Acound();
        }

        [MaxLength(3)]
        public string Type_Of_Account { get; private set; } = "401";

        [MaxLength(6)]
        [MinLength(5)]
        public string Number_Of_Account { get; private set; }

        [MaxLength(1)]
        public string Digits_Of_Control { get; private set; } = "1";

        private string Make_Number_Of_Acound()
        {
            Random random = new Random();
            return random.Next(10000, 1000000).ToString();
        }

        public override string ToString()
        {
            return $"{Type_Of_Account}{Number_Of_Account}{Digits_Of_Control}";
        }
    }
}
