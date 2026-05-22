using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Model.Domain.Entidades.Cards.PAM_Card
{
    [Owned]
    public class PAM
    {
        public PAM()
        {
            Acound_Linked_Info = string.Empty;
        }

        public PAM(Bank_Entity_Enum bank_Entity_Emiter, Bank_BIN bank_Bin_Emiter, string acound_Linked_Info)
        {
            Bank_Entity_Emiter = bank_Entity_Emiter;
            Bank_Bin_Emiter = bank_Bin_Emiter;
            Acound_Linked_Info = acound_Linked_Info;
        }

        public Bank_Entity_Enum Bank_Entity_Emiter { get; set; } = Bank_Entity_Enum.CoopHispanica;

        public Bank_BIN Bank_Bin_Emiter { get; set; } = Bank_BIN.CoopHispanica;

        [MaxLength(9)]
        [MinLength(8)]
        public string Acound_Linked_Info { get; set; }

        public override string ToString()
        {
            return $"{Bank_Entity_Emiter}{Bank_Bin_Emiter}{Acound_Linked_Info}";
        }
    }
}
