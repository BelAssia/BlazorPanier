using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorPanier.Migrations
{
    /// <inheritdoc />
    public partial class AjouterImageUrlColonne : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
             name: "ImageUrl",
             table: "Produits",
             type: "nvarchar(max)",
             nullable: false,
             defaultValue: "images/defaultimgproduit.png");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
         name: "ImageUrl",
         table: "Produits");
        }
    }
}
