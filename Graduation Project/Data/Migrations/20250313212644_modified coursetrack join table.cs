using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Graduation_Project.Migrations
{
    /// <inheritdoc />
    public partial class modifiedcoursetrackjointable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LearningMaterials_Courses_CourseID",
                table: "LearningMaterials");

            migrationBuilder.DropIndex(
                name: "IX_LearningMaterials_CourseID",
                table: "LearningMaterials");

            migrationBuilder.DropColumn(
                name: "CourseID",
                table: "LearningMaterials");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "CourseTracks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImageURL",
                table: "CourseTracks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "CourseLearningMaterial",
                columns: table => new
                {
                    CoursesID = table.Column<int>(type: "int", nullable: false),
                    MaterialsID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseLearningMaterial", x => new { x.CoursesID, x.MaterialsID });
                    table.ForeignKey(
                        name: "FK_CourseLearningMaterial_Courses_CoursesID",
                        column: x => x.CoursesID,
                        principalTable: "CourseTracks",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CourseLearningMaterial_LearningMaterials_MaterialsID",
                        column: x => x.MaterialsID,
                        principalTable: "LearningMaterials",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CourseTracks",
                columns: table => new
                {
                    CoursesID = table.Column<int>(type: "int", nullable: false),
                    TracksID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseTrack", x => new { x.CoursesID, x.TracksID });
                    table.ForeignKey(
                        name: "FK_CourseTrack_Courses_CoursesID",
                        column: x => x.CoursesID,
                        principalTable: "CourseTracks",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CourseTrack_Tracks_TracksID",
                        column: x => x.TracksID,
                        principalTable: "CourseTracks",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CourseLearningMaterial_MaterialsID",
                table: "CourseLearningMaterial",
                column: "MaterialsID");

            migrationBuilder.CreateIndex(
                name: "IX_CourseTrack_TracksID",
                table: "CourseTracks",
                column: "TracksID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CourseLearningMaterial");

            migrationBuilder.DropTable(
                name: "CourseTracks");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "CourseTracks");

            migrationBuilder.DropColumn(
                name: "ImageURL",
                table: "CourseTracks");

            migrationBuilder.AddColumn<int>(
                name: "CourseID",
                table: "LearningMaterials",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LearningMaterials_CourseID",
                table: "LearningMaterials",
                column: "CourseID");

            migrationBuilder.AddForeignKey(
                name: "FK_LearningMaterials_Courses_CourseID",
                table: "LearningMaterials",
                column: "CourseID",
                principalTable: "CourseTracks",
                principalColumn: "ID");
        }
    }
}
