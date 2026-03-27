using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NetCoreAuth.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class Initialize : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    HashedToken = table.Column<string>(type: "TEXT", nullable: false, comment: "SHA256 hash of the refresh token. The raw token is only sent to the client once."),
                    IsRevoked = table.Column<bool>(type: "INTEGER", nullable: false, comment: "Indicates whether the token has been revoked. Set to true on logout or token rotation."),
                    ExpiresAt = table.Column<DateTime>(type: "TEXT", nullable: false, comment: "Token expiration time. Tokens past this time are considered invalid."),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserAuthProviders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false, comment: "Unique identifier"),
                    Provider = table.Column<string>(type: "TEXT", nullable: false, comment: "User provider name, e.g. local, google"),
                    ProviderUserId = table.Column<string>(type: "TEXT", nullable: true, comment: "User ID of external login provider, such as Google sub, Line userId, null for local login"),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true, comment: "A hashed password"),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAuthProviders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false, comment: "User name"),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false, comment: "Email address"),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "UserAuthProviders");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
