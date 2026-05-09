def AreaRectangulo(base, altura):
    area = base * altura
    return area

print("Ingrese la base del rectangulo: ")
base = float(input())

print("Ingrese la altura del rectangulo: ")
altura = float(input())

area = AreaRectangulo(base, altura)

print("El area del rectangulo de ", base, " y altura ", altura, " es ", area)