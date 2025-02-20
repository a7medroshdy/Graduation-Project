using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Graduation_Project.Migrations
{
    /// <inheritdoc />
    public partial class InstructorNameChanging : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_AspNetUsers_TeacherID",
                table: "Courses");

            migrationBuilder.RenameColumn(
                name: "TeacherID",
                table: "Courses",
                newName: "InstructorID");

            migrationBuilder.RenameIndex(
                name: "IX_Courses_TeacherID",
                table: "Courses",
                newName: "IX_Courses_InstructorID");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_AspNetUsers_InstructorID",
                table: "Courses",
                column: "InstructorID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_AspNetUsers_InstructorID",
                table: "Courses");

            migrationBuilder.RenameColumn(
                name: "InstructorID",
                table: "Courses",
                newName: "TeacherID");

            migrationBuilder.RenameIndex(
                name: "IX_Courses_InstructorID",
                table: "Courses",
                newName: "IX_Courses_TeacherID");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_AspNetUsers_TeacherID",
                table: "Courses",
                column: "TeacherID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
