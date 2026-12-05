using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutoCheck.Api.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ReserveCitizenRegistration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PendingCitizenRegistration",
                schema: "autocheck",
                columns: table => new
                {
                    Cedula = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: false),
                    Email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Correlation = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PendingCitizenRegistration", x => x.Cedula);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PendingCitizenRegistration_Email",
                schema: "autocheck",
                table: "PendingCitizenRegistration",
                column: "Email",
                unique: true);

            migrationBuilder.Sql("""
                DO $role$ BEGIN
                    IF EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'autocheck_api') THEN
                        GRANT SELECT, INSERT, DELETE ON autocheck."PendingCitizenRegistration" TO autocheck_api;
                    END IF;
                END $role$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                LOCK TABLE autocheck."PendingCitizenRegistration" IN ACCESS EXCLUSIVE MODE;
                DO $rollback$ BEGIN
                    IF EXISTS (SELECT 1 FROM autocheck."PendingCitizenRegistration") THEN
                        RAISE EXCEPTION 'Reconcile pending citizen registrations before rollback.';
                    END IF;
                END $rollback$;
                """);

            migrationBuilder.DropTable(
                name: "PendingCitizenRegistration",
                schema: "autocheck");
        }
    }
}
