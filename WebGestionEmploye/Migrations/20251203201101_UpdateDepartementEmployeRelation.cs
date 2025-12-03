using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebGestionEmploye.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDepartementEmployeRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_employes_departements_DepartementId",
                table: "employes");

            migrationBuilder.AddForeignKey(
                name: "FK_employes_departements_DepartementId",
                table: "employes",
                column: "DepartementId",
                principalTable: "departements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_employes_departements_DepartementId",
                table: "employes");

            migrationBuilder.AddForeignKey(
                name: "FK_employes_departements_DepartementId",
                table: "employes",
                column: "DepartementId",
                principalTable: "departements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
