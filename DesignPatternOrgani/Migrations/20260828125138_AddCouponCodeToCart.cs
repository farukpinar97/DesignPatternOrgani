using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DesignPatternOrgani.Migrations
{
    /// <inheritdoc />
    public partial class AddCouponCodeToCart : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CouponCode",
                table: "Carts",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CouponCode",
                table: "Carts");
        }
    }
}
