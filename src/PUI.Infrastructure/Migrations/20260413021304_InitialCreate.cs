using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PUI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CredencialesPUI",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Usuario = table.Column<string>(type: "varchar(3)", unicode: false, maxLength: 3, nullable: false),
                    ClaveHash = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaModificacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CredencialesPUI", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReportesBusqueda",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(75)", unicode: false, maxLength: 75, nullable: false),
                    Curp = table.Column<string>(type: "varchar(18)", unicode: false, maxLength: 18, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PrimerApellido = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SegundoApellido = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FechaNacimiento = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    FechaDesaparicion = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    LugarNacimiento = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SexoAsignado = table.Column<string>(type: "varchar(1)", unicode: false, maxLength: 1, nullable: true),
                    Telefono = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: true),
                    Correo = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    Direccion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Calle = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Numero = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Colonia = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CodigoPostal = table.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: true),
                    MunicipioOAlcaldia = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EntidadFederativa = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    FechaRecepcion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaDesactivacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportesBusqueda", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BitacoraAuditoria",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Endpoint = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: false),
                    MetodoHttp = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    IpOrigen = table.Column<string>(type: "varchar(45)", unicode: false, maxLength: 45, nullable: true),
                    ReporteBusquedaId = table.Column<string>(type: "varchar(75)", unicode: false, maxLength: 75, nullable: true),
                    CuerpoSolicitud = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CodigoRespuesta = table.Column<int>(type: "int", nullable: false),
                    Direccion = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    FechaHora = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BitacoraAuditoria", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BitacoraAuditoria_ReportesBusqueda_ReporteBusquedaId",
                        column: x => x.ReporteBusquedaId,
                        principalTable: "ReportesBusqueda",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CoincidenciasNotificadas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReporteBusquedaId = table.Column<string>(type: "varchar(75)", unicode: false, maxLength: 75, nullable: false),
                    FaseBusqueda = table.Column<int>(type: "int", nullable: false),
                    TipoEvento = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FechaEvento = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    DescripcionLugarEvento = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DireccionEvento = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CalleEvento = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NumeroEvento = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ColoniaEvento = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CodigoPostalEvento = table.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: true),
                    MunicipioOAlcaldiaEvento = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EntidadFederativaEvento = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    NotificadaExitosamente = table.Column<bool>(type: "bit", nullable: false),
                    CodigoRespuestaPUI = table.Column<int>(type: "int", nullable: true),
                    FechaNotificacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoincidenciasNotificadas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CoincidenciasNotificadas_ReportesBusqueda_ReporteBusquedaId",
                        column: x => x.ReporteBusquedaId,
                        principalTable: "ReportesBusqueda",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BitacoraAuditoria_Endpoint",
                table: "BitacoraAuditoria",
                column: "Endpoint");

            migrationBuilder.CreateIndex(
                name: "IX_BitacoraAuditoria_FechaHora",
                table: "BitacoraAuditoria",
                column: "FechaHora");

            migrationBuilder.CreateIndex(
                name: "IX_BitacoraAuditoria_ReporteBusquedaId",
                table: "BitacoraAuditoria",
                column: "ReporteBusquedaId");

            migrationBuilder.CreateIndex(
                name: "IX_CoincidenciasNotificadas_FaseBusqueda",
                table: "CoincidenciasNotificadas",
                column: "FaseBusqueda");

            migrationBuilder.CreateIndex(
                name: "IX_CoincidenciasNotificadas_ReporteBusquedaId",
                table: "CoincidenciasNotificadas",
                column: "ReporteBusquedaId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportesBusqueda_Curp",
                table: "ReportesBusqueda",
                column: "Curp");

            migrationBuilder.CreateIndex(
                name: "IX_ReportesBusqueda_Estado",
                table: "ReportesBusqueda",
                column: "Estado");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BitacoraAuditoria");

            migrationBuilder.DropTable(
                name: "CoincidenciasNotificadas");

            migrationBuilder.DropTable(
                name: "CredencialesPUI");

            migrationBuilder.DropTable(
                name: "ReportesBusqueda");
        }
    }
}
