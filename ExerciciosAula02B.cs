
namespace ExerciciosAula02B
{
  public class AlunoRecursividade
  {
    public void Executar()
    {
      Console.WriteLine("\n\n🔄 1. EXERCÍCIOS DE RECURSIVIDADE");
      Console.WriteLine("==================================\n");

      // FATORIAL
      Console.WriteLine("📝 Exercício 2: Fatorial Recursivo");

      Console.Write("Digite um número para calcular o fatorial: ");
      int n = Convert.ToInt32(Console.ReadLine());

      if (n < 0)
      {
        Console.WriteLine("Erro: Não é possível calcular fatorial de número negativo!");
      }
      else
      {
        Console.WriteLine($"{n}! = {Fatorial(n)}");
      }

      Console.WriteLine();

      // FIBONACCI 
      Console.WriteLine("\n📝 Exercício 6: Sequência de Fibonacci (Recursivo)");

      Console.Write("Digite a posição desejada da sequência: ");
      int pos = Convert.ToInt32(Console.ReadLine());

      if (pos < 0)
      {
        Console.WriteLine("Erro: posição inválida!");
      }
      else
      {
        Console.WriteLine($"O valor na posição {pos} da sequência é: {Fibonacci(pos)}");

        Console.WriteLine("\nSequência completa:");
        for (int i = 0; i <= pos; i++)
        {
          Console.WriteLine($"Posição {i}: {Fibonacci(i)}");
        }
      }

      Console.WriteLine();

      // PALÍNDROMO 
      Console.WriteLine("\n📝 Exercício 7: Verificador de Palíndromo (Recursivo)");

      Console.Write("Digite uma palavra ou frase: ");
      string texto = Console.ReadLine().ToLower().Replace(" ", "");

      if (EhPalindromo(texto))
      {
        Console.WriteLine($"\"{texto}\" É um palíndromo!");
      }
      else
      {
        Console.WriteLine($"\"{texto}\" NÃO é um palíndromo!");
      }
    }

    // 🔁 FATORIAL
    int Fatorial(int n)
    {
      if (n == 0 || n == 1)
        return 1;

      return n * Fatorial(n - 1);
    }

    // 🔁 FIBONACCI
    int Fibonacci(int n)
    {
      if (n == 0) return 0;
      if (n == 1) return 1;

      return Fibonacci(n - 1) + Fibonacci(n - 2);
    }

    // 🔁 PALÍNDROMO
    bool EhPalindromo(string texto)
    {
      if (texto.Length <= 1)
        return true;

      if (texto[0] != texto[texto.Length - 1])
        return false;

      return EhPalindromo(texto.Substring(1, texto.Length - 2));
    }
  }
}