using SCA_TP4.Models;
using SCA_TP4.Repository;

namespace SCA_TP4.Service;

public class AlunoService
{
    private readonly AlunoRepository alunoRepository;
    private readonly TurmaRepository turmaRepository;

    public AlunoService(AlunoRepository alunoRepository, TurmaRepository turmaRepository)
    {
        this.alunoRepository = alunoRepository;
        this.turmaRepository = turmaRepository;
    }

    public void Criar(int id, string nome)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Erro: id tem que ser maior que zero");
        }

        var aluno = ConsultarAluno(id);
        if (aluno != null)
        {
            throw new ArgumentException($"Erro: aluno {id} já existe");
        }

        ValidarNomeAluno(nome);

        alunoRepository.Criar(new Aluno(id, nome));
    }

    public Aluno? ConsultarAluno(int id)
    {
        return alunoRepository.ConsultarAluno(id);
    }

    public List<Aluno> ConsultarAlunos()
    {
        var alunos = alunoRepository.ConsultarAlunos();
        if (alunos.Count() == 0)
        {
            throw new ArgumentException("Não há alunos cadastrados");
        }

        return alunos;
    }

    public List<Turma> ConsultarTurmasPorAluno(int idAluno)
    {
        var aluno = alunoRepository.ConsultarAluno(idAluno);
        if (aluno == null)
        {
            throw new ArgumentException("\nErro: aluno não encontrado");
        }

        var turmasAluno = turmaRepository.ConsultarTurmasPorAluno(idAluno);
        if (turmasAluno.Count == 0)
        {
            throw new ArgumentException($"\nO aluno {aluno.IdAluno} não está matriculado em nenhuma turma");
        }

        return turmasAluno;
    }

    public void Atualizar(int idAluno, string novoNome)
    {
        if (idAluno <= 0)
        {
            throw new ArgumentException("Erro: id tem que ser maior que zero");
        }

        var aluno = ConsultarAluno(idAluno);
        if (aluno == null)
        {
            throw new ArgumentException("\nErro: aluno não encontrado");
        }

        ValidarNomeAluno(novoNome);

        alunoRepository.Atualizar(idAluno, novoNome);
    }

    public void Excluir(int idAluno)
    {
        if (idAluno <= 0)
        {
            throw new ArgumentException("Erro: id tem que ser maior que zero");
        }

        var aluno = ConsultarAluno(idAluno);
        if (aluno == null)
        {
            throw new ArgumentException("\nErro: aluno não encontrado");
        }

        alunoRepository.Excluir(idAluno);
    }

    public void ValidarNomeAluno(string nome)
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
}
