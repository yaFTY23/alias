//Revisado por el Ing. Jefe de Planta.
using System;

class MonitoreoIndustrial
{
    // Variable global
    static double LimiteAlertaGlobal = 85.0;

    static void MostrarEncabezado()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("    SISTEMA DE MONITOREO INDUSTRIAL     ");
        Console.WriteLine("========================================");
    }

    static bool ValidarTemperatura(double tempActual)
    {
        if (tempActual > LimiteAlertaGlobal)
        {
            return true;
        }
        return false;
    }
    static void CalibrarSensor(ref double temperatura, double ajuste)
    {
        temperatura += ajuste;
    }


    static void Main()
    {
        MostrarEncabezado();

        Console.Write("Ingrese la temperatura del motor (°C): ");
        double lecturaSensor = double.Parse(Console.ReadLine());

        if (ValidarTemperatura(lecturaSensor))
        {
            Console.WriteLine("¡PELIGRO! Temperatura excede el límite operativo.");
        }
        else
        {
            Console.WriteLine("Estado del motor: Operativo y estable.");
        }
        Console.WriteLine("\n--- Modo Calibración ---");
        double ajusteTecnico = 2.5;
        CalibrarSensor(ref lecturaSensor, ajusteTecnico);
        Console.WriteLine($"Temperatura tras calibración de +{ajusteTecnico}°C: {lecturaSensor}°C");
    }
}
