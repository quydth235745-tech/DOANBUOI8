using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyHosting.Migrations
{
    /// <inheritdoc />
    public partial class CapNhatCSDL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NgaySinh",
                table: "NhanVien",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NgaySinh",
                table: "NhanVien");
        }
    }
}
