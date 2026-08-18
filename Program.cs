namespace GitHubActions;

public class Program
{
    public static void Main(string[] args)
    {
        string WelcomeMessage = "Hola, a continuacion se te pediran 2 numeros para sumar";
        string ErrorInputMessage = "La entrada no fue la esperada, por favor colocar lo que se pide";

        while (true) 
        {
            Console.WriteLine(WelcomeMessage);

            try
            {
                Console.Write("Ingresa numero uno: ");
                string? inputUno = Console.ReadLine();

                Console.Write("Ingresa numero dos: ");
                string? inputDos = Console.ReadLine();

                // Validamos si son números válidos antes de convertirlos
                if (!int.TryParse(inputUno, out int numeroUno) || !int.TryParse(inputDos, out int numeroDos))
                {
                    throw new ArgumentException(ErrorInputMessage);
                }

                // Llamamos a la función matemática
                int result = SumarDosNumeros(numeroUno, numeroDos);
                Console.WriteLine($"El resultado de la suma es: {result}\n");
            }
            catch (Exception err)
            {
                Console.WriteLine($"Error: {err.Message}\n");
                // Nota: Quitamos el 'throw;' para que el bucle while no rompa la app al fallar
            }
        }
    }

    // Hacemos el método público y estático para que el proyecto de xUnit pueda probarlo
    public static int SumarDosNumeros(int a, int b) => a + b;
}
