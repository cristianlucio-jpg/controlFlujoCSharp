using System;

/// <summary>
/// Representa una medición climática realizada por un instrumento.
/// Contiene la fecha y hora de la medición, la temperatura,
/// así como la fuerza y dirección del viento.
/// </summary>
/// <author>Cristian Alexis Lucio Narváez</author>
public class medicion
{
    /// <summary>
    /// Fecha y hora de la medición.
    /// </summary>
    public DateTime fechaHora { get; set; }

    /// <summary>
    /// Temperatura registrada en grados Celsius.
    /// </summary>
    public double temperatura { get; set; }

    /// <summary>
    /// Fuerza del viento registrada en la medición.
    /// </summary>
    public double fuerzaViento { get; set; }

    /// <summary>
    /// Dirección del viento registrada en grados.
    /// </summary>
    public double direccionViento { get; set; }

    /// <summary>
    /// Devuelve un reporte básico de la medición.
    /// </summary>
    /// <returns>Cadena con fecha, temperatura y viento.</returns>
    public virtual string GenerarReporte()
    {
        return $"FechaHora: {fechaHora}, Temperatura: {temperatura}°C, Viento: {fuerzaViento} Km/h, Dirección: {direccionViento}°";
    }
}

