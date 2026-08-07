using System;

/// <summary>
/// Clase principal del programa.
/// Solicita al usuario múltiples mediciones climáticas
/// y al finalizar muestra estadísticas y reportes.
/// </summary>
/// <author>Cristian Alexis Lucio Narváez</author>
internal class Programa
{
    /// <summary>
    /// Método principal del programa.
    /// Crea mediciones, aplica condicionales y muestra reportes.
    /// </summary>
    /// <param name="args">Argumentos de línea de comandos (no utilizados).</param>
    /// <returns>Devuelve 0 si la ejecución finaliza correctamente.</returns>
    static int Main(string[] args)
    {
        // Solicitar al usuario la cantidad de mediciones
        Console.Write("Ingrese la cantidad de mediciones: ");
        int cantidadMediciones = int.Parse(Console.ReadLine());

        // Crear arreglo para almacenar las mediciones
        medicion[] listaMediciones = new medicion[cantidadMediciones];
        double sumaTemperaturas = 0;

        // Capturar datos de cada medición
        for (int indice = 0; indice < cantidadMediciones; indice++)
        {
            medicion nuevaMedicion;

            // Ejemplo de polimorfismo: alternar entre Medicion y MedicionAvanzada
            if (indice % 2 == 0)
                nuevaMedicion = new medicion();
            else
                nuevaMedicion = new medicionAvanzada();

            Console.Write("Fecha (dd/MM/yyyy): ");
            string fechaMedicion = Console.ReadLine();

            Console.Write("Hora (HH:mm): ");
            string horaMedicion = Console.ReadLine();

            // Combinar fecha y hora en un solo objeto DateTime
            nuevaMedicion.fechaHora = DateTime.Parse($"{fechaMedicion} {horaMedicion}");

            Console.Write("Temperatura (°C): ");
            nuevaMedicion.temperatura = double.Parse(Console.ReadLine());

            Console.Write("Fuerza del viento (Km/h): ");
            nuevaMedicion.fuerzaViento = double.Parse(Console.ReadLine());

            Console.Write("Dirección del viento (grados): ");
            nuevaMedicion.direccionViento = double.Parse(Console.ReadLine());
            
            // Condicionales: evaluar temperatura
            if (nuevaMedicion.temperatura < 0)
                Console.WriteLine("Temperatura bajo cero detectada.");
            else if (nuevaMedicion.temperatura > 35)
                Console.WriteLine("Temperatura alta detectada.");
            else
                Console.WriteLine("Temperatura dentro de rango normal.");
                Console.WriteLine();
            // Si es MedicionAvanzada, pedir descripción del clima
            if (nuevaMedicion is medicionAvanzada avanzada)
            {
                Console.Write("Tiempo atmosférico: ");
                avanzada.descripcionClima = Console.ReadLine();
            }

            // Guardar la medición en el arreglo
            listaMediciones[indice] = nuevaMedicion;

            // Acumular temperatura para calcular promedio
            sumaTemperaturas += nuevaMedicion.temperatura;
        }

        // Reporte final: cantidad de mediciones
        Console.WriteLine($"\nCantidad de mediciones: {listaMediciones.Length}");

        // Reporte final: promedio de temperatura
        double promedioTemperatura = sumaTemperaturas / cantidadMediciones;
        Console.WriteLine($"Promedio de temperatura: {promedioTemperatura:F2}°");

        // Reporte final: fuerza y dirección del viento
        Console.WriteLine("\nReportes de viento:");
        foreach (var medicion in listaMediciones)
        {
            Console.WriteLine(medicion.GenerarReporte());
        }

        return 0;
    }
}
