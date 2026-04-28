using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Muslim.Data.Migrations
{
    /// <inheritdoc />
    public partial class removelastdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastRead",
                table: "D365Info");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastRead",
                table: "D365Info",
                type: "TEXT",
                nullable: true);
        }
    }
}
