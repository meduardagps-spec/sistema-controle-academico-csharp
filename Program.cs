using SistemaControleAcademicoTp5.Data;
using SistemaControleAcademicoTp5.Models;
using SistemaControleAcademicoTp5.Repository;
using SistemaControleAcademicoTp5.Service;
using SistemaControleAcademicoTp5.UI;
using System;

namespace SistemaControleAcademicoTp5
{
    public class Program
    {
        static void Main(string[] args)
        {
            var (
                alunoUI,
                professorUI,
                disciplinaUI,
                turmaUI,
                alunoService,
                turmaService,
                notasService,
                frequenciaService
            ) = InjetarDependencias();

            Aluno aluno1 = new Aluno(0, "Ana");
            Aluno aluno2 = new Aluno(0, "Joao");
            Aluno aluno3 = new Aluno(0, "Excluir");
            Aluno aluno4 = new Aluno(0, "Maria");
            Aluno aluno5 = new Aluno(0, "Pedro");
            Aluno aluno6 = new Aluno(0, "Lucas");
            Aluno aluno7 = new Aluno(0, "Julia");

            alunoUI.CriarAluno(aluno1);
            alunoUI.CriarAluno(aluno2);
            alunoUI.CriarAluno(aluno3);
            alunoUI.CriarAluno(aluno4);
            alunoUI.CriarAluno(aluno5);
            alunoUI.CriarAluno(aluno6);
            alunoUI.CriarAluno(aluno7);

            alunoUI.ExibirAlunos();

            Professor professor1 = new Professor(
                0, "Carlos", "MAT001", "Rua A", "11999999999",
                "Mestre", "CLT", "Curriculo", "Noite");

            Professor professor2 = new Professor(
                0, "Excluir", "MAT002", "Rua B", "11888888888",
                "Doutor", "CLT", "Curriculo", "Manha");

            professorUI.CriarProfessor(professor1);
            professorUI.CriarProfessor(professor2);
            professorUI.ExibirProfessores();

            Disciplina disciplina1 = new Disciplina(
                0, "D001", "Programacao", 60, 4, "Programacao");

            Disciplina disciplina2 = new Disciplina(
                0, "D002", "Excluir", 40, 2, "Teste");

            disciplinaUI.CriarDisciplina(disciplina1);
            disciplinaUI.CriarDisciplina(disciplina2);
            disciplinaUI.ExibirDisciplinas();

            Turma turma1 = new Turma(
                0, "Turma A", "2026/2", "19:00", "Sala 1",
                professor1, disciplina1);

            Turma turma2 = new Turma(
                0, "Turma B", "2026/2", "20:00", "Sala 2",
                professor1, disciplina1);

            turmaUI.CriarTurma(turma1);
            turmaUI.CriarTurma(turma2);
            turmaUI.ExibirTurmas();

            Console.WriteLine("------ Testes de Matricula ------");

            turmaUI.MatricularAluno(turma1.Id, aluno1.Id);
            turmaUI.MatricularAluno(turma1.Id, aluno2.Id);
            turmaUI.MatricularAluno(turma1.Id, aluno4.Id);
            turmaUI.MatricularAluno(turma1.Id, aluno5.Id);
            turmaUI.MatricularAluno(turma1.Id, aluno6.Id);

            Console.WriteLine("Teste de matricula duplicada:");
            turmaUI.MatricularAluno(turma1.Id, aluno1.Id);

            Console.WriteLine("Teste de matricula adicional:");
            turmaUI.MatricularAluno(turma1.Id, aluno7.Id);

            Turma turmaParaRegistros = turmaService.BuscarPorId(turma1.Id);

            Aluno alunoAna = alunoService.BuscarPorId(aluno1.Id);
            Aluno alunoJoao = alunoService.BuscarPorId(aluno2.Id);

            Notas notas1 = new Notas
            {
                Aluno = alunoAna,
                Turma = turmaParaRegistros
            };

            Notas notas2 = new Notas
            {
                Aluno = alunoJoao,
                Turma = turmaParaRegistros
            };

            notasService.Adicionar(notas1);
            notasService.Adicionar(notas2);

            notasService.RegistrarNotas(
                notasService.BuscarPorAlunoETurma(aluno1.Id, turma1.Id),
                8.0, 7.0, null);

            notasService.RegistrarNotas(
                notasService.BuscarPorAlunoETurma(aluno2.Id, turma1.Id),
                6.0, 5.0, null);

            Frequencia frequencia1 = new Frequencia
            {
                Aluno = alunoAna,
                Turma = turmaParaRegistros,
                Percentual = 90
            };

            Frequencia frequencia2 = new Frequencia
            {
                Aluno = alunoJoao,
                Turma = turmaParaRegistros,
                Percentual = 85
            };

            frequenciaService.Adicionar(frequencia1);
            frequenciaService.Adicionar(frequencia2);

            alunoUI.ExibirTurmasDoAluno(aluno1.Id);
            professorUI.ExibirTurmasDoProfessor(professor1.Id);
            disciplinaUI.ExibirTurmasDaDisciplina(disciplina1.Id);

            Console.WriteLine("Teste de abertura de turma sem alunos:");
            turmaUI.AbrirTurma(turma2.Id);

            Console.WriteLine("Teste de abertura de turma:");
            turmaUI.AbrirTurma(turma1.Id);
            turmaUI.ExibirPauta(turma1.Id);

            turmaUI.ExcluirTurma(turma1.Id);
            turmaUI.ExcluirTurma(turma2.Id);

            Console.WriteLine("------ Exclusao de Cadastros ------");

            alunoUI.ExcluirAluno(aluno3.Id);
            professorUI.ExcluirProfessor(professor2.Id);
            disciplinaUI.ExcluirDisciplina(disciplina2.Id);

            alunoUI.ExibirAlunos();
            professorUI.ExibirProfessores();
            disciplinaUI.ExibirDisciplinas();

            Console.WriteLine("------ Testes de Registros Excluidos ------");

            turmaUI.MatricularAluno(turma2.Id, aluno3.Id);
            turmaUI.AlocarProfessor(turma2.Id, professor2.Id);
            turmaUI.AlocarDisciplina(turma2.Id, disciplina2.Id);
        }

        public static (
            AlunoUI,
            ProfessorUI,
            DisciplinaUI,
            TurmaUI,
            AlunoService,
            TurmaService,
            NotasService,
            FrequenciaService
        ) InjetarDependencias()
        {
            AcademicoContext context = new AcademicoContext();

            AlunoRepository alunoRepository = new AlunoRepository(context);
            ProfessorRepository professorRepository = new ProfessorRepository(context);
            DisciplinaRepository disciplinaRepository = new DisciplinaRepository(context);
            TurmaRepository turmaRepository = new TurmaRepository(context);
            NotasRepository notasRepository = new NotasRepository(context);
            FrequenciaRepository frequenciaRepository = new FrequenciaRepository(context);

            AlunoService alunoService = new AlunoService(alunoRepository);

            ProfessorService professorService = new ProfessorService(
                professorRepository, turmaRepository);

            DisciplinaService disciplinaService = new DisciplinaService(
                disciplinaRepository, turmaRepository);

            TurmaService turmaService = new TurmaService(turmaRepository);

            NotasService notasService = new NotasService(
                notasRepository, frequenciaRepository);

            FrequenciaService frequenciaService = new FrequenciaService(
                frequenciaRepository, notasService);

            AlunoUI alunoUI = new AlunoUI(alunoService);
            ProfessorUI professorUI = new ProfessorUI(professorService);
            DisciplinaUI disciplinaUI = new DisciplinaUI(disciplinaService);

            TurmaUI turmaUI = new TurmaUI(
                turmaService,
                alunoService,
                professorService,
                disciplinaService,
                notasService,
                frequenciaService
            );

            return (
                alunoUI,
                professorUI,
                disciplinaUI,
                turmaUI,
                alunoService,
                turmaService,
                notasService,
                frequenciaService
            );
        }
    }
}

