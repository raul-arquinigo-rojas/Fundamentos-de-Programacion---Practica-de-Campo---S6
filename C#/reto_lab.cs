// FUNCIONES DEL PROGRAMA

// Pide y valida la nota
static double LeerNota(string mensaje)
{
    double nota_valida;

    do
    {
        Console.WriteLine(mensaje + " (0-20):");
        nota_valida = double.Parse(Console.ReadLine());

        if (nota_valida < 0 || nota_valida > 20)
        {
            Console.WriteLine("Error: Nota fuera de rango");
        }

    } while (nota_valida < 0 || nota_valida > 20);

    return nota_valida;
}

// Retorna True si la nota es >= 11
static bool EsAprobado(double nota)
{
    bool resultado;

    resultado = nota >= 11;

    return resultado;
}

// Clasifica la nota según el rendimiento
static string ClasificarNota(double nota)
{
    string categoria;

    if (nota >= 11)
    {
        if (nota == 20)
        {
            categoria = "Excelente";
        }
        else
        {
            if (nota > 15)
            {
                categoria = "Bueno";
            }
            else
            {
                categoria = "Aprobado";
            }
        }
    }
    else
    {
        categoria = "Desaprobado";
    }

    return categoria;
}

// Calcula el promedio simple
static double CalcularPromedio(double suma, int n)
{
    double prom;

    if (n > 0)
    {
        prom = suma / n;
    }
    else
    {
        prom = 0;
    }

    return prom;
}

// Esta es una funcion que solo muestra datos (sin retorno)
static void MostrarEstadisticas(double prom, double mayor, double menor, int aprobados, int total)
{
    Console.WriteLine("");
    Console.WriteLine("========= REPORTES =========");
    Console.WriteLine("Cantidad de Notas: " + total);
    Console.WriteLine("Promedio Final:    " + prom);
    Console.WriteLine("Nota mas Alta:     " + mayor);
    Console.WriteLine("Nota mas Baja:     " + menor);
    Console.WriteLine("Total Aprobados:   " + aprobados);
    Console.WriteLine("Total Desaprobados: " + (total - aprobados));
    Console.WriteLine("============================");
}

// --- ALGORITMO PRINCIPAL ---

int n, i, cuenta_aprobados;
double calificacion, suma, max, min, prom_final;

Console.WriteLine("Ingrese la cantidad de notas a procesar:");
n = int.Parse(Console.ReadLine());

// Inicialización
suma = 0;
cuenta_aprobados = 0;
max = -1;
min = 21;

for (i = 1; i <= n; i++)
{
    Console.WriteLine("Registro #" + i);

    // Uso de funciones
    calificacion = LeerNota("Escriba la nota");

    // Acumulación y cálculos de extremos
    suma = suma + calificacion;

    if (calificacion > max)
    {
        max = calificacion;
    }

    if (calificacion < min)
    {
        min = calificacion;
    }

    // Verificación de aprobación
    if (EsAprobado(calificacion))
    {
        cuenta_aprobados = cuenta_aprobados + 1;
    }

    // Mostrar clasificación en el momento
    Console.WriteLine("Nivel: " + ClasificarNota(calificacion));
    Console.WriteLine("----------------------------");
}

// Resultados Finales
prom_final = CalcularPromedio(suma, n);
MostrarEstadisticas(prom_final, max, min, cuenta_aprobados, n);