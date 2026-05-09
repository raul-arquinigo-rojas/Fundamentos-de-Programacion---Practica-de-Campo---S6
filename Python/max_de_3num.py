def MaxDe3(a, b, c):
    if a > b and a > c:
        mayor = a
    else:
        if b > c:
            mayor = b
        else:
            mayor = c
    return mayor

print("Ingrese el primer número:")
n1 = int(input())

print("Ingrese el segundo número:")
n2 = int(input())

print("Ingrese el tercer número:")
n3 = int(input())

resultado = MaxDe3(n1, n2, n3)

print("El número mayor es: ", resultado)