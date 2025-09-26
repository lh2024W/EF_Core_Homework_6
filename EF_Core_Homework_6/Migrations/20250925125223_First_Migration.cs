using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF_Core_Homework_6.Migrations
{
    /// <inheritdoc />
    public partial class First_Migration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    categories_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    categories_categoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    categories_categoryIcon = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.categories_id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    users_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    users_userName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    users_userLogin = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    users_userPassword = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    users_userEmail = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.users_id);
                });

            migrationBuilder.CreateTable(
                name: "Words",
                columns: table => new
                {
                    words_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    words_wordHeader = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    words_wordKeyWord = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Words", x => x.words_id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    products_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    products_productName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    products_productPrice = table.Column<decimal>(type: "money", nullable: false, defaultValueSql: "('0')"),
                    products_productActionPrice = table.Column<decimal>(type: "money", nullable: false, defaultValueSql: "('0')"),
                    products_productDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    products_productDescriptionField1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    products_productDescriptionField2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    products_productImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    products_categoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.products_id);
                    table.ForeignKey(
                        name: "FK_products_categoryId",
                        column: x => x.products_categoryId,
                        principalTable: "Categories",
                        principalColumn: "categories_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Carts",
                columns: table => new
                {
                    carts_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    carts_userId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    carts_productId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.carts_id);
                    table.ForeignKey(
                        name: "FK_carts_productId",
                        column: x => x.carts_productId,
                        principalTable: "Products",
                        principalColumn: "products_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_carts_userId",
                        column: x => x.carts_userId,
                        principalTable: "Users",
                        principalColumn: "users_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "KeysParams",
                columns: table => new
                {
                    keysParams_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    keysParams_productId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    keysParams_wordId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KeysParams", x => x.keysParams_id);
                    table.ForeignKey(
                        name: "FK_keysParams_productId",
                        column: x => x.keysParams_productId,
                        principalTable: "Products",
                        principalColumn: "products_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_keysParams_wordId",
                        column: x => x.keysParams_wordId,
                        principalTable: "Words",
                        principalColumn: "words_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Carts_carts_productId_carts_userId",
                table: "Carts",
                columns: new[] { "carts_productId", "carts_userId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Carts_carts_userId",
                table: "Carts",
                column: "carts_userId");

            migrationBuilder.CreateIndex(
                name: "IX_KeysParams_keysParams_productId_keysParams_wordId",
                table: "KeysParams",
                columns: new[] { "keysParams_productId", "keysParams_wordId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KeysParams_keysParams_wordId",
                table: "KeysParams",
                column: "keysParams_wordId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_products_categoryId",
                table: "Products",
                column: "products_categoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "KeysParams");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Words");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
