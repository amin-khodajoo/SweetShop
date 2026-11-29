using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SweetShop.Infrastructure.Data;

#nullable disable

namespace SweetShop.Infrastructure.Migrations;

[DbContext(typeof(SweetShopDbContext))]
[Migration("20261129130000_AddPasswordReset")]
public partial class AddPasswordReset : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "PasswordResetCodeHash", table: "Users", type: "nvarchar(64)", maxLength: 64, nullable: true);
        migrationBuilder.AddColumn<DateTime>(
            name: "PasswordResetExpiresAt", table: "Users", type: "datetime2", nullable: true);
        migrationBuilder.AddColumn<DateTime>(
            name: "PasswordResetRequestedAt", table: "Users", type: "datetime2", nullable: true);
        migrationBuilder.AddColumn<int>(
            name: "PasswordResetAttempts", table: "Users", type: "int", nullable: false, defaultValue: 0);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn("PasswordResetCodeHash", "Users");
        migrationBuilder.DropColumn("PasswordResetExpiresAt", "Users");
        migrationBuilder.DropColumn("PasswordResetRequestedAt", "Users");
        migrationBuilder.DropColumn("PasswordResetAttempts", "Users");
    }
}
