using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CentroSalud.DAL.Migrations
{
    /// <inheritdoc />
    public partial class SegundaMigracionDatosPersonas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CodigoPostal",
                table: "Pacientes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdEspecialidad",
                table: "Pacientes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdMedico",
                table: "Pacientes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroSeguridadSocial",
                table: "Pacientes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodigoPostal",
                table: "Medicos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Direccion",
                table: "Medicos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroSeguridadSocial",
                table: "Medicos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Poblacion",
                table: "Medicos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Provincia",
                table: "Medicos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TipoMedico",
                table: "Medicos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TipoPersona",
                table: "Especialidades",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodigoPostal",
                table: "Empleados",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Direccion",
                table: "Empleados",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdEspecialidad",
                table: "Empleados",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroSeguridadSocial",
                table: "Empleados",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Poblacion",
                table: "Empleados",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Provincia",
                table: "Empleados",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pacientes_IdEspecialidad",
                table: "Pacientes",
                column: "IdEspecialidad");

            migrationBuilder.CreateIndex(
                name: "IX_Pacientes_IdMedico",
                table: "Pacientes",
                column: "IdMedico");

            migrationBuilder.CreateIndex(
                name: "IX_Empleados_IdEspecialidad",
                table: "Empleados",
                column: "IdEspecialidad");

            migrationBuilder.AddForeignKey(
                name: "FK_Empleados_Especialidades_IdEspecialidad",
                table: "Empleados",
                column: "IdEspecialidad",
                principalTable: "Especialidades",
                principalColumn: "IdEspecialidad",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Pacientes_Especialidades_IdEspecialidad",
                table: "Pacientes",
                column: "IdEspecialidad",
                principalTable: "Especialidades",
                principalColumn: "IdEspecialidad",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Pacientes_Medicos_IdMedico",
                table: "Pacientes",
                column: "IdMedico",
                principalTable: "Medicos",
                principalColumn: "IdMedico",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Empleados_Especialidades_IdEspecialidad",
                table: "Empleados");

            migrationBuilder.DropForeignKey(
                name: "FK_Pacientes_Especialidades_IdEspecialidad",
                table: "Pacientes");

            migrationBuilder.DropForeignKey(
                name: "FK_Pacientes_Medicos_IdMedico",
                table: "Pacientes");

            migrationBuilder.DropIndex(
                name: "IX_Pacientes_IdEspecialidad",
                table: "Pacientes");

            migrationBuilder.DropIndex(
                name: "IX_Pacientes_IdMedico",
                table: "Pacientes");

            migrationBuilder.DropIndex(
                name: "IX_Empleados_IdEspecialidad",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "CodigoPostal",
                table: "Pacientes");

            migrationBuilder.DropColumn(
                name: "IdEspecialidad",
                table: "Pacientes");

            migrationBuilder.DropColumn(
                name: "IdMedico",
                table: "Pacientes");

            migrationBuilder.DropColumn(
                name: "NumeroSeguridadSocial",
                table: "Pacientes");

            migrationBuilder.DropColumn(
                name: "CodigoPostal",
                table: "Medicos");

            migrationBuilder.DropColumn(
                name: "Direccion",
                table: "Medicos");

            migrationBuilder.DropColumn(
                name: "NumeroSeguridadSocial",
                table: "Medicos");

            migrationBuilder.DropColumn(
                name: "Poblacion",
                table: "Medicos");

            migrationBuilder.DropColumn(
                name: "Provincia",
                table: "Medicos");

            migrationBuilder.DropColumn(
                name: "TipoMedico",
                table: "Medicos");

            migrationBuilder.DropColumn(
                name: "TipoPersona",
                table: "Especialidades");

            migrationBuilder.DropColumn(
                name: "CodigoPostal",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "Direccion",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "IdEspecialidad",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "NumeroSeguridadSocial",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "Poblacion",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "Provincia",
                table: "Empleados");
        }
    }
}
