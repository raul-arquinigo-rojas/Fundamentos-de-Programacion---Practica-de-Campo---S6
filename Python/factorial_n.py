def Factorial(n):
    # Validamos si el número es negativo, cero o positivo
    if n < 0:
        return "El factorial no está definido para números negativos."
    elif n == 0:
        return 1
    else:
        factorial = 1
        for i in range(1, n + 1):
            factorial = factorial * i
        return factorial
    
n = int(input("Ingrese un número para calcular su factorial: "))
print(f"El factorial de {n} es: {Factorial(n)}")