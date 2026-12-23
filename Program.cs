using SCA_TP4.Repository;
using SCA_TP4.Service;
using SCA_TP4.UI;

namespace SCA_TP4
{
    public class Program
    {
        static void Main(string[] args)
        {
            var (alunoUI, turmaUI) = InjetarDependencias();

            // Criando alunos e turmas de forma manual (digitando os dados via console):
            //alunoUI.Criar();
            //turmaUI.Criar();

            // Criando alunos e turmas de forma automática (dados mockados):
            alunoUI.CriarAlunos();
            turmaUI.CriarTurmas();

            turmaUI.MatricularAlunos();

            alunoUI.ExibirAlunos();
            turmaUI.ExibirTurmas();

            //alunoUI.ExibirTurmasPorAluno();
            
            turmaUI.AbrirTurma();
            //alunoUI.ExibirTurmasPorAluno();

            turmaUI.ExibirPauta();
            turmaUI.Excluir();
            turmaUI.ExibirTurmas();
            //turmaUI.ExibirPauta();
            //turmaUI.Excluir();
            //turmaUI.ExibirPauta();

            // Se quiser atualizar o nome de um aluno ou de uma turma, é só chamar os métodos abaixo:
            //alunoUI.Atualizar();
            //turmaUI.Atualizar();
            
            //alunoUI.Excluir();
        }

        public static (AlunoUI, TurmaUI) InjetarDependencias()
        {
            AlunoRepository alunoRepository = new AlunoRepository();
            TurmaRepository turmaRepository = new TurmaRepository();

            AlunoService alunoService = new AlunoService(alunoRepository, turmaRepository);
            TurmaService turmaService = new TurmaService(turmaRepository, alunoRepository);

            AlunoUI alunoUI = new AlunoUI(alunoService);
            TurmaUI turmaUI = new TurmaUI(turmaService);

            return (alunoUI, turmaUI);
        }
    }
}
