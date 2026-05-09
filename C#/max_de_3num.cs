static int MaxDe3(int a, int b, int c)
{
    int mayor;

    if (a > b && a > c)
    {
        mayor = a;
    }
    else
    {
        if (b > c)
        {
            mayor = b;
        }
        else
        {
            mayor = c;
        }
    }

    return mayor;
}

int n1, n2, n3, resultado;

Console.WriteLine("Ingrese el primer número:");
n1 = int.Parse(Console.ReadLine());

Console.WriteLine("Ingrese el segundo número:");
n2 = int.Parse(Console.ReadLine());

Console.WriteLine("Ingrese el tercer número:");
n3 = int.Parse(Console.ReadLine());

resultado = MaxDe3(n1, n2, n3);

Console.WriteLine("El número mayor es: " + resultado);