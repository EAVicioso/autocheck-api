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
                unique: true,
                filter: "\"Cedula\" IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "valid_cedula",
                schema: "autocheck",
                table: "UserAccount",
                sql: "\"Cedula\" ~ '^[0-9]{3}-[0-9]{7}-[0-9]$'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                LOCK TABLE autocheck."UserAccount" IN ACCESS EXCLUSIVE MODE;
                DO $rollback$ BEGIN
                    IF EXISTS (SELECT 1 FROM autocheck."UserAccount" WHERE "Cedula" IS NOT NULL) THEN
                        RAISE EXCEPTION 'Preserve registered citizen documents before rollback.';
                    END IF;
                END $rollback$;
                """);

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
