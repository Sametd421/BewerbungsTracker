using System;
using BewerbungsTracker.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BewerbungsTracker.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20260501000000_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Applications",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Company = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                Position = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                Status = table.Column<int>(type: "INTEGER", nullable: false),
                ApplicationDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                ContactPerson = table.Column<string>(type: "TEXT", maxLength: 120, nullable: true),
                Notes = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Applications", x => x.Id);
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Applications");
    }

    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder.HasAnnotation("ProductVersion", "10.0.7");

        modelBuilder.Entity("BewerbungsTracker.Models.Application", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");

            b.Property<DateTime>("ApplicationDate")
                .HasColumnType("TEXT");

            b.Property<string>("Company")
                .IsRequired()
                .HasMaxLength(120)
                .HasColumnType("TEXT");

            b.Property<string>("ContactPerson")
                .HasMaxLength(120)
                .HasColumnType("TEXT");

            b.Property<string>("Notes")
                .HasMaxLength(2000)
                .HasColumnType("TEXT");

            b.Property<string>("Position")
                .IsRequired()
                .HasMaxLength(120)
                .HasColumnType("TEXT");

            b.Property<int>("Status")
                .HasColumnType("INTEGER");

            b.HasKey("Id");

            b.ToTable("Applications");
        });
#pragma warning restore 612, 618
    }
}
