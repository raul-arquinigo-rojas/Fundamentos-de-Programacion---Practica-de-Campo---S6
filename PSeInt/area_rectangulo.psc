Algoritmo area_rectangulo
	Escribir "Ingrese la base del rectangulo: "	
	Leer base
	Escribir "Ingrese la altura del rectangulo: "	
	Leer altura
	area = AreaRectangulo(base, altura)
	Escribir "El area del rectangulo de ", base, " y altura ",altura," es ",area
FinAlgoritmo
Funcion area <- AreaRectangulo(base,altura) 
	area = base*altura
FinFuncion
	