using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model.Domain.Entidades.Cards.CVV_Card
{
    [Owned]
    public class CVV
    {

        public CVV()
        {
            CVV_Number = Make_CVV_Number();
        }

        public string CVV_Number { get; private set; }

        private string Make_CVV_Number()
        {
            Random random = new Random();
            int cvv = random.Next(100, 1000); 
            return cvv.ToString();
        }
    }
}
