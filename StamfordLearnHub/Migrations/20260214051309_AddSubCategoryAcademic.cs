using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace StamfordLearnHub.Migrations
{
    public partial class AddSubCategoryAcademic : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
                   
            migrationBuilder.DropForeignKey(
                name: "FK_AcademicResources_SubCategories_SubCategoryId",
                table: "AcademicResources");

            migrationBuilder.AlterColumn<Guid>(
                name: "SubCategoryId",
                table: "AcademicResources",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicResources_SubCategories_SubCategoryId",
                table: "AcademicResources",
                column: "SubCategoryId",
                principalTable: "SubCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AcademicResources_SubCategories_SubCategoryId",
                table: "AcademicResources");

            migrationBuilder.AlterColumn<Guid>(
                name: "SubCategoryId",
                table: "AcademicResources",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicResources_SubCategories_SubCategoryId",
                table: "AcademicResources",
                column: "SubCategoryId",
                principalTable: "SubCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }
    }
}
