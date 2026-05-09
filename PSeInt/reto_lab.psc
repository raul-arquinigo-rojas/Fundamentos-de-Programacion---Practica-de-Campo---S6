// FUNCIONES DEL PROGRAMA

// Pide y valida la nota
Funcion nota_valida <- LeerNota(mensaje)
    Definir nota_valida Como Real
    Repetir
        Escribir mensaje, " (0-20):"
        Leer nota_valida
        Si nota_valida < 0 O nota_valida > 20 Entonces
            Escribir "Error: Nota fuera de rango"
        FinSi
    Hasta Que nota_valida >= 0 Y nota_valida <= 20
FinFuncion

// Retorna True si la nota es >= 11
Funcion resultado <- EsAprobado(nota)
    Definir resultado Como Logico
    resultado <- nota >= 11
FinFuncion

// Clasifica la nota según el rendimiento
Funcion categoria <- ClasificarNota(nota)
    Definir categoria Como Caracter
    Si nota >= 11 Entonces
        Si nota == 20 Entonces
            categoria <- "Excelente"
        SiNo
            Si nota > 15 Entonces
                categoria <- "Bueno"
            SiNo
                categoria <- "Aprobado"
            FinSi
        FinSi
    SiNo
        categoria <- "Desaprobado"
    FinSi
FinFuncion

// Calcula el promedio simple
Funcion prom <- CalcularPromedio(suma, n)
    Definir prom Como Real
    Si n > 0 Entonces
        prom <- suma / n
    SiNo
        prom <- 0
    FinSi
FinFuncion

// Esta es una funcion que solo muestra datos (sin retorno)
Funcion MostrarEstadisticas(prom, mayor, menor, aprobados, total)
    Escribir ""
    Escribir "========= REPORTES ========="
    Escribir "Cantidad de Notas: ", total
    Escribir "Promedio Final:    ", prom
    Escribir "Nota mas Alta:     ", mayor
    Escribir "Nota mas Baja:     ", menor
    Escribir "Total Aprobados:   ", aprobados
    Escribir "Total Desaprobados: ", (total - aprobados)
    Escribir "============================"
FinFuncion

// --- ALGORITMO PRINCIPAL ---

Algoritmo Analisis_Notas_Modular
    Definir n, i, cuenta_aprobados Como Entero
    Definir calificacion, suma, max, min, prom_final Como Real
    
    Escribir "Ingrese la cantidad de notas a procesar:"
    Leer n
    
    // Inicialización
    suma <- 0
    cuenta_aprobados <- 0
    max <- -1 
    min <- 21
    
    Para i <- 1 Hasta n Hacer
        Escribir "Registro #", i
        
        // Uso de funciones
        calificacion <- LeerNota("Escriba la nota")
        
        // Acumulación y cálculos de extremos
        suma <- suma + calificacion
        
        Si calificacion > max Entonces
            max <- calificacion
        FinSi
        
        Si calificacion < min Entonces
            min <- calificacion
        FinSi
        
        // Verificación de aprobación
        Si EsAprobado(calificacion) Entonces
            cuenta_aprobados <- cuenta_aprobados + 1
        FinSi
        
        // Mostrar clasificación en el momento
        Escribir "Nivel: ", ClasificarNota(calificacion)
        Escribir "----------------------------"
    FinPara
    
    // Resultados Finales
    prom_final <- CalcularPromedio(suma, n)
    MostrarEstadisticas(prom_final, max, min, cuenta_aprobados, n)
    
FinAlgoritmo