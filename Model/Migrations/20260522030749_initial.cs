using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Model.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    ID_Usuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Last_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type_Of_Document = table.Column<int>(type: "int", nullable: false),
                    Document_Number = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.ID_Usuario);
                });

            migrationBuilder.CreateTable(
                name: "Accounts",
                columns: table => new
                {
                    ID_Account = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Balance = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    ID_Usuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UsuarioID_Usuario = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accounts", x => x.ID_Account);
                    table.ForeignKey(
                        name: "FK_Accounts_Usuarios_UsuarioID_Usuario",
                        column: x => x.UsuarioID_Usuario,
                        principalTable: "Usuarios",
                        principalColumn: "ID_Usuario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Cards",
                columns: table => new
                {
                    ID_Card = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PAM_Card_Bank_Entity_Emiter = table.Column<int>(type: "int", nullable: false),
                    PAM_Card_Bank_Bin_Emiter = table.Column<int>(type: "int", nullable: false),
                    PAM_Card_Acound_Linked_Info = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false),
                    CVV_Card_CVV_Number = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ID_Account = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccountID_Account = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cards", x => x.ID_Card);
                    table.ForeignKey(
                        name: "FK_Cards_Accounts_AccountID_Account",
                        column: x => x.AccountID_Account,
                        principalTable: "Accounts",
                        principalColumn: "ID_Account",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Transacctions",
                columns: table => new
                {
                    ID_Transacction = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReferceConcept = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    AccountID_Account = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transacctions", x => x.ID_Transacction);
                    table.ForeignKey(
                        name: "FK_Transacctions_Accounts_AccountID_Account",
                        column: x => x.AccountID_Account,
                        principalTable: "Accounts",
                        principalColumn: "ID_Account");
                });

            migrationBuilder.CreateTable(
                name: "Movements_Accounts",
                columns: table => new
                {
                    ID_Movements = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type_Movements = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    ID_Account = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccountID_Account = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ID_Transacction = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransacctionID_Transacction = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movements_Accounts", x => x.ID_Movements);
                    table.ForeignKey(
                        name: "FK_Movements_Accounts_Accounts_AccountID_Account",
                        column: x => x.AccountID_Account,
                        principalTable: "Accounts",
                        principalColumn: "ID_Account",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Movements_Accounts_Transacctions_TransacctionID_Transacction",
                        column: x => x.TransacctionID_Transacction,
                        principalTable: "Transacctions",
                        principalColumn: "ID_Transacction",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_UsuarioID_Usuario",
                table: "Accounts",
                column: "UsuarioID_Usuario");

            migrationBuilder.CreateIndex(
                name: "IX_Cards_AccountID_Account",
                table: "Cards",
                column: "AccountID_Account");

            migrationBuilder.CreateIndex(
                name: "IX_Movements_Accounts_AccountID_Account",
                table: "Movements_Accounts",
                column: "AccountID_Account");

            migrationBuilder.CreateIndex(
                name: "IX_Movements_Accounts_TransacctionID_Transacction",
                table: "Movements_Accounts",
                column: "TransacctionID_Transacction");

            migrationBuilder.CreateIndex(
                name: "IX_Transacctions_AccountID_Account",
                table: "Transacctions",
                column: "AccountID_Account");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cards");

            migrationBuilder.DropTable(
                name: "Movements_Accounts");

            migrationBuilder.DropTable(
                name: "Transacctions");

            migrationBuilder.DropTable(
                name: "Accounts");

            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}
