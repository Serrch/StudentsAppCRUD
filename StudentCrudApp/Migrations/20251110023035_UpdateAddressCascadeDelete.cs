using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentCrudApp.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAddressCascadeDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Students_student_id",
                table: "Addresses");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Students_student_id",
                table: "Addresses",
                column: "student_id",
                principalTable: "Students",
                principalColumn: "student_id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Students_student_id",
                table: "Addresses");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Students_student_id",
                table: "Addresses",
                column: "student_id",
                principalTable: "Students",
                principalColumn: "student_id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
