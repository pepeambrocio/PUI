using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PUI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AmpliarCredenciales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Usuario",
                table: "CredencialesPUI",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(3)",
                oldUnicode: false,
                oldMaxLength: 3);

            migrationBuilder.CreateIndex(
                name: "IX_CredencialesPUI_Usuario",
                table: "CredencialesPUI",
                column: "Usuario",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CredencialesPUI_Usuario",
                table: "CredencialesPUI");

            migrationBuilder.AlterColumn<string>(
                name: "Usuario",
                table: "CredencialesPUI",
                type: "varchar(3)",
                unicode: false,
                maxLength: 3,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50);
        }
    }
}
