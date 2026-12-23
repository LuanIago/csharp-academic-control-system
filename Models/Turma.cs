namespace SCA_TP4.Models;

public class Turma
{
    private int _idTurma;
    private string _nome;
    private List<Aluno> _alunos = new();
    private bool _aberta = false;

    public Turma(int id, string nome)
    {
        this._idTurma = id;
        this._nome = nome;
    }

    public int IdTurma
    {
        get { return _idTurma; }
    }

    public string Nome
    {
        get { return _nome; }
        set { _nome = value; }
    }

    public List<Aluno> Alunos
    {
        get { return _alunos; }
    }

    public bool Aberta
    {
        get { return _aberta; }
    }

    public void Matricular(Aluno aluno)
    {
        if (Alunos.Count >= 5)
        {
            throw new ArgumentException("Erro: a turma já possui o máximo de 5 alunos.");
        }
        if (AlunoMatriculado(aluno.IdAluno))
        {
            throw new ArgumentException($"Erro: aluno {aluno.IdAluno} já está matriculado na turma {this.IdTurma}.");
        }

        Alunos.Add(aluno);
    }

    public bool AlunoMatriculado(int idAluno)
    {
        return Alunos.Any(a => a.IdAluno == idAluno);
    }

    public void Abrir()
    {
        if (Alunos.Count < 2)
        {
            throw new ArgumentException("Erro: a turma precisa de pelo menos 2 alunos para ser aberta.");
        }

        this._aberta = true;
    }

    public bool GetAberta()
    {
        return this.Aberta;
    }

    public override string ToString()
    {
        string turma = "";

        if (Alunos.Count == 0)
        {
            return "Nenhum aluno matriculado";
        }

        foreach (Aluno aluno in Alunos)
        {
            turma += aluno.ToString() + "\n";
        }

        return $"ID: {IdTurma} | Turma: {Nome} | Status: {(Aberta ? "Aberta" : "Fechada")}\n\nAlunos:\n{turma}";
    }
}
