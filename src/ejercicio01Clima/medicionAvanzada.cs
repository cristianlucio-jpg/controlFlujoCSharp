using System;

/// <summary>
/// Clase derivada de Medicion que agrega descripción del clima.
/// Demuestra polimorfismo sobrescribiendo el método GenerarReporte.
/// </summary>
/// <author>Cristian Alexis Lucio Narváez</author>
public class medicionAvanzada : medicion
{
    /// <summary>
    /// Descripción cualitativa del clima (ej. "Soleado", "Nublado").
    /// </summary>
    public string descripcionClima { get; set; }

    /// <summary>
    /// Genera un reporte extendido incluyendo descripción del clima.
    /// </summary>
    /// <returns>Cadena con datos de la medición y descripción.</returns>
    public override string GenerarReporte()
    {
        return base.GenerarReporte() + $", Clima: {descripcionClima}";
    }
}
