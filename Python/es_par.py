def EsPar(numero):
    #Validamos si el número es par o impar usando el operador módulo
    if numero % 2 == 0:
        return True
    else:
        return False
    
#Pruebas
#Solicitamos al usuario que ingrese un número
n = int(input("Ingrese un número: "))
#Llamamos a la función EsPar y mostramos el resultado
print(EsPar(n))