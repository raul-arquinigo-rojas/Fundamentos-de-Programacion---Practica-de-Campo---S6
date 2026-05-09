Funcion resultado <- Factorial(n)
	//Validad si el numeo es negatvo, cero y positivo
	Si n < 0 Entonces
		Escribir "El factorial no está definido para números negativos."
	SiNo
		Si n == 0 Entonces
			resultado = 1
		Sino
			resultado = 1
			Para i <- 1 Hasta  n Hacer
				resultado = resultado*i
			FinPara
		FinSi
	FinSi
		
FinFuncion
Algoritmo factorial_n
	Escribir  "Ingrese un numero para calcular su factorial"
	Leer  n
	resultado = Factorial(n)
	Escribir  "Factoral de ",n " es: ", resultado
FinAlgoritmo


