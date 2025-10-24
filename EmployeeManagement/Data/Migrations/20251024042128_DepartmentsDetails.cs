using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class DepartmentsDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
             name: "Departments",
             columns: table => new
             {
                 Id = table.Column<int>(type: "int", nullable: false)
                     .Annotation("SqlServer:Identity", "1, 1"),
                 Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                 DepartmentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
              
             },
             constraints: table =>
             {
                 table.PrimaryKey("PK_Departments", x => x.Id);
             });

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
               name: "Departments");
        }
    }
}
