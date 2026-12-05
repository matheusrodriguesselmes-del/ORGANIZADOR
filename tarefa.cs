
abstract class Tarefa
{
    private string descricao;
    private bool concluida;

    public string Descricao
    {
        get { return descricao; }
        set { descricao = value; }
    }

    public bool Concluida
    {
        get { return concluida; }
        set { concluida = value; }
    }

    public Tarefa(string descricao)
    {
        this.descricao = descricao;
        concluida = false;
    }

    public void MarcarComoConcluida()
    {
        concluida = true;
    }

    public virtual void ExibirDados()
    {
        Console.WriteLine("Descrição: " + descricao);
        Console.WriteLine("Concluída: " + concluida);
    }
}
