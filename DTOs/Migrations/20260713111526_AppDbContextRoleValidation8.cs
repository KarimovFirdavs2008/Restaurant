using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication2.Migrations
{
    /// <inheritdoc />
    public partial class AppDbContextRoleValidation8 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_Deliveries_DeliveryId",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_DeliveryId",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "DeliveryId",
                table: "Employees");

            migrationBuilder.AddColumn<int>(
                name: "EmployeeId",
                table: "Deliveries",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EmployeedId",
                table: "Deliveries",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Deliveries_EmployeeId",
                table: "Deliveries",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Deliveries_Employees_EmployeeId",
                table: "Deliveries",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Deliveries_Employees_EmployeeId",
                table: "Deliveries");

            migrationBuilder.DropIndex(
                name: "IX_Deliveries_EmployeeId",
                table: "Deliveries");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "Deliveries");

            migrationBuilder.DropColumn(
                name: "EmployeedId",
                table: "Deliveries");

            migrationBuilder.AddColumn<int>(
                name: "DeliveryId",
                table: "Employees",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_DeliveryId",
                table: "Employees",
                column: "DeliveryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_Deliveries_DeliveryId",
                table: "Employees",
                column: "DeliveryId",
                principalTable: "Deliveries",
                principalColumn: "Id");
        }
    }
}
