Console.WriteLine("Ingrese la temperatura en grados Celsius: ");
double celsius = double.Parse(Console.ReadLine());
double fahrenheit = ConvertirTemp(celsius);
Console.WriteLine(celsius + " grados Celsius son " + fahrenheit + " grados Fahrenheit.");

static double ConvertirTemp(double celsius)
{
    double fahrenheit = (celsius * 9 / 5) + 32;
    return fahrenheit;
}