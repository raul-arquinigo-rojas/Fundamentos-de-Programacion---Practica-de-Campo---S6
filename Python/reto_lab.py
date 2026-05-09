#FUNCIONES DEL PROGRAMA
#Funcion que pide y valida la nota
def LeerNota(mensaje):
    nota_valida = int
    while True:
        print()
        nota_valida =int(input(mensaje + " (0-20): "))
        if nota_valida < 0 or nota_valida > 20:
            print("Error: Nota fuera de rango")
        else:
            return nota_valida
            
#Retornamaos True si la nota es aprobatoria, False si es reprobatoria
def EsAprobado(nota):
    if nota >= 10:
        return True
    else:
        return False

#Clasificamos la nota en EXCELENTE,BUENO, APROBADO, DESAPROBADO
def ClasificarNota(nota):
    if nota >= 18:
        return "EXCELENTE"
    elif nota >= 15:
        return "BUENO"
    elif nota >= 11:
        return "APROBADO"
    else:
        return "DESAPROBADO"
    
    
#Calculamos el promedio de las notas
def CalcularPromedio(notas, n):
    if n > 0:
        promedio = suma / n
        return promedio
    else:
        return 0

#Creamos una función void para mostrar el resultado final
def MostrarResultado(promedio, mayor, menor, aprobados,total):
    
    print()
    print("Cantidad de notas:", total)
    print("Promedio Final:", promedio)
    print("Nota más alta:", mayor)
    print("Nota más baja:", menor)
    print("Total de aprobados:", aprobados)
    print("Total de desaprobados:", total - aprobados)   
    print("=====================================")

#ALGORITMO PRINCIPAL - ANALISIS MODULAR DE NOTAAS
# Pedimos al usuario que ingrese la nota
n = int(input("Ingrese la cantidad de notas a procesar: "))
#INICIALIZAMOS VARIABLES
suma = 0
cont_aprobados = 0
max_nota = -1
min_nota = 21

for i in range(1, n + 1):
    print("Resgistro de nota ", i    )

    #Usamos la función para leer y validar la nota
    nota = LeerNota("Ingrese la nota del estudiante")
    #Calculamos la suma total y el menor y mayor nota
    suma = suma + nota
    if nota > max_nota:
        max_nota = nota
    if nota < min_nota:
        min_nota = nota

    #usamos la funcion para ver si es aprobado o no
    if EsAprobado(nota):
        cont_aprobados = cont_aprobados + 1
    
    #Usamos la función para clasificar la nota
    clasificacion = ClasificarNota(nota)
    print("La nota es:", clasificacion)

#Calculamos el promedio usando la función
promedio = CalcularPromedio(suma, n)
#Mostramos el resultado final usando la función
MostrarResultado(promedio, max_nota, min_nota, cont_aprobados, n)


