static int Factorial(int num)
{
    if (num < 0)
    {
        Console.WriteLine("El factorial no está definido para números negativos.");
        return -1;
    }
    else if (num == 0 || num == 1)
    {
        return 1;
    }
    else
    {
        int factorial = 1;

        for (int i = 2; i <= num; i++)
        {
            factorial *= i;
        }

        return factorial;
    }
}

Console.WriteLine("Ingrese un número entero para calcular su factorial: ");
int num = int.Parse(Console.ReadLine());

int resultado = Factorial(num);

Console.WriteLine("El factorial de " + num + " es " + resultado + ".");