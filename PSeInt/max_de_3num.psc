Funcion mayor <- MaxDe3(a, b, c)
	Si a > b Y a > c Entonces
		mayor <- a
	SiNo
		Si b > c Entonces
			mayor <- b
		SiNo
			mayor <- c
		FinSi
	FinSi
FinFuncion

Algoritmo maximo_de_3num
	Definir n1, n2, n3, resultado Como Entero
	Escribir "Ingrese el primer número:"
	Leer n1
	Escribir "Ingrese el segundo número:"
	Leer n2
	Escribir "Ingrese el tercer número:"
	Leer n3
	
	resultado <- MaxDe3(n1, n2, n3)
	
	Escribir "El número mayor es: ", resultado
FinAlgoritmo

