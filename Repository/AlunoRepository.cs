using SCA_TP4.Models;

namespace SCA_TP4.Repository;

public class AlunoRepository
{
    private readonly List<Aluno> alunos = new();

    public void Criar(Aluno aluno)
    {
        alunos.Add(aluno);
    }

    public Aluno? ConsultarAluno(int id)
    {
        return alunos.FirstOrDefault(a => a.IdAluno == id);
    }

    public List<Aluno> ConsultarAlunos()
    {
        return alunos.ToList();
    }

    public void Atualizar(int idAluno, string novoNome)
    {
        alunos.Find(a => a.IdAluno == idAluno).Nome = novoNome;
    }

    public void Excluir(int idAluno)
    {
        alunos.RemoveAll(a => a.IdAluno == idAluno);
    }
}
