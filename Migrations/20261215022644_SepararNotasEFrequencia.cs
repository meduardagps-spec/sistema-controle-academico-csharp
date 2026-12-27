
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaControleAcademicoTp5.Migrations
{
    public partial class SepararNotasEFrequencia : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "frequencias",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    percentual = table.Column<double>(type: "float", nullable: true),
                    AlunoId = table.Column<int>(type: "int", nullable: false),
                    TurmaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_frequencias", x => x.id);
                    table.ForeignKey(
                        name: "FK_frequencias_turmas_TurmaId",
                        column: x => x.TurmaId,
                        principalTable: "turmas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_frequencias_usuarios_AlunoId",
                        column: x => x.AlunoId,
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "notas",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nota1 = table.Column<double>(type: "float", nullable: true),
                    nota2 = table.Column<double>(type: "float", nullable: true),
                    nota3 = table.Column<double>(type: "float", nullable: true),
                    media = table.Column<double>(type: "float", nullable: true),
                    situacao = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AlunoId = table.Column<int>(type: "int", nullable: false),
                    TurmaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notas", x => x.id);
                    table.ForeignKey(
                        name: "FK_notas_turmas_TurmaId",
                        column: x => x.TurmaId,
                        principalTable: "turmas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_notas_usuarios_AlunoId",
                        column: x => x.AlunoId,
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_frequencias_AlunoId",
                table: "frequencias",
                column: "AlunoId");

            migrationBuilder.CreateIndex(
                name: "IX_frequencias_TurmaId",
                table: "frequencias",
                column: "TurmaId");

            migrationBuilder.CreateIndex(
                name: "IX_notas_AlunoId",
                table: "notas",
                column: "AlunoId");

            migrationBuilder.CreateIndex(
                name: "IX_notas_TurmaId",
                table: "notas",
                column: "TurmaId");

            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT frequencias ON;

                INSERT INTO frequencias (id, percentual, AlunoId, TurmaId)
                SELECT id, frequencia, AlunoId, TurmaId
                FROM desempenhos_alunos;

                SET IDENTITY_INSERT frequencias OFF;
            ");

            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT notas ON;

                INSERT INTO notas (id, nota1, nota2, nota3, media, situacao, AlunoId, TurmaId)
                SELECT id, nota1, nota2, nota3, NULL, situacao, AlunoId, TurmaId
                FROM desempenhos_alunos;

                SET IDENTITY_INSERT notas OFF;
            ");

            migrationBuilder.DropTable(
                name: "desempenhos_alunos");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "desempenhos_alunos",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlunoId = table.Column<int>(type: "int", nullable: false),
                    TurmaId = table.Column<int>(type: "int", nullable: false),
                    frequencia = table.Column<double>(type: "float", nullable: true),
                    nota1 = table.Column<double>(type: "float", nullable: true),
                    nota2 = table.Column<double>(type: "float", nullable: true),
                    nota3 = table.Column<double>(type: "float", nullable: true),
                    situacao = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_desempenhos_alunos", x => x.id);
                    table.ForeignKey(
                        name: "FK_desempenhos_alunos_turmas_TurmaId",
                        column: x => x.TurmaId,
                        principalTable: "turmas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_desempenhos_alunos_usuarios_AlunoId",
                        column: x => x.AlunoId,
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_desempenhos_alunos_AlunoId",
                table: "desempenhos_alunos",
                column: "AlunoId");

            migrationBuilder.CreateIndex(
                name: "IX_desempenhos_alunos_TurmaId",
                table: "desempenhos_alunos",
                column: "TurmaId");

            migrationBuilder.DropTable(
                name: "frequencias");

            migrationBuilder.DropTable(
                name: "notas");
        }
    }
}
