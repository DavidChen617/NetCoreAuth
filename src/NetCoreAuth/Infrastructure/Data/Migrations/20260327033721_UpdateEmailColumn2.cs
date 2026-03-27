using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NetCoreAuth.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateEmailColumn2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Email_Value",
                table: "Users",
                newName: "Email");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Users",
                newName: "Email_Value");
        }
    }
}
