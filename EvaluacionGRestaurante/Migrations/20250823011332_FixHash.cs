using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EvaluacionGRestaurante.Migrations
{
    /// <inheritdoc />
    public partial class FixHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "UsuarioId",
                keyValue: 1,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAECHlaaqFBOwP10/AL5FfzFHp5fWwUYAJnV7AiQR6VzElFcXxvX4m81U0ccVlhY48Nw==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "UsuarioId",
                keyValue: 1,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMbN8fAruMWMTIQ9AzNmQGTMr6RwTnrGFYA/EldCUlhEYlz1HotoSxkvNqHXWcvdTg==");
        }
    }
}
