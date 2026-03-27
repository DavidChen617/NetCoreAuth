using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NetCoreAuth.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTokenColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HashedToken",
                table: "RefreshTokens");

            migrationBuilder.AddColumn<string>(
                name: "Token",
                table: "RefreshTokens",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Token",
                table: "RefreshTokens");

            migrationBuilder.AddColumn<string>(
                name: "HashedToken",
                table: "RefreshTokens",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                comment: "SHA256 hash of the refresh token. The raw token is only sent to the client once.");
        }
    }
}
