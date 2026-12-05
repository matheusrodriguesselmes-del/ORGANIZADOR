
Tarefa pessoal = new TarefaPessoal("Arrumar o quarto", "Casa");

Tarefa escolar = new TarefaEscolar(
    "Fazer atividade",
    "Matemática",
    new DateTime(2026, 12, 10)
);

Console.WriteLine("=== TAREFA PESSOAL ===");
pessoal.ExibirDados();

Console.WriteLine();

Console.WriteLine("=== TAREFA ESCOLAR ===");
escolar.ExibirDados();

Console.WriteLine();

pessoal.MarcarComoConcluida();

Console.WriteLine("=== DEPOIS DE CONCLUIR ===");
pessoal.ExibirDados();
