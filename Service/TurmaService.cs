using SCA_TP4.Models;
using SCA_TP4.Repository;

namespace SCA_TP4.Service;

public class TurmaService
{
    private readonly TurmaRepository turmaRepository;
    private readonly AlunoRepository alunoRepository;

    public TurmaService(TurmaRepository turmaRepository, AlunoRepository alunoRepository)
    {
        this.turmaRepository = turmaRepository;
        this.alunoRepository = alunoRepository;
    }

    public void Criar(int id, string nome)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Erro: id tem que ser maior que zero");
        }

        var turma = ConsultarTurma(id);
        if (turma != null)
        {
            throw new ArgumentException($"Erro: turma {id} já existe");
        }

        ValidarNomeTurma(nome);

        turmaRepository.Criar(new Turma(id, nome));
    }

    public Turma? ConsultarTurma(int id)
    {
        return turmaRepository.ConsultarTurma(id);
    }

    public List<Turma> ConsultarTurmas()
    {
        var turmas = turmaRepository.ConsultarTurmas();
        if (turmas.Count == 0)
        {
            throw new ArgumentException("Não há turmas cadastradas");
        }

        return turmas;
    }

    public void Atualizar(int idTurma, string novoNome)
    {
        if (idTurma <= 0)
        {
            throw new ArgumentException("Erro: id tem que ser maior que zero");
        }

        var turma = ConsultarTurma(idTurma);
        if (turma == null)
        {
            throw new ArgumentException("\nErro: turma não encontrada");
        }

        ValidarNomeTurma(novoNome);

        turmaRepository.Atualizar(idTurma, novoNome);
    }

    public void Excluir(int idTurma)
    {
        var turma = ConsultarTurma(idTurma);
        if (turma == null)
        {
            throw new ArgumentException("Erro: turma não encontrada no sistema");
        }

        if (turma.Aberta)
        {
            throw new ArgumentException("Erro: não é permitido excluir uma turma que esteja aberta");
        }

        turmaRepository.Excluir(idTurma);
    }
    
    public void ValidarNomeTurma(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Erro: nome não pode ser nulo ou branco");
        }
        if (nome.Length <= 2)
        {
            throw new ArgumentException("Erro: nome tem que ter mais de dois caracteres");
        }
    }

    public void Matricular(int idTurma, int idAluno)
    {
        var aluno = alunoRepository.ConsultarAluno(idAluno);
        if (aluno == null)
        {
            throw new ArgumentException("Erro: aluno não encontrado no sistema");
        }

        var turma = ConsultarTurma(idTurma);
        if (turma == null)
        {
            throw new ArgumentException("Erro: turma não encontrada no sistema");
        }

        turma.Matricular(aluno);
    }

    public void Abrir(int idTurma)
    {
        var turma = ConsultarTurma(idTurma);
        if (turma == null)
        {
            throw new ArgumentException("Erro: turma não encontrada no sistema");
        }

        turma.Abrir();
    }

    public string ExibirPauta(int idTurma)
    {
        var turma = ConsultarTurma(idTurma);
        if (turma == null)
        {
            throw new ArgumentException("Erro: turma não encontrada no sistema");
        }

        return turma.ToString();
    }
}
