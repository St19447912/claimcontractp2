using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace claimcontract.Migrations
{
    /// <inheritdoc />
    public partial class AddHrSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Name", "Password", "Role", "StaffNumber", "Username" },
                values: new object[] { 4, "HR One", "1234", "HR", "H001", "hr1" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
