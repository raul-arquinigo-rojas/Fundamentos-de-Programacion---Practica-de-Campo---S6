static double AreaRectangulo(double baseRectangulo, double altura)
    {
        double area = baseRectangulo * altura;
        return area;
    }

  double baseRectangulo, altura, area;

Console.WriteLine("Ingrese la base del rectangulo: ");
baseRectangulo = double.Parse(Console.ReadLine());

Console.WriteLine("Ingrese la altura del rectangulo: ");
altura = double.Parse(Console.ReadLine());

area = AreaRectangulo(baseRectangulo, altura);

Console.WriteLine("El area del rectangulo de " + baseRectangulo + " y altura " + altura + " es " + area);