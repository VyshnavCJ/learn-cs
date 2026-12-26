using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVCApp.Migrations;

/// <inheritdoc />
public partial class _20261225153434_AddNewModel : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // migrationBuilder.CreateTable(
        //     name: "Categories",
        //     columns: table => new
        //     {
        //         CategoryId = table.Column<int>(type: "int", nullable: false)
        //             .Annotation("SqlServer:Identity", "1, 1"),
        //         Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
        //         Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
        //     },
        //     constraints: table =>
        //     {
        //         table.PrimaryKey("PK_Categories", x => x.CategoryId);
        //     });
        //
        // migrationBuilder.CreateTable(
        //     name: "Customers",
        //     columns: table => new
        //     {
        //         CustomerId = table.Column<int>(type: "int", nullable: false)
        //             .Annotation("SqlServer:Identity", "1, 1"),
        //         FullName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
        //         Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
        //         Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
        //         CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
        //             .Annotation("Relational:DefaultConstraintName", "DF_Customers_CreatedAt")
        //     },
        //     constraints: table =>
        //     {
        //         table.PrimaryKey("PK_Customers", x => x.CustomerId);
        //     });

        migrationBuilder.CreateTable(
            name: "Items",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Items", x => x.Id);
            }
        );

        // migrationBuilder.CreateTable(
        //     name: "Products",
        //     columns: table => new
        //     {
        //         ProductId = table
        //             .Column<int>(type: "int", nullable: false)
        //             .Annotation("SqlServer:Identity", "1, 1"),
        //         CategoryId = table.Column<int>(type: "int", nullable: false),
        //         Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
        //         Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
        //         StockQty = table.Column<int>(type: "int", nullable: false),
        //         IsActive = table
        //             .Column<bool>(type: "bit", nullable: false, defaultValue: true)
        //             .Annotation("Relational:DefaultConstraintName", "DF_Products_IsActive"),
        //     },
        //     constraints: table =>
        //     {
        //         table.PrimaryKey("PK_Products", x => x.ProductId);
        //         table.ForeignKey(
        //             name: "FK_Products_Categories",
        //             column: x => x.CategoryId,
        //             principalTable: "Categories",
        //             principalColumn: "CategoryId"
        //         );
        //     }
        // );
        //
        // migrationBuilder.CreateTable(
        //     name: "Orders",
        //     columns: table => new
        //     {
        //         OrderId = table
        //             .Column<int>(type: "int", nullable: false)
        //             .Annotation("SqlServer:Identity", "1, 1"),
        //         CustomerId = table.Column<int>(type: "int", nullable: false),
        //         OrderDate = table
        //             .Column<DateTime>(
        //                 type: "datetime2",
        //                 nullable: false,
        //                 defaultValueSql: "(sysutcdatetime())"
        //             )
        //             .Annotation("Relational:DefaultConstraintName", "DF_Orders_OrderDate"),
        //         Status = table
        //             .Column<string>(
        //                 type: "nvarchar(30)",
        //                 maxLength: 30,
        //                 nullable: false,
        //                 defaultValue: "Pending"
        //             )
        //             .Annotation("Relational:DefaultConstraintName", "DF_Orders_Status"),
        //     },
        //     constraints: table =>
        //     {
        //         table.PrimaryKey("PK_Orders", x => x.OrderId);
        //         table.ForeignKey(
        //             name: "FK_Orders_Customers",
        //             column: x => x.CustomerId,
        //             principalTable: "Customers",
        //             principalColumn: "CustomerId"
        //         );
        //     }
        // );
        //
        // migrationBuilder.CreateTable(
        //     name: "OrderItems",
        //     columns: table => new
        //     {
        //         OrderItemId = table
        //             .Column<int>(type: "int", nullable: false)
        //             .Annotation("SqlServer:Identity", "1, 1"),
        //         OrderId = table.Column<int>(type: "int", nullable: false),
        //         ProductId = table.Column<int>(type: "int", nullable: false),
        //         Quantity = table.Column<int>(type: "int", nullable: false),
        //         UnitPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
        //     },
        //     constraints: table =>
        //     {
        //         table.PrimaryKey("PK_OrderItems", x => x.OrderItemId);
        //         table.ForeignKey(
        //             name: "FK_OrderItems_Orders",
        //             column: x => x.OrderId,
        //             principalTable: "Orders",
        //             principalColumn: "OrderId",
        //             onDelete: ReferentialAction.Cascade
        //         );
        //         table.ForeignKey(
        //             name: "FK_OrderItems_Products",
        //             column: x => x.ProductId,
        //             principalTable: "Products",
        //             principalColumn: "ProductId"
        //         );
        //     }
        // );
        //
        // migrationBuilder.CreateIndex(
        //     name: "UQ_Categories_Name",
        //     table: "Categories",
        //     column: "Name",
        //     unique: true
        // );
        //
        // migrationBuilder.CreateIndex(
        //     name: "UQ_Customers_Email",
        //     table: "Customers",
        //     column: "Email",
        //     unique: true
        // );
        //
        // migrationBuilder.CreateIndex(
        //     name: "IX_OrderItems_ProductId",
        //     table: "OrderItems",
        //     column: "ProductId"
        // );
        //
        // migrationBuilder.CreateIndex(
        //     name: "UQ_OrderItems_Order_Product",
        //     table: "OrderItems",
        //     columns: new[] { "OrderId", "ProductId" },
        //     unique: true
        // );
        //
        // migrationBuilder.CreateIndex(
        //     name: "IX_Orders_CustomerId",
        //     table: "Orders",
        //     column: "CustomerId"
        // );
        //
        // migrationBuilder.CreateIndex(
        //     name: "IX_Products_CategoryId",
        //     table: "Products",
        //     column: "CategoryId"
        // );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Items");

        migrationBuilder.DropTable(name: "OrderItems");

        migrationBuilder.DropTable(name: "Orders");

        migrationBuilder.DropTable(name: "Products");

        migrationBuilder.DropTable(name: "Customers");

        migrationBuilder.DropTable(name: "Categories");
    }
}
