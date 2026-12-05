using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutoCheck.Api.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCitizenCedula : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Cedula",
                schema: "autocheck",
                table: "UserAccount",
                type: "character varying(13)",
                maxLength: 13,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserAccount_Cedula",
                schema: "autocheck",
                table: "UserAccount",
                column: "Cedula",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "valid_cedula",
                schema: "autocheck",
                table: "UserAccount",
                sql: "\"Cedula\" ~ '^[0-9]{3}-[0-9]{7}-[0-9]$'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserAccount_Cedula",
                schema: "autocheck",
                table: "UserAccount");

            migrationBuilder.DropCheckConstraint(
                name: "valid_cedula",
                schema: "autocheck",
                table: "UserAccount");

            migrationBuilder.DropColumn(
                name: "Cedula",
                schema: "autocheck",
                table: "UserAccount");
        }
    }
}
