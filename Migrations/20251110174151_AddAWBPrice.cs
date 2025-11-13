using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShippingApi.Migrations
{
    /// <inheritdoc />
    public partial class AddAWBPrice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Price",
                table: "AWBs",
                type: "double precision",
                maxLength: 10,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Price",
                table: "AWBs");
        }
    }
}
