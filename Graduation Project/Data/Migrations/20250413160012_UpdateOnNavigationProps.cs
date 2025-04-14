using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Graduation_Project.Migrations
{
    /// <inheritdoc />
    public partial class UpdateOnNavigationProps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CourseTracks_CourseID",
                table: "CourseTracks");

            migrationBuilder.CreateIndex(
                name: "IX_CourseTracks_CourseID_TrackID",
                table: "CourseTracks",
                columns: new[] { "CourseID", "TrackID" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CourseTracks_CourseID_TrackID",
                table: "CourseTracks");

            migrationBuilder.CreateIndex(
                name: "IX_CourseTracks_CourseID",
                table: "CourseTracks",
                column: "CourseID");
        }
    }
}
