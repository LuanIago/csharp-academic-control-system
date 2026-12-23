namespace SCA_TP4.Models;

public class Aluno
{
    private int _idAluno;
    private string _nome;

    public Aluno(int id, string nome)
    {
        this._idAluno = id;
        this._nome = nome;
    }

    public int IdAluno
    {
        get { return _idAluno; }
    }

    public string Nome
    {
        get { return _nome; }
        set { _nome = value; }
    }

    public override string ToString()
    {
        return $"{IdAluno} {Nome}";
    }
}

