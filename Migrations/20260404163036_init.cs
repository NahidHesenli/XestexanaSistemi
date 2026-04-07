using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace XestexanaSistemi.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Palatas",
                columns: table => new
                {
                    PalataNomresi = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PalataNovu = table.Column<string>(type: "text", nullable: true),
                    Tutum = table.Column<int>(type: "integer", nullable: true),
                    Status = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Palatas", x => x.PalataNomresi);
                });

            migrationBuilder.CreateTable(
                name: "Sobes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SobeAdi = table.Column<string>(type: "text", nullable: true),
                    Mertebe = table.Column<int>(type: "integer", nullable: true),
                    Sobe_Telefon = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sobes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Xestes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Ad = table.Column<string>(type: "text", nullable: false),
                    Soyad = table.Column<string>(type: "text", nullable: false),
                    Cins = table.Column<string>(type: "text", nullable: false),
                    Telefon = table.Column<string>(type: "text", nullable: false),
                    Unvan = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Xestes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Hekims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Ad = table.Column<string>(type: "text", nullable: true),
                    Soyad = table.Column<string>(type: "text", nullable: true),
                    Ixtisas = table.Column<string>(type: "text", nullable: true),
                    Telefon = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true),
                    IseBaslamaTarixi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SobeId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hekims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Hekims_Sobes_SobeId",
                        column: x => x.SobeId,
                        principalTable: "Sobes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Yatis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GirisTarixi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CixisTarixi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    XesteId = table.Column<int>(type: "integer", nullable: false),
                    PalataNomresi = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Yatis", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Yatis_Palatas_PalataNomresi",
                        column: x => x.PalataNomresi,
                        principalTable: "Palatas",
                        principalColumn: "PalataNomresi",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Yatis_Xestes_XesteId",
                        column: x => x.XesteId,
                        principalTable: "Xestes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Diaqnozs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DiaqnozAdi = table.Column<string>(type: "text", nullable: true),
                    DiaqnozQoyulmaTarixi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DiaqnozTeseviri = table.Column<string>(type: "text", nullable: true),
                    XesteId = table.Column<int>(type: "integer", nullable: false),
                    HekimId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Diaqnozs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Diaqnozs_Hekims_HekimId",
                        column: x => x.HekimId,
                        principalTable: "Hekims",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Diaqnozs_Xestes_XesteId",
                        column: x => x.XesteId,
                        principalTable: "Xestes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Laboratoriyas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ElanTarixi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Netice = table.Column<string>(type: "text", nullable: true),
                    XesteId = table.Column<int>(type: "integer", nullable: false),
                    HekimId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Laboratoriyas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Laboratoriyas_Hekims_HekimId",
                        column: x => x.HekimId,
                        principalTable: "Hekims",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Laboratoriyas_Xestes_XesteId",
                        column: x => x.XesteId,
                        principalTable: "Xestes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Qebuls",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    QebulTarixi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<string>(type: "text", nullable: true),
                    Aciqlama = table.Column<string>(type: "text", nullable: true),
                    Xeste_Id = table.Column<int>(type: "integer", nullable: false),
                    XesteId = table.Column<int>(type: "integer", nullable: true),
                    Hekim_Id = table.Column<int>(type: "integer", nullable: false),
                    HekimId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Qebuls", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Qebuls_Hekims_HekimId",
                        column: x => x.HekimId,
                        principalTable: "Hekims",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Qebuls_Xestes_XesteId",
                        column: x => x.XesteId,
                        principalTable: "Xestes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Resepts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    YazilmaTarixi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Notlar = table.Column<string>(type: "text", nullable: true),
                    XesteId = table.Column<int>(type: "integer", nullable: false),
                    HekimId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resepts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Resepts_Hekims_HekimId",
                        column: x => x.HekimId,
                        principalTable: "Hekims",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Resepts_Xestes_XesteId",
                        column: x => x.XesteId,
                        principalTable: "Xestes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Diaqnozs_HekimId",
                table: "Diaqnozs",
                column: "HekimId");

            migrationBuilder.CreateIndex(
                name: "IX_Diaqnozs_XesteId",
                table: "Diaqnozs",
                column: "XesteId");

            migrationBuilder.CreateIndex(
                name: "IX_Hekims_SobeId",
                table: "Hekims",
                column: "SobeId");

            migrationBuilder.CreateIndex(
                name: "IX_Laboratoriyas_HekimId",
                table: "Laboratoriyas",
                column: "HekimId");

            migrationBuilder.CreateIndex(
                name: "IX_Laboratoriyas_XesteId",
                table: "Laboratoriyas",
                column: "XesteId");

            migrationBuilder.CreateIndex(
                name: "IX_Qebuls_HekimId",
                table: "Qebuls",
                column: "HekimId");

            migrationBuilder.CreateIndex(
                name: "IX_Qebuls_XesteId",
                table: "Qebuls",
                column: "XesteId");

            migrationBuilder.CreateIndex(
                name: "IX_Resepts_HekimId",
                table: "Resepts",
                column: "HekimId");

            migrationBuilder.CreateIndex(
                name: "IX_Resepts_XesteId",
                table: "Resepts",
                column: "XesteId");

            migrationBuilder.CreateIndex(
                name: "IX_Yatis_PalataNomresi",
                table: "Yatis",
                column: "PalataNomresi");

            migrationBuilder.CreateIndex(
                name: "IX_Yatis_XesteId",
                table: "Yatis",
                column: "XesteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Diaqnozs");

            migrationBuilder.DropTable(
                name: "Laboratoriyas");

            migrationBuilder.DropTable(
                name: "Qebuls");

            migrationBuilder.DropTable(
                name: "Resepts");

            migrationBuilder.DropTable(
                name: "Yatis");

            migrationBuilder.DropTable(
                name: "Hekims");

            migrationBuilder.DropTable(
                name: "Palatas");

            migrationBuilder.DropTable(
                name: "Xestes");

            migrationBuilder.DropTable(
                name: "Sobes");
        }
    }
}
