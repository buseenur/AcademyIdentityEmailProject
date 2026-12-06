using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyIdentityEmailProject.Migrations
{
    /// <inheritdoc />
    public partial class EmailVerification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastVerificationEmailSentAt",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ValidCodeExpiretDate",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastVerificationEmailSentAt",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "ValidCodeExpiretDate",
                table: "AspNetUsers");
        }
    }
}
