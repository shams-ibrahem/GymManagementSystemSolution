using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class FixPendingModelChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "GymUser_PhoneCheck1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "GymUser_PhoneCheck",
                table: "Members");

            migrationBuilder.AddCheckConstraint(
                name: "GymUser_PhoneCheck1",
                table: "Trainers",
                sql: "LEN(Phone) = 11 AND (Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%')");

            migrationBuilder.AddCheckConstraint(
                name: "GymUser_PhoneCheck",
                table: "Members",
                sql: "LEN(Phone) = 11 AND (Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "GymUser_PhoneCheck1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "GymUser_PhoneCheck",
                table: "Members");

            migrationBuilder.AddCheckConstraint(
                name: "GymUser_PhoneCheck1",
                table: "Trainers",
                sql: "LEN(Phone) = 11 AND (Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%')");

            migrationBuilder.AddCheckConstraint(
                name: "GymUser_PhoneCheck",
                table: "Members",
                sql: "LEN(Phone) = 11 AND (Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%')");
        }
    }
}
