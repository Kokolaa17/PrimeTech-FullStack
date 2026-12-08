using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrimeTechAPI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUserIdToShippingAddress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "ShippingAddresses",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "ShippingAddresses");
        }
    }
}
