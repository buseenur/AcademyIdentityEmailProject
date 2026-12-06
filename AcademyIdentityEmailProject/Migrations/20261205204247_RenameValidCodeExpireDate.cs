using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyIdentityEmailProject.Migrations
{
    /// <inheritdoc />
    public partial class RenameValidCodeExpireDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ValidCodeExpiretDate",
                table: "AspNetUsers",
                newName: "ValidCodeExpireDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ValidCodeExpireDate",
                table: "AspNetUsers",
                newName: "ValidCodeExpiretDate");
        }
    }
}
