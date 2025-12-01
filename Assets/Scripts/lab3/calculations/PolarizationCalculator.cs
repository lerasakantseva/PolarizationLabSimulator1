using UnityEngine;
using System;

public static class PolarizationCalculator
{
    // Константы
    public const double C = 3e8; // скорость света в вакууме, м/с
    
    /// <summary>
    /// Расчет диапазона частот для квадратного волновода
    /// </summary>
    public static (double minFreq, double maxFreq) CalculateFrequencyRange(double a)
    {
        // Критическая длина волны для H10 и H01
        double lambdaCrit = 2 * a;
        
        // Минимальная частота
        double fMin = C / lambdaCrit;
        
        // Максимальная частота (до появления высших мод)
        double lambdaCritNext = 2 * a / Math.Sqrt(2); // для H11
        double fMax = C / lambdaCritNext;
        
        return (fMin, fMax);
    }
    
    /// <summary>
    /// Расчет допустимой толщины металлической пластинки
    /// </summary>
    public static double CalculateMaxMetalThickness(double a, double f)
    {
        double lambda0 = C / f;
        double tMax = a - lambda0 / 2;
        return Math.Max(0, tMax);
    }
    
    /// <summary>
    /// Расчет длины волны в волноводе
    /// </summary>
    public static double CalculateWaveguideWavelength(double lambda0, double a, double? reducedDimension = null)
    {
        double dimension = reducedDimension ?? a;
        double lambdaB = lambda0 / Math.Sqrt(1 - Math.Pow(lambda0 / (2 * dimension), 2));
        return lambdaB;
    }
    
    /// <summary>
    /// Расчет длины металлической пластинки для круговой поляризации
    /// </summary>
    public static double CalculateMetalPlateLength(double a, double t, double f)
    {
        double lambda0 = C / f;
        
        // Длины волн в волноводе
        double lambdaB10 = CalculateWaveguideWavelength(lambda0, a);
        double lambdaB01 = CalculateWaveguideWavelength(lambda0, a, a - t);
        
        // Длина пластинки для фазового сдвига π/2
        double l = (lambdaB10 * lambdaB01) / (4 * Math.Abs(lambdaB10 - lambdaB01));
        
        return l;
    }
    
    /// <summary>
    /// Расчет длины диэлектрической пластинки для круговой поляризации
    /// </summary>
    /// <summary>
/// Расчет длины диэлектрической пластинки для круговой поляризации
/// </summary>
public static double CalculateDielectricPlateLength(double a, double t, double epsilon, double f)
    {
        double lambda0 = C / f;
    
    // Длина волны H01 (приближенно)
        double lambdaB01 = CalculateWaveguideWavelength(lambda0, a);
    
    // Правильная формула для длины волны H10 с диэлектриком
        double term = ((epsilon - 1) * t * lambdaB01) / (a * lambda0);
        double lambdaB10 = lambdaB01 / (term + 1);
    
    // Длина пластинки для фазового сдвига π/2
        double l = (lambdaB10 * lambdaB01) / (4 * Math.Abs(lambdaB10 - lambdaB01));
    
        return l;
    }
    
    /// <summary>
    /// Расчет коэффициента эллиптичности
    /// </summary>
    public static double CalculateEllipticityCoefficient(double Umin, double Umax)
    {
        return Math.Sqrt(Umin / Umax);
    }
    
    /// <summary>
    /// Расчет угла наклона эллипса
    /// </summary>
    public static double CalculateEllipseAngle(double Emx, double Emy, double phaseShift)
    {
        double numerator = 2 * Emx * Emy * Math.Cos(phaseShift);
        double denominator = Math.Pow(Emx, 2) - Math.Pow(Emy, 2);
        
        if (Math.Abs(denominator) < 1e-10)
            return 45.0; // 45 градусов при равных амплитудах
            
        return 0.5 * Math.Atan(numerator / denominator) * 180.0 / Math.PI;
    }
}