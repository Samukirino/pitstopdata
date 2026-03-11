public class Program {
    public static void Main() {
        // Testando com Strings para o sistema de Carros
        List<string> frota = new List<string>(10);

        Console.WriteLine("=== TESTE DE GERENCIAMENTO DE FROTA ===");
        frota.InsertEnd("Fusca");
        frota.InsertEnd("Civic");
        frota.InsertEnd("Opala");
        frota.InsertEnd("Uno");
        frota.Print(); // Opala, Civic, Fusca, Uno (dependendo da sua ordem de inserção)

        // 1. Teste de Contains
        Console.WriteLine("\n--- Teste Contains ---");
        Console.WriteLine("Tem Civic? " + frota.Contains("Civic")); // True
        Console.WriteLine("Tem Ferrari? " + frota.Contains("Ferrari")); // False

        // 2. Teste de IndexOf
        Console.WriteLine("\n--- Teste IndexOf ---");
        int posOpala = frota.IndexOf("Opala");
        Console.WriteLine("Onde está o Opala? Posição " + posOpala);
        
        int posInexistente = frota.IndexOf("Brasília");
        Console.WriteLine("Onde está a Brasília? Posição " + posInexistente); // Deve ser -1

        // 3. Teste de Set (Substituição)
        Console.WriteLine("\n--- Teste Set ---");
        Console.WriteLine("Trocando o carro da posição 1 por 'BMW'...");
        frota.Set(1, "BMW");
        frota.Print();

        // Teste de Erro no Set
        Console.WriteLine("Tentando dar Set em posição inválida (pos 10):");
        string resultadoSet = frota.Set(10, "Tesla");
        if (resultadoSet == null) Console.WriteLine("Ação negada: Índice fora dos limites.");

        // 4. Teste de Get
        Console.WriteLine("\n--- Teste Get ---");
        Console.WriteLine("Qual carro está na vaga 0? " + frota.Get(0));

        // 5. Teste de Remoção por posição usando IndexOf (Combo!)
        Console.WriteLine("\n--- Combo: Localizar e Remover ---");
        string carroParaRemover = "Fusca";
        int indice = frota.IndexOf(carroParaRemover);
        if(indice != -1) {
            frota.RemovePosition(indice);
            Console.WriteLine(carroParaRemover + " foi removido com sucesso.");
        }
        frota.Print();

        Console.WriteLine("\n=== FIM DOS TESTES ===");
    }
}