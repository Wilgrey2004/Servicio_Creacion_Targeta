using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Model.Migrations
{
    /// <inheritdoc />
    public partial class seedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "ID_Usuario", "Created_At", "Document_Number", "Email", "Last_Name", "Name", "Password", "Type_Of_Document" },
                values: new object[,]
                {
                    { new Guid("8f3d1e7b-7b0d-4d4d-a16c-2a22b6b1d202"), new DateTime(2026, 1, 2, 8, 0, 0, 0, DateTimeKind.Utc), "AA1234567", "luis.perez@test.local", "Perez", "Luis", "Pass1234*", 2 },
                    { new Guid("9d1f2a4c-9a8f-4aa3-bd47-3f19a0a3e101"), new DateTime(2026, 1, 1, 8, 0, 0, 0, DateTimeKind.Utc), "12345678", "ana.gomez@test.local", "Gomez", "Ana", "Pass1234*", 1 },
                    { new Guid("a4b8c3d6-1f2a-4e91-9820-9e77d4c4f303"), new DateTime(2026, 1, 3, 8, 0, 0, 0, DateTimeKind.Utc), "B123456789", "maria.lopez@test.local", "Lopez", "Maria", "Pass1234*", 3 }
                });

            migrationBuilder.InsertData(
                table: "Accounts",
                columns: new[] { "ID_Account", "Balance", "ID_Usuario", "UsuarioID_Usuario", "Digits_Of_Control", "Number_Of_Account", "Type_Of_Account" },
                values: new object[,]
                {
                    { new Guid("b2e93b1c-86d1-44f2-8d97-44f1d9b50111"), 2500.75m, new Guid("9d1f2a4c-9a8f-4aa3-bd47-3f19a0a3e101"), new Guid("9d1f2a4c-9a8f-4aa3-bd47-3f19a0a3e101"), "1", "123456", "401" },
                    { new Guid("c3f74c2d-97e2-45a3-9ea8-55f2eac60222"), 9850.10m, new Guid("8f3d1e7b-7b0d-4d4d-a16c-2a22b6b1d202"), new Guid("8f3d1e7b-7b0d-4d4d-a16c-2a22b6b1d202"), "1", "223456", "401" },
                    { new Guid("d4a85d3e-a8f3-46b4-afb9-66f3fbd70333"), 120.30m, new Guid("a4b8c3d6-1f2a-4e91-9820-9e77d4c4f303"), new Guid("a4b8c3d6-1f2a-4e91-9820-9e77d4c4f303"), "1", "323456", "401" }
                });

            migrationBuilder.InsertData(
                table: "Cards",
                columns: new[] { "ID_Card", "AccountID_Account", "Created_At", "ID_Account", "CVV_Number", "Expiration_MM", "Expiration_YY", "Acound_Linked_Info", "Bank_Bin_Emiter", "Bank_Entity_Emiter" },
                values: new object[,]
                {
                    { new Guid("07db8051-db26-49e7-d2ec-99f62efa0663"), new Guid("c3f74c2d-97e2-45a3-9ea8-55f2eac60222"), new DateTime(2026, 1, 15, 8, 0, 0, 0, DateTimeKind.Utc), new Guid("c3f74c2d-97e2-45a3-9ea8-55f2eac60222"), "345", "03", "29", "55556666", 400000, 4 },
                    { new Guid("18ec9162-ec37-4af8-e3fd-aa0730fb1774"), new Guid("c3f74c2d-97e2-45a3-9ea8-55f2eac60222"), new DateTime(2026, 3, 5, 8, 0, 0, 0, DateTimeKind.Utc), new Guid("c3f74c2d-97e2-45a3-9ea8-55f2eac60222"), "456", "04", "29", "77778888", 400000, 4 },
                    { new Guid("29fda273-fd48-4b09-f40e-bb1841fc2885"), new Guid("d4a85d3e-a8f3-46b4-afb9-66f3fbd70333"), new DateTime(2026, 1, 20, 8, 0, 0, 0, DateTimeKind.Utc), new Guid("d4a85d3e-a8f3-46b4-afb9-66f3fbd70333"), "567", "05", "30", "99990000", 400000, 4 },
                    { new Guid("e5b96e4f-b904-47c5-b0ca-77f40ce80441"), new Guid("b2e93b1c-86d1-44f2-8d97-44f1d9b50111"), new DateTime(2026, 1, 10, 8, 0, 0, 0, DateTimeKind.Utc), new Guid("b2e93b1c-86d1-44f2-8d97-44f1d9b50111"), "123", "01", "28", "11112222", 400000, 4 },
                    { new Guid("f6ca7f50-ca15-48d6-c1db-88f51df90552"), new Guid("b2e93b1c-86d1-44f2-8d97-44f1d9b50111"), new DateTime(2026, 2, 10, 8, 0, 0, 0, DateTimeKind.Utc), new Guid("b2e93b1c-86d1-44f2-8d97-44f1d9b50111"), "234", "02", "28", "33334444", 400000, 4 }
                });

            migrationBuilder.InsertData(
                table: "Transacctions",
                columns: new[] { "ID_Transacction", "AccountID_Account", "Created_At", "ReferceConcept" },
                values: new object[,]
                {
                    { new Guid("3a0eb384-0e59-4c1a-051f-cc2952fd3996"), new Guid("b2e93b1c-86d1-44f2-8d97-44f1d9b50111"), new DateTime(2026, 4, 1, 10, 0, 0, 0, DateTimeKind.Utc), "Pago servicios" },
                    { new Guid("4b1fc495-1f6a-4d2b-1620-dd3a630e4aa7"), new Guid("b2e93b1c-86d1-44f2-8d97-44f1d9b50111"), new DateTime(2026, 4, 2, 10, 0, 0, 0, DateTimeKind.Utc), "Transferencia recibida" },
                    { new Guid("5c20d5a6-2a7b-4e3c-2731-ee4b741f5bb8"), new Guid("c3f74c2d-97e2-45a3-9ea8-55f2eac60222"), new DateTime(2026, 4, 3, 10, 0, 0, 0, DateTimeKind.Utc), "Compra supermercado" },
                    { new Guid("6d31e6b7-3b8c-4f4d-3842-ff5c85206cc9"), new Guid("c3f74c2d-97e2-45a3-9ea8-55f2eac60222"), new DateTime(2026, 4, 4, 10, 0, 0, 0, DateTimeKind.Utc), "Retiro cajero" },
                    { new Guid("7e42f7c8-4c9d-405e-4953-106d96317dda"), new Guid("d4a85d3e-a8f3-46b4-afb9-66f3fbd70333"), new DateTime(2026, 4, 5, 10, 0, 0, 0, DateTimeKind.Utc), "Recarga" },
                    { new Guid("8f5308d9-5dae-416f-5a64-217ea7428eeb"), new Guid("d4a85d3e-a8f3-46b4-afb9-66f3fbd70333"), new DateTime(2026, 4, 6, 10, 0, 0, 0, DateTimeKind.Utc), "Pago tarjeta" }
                });

            migrationBuilder.InsertData(
                table: "Movements_Accounts",
                columns: new[] { "ID_Movements", "AccountID_Account", "Amount", "ID_Account", "ID_Transacction", "TransacctionID_Transacction", "Type_Movements" },
                values: new object[,]
                {
                    { new Guid("07ca8051-d526-49e7-d2ec-a9f62fca0763"), new Guid("d4a85d3e-a8f3-46b4-afb9-66f3fbd70333"), 30.00m, new Guid("d4a85d3e-a8f3-46b4-afb9-66f3fbd70333"), new Guid("7e42f7c8-4c9d-405e-4953-106d96317dda"), new Guid("7e42f7c8-4c9d-405e-4953-106d96317dda"), 1 },
                    { new Guid("18db9162-e637-4af8-e3fd-ba0730db1874"), new Guid("d4a85d3e-a8f3-46b4-afb9-66f3fbd70333"), 20.00m, new Guid("d4a85d3e-a8f3-46b4-afb9-66f3fbd70333"), new Guid("8f5308d9-5dae-416f-5a64-217ea7428eeb"), new Guid("8f5308d9-5dae-416f-5a64-217ea7428eeb"), 0 },
                    { new Guid("29eca273-f748-4b09-f40e-cb1841ec2985"), new Guid("d4a85d3e-a8f3-46b4-afb9-66f3fbd70333"), 70.00m, new Guid("d4a85d3e-a8f3-46b4-afb9-66f3fbd70333"), new Guid("8f5308d9-5dae-416f-5a64-217ea7428eeb"), new Guid("8f5308d9-5dae-416f-5a64-217ea7428eeb"), 1 },
                    { new Guid("905319ea-6ebf-4270-6b75-328fb8539ffc"), new Guid("b2e93b1c-86d1-44f2-8d97-44f1d9b50111"), 500.00m, new Guid("b2e93b1c-86d1-44f2-8d97-44f1d9b50111"), new Guid("3a0eb384-0e59-4c1a-051f-cc2952fd3996"), new Guid("3a0eb384-0e59-4c1a-051f-cc2952fd3996"), 1 },
                    { new Guid("a1642afb-7fc0-4381-7c86-4390c964a10d"), new Guid("b2e93b1c-86d1-44f2-8d97-44f1d9b50111"), 100.00m, new Guid("b2e93b1c-86d1-44f2-8d97-44f1d9b50111"), new Guid("3a0eb384-0e59-4c1a-051f-cc2952fd3996"), new Guid("3a0eb384-0e59-4c1a-051f-cc2952fd3996"), 0 },
                    { new Guid("b2753b0c-80d1-4492-8d97-54a1da75b21e"), new Guid("b2e93b1c-86d1-44f2-8d97-44f1d9b50111"), 1200.00m, new Guid("b2e93b1c-86d1-44f2-8d97-44f1d9b50111"), new Guid("4b1fc495-1f6a-4d2b-1620-dd3a630e4aa7"), new Guid("4b1fc495-1f6a-4d2b-1620-dd3a630e4aa7"), 1 },
                    { new Guid("c3864c1d-91e2-45a3-9ea8-65b2eb86c32f"), new Guid("c3f74c2d-97e2-45a3-9ea8-55f2eac60222"), 350.25m, new Guid("c3f74c2d-97e2-45a3-9ea8-55f2eac60222"), new Guid("5c20d5a6-2a7b-4e3c-2731-ee4b741f5bb8"), new Guid("5c20d5a6-2a7b-4e3c-2731-ee4b741f5bb8"), 0 },
                    { new Guid("d4975d2e-a2f3-46b4-afb9-76c3fc97d430"), new Guid("c3f74c2d-97e2-45a3-9ea8-55f2eac60222"), 900.00m, new Guid("c3f74c2d-97e2-45a3-9ea8-55f2eac60222"), new Guid("5c20d5a6-2a7b-4e3c-2731-ee4b741f5bb8"), new Guid("5c20d5a6-2a7b-4e3c-2731-ee4b741f5bb8"), 1 },
                    { new Guid("e5a86e3f-b304-47c5-b0ca-87d40da8e541"), new Guid("c3f74c2d-97e2-45a3-9ea8-55f2eac60222"), 200.00m, new Guid("c3f74c2d-97e2-45a3-9ea8-55f2eac60222"), new Guid("6d31e6b7-3b8c-4f4d-3842-ff5c85206cc9"), new Guid("6d31e6b7-3b8c-4f4d-3842-ff5c85206cc9"), 0 },
                    { new Guid("f6b97f40-c415-48d6-c1db-98e51eb9f652"), new Guid("d4a85d3e-a8f3-46b4-afb9-66f3fbd70333"), 50.00m, new Guid("d4a85d3e-a8f3-46b4-afb9-66f3fbd70333"), new Guid("7e42f7c8-4c9d-405e-4953-106d96317dda"), new Guid("7e42f7c8-4c9d-405e-4953-106d96317dda"), 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Cards",
                keyColumn: "ID_Card",
                keyValue: new Guid("07db8051-db26-49e7-d2ec-99f62efa0663"));

            migrationBuilder.DeleteData(
                table: "Cards",
                keyColumn: "ID_Card",
                keyValue: new Guid("18ec9162-ec37-4af8-e3fd-aa0730fb1774"));

            migrationBuilder.DeleteData(
                table: "Cards",
                keyColumn: "ID_Card",
                keyValue: new Guid("29fda273-fd48-4b09-f40e-bb1841fc2885"));

            migrationBuilder.DeleteData(
                table: "Cards",
                keyColumn: "ID_Card",
                keyValue: new Guid("e5b96e4f-b904-47c5-b0ca-77f40ce80441"));

            migrationBuilder.DeleteData(
                table: "Cards",
                keyColumn: "ID_Card",
                keyValue: new Guid("f6ca7f50-ca15-48d6-c1db-88f51df90552"));

            migrationBuilder.DeleteData(
                table: "Movements_Accounts",
                keyColumn: "ID_Movements",
                keyValue: new Guid("07ca8051-d526-49e7-d2ec-a9f62fca0763"));

            migrationBuilder.DeleteData(
                table: "Movements_Accounts",
                keyColumn: "ID_Movements",
                keyValue: new Guid("18db9162-e637-4af8-e3fd-ba0730db1874"));

            migrationBuilder.DeleteData(
                table: "Movements_Accounts",
                keyColumn: "ID_Movements",
                keyValue: new Guid("29eca273-f748-4b09-f40e-cb1841ec2985"));

            migrationBuilder.DeleteData(
                table: "Movements_Accounts",
                keyColumn: "ID_Movements",
                keyValue: new Guid("905319ea-6ebf-4270-6b75-328fb8539ffc"));

            migrationBuilder.DeleteData(
                table: "Movements_Accounts",
                keyColumn: "ID_Movements",
                keyValue: new Guid("a1642afb-7fc0-4381-7c86-4390c964a10d"));

            migrationBuilder.DeleteData(
                table: "Movements_Accounts",
                keyColumn: "ID_Movements",
                keyValue: new Guid("b2753b0c-80d1-4492-8d97-54a1da75b21e"));

            migrationBuilder.DeleteData(
                table: "Movements_Accounts",
                keyColumn: "ID_Movements",
                keyValue: new Guid("c3864c1d-91e2-45a3-9ea8-65b2eb86c32f"));

            migrationBuilder.DeleteData(
                table: "Movements_Accounts",
                keyColumn: "ID_Movements",
                keyValue: new Guid("d4975d2e-a2f3-46b4-afb9-76c3fc97d430"));

            migrationBuilder.DeleteData(
                table: "Movements_Accounts",
                keyColumn: "ID_Movements",
                keyValue: new Guid("e5a86e3f-b304-47c5-b0ca-87d40da8e541"));

            migrationBuilder.DeleteData(
                table: "Movements_Accounts",
                keyColumn: "ID_Movements",
                keyValue: new Guid("f6b97f40-c415-48d6-c1db-98e51eb9f652"));

            migrationBuilder.DeleteData(
                table: "Transacctions",
                keyColumn: "ID_Transacction",
                keyValue: new Guid("3a0eb384-0e59-4c1a-051f-cc2952fd3996"));

            migrationBuilder.DeleteData(
                table: "Transacctions",
                keyColumn: "ID_Transacction",
                keyValue: new Guid("4b1fc495-1f6a-4d2b-1620-dd3a630e4aa7"));

            migrationBuilder.DeleteData(
                table: "Transacctions",
                keyColumn: "ID_Transacction",
                keyValue: new Guid("5c20d5a6-2a7b-4e3c-2731-ee4b741f5bb8"));

            migrationBuilder.DeleteData(
                table: "Transacctions",
                keyColumn: "ID_Transacction",
                keyValue: new Guid("6d31e6b7-3b8c-4f4d-3842-ff5c85206cc9"));

            migrationBuilder.DeleteData(
                table: "Transacctions",
                keyColumn: "ID_Transacction",
                keyValue: new Guid("7e42f7c8-4c9d-405e-4953-106d96317dda"));

            migrationBuilder.DeleteData(
                table: "Transacctions",
                keyColumn: "ID_Transacction",
                keyValue: new Guid("8f5308d9-5dae-416f-5a64-217ea7428eeb"));

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "ID_Account",
                keyValue: new Guid("b2e93b1c-86d1-44f2-8d97-44f1d9b50111"));

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "ID_Account",
                keyValue: new Guid("c3f74c2d-97e2-45a3-9ea8-55f2eac60222"));

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "ID_Account",
                keyValue: new Guid("d4a85d3e-a8f3-46b4-afb9-66f3fbd70333"));

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "ID_Usuario",
                keyValue: new Guid("8f3d1e7b-7b0d-4d4d-a16c-2a22b6b1d202"));

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "ID_Usuario",
                keyValue: new Guid("9d1f2a4c-9a8f-4aa3-bd47-3f19a0a3e101"));

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "ID_Usuario",
                keyValue: new Guid("a4b8c3d6-1f2a-4e91-9820-9e77d4c4f303"));
        }
    }
}
