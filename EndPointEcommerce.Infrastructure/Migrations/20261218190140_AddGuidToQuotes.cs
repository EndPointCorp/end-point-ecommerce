using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EndPointEcommerce.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261218190140_AddGuidToQuotes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "guid",
            table: "quotes",
            type: "uuid",
            nullable: false,
            defaultValueSql: "gen_random_uuid()");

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
