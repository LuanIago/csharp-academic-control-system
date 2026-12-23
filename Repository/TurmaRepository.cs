using SCA_TP4.Models;

namespace SCA_TP4.Repository;

public class TurmaRepository
{
    private readonly List<Turma> turmas = new();

    public void Criar(Turma turma)
    {
        turmas.Add(turma);
    }

    public Turma? ConsultarTurma(int id)
    {
        return turmas.FirstOrDefault(t => t.IdTurma == id);
    }

    public List<Turma> ConsultarTurmas()
    {
        return turmas.ToList();
    }

    public List<Turma> ConsultarTurmasPorAluno(int idAluno)
    {
        return turmas.Where(t => t.AlunoMatriculado(idAluno)).ToList();
    }

    public void Atualizar(int idTurma, string novoNome)
    {
        turmas.Find(t => t.IdTurma == idTurma).Nome = novoNome;
    }

    public void Excluir(int idTurma)
    {
        turmas.RemoveAll(t => t.IdTurma == idTurma);
    }
}
