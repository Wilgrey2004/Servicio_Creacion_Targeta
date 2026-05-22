using Microsoft.EntityFrameworkCore;

namespace Model.Domain.Entidades.Cards.MMAA
{
    [Owned]
    public class MM_YY
    {
        public MM_YY() => Generated_MM_YY();

        public string MM { get; private set; } = "00";
        public string YY { get; private set; } = "01";

        private void Generated_MM_YY()
        {
            MM = DateTime.Now.Month.ToString("D2");
            string year = DateTime.Now.Year.ToString().Substring(2);
            int yearInt = int.Parse(year);
            YY = Convert.ToString(yearInt + 3);
        }

        public override string ToString()
        {
            return $"{MM}/{YY}";
        }
    }
}
