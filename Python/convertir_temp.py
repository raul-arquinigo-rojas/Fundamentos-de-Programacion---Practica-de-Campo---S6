def ComvertirTemp(c):
    temp = c * 9 / 5 + 32
    return temp

print("Ingrese la temperatura en Celcuis: ")
c = float(input())

fahrenheit = ComvertirTemp(c)

print(c, " grados Celcius ,equivale a ", fahrenheit, " grados Fahrenheit")