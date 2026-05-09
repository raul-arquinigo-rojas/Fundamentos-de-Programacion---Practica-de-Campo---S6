//Solicitamos al usuario que ingrese un número entero
Console.WriteLine("Ingrese un número entero: ");
int numero = int.Parse(Console.ReadLine());
//Llamamos a la función EsPar para verificar si el número es par o impar
bool esPar = EsPar(numero);
//Mostramos el resultado al usuario
Console.WriteLine("El número " + numero + " es " + (esPar ? "par" : "impar") + ".");    

//Creamos la función EsPar que recibe un número entero y devuelve un valor booleano
static bool EsPar(int num)
{
    //Verificamos si el número es divisible por 2
    if (num % 2 == 0)
    {
        return true; //El número es par
    }
    else
    {
        return false; //El número es impar
    }
}