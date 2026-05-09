def MostrarLinea(letra, numero):
    # Usamos range para repetir el ciclo 'numero' veces
    for i in range(numero):
        # end="" evita que salte de línea en cada impresión
        print(letra, end="")
    print() # Esto hace un salto de línea al final

# Pruebas
letra = input("Ingrese una letra: ")
numero = int(input("Ingrese un número: "))

MostrarLinea(letra, numero)
