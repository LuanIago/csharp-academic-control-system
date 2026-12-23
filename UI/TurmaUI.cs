using SCA_TP4.Models;
using SCA_TP4.Service;
using static SCA_TP4.UI.Util;

namespace SCA_TP4.UI;

public class TurmaUI
{
    private readonly TurmaService service;

    public TurmaUI(TurmaService service)
    {
        this.service = service;
    }

    public void Criar()
    {
        Console.WriteLine("\n==== CRIE UMA TURMA: ====");
        int id = EntrarId();
        string nome = EntrarNome();

        try
        {
            service.Criar(id, nome);
            Console.WriteLine($"Turma {id} cadastrada");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public void CriarTurmas()
    {
        try
        {
            service.Criar(1, "101");
            service.Criar(2, "102");
            service.Criar(3, "203");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public void ExibirTurmas()
    {
        try
        {
            var turmas = service.ConsultarTurmas();

            Console.WriteLine("\n------- Turmas Cadastradas -------");
            foreach (var turma in turmas)
            {
                Console.WriteLine($"{turma.IdTurma} {turma.Nome}");
            }
            Console.WriteLine();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    
    public void ExibirPauta()
    {
        Console.WriteLine("\n==== EXIBIR A PAUTA DE UMA TURMA ====");
        int idTurma = EntrarId();

        try
        {
            var pautaTurma = service.ExibirPauta(idTurma);

            Console.WriteLine("\n-------- Pauta da Turma --------");
            Console.WriteLine(pautaTurma);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public void Atualizar()
    {
        Console.WriteLine("\n==== ATUALIZAR OS DADOS DE UMA TURMA: ====");
        int idTurma = EntrarId();
        string novoNomeTurma = EntrarNome();

        try
        {
            service.Atualizar(idTurma, novoNomeTurma);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public void Excluir()
    {
        Console.WriteLine("\n==== EXCLUA UMA TURMA ====");
        int idTurma = EntrarId();

        try
        {
            service.Excluir(idTurma);
            Console.WriteLine($"Turma {idTurma} excluída com sucesso");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public void MatricularAlunos()
    {
        try
        {
            service.Matricular(1, 1);
            service.Matricular(1, 2);
            service.Matricular(1, 3);
            service.Matricular(1, 5);
            service.Matricular(2, 5);
            service.Matricular(2, 4);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public void AbrirTurma()
    {
        Console.WriteLine("\n==== ABRA UMA TURMA: ====");
        int idTurma = EntrarId();

        try
        {
            service.Abrir(idTurma);
            Console.WriteLine($"Turma {idTurma} aberta com sucesso!");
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
            id = EntrarInteiro("Entre com o id da turma: ");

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
            Console.Write("Entre com o nome da turma: ");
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
