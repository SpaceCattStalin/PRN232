using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElectricVManagement.Repositories.BaoTDQ.Migrations
{
    /// <inheritdoc />
    public partial class Fixdatabasev2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SalesConsultantsBaoTDQ",
                columns: table => new
                {
                    SalesConsultantId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Department = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HireDate = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesConsultantsBaoTDQ", x => x.SalesConsultantId);
                });

            migrationBuilder.CreateTable(
                name: "System.UserAccount",
                columns: table => new
                {
                    UserAccountID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EmployeeCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    RequestCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    ApplicationCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_System.UserAccount", x => x.UserAccountID);
                });

            migrationBuilder.CreateTable(
                name: "CustomersBaoTDQ",
                columns: table => new
                {
                    CustomerBaoTDQid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DateOfBirth = table.Column<int>(type: "int", nullable: true),
                    IsVip = table.Column<bool>(type: "bit", nullable: false),
                    TotalSpent = table.Column<decimal>(type: "decimal(15,2)", nullable: false, defaultValue: 0m),
                    CreatedAt = table.Column<int>(type: "int", nullable: true),
                    UpdatedAt = table.Column<int>(type: "int", nullable: true),
                    SalesConsultantId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomersBaoTDQ", x => x.CustomerBaoTDQid);
                    table.ForeignKey(
                        name: "FK_CustomersBaoTDQ_SalesConsultantsBaoTDQ_SalesConsultantId",
                        column: x => x.SalesConsultantId,
                        principalTable: "SalesConsultantsBaoTDQ",
                        principalColumn: "SalesConsultantId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CustomersBaoTDQ_SalesConsultantId",
                table: "CustomersBaoTDQ",
                column: "SalesConsultantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustomersBaoTDQ");

            migrationBuilder.DropTable(
                name: "System.UserAccount");

            migrationBuilder.DropTable(
                name: "SalesConsultantsBaoTDQ");
        }
    }
}
