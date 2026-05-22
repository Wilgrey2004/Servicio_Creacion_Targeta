using Microsoft.EntityFrameworkCore;
using Model.Domain.Entidades;

namespace Model.Contet_Db
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<Movements_Account> Movements_Accounts { get; set; }
        public DbSet<Transacction> Transacctions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var usuario1Id = Guid.Parse("9D1F2A4C-9A8F-4AA3-BD47-3F19A0A3E101");
            var usuario2Id = Guid.Parse("8F3D1E7B-7B0D-4D4D-A16C-2A22B6B1D202");
            var usuario3Id = Guid.Parse("A4B8C3D6-1F2A-4E91-9820-9E77D4C4F303");

            var account1Id = Guid.Parse("B2E93B1C-86D1-44F2-8D97-44F1D9B50111");
            var account2Id = Guid.Parse("C3F74C2D-97E2-45A3-9EA8-55F2EAC60222");
            var account3Id = Guid.Parse("D4A85D3E-A8F3-46B4-AFB9-66F3FBD70333");

            var card1Id = Guid.Parse("E5B96E4F-B904-47C5-B0CA-77F40CE80441");
            var card2Id = Guid.Parse("F6CA7F50-CA15-48D6-C1DB-88F51DF90552");
            var card3Id = Guid.Parse("07DB8051-DB26-49E7-D2EC-99F62EFA0663");
            var card4Id = Guid.Parse("18EC9162-EC37-4AF8-E3FD-AA0730FB1774");
            var card5Id = Guid.Parse("29FDA273-FD48-4B09-F40E-BB1841FC2885");

            var trans1Id = Guid.Parse("3A0EB384-0E59-4C1A-051F-CC2952FD3996");
            var trans2Id = Guid.Parse("4B1FC495-1F6A-4D2B-1620-DD3A630E4AA7");
            var trans3Id = Guid.Parse("5C20D5A6-2A7B-4E3C-2731-EE4B741F5BB8");
            var trans4Id = Guid.Parse("6D31E6B7-3B8C-4F4D-3842-FF5C85206CC9");
            var trans5Id = Guid.Parse("7E42F7C8-4C9D-405E-4953-106D96317DDA");
            var trans6Id = Guid.Parse("8F5308D9-5DAE-416F-5A64-217EA7428EEB");

            modelBuilder.Entity<Account>(entity =>
            {
                entity.OwnsOne(a => a.Account_Number, owned =>
                {
                    owned.Property(p => p.Type_Of_Account).HasColumnName("Type_Of_Account").HasMaxLength(3);
                    owned.Property(p => p.Number_Of_Account).HasColumnName("Number_Of_Account").HasMaxLength(6);
                    owned.Property(p => p.Digits_Of_Control).HasColumnName("Digits_Of_Control").HasMaxLength(1);

                    owned.HasData(
                        new { AccountID_Account = account1Id, Type_Of_Account = "401", Number_Of_Account = "123456", Digits_Of_Control = "1" },
                        new { AccountID_Account = account2Id, Type_Of_Account = "401", Number_Of_Account = "223456", Digits_Of_Control = "1" },
                        new { AccountID_Account = account3Id, Type_Of_Account = "401", Number_Of_Account = "323456", Digits_Of_Control = "1" });
                });

                entity.HasData(
                    new { ID_Account = account1Id, Balance = 2500.75m, ID_Usuario = usuario1Id, UsuarioID_Usuario = usuario1Id },
                    new { ID_Account = account2Id, Balance = 9850.10m, ID_Usuario = usuario2Id, UsuarioID_Usuario = usuario2Id },
                    new { ID_Account = account3Id, Balance = 120.30m, ID_Usuario = usuario3Id, UsuarioID_Usuario = usuario3Id });
            });

            modelBuilder.Entity<Card>(entity =>
            {
                entity.OwnsOne(c => c.PAM_Card, owned =>
                {
                    owned.Property(p => p.Bank_Entity_Emiter).HasColumnName("Bank_Entity_Emiter");
                    owned.Property(p => p.Bank_Bin_Emiter).HasColumnName("Bank_Bin_Emiter");
                    owned.Property(p => p.Acound_Linked_Info).HasColumnName("Acound_Linked_Info").HasMaxLength(9);

                    owned.HasData(
                        new { CardID_Card = card1Id, Bank_Entity_Emiter = Domain.Entidades.Cards.PAM_Card.Bank_Entity_Enum.CoopHispanica, Bank_Bin_Emiter = Domain.Entidades.Cards.PAM_Card.Bank_BIN.CoopHispanica, Acound_Linked_Info = "11112222" },
                        new { CardID_Card = card2Id, Bank_Entity_Emiter = Domain.Entidades.Cards.PAM_Card.Bank_Entity_Enum.CoopHispanica, Bank_Bin_Emiter = Domain.Entidades.Cards.PAM_Card.Bank_BIN.CoopHispanica, Acound_Linked_Info = "33334444" },
                        new { CardID_Card = card3Id, Bank_Entity_Emiter = Domain.Entidades.Cards.PAM_Card.Bank_Entity_Enum.CoopHispanica, Bank_Bin_Emiter = Domain.Entidades.Cards.PAM_Card.Bank_BIN.CoopHispanica, Acound_Linked_Info = "55556666" },
                        new { CardID_Card = card4Id, Bank_Entity_Emiter = Domain.Entidades.Cards.PAM_Card.Bank_Entity_Enum.CoopHispanica, Bank_Bin_Emiter = Domain.Entidades.Cards.PAM_Card.Bank_BIN.CoopHispanica, Acound_Linked_Info = "77778888" },
                        new { CardID_Card = card5Id, Bank_Entity_Emiter = Domain.Entidades.Cards.PAM_Card.Bank_Entity_Enum.CoopHispanica, Bank_Bin_Emiter = Domain.Entidades.Cards.PAM_Card.Bank_BIN.CoopHispanica, Acound_Linked_Info = "99990000" });
                });

                entity.OwnsOne(c => c.Expiration_Date, owned =>
                {
                    owned.Property(p => p.MM).HasColumnName("Expiration_MM").HasMaxLength(2);
                    owned.Property(p => p.YY).HasColumnName("Expiration_YY").HasMaxLength(2);

                    owned.HasData(
                        new { CardID_Card = card1Id, MM = "01", YY = "28" },
                        new { CardID_Card = card2Id, MM = "02", YY = "28" },
                        new { CardID_Card = card3Id, MM = "03", YY = "29" },
                        new { CardID_Card = card4Id, MM = "04", YY = "29" },
                        new { CardID_Card = card5Id, MM = "05", YY = "30" });
                });

                entity.OwnsOne(c => c.CVV_Card, owned =>
                {
                    owned.Property(p => p.CVV_Number).HasColumnName("CVV_Number").HasMaxLength(3);

                    owned.HasData(
                        new { CardID_Card = card1Id, CVV_Number = "123" },
                        new { CardID_Card = card2Id, CVV_Number = "234" },
                        new { CardID_Card = card3Id, CVV_Number = "345" },
                        new { CardID_Card = card4Id, CVV_Number = "456" },
                        new { CardID_Card = card5Id, CVV_Number = "567" });
                });

                entity.HasData(
                    new { ID_Card = card1Id, ID_Account = account1Id, AccountID_Account = account1Id, Created_At = new DateTime(2026, 1, 10, 8, 0, 0, DateTimeKind.Utc) },
                    new { ID_Card = card2Id, ID_Account = account1Id, AccountID_Account = account1Id, Created_At = new DateTime(2026, 2, 10, 8, 0, 0, DateTimeKind.Utc) },
                    new { ID_Card = card3Id, ID_Account = account2Id, AccountID_Account = account2Id, Created_At = new DateTime(2026, 1, 15, 8, 0, 0, DateTimeKind.Utc) },
                    new { ID_Card = card4Id, ID_Account = account2Id, AccountID_Account = account2Id, Created_At = new DateTime(2026, 3, 5, 8, 0, 0, DateTimeKind.Utc) },
                    new { ID_Card = card5Id, ID_Account = account3Id, AccountID_Account = account3Id, Created_At = new DateTime(2026, 1, 20, 8, 0, 0, DateTimeKind.Utc) });
            });

            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    ID_Usuario = usuario1Id,
                    Name = "Ana",
                    Last_Name = "Gomez",
                    Email = "ana.gomez@test.local",
                    Password = "Pass1234*",
                    Type_Of_Document = Domain.Entidades.Usuario_Info.Type_Of_Document.Cedula,
                    Document_Number = "12345678",
                    Created_At = new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc)
                },
                new Usuario
                {
                    ID_Usuario = usuario2Id,
                    Name = "Luis",
                    Last_Name = "Perez",
                    Email = "luis.perez@test.local",
                    Password = "Pass1234*",
                    Type_Of_Document = Domain.Entidades.Usuario_Info.Type_Of_Document.Pasaporte,
                    Document_Number = "AA1234567",
                    Created_At = new DateTime(2026, 1, 2, 8, 0, 0, DateTimeKind.Utc)
                },
                new Usuario
                {
                    ID_Usuario = usuario3Id,
                    Name = "Maria",
                    Last_Name = "Lopez",
                    Email = "maria.lopez@test.local",
                    Password = "Pass1234*",
                    Type_Of_Document = Domain.Entidades.Usuario_Info.Type_Of_Document.Licencia_De_Conducir,
                    Document_Number = "B123456789",
                    Created_At = new DateTime(2026, 1, 3, 8, 0, 0, DateTimeKind.Utc)
                });

            modelBuilder.Entity<Transacction>().HasData(
                new { ID_Transacction = trans1Id, Created_At = new DateTime(2026, 4, 1, 10, 0, 0, DateTimeKind.Utc), ReferceConcept = "Pago servicios", AccountID_Account = account1Id },
                new { ID_Transacction = trans2Id, Created_At = new DateTime(2026, 4, 2, 10, 0, 0, DateTimeKind.Utc), ReferceConcept = "Transferencia recibida", AccountID_Account = account1Id },
                new { ID_Transacction = trans3Id, Created_At = new DateTime(2026, 4, 3, 10, 0, 0, DateTimeKind.Utc), ReferceConcept = "Compra supermercado", AccountID_Account = account2Id },
                new { ID_Transacction = trans4Id, Created_At = new DateTime(2026, 4, 4, 10, 0, 0, DateTimeKind.Utc), ReferceConcept = "Retiro cajero", AccountID_Account = account2Id },
                new { ID_Transacction = trans5Id, Created_At = new DateTime(2026, 4, 5, 10, 0, 0, DateTimeKind.Utc), ReferceConcept = "Recarga", AccountID_Account = account3Id },
                new { ID_Transacction = trans6Id, Created_At = new DateTime(2026, 4, 6, 10, 0, 0, DateTimeKind.Utc), ReferceConcept = "Pago tarjeta", AccountID_Account = account3Id });

            modelBuilder.Entity<Movements_Account>().HasData(
                new { ID_Movements = Guid.Parse("905319EA-6EBF-4270-6B75-328FB8539FFC"), Type_Movements = Domain.Entidades.Movements.Type_Movements.Ingreso, Amount = 500.00m, ID_Account = account1Id, AccountID_Account = account1Id, ID_Transacction = trans1Id, TransacctionID_Transacction = trans1Id },
                new { ID_Movements = Guid.Parse("A1642AFB-7FC0-4381-7C86-4390C964A10D"), Type_Movements = Domain.Entidades.Movements.Type_Movements.Retiro, Amount = 100.00m, ID_Account = account1Id, AccountID_Account = account1Id, ID_Transacction = trans1Id, TransacctionID_Transacction = trans1Id },
                new { ID_Movements = Guid.Parse("B2753B0C-80D1-4492-8D97-54A1DA75B21E"), Type_Movements = Domain.Entidades.Movements.Type_Movements.Ingreso, Amount = 1200.00m, ID_Account = account1Id, AccountID_Account = account1Id, ID_Transacction = trans2Id, TransacctionID_Transacction = trans2Id },
                new { ID_Movements = Guid.Parse("C3864C1D-91E2-45A3-9EA8-65B2EB86C32F"), Type_Movements = Domain.Entidades.Movements.Type_Movements.Retiro, Amount = 350.25m, ID_Account = account2Id, AccountID_Account = account2Id, ID_Transacction = trans3Id, TransacctionID_Transacction = trans3Id },
                new { ID_Movements = Guid.Parse("D4975D2E-A2F3-46B4-AFB9-76C3FC97D430"), Type_Movements = Domain.Entidades.Movements.Type_Movements.Ingreso, Amount = 900.00m, ID_Account = account2Id, AccountID_Account = account2Id, ID_Transacction = trans3Id, TransacctionID_Transacction = trans3Id },
                new { ID_Movements = Guid.Parse("E5A86E3F-B304-47C5-B0CA-87D40DA8E541"), Type_Movements = Domain.Entidades.Movements.Type_Movements.Retiro, Amount = 200.00m, ID_Account = account2Id, AccountID_Account = account2Id, ID_Transacction = trans4Id, TransacctionID_Transacction = trans4Id },
                new { ID_Movements = Guid.Parse("F6B97F40-C415-48D6-C1DB-98E51EB9F652"), Type_Movements = Domain.Entidades.Movements.Type_Movements.Ingreso, Amount = 50.00m, ID_Account = account3Id, AccountID_Account = account3Id, ID_Transacction = trans5Id, TransacctionID_Transacction = trans5Id },
                new { ID_Movements = Guid.Parse("07CA8051-D526-49E7-D2EC-A9F62FCA0763"), Type_Movements = Domain.Entidades.Movements.Type_Movements.Ingreso, Amount = 30.00m, ID_Account = account3Id, AccountID_Account = account3Id, ID_Transacction = trans5Id, TransacctionID_Transacction = trans5Id },
                new { ID_Movements = Guid.Parse("18DB9162-E637-4AF8-E3FD-BA0730DB1874"), Type_Movements = Domain.Entidades.Movements.Type_Movements.Retiro, Amount = 20.00m, ID_Account = account3Id, AccountID_Account = account3Id, ID_Transacction = trans6Id, TransacctionID_Transacction = trans6Id },
                new { ID_Movements = Guid.Parse("29EC A273-F748-4B09-F40E-CB1841EC2985".Replace(" ", "")), Type_Movements = Domain.Entidades.Movements.Type_Movements.Ingreso, Amount = 70.00m, ID_Account = account3Id, AccountID_Account = account3Id, ID_Transacction = trans6Id, TransacctionID_Transacction = trans6Id });
        }
    }
}
