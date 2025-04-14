using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Graduation_Project.Migrations
{
    /// <inheritdoc />
    public partial class updatedrecommendationtable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TrackName",
                table: "Recommendations");

            migrationBuilder.AddColumn<int>(
                name: "TrackID",
                table: "Recommendations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Recommendations_TrackID",
                table: "Recommendations",
                column: "TrackID");

            migrationBuilder.AddForeignKey(
                name: "FK_Recommendations_Tracks_TrackID",
                table: "Recommendations",
                column: "TrackID",
                principalTable: "CourseTracks",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recommendations_Tracks_TrackID",
                table: "Recommendations");

            migrationBuilder.DropIndex(
                name: "IX_Recommendations_TrackID",
                table: "Recommendations");

            migrationBuilder.DropColumn(
                name: "TrackID",
                table: "Recommendations");

            migrationBuilder.AddColumn<string>(
                name: "TrackName",
                table: "Recommendations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
