// Números Collatz 3n+1

do
{
    Console.Clear();
    Console.Write("Ingrese un número entero positivo: ");
    if (int.TryParse(Console.ReadLine(), out int numero) && numero > 0)
    {
        
        var pasosEnumerable = numeros(numero);
        Console.WriteLine($"El número de pasos para llegar a 1 es: {string.Join(" -> ",pasosEnumerable)}");
        Console.WriteLine($"El número de pasos es: {pasosEnumerable.Count()}");
        Console.WriteLine("Presione cualquier tecla para continuar...");
        Console.ReadKey();
    }
    else if (numero == 0)
    {
        break;
    }
    else
    {
        Console.WriteLine("Por favor, ingrese un número entero positivo válido.");
    }
} while (true);

static IEnumerable<int> numeros(int num)
{
    do
    {
        yield return num;
        if (num == 1)  yield break; // Termina la secuencia cuando se alcanza 1
        
        if (num != 1)
        {
            num = (num % 2 == 0) ? num / 2 : 3 * num + 1;
        }
    }while (true);
}