Funcion linea <- MostrarLinea(letra, numero)
	Para i <- 0 Hasta numero - 1 Hacer		
        // end="" evita que salte de línea en cada impresión
        Escribir Sin Saltar letra		
    FinPara	
    Escribir "" // Esto hace un salto de línea al final
FinFuncion
Algoritmo mostrar_linea
// Pruebas
Definir letra Como Cadena
Definir numero Como Entero
	
Escribir "Ingrese una letra: "
Leer letra
	
Escribir "Ingrese un número: "
Leer numero
linea = MostrarLinea(letra, numero)
	
FinAlgoritmo
