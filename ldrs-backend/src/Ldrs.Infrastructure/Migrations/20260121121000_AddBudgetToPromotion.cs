using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ldrs.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBudgetToPromotion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Budget",
                table: "Promotions",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Budget",
                table: "Promotions");
        }
    }
}
