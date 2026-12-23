using SCA_TP4.Models;
using SCA_TP4.Service;
using static SCA_TP4.UI.Util;

namespace SCA_TP4.UI;

public class AlunoUI
{
    private readonly AlunoService service;

    public AlunoUI(AlunoService service)
    {
        this.service = service;
    }

    public void Criar()
    {
        int id = EntrarId();
        string nome = EntrarNome();

        try
        {
            service.Criar(id, nome);
            Console.WriteLine($"Aluno {id} cadastrado");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public void CriarAlunos()
    {
        try
        {
            service.Criar(1, "Aurora");
            service.Criar(2, "Beatriz");
            service.Criar(3, "Carmen");
            service.Criar(4, "Daniel");
            service.Criar(5, "Enrique");
            service.Criar(6, "Fred");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public void ExibirAlunos()
    {
        try
        {
            var alunos = service.ConsultarAlunos();

            Console.WriteLine("\n------- Alunos Cadastrados -------");
            foreach (var aluno in alunos)
            {
                Console.WriteLine($"{aluno.IdAluno} {aluno.Nome}");
            }
            Console.WriteLine();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public void ExibirTurmasPorAluno()
    {
        Console.WriteLine("\n==== EXIBIR TURMAS DE UM ALUNO: ====");
        int idAluno = EntrarId();

        try
        {
            var turmasAluno = service.ConsultarTurmasPorAluno(idAluno);

            Console.WriteLine($"\n------ Turmas do Aluno {idAluno} ------");
            foreach (var turma in turmasAluno)
            {
                Console.WriteLine($"ID: {turma.IdTurma} | Nome: {turma.Nome} | Status: {(turma.Aberta ? "Aberta" : "Fechada")}");
            }
            Console.WriteLine();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public void Atualizar()
    {
        Console.WriteLine("\n==== ATUALIZAR OS DADOS DE UM ALUNO: ====");
        int idAluno = EntrarId();
        string novoNomeAluno = EntrarNome();

        try
        {
            service.Atualizar(idAluno, novoNomeAluno);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public void Excluir()
    {
        Console.WriteLine("\n==== EXCLUA UM ALUNO: ====");
        int idAluno = EntrarId();

        try
        {
            service.Excluir(idAluno);
            Console.WriteLine($"Aluno {idAluno} excluído com sucesso");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public int EntrarId()
    {
        int id = 0;

        do
        {
            id = EntrarInteiro("Entre com o id do aluno: ");

            if (id > 0)
            {
                break;
            }
            else
            {
                Console.WriteLine("Erro: id inválido");
            }

        } while (true);

        return id;
    }

    public string EntrarNome()
    {
        string nome = null;

        do
        {
            Console.Write("Entre com o nome do aluno: ");
            nome = Console.ReadLine();

            if (nome.Length > 2)
            {
                break;
            }
            else
            {
                Console.WriteLine("Erro: nome deve ter pelo menos três caracteres");
            }

        } while (true);

        return nome;
    }
}
