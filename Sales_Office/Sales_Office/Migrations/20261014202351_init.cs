using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sales_Office.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "owner",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_owner", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "employee",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SalesOfficeNum = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_employee", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "SalesOffice",
                columns: table => new
                {
                    num = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Manager_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesOffice", x => x.num);
                    table.ForeignKey(
                        name: "FK_SalesOffice_employee_Manager_id",
                        column: x => x.Manager_id,
                        principalTable: "employee",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "property",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    city = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    state = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    zip = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SalesOfficeNum = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_property", x => x.id);
                    table.ForeignKey(
                        name: "FK_property_SalesOffice_SalesOfficeNum",
                        column: x => x.SalesOfficeNum,
                        principalTable: "SalesOffice",
                        principalColumn: "num",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PropertyOwner",
                columns: table => new
                {
                    Property_id = table.Column<int>(type: "int", nullable: false),
                    Owner_id = table.Column<int>(type: "int", nullable: false),
                    Percent_Owned = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyOwner", x => new { x.Property_id, x.Owner_id });
                    table.ForeignKey(
                        name: "FK_PropertyOwner_owner_Owner_id",
                        column: x => x.Owner_id,
                        principalTable: "owner",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PropertyOwner_property_Property_id",
                        column: x => x.Property_id,
                        principalTable: "property",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_employee_SalesOfficeNum",
                table: "employee",
                column: "SalesOfficeNum");

            migrationBuilder.CreateIndex(
                name: "IX_property_SalesOfficeNum",
                table: "property",
                column: "SalesOfficeNum");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyOwner_Owner_id",
                table: "PropertyOwner",
                column: "Owner_id");

            migrationBuilder.CreateIndex(
                name: "IX_SalesOffice_Manager_id",
                table: "SalesOffice",
                column: "Manager_id",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_employee_SalesOffice_SalesOfficeNum",
                table: "employee",
                column: "SalesOfficeNum",
                principalTable: "SalesOffice",
                principalColumn: "num");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_employee_SalesOffice_SalesOfficeNum",
                table: "employee");

            migrationBuilder.DropTable(
                name: "PropertyOwner");

            migrationBuilder.DropTable(
                name: "owner");

            migrationBuilder.DropTable(
                name: "property");

            migrationBuilder.DropTable(
                name: "SalesOffice");

            migrationBuilder.DropTable(
                name: "employee");
        }
    }
}
