using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EndPointEcommerce.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261214020057_AddGuidToQuotes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "guid",
            table: "quotes",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        // Assign new GUIDs to existing quotes
        migrationBuilder.Sql("UPDATE quotes SET guid = gen_random_uuid()");

        migrationBuilder.CreateIndex(
            name: "ix_quotes_guid",
            table: "quotes",
            column: "guid",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_quotes_guid",
            table: "quotes");

        migrationBuilder.DropColumn(
            name: "guid",
            table: "quotes");
    }
}
