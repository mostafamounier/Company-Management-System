using Microsoft.EntityFrameworkCore.Migrations;

namespace CompanyG02DAL.Migrations
{
    public partial class intial_create0021 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageName",
                table: "Empolyees",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageName",
                table: "Empolyees");
        }
    }
}
