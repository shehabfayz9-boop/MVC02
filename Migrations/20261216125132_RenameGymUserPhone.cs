using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVC02.Migrations
{
    /// <inheritdoc />
    public partial class RenameGymUserPhone : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "GymUser_PhoneNumberCheck1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "GymUser_PhoneNumberCheck",
                table: "Members");

            migrationBuilder.RenameColumn(
                name: "phoneNumber",
                table: "Trainers",
                newName: "Phone");

            migrationBuilder.RenameIndex(
                name: "IX_Trainers_phoneNumber",
                table: "Trainers",
                newName: "IX_Trainers_Phone");

            migrationBuilder.RenameColumn(
                name: "phoneNumber",
                table: "Members",
                newName: "Phone");

            migrationBuilder.RenameIndex(
                name: "IX_Members_phoneNumber",
                table: "Members",
                newName: "IX_Members_Phone");

            migrationBuilder.AddCheckConstraint(
                name: "GymUser_PhoneNumberCheck1",
                table: "Trainers",
                sql: "LEN(Phone) = 11 AND (Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%')");

            migrationBuilder.AddCheckConstraint(
                name: "GymUser_PhoneNumberCheck",
                table: "Members",
                sql: "LEN(Phone) = 11 AND (Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "GymUser_PhoneNumberCheck1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "GymUser_PhoneNumberCheck",
                table: "Members");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "Trainers",
                newName: "phoneNumber");

            migrationBuilder.RenameIndex(
                name: "IX_Trainers_Phone",
                table: "Trainers",
                newName: "IX_Trainers_phoneNumber");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "Members",
                newName: "phoneNumber");

            migrationBuilder.RenameIndex(
                name: "IX_Members_Phone",
                table: "Members",
                newName: "IX_Members_phoneNumber");

            migrationBuilder.AddCheckConstraint(
                name: "GymUser_PhoneNumberCheck1",
                table: "Trainers",
                sql: "LEN(phoneNumber) = 11 AND (phoneNumber LIKE '010%' OR phoneNumber LIKE '011%' OR phoneNumber LIKE '012%' OR phoneNumber LIKE '015%')");

            migrationBuilder.AddCheckConstraint(
                name: "GymUser_PhoneNumberCheck",
                table: "Members",
                sql: "LEN(phoneNumber) = 11 AND (phoneNumber LIKE '010%' OR phoneNumber LIKE '011%' OR phoneNumber LIKE '012%' OR phoneNumber LIKE '015%')");
        }
    }
}
