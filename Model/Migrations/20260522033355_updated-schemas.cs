using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Model.Migrations
{
    /// <inheritdoc />
    public partial class updatedschemas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PAM_Card_Bank_Entity_Emiter",
                table: "Cards",
                newName: "Bank_Entity_Emiter");

            migrationBuilder.RenameColumn(
                name: "PAM_Card_Bank_Bin_Emiter",
                table: "Cards",
                newName: "Bank_Bin_Emiter");

            migrationBuilder.RenameColumn(
                name: "PAM_Card_Acound_Linked_Info",
                table: "Cards",
                newName: "Acound_Linked_Info");

            migrationBuilder.RenameColumn(
                name: "CVV_Card_CVV_Number",
                table: "Cards",
                newName: "CVV_Number");

            migrationBuilder.AlterColumn<string>(
                name: "CVV_Number",
                table: "Cards",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Expiration_MM",
                table: "Cards",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Expiration_YY",
                table: "Cards",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Digits_Of_Control",
                table: "Accounts",
                type: "nvarchar(1)",
                maxLength: 1,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Number_Of_Account",
                table: "Accounts",
                type: "nvarchar(6)",
                maxLength: 6,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Type_Of_Account",
                table: "Accounts",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Expiration_MM",
                table: "Cards");

            migrationBuilder.DropColumn(
                name: "Expiration_YY",
                table: "Cards");

            migrationBuilder.DropColumn(
                name: "Digits_Of_Control",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "Number_Of_Account",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "Type_Of_Account",
                table: "Accounts");

            migrationBuilder.RenameColumn(
                name: "CVV_Number",
                table: "Cards",
                newName: "CVV_Card_CVV_Number");

            migrationBuilder.RenameColumn(
                name: "Bank_Entity_Emiter",
                table: "Cards",
                newName: "PAM_Card_Bank_Entity_Emiter");

            migrationBuilder.RenameColumn(
                name: "Bank_Bin_Emiter",
                table: "Cards",
                newName: "PAM_Card_Bank_Bin_Emiter");

            migrationBuilder.RenameColumn(
                name: "Acound_Linked_Info",
                table: "Cards",
                newName: "PAM_Card_Acound_Linked_Info");

            migrationBuilder.AlterColumn<string>(
                name: "CVV_Card_CVV_Number",
                table: "Cards",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(3)",
                oldMaxLength: 3);
        }
    }
}
