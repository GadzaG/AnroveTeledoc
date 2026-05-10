using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnroveTeledoc.Infrastructure.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "clients",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "timezone('utc', now())"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "timezone('utc', now())"),
                    inn = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    type = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    title = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_clients", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "founders",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    inn = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    first_name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    last_name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    patronymic = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "timezone('utc', now())"),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "timezone('utc', now())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_founders", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "client_founders",
                columns: table => new
                {
                    client_id = table.Column<Guid>(type: "uuid", nullable: false),
                    founder_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "timezone('utc', now())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_client_founders", x => new { x.client_id, x.founder_id });
                    table.ForeignKey(
                        name: "fk_client_founders_clients_client_id",
                        column: x => x.client_id,
                        principalTable: "clients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_client_founders_founders_founder_id",
                        column: x => x.founder_id,
                        principalTable: "founders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_client_founders_client_id",
                table: "client_founders",
                column: "client_id");

            migrationBuilder.CreateIndex(
                name: "ix_client_founders_created_at",
                table: "client_founders",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "ix_client_founders_founder_id",
                table: "client_founders",
                column: "founder_id");

            migrationBuilder.CreateIndex(
                name: "ix_clients_created_at",
                table: "clients",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "ix_clients_type",
                table: "clients",
                column: "type");

            migrationBuilder.CreateIndex(
                name: "ix_clients_updated_at",
                table: "clients",
                column: "updated_at");

            migrationBuilder.CreateIndex(
                name: "ux_clients_inn",
                table: "clients",
                column: "inn",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_clients_title",
                table: "clients",
                column: "title",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_founders_created_at",
                table: "founders",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "ix_founders_full_name",
                table: "founders",
                columns: new[] { "last_name", "first_name", "patronymic" });

            migrationBuilder.CreateIndex(
                name: "ix_founders_updated_at",
                table: "founders",
                column: "updated_at");

            migrationBuilder.CreateIndex(
                name: "ux_founders_inn",
                table: "founders",
                column: "inn",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "client_founders");

            migrationBuilder.DropTable(
                name: "clients");

            migrationBuilder.DropTable(
                name: "founders");
        }
    }
}
