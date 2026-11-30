using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace voiceSpend.Dominio.Migrations
{
    /// <inheritdoc />
    public partial class IndiceUsuarioFecha : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Transacciones_IdUsuarioTelegram_Fecha",
                table: "Transacciones",
                columns: new[] { "IdUsuarioTelegram", "Fecha" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Transacciones_IdUsuarioTelegram_Fecha",
                table: "Transacciones");
        }
    }
}
