Algoritmo convertir_temp
	Escribir "Ingrese la temperatura en Celcuis: "
	Leer c
	fahrenheit = ComvertirTemp(c)
	Escribir c, " grados Celcius equivale a ", fahrenheit, " grados Fahrenheit"
	
FinAlgoritmo
Funcion temp <- ComvertirTemp(c)	
	temp = c*9/5+32
FinFuncion
