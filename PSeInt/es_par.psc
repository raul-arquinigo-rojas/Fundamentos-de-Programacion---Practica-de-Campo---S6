Funcion resultado <- EsPar(numero)
    // Validamos si el número es par o impar usando el operador módulo
    Si numero % 2 = 0 Entonces
        resultado <- Verdadero
    Sino
        resultado <- Falso
    FinSi
FinFuncion
Algoritmo es_par
	// Solicitamos al usuario que ingrese un número
    Escribir "Ingrese un número:"
    Leer n
    
    // Llamamos a la función EsPar y mostramos el resultado
    Escribir EsPar(n)
	
FinAlgoritmo
