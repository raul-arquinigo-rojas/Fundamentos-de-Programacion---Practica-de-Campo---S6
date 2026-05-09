static string MostrarLinea(string letra, int numero)
{
    for (int i = 0; i <= numero - 1; i++)
    {
       
        Console.Write(letra);
    }

    Console.WriteLine(""); // Esto hace un salto de línea al final

    return "";
}

// Pruebas
string letra;
int numero;

Console.WriteLine("Ingrese una letra: ");
letra = Console.ReadLine();

Console.WriteLine("Ingrese un número: ");
numero = int.Parse(Console.ReadLine());

string linea = MostrarLinea(letra, numero);