using UnityEngine;
using System;

public class Lab3TestController : MonoBehaviour
{
    [Header("Параметры варианта")]
    public int brigadeNumber = 1;
    public double frequencyMHz = 8900;
    public double wallSizeMM = 23;
    public double metalPlateThicknessMM = 3;
    public double dielectricPlateThicknessMM = 2;
    public double dielectricConstant = 2.8;
    
    [Header("Результаты расчетов")]
    public string frequencyRange;
    public string maxMetalThickness;
    public string metalPlateLength;
    public string dielectricPlateLength;
    
    void Start()
    {
        TestCalculations();
    }
    
    [ContextMenu("Провести расчеты")]
    public void TestCalculations()
    {
        // Конвертация единиц
        double a = wallSizeMM / 1000.0; // из мм в м
        double f = frequencyMHz * 1e6;  // из МГц в Гц
        double tMetal = metalPlateThicknessMM / 1000.0;
        double tDielectric = dielectricPlateThicknessMM / 1000.0;
        
        // 1. Расчет диапазона частот
        var freqRange = PolarizationCalculator.CalculateFrequencyRange(a);
        frequencyRange = $"Диапазон: {freqRange.minFreq/1e9:F2} - {freqRange.maxFreq/1e9:F2} ГГц";
        
        // 2. Максимальная толщина металлической пластинки
        double maxThickness = PolarizationCalculator.CalculateMaxMetalThickness(a, f);
        maxMetalThickness = $"Макс. толщина: {maxThickness*1000:F2} мм";
        
        // 3. Длина металлической пластинки для круговой поляризации
        double metalLength = PolarizationCalculator.CalculateMetalPlateLength(a, tMetal, f);
        metalPlateLength = $"Длина метал. пластины: {metalLength*1000:F2} мм";
        
        // 4. Длина диэлектрической пластинки для круговой поляризации
        double dielectricLength = PolarizationCalculator.CalculateDielectricPlateLength(a, tDielectric, dielectricConstant, f);
        dielectricPlateLength = $"Длина диэл. пластины: {dielectricLength*1000:F2} мм";
        
        // Вывод в консоль
        Debug.Log("=== РАСЧЕТЫ ДЛЯ ЛАБОРАТОРНОЙ РАБОТЫ №3 ===");
        Debug.Log(frequencyRange);
        Debug.Log(maxMetalThickness);
        Debug.Log(metalPlateLength);
        Debug.Log(dielectricPlateLength);
        Debug.Log("==========================================");
    }
    
    [ContextMenu("Протестировать все варианты")]
    public void TestAllVariants()
    {
        // Создаем варианты согласно таблице 3.1
        Lab3Variant[] variants = {
            new Lab3Variant(1, 8900, 23, 3, 2, 2.8),
            new Lab3Variant(2, 8950, 23, 3, 2, 2.8),
            new Lab3Variant(3, 9000, 23, 3, 2, 2.8),
            new Lab3Variant(4, 9050, 23, 4, 2, 7.2),
            new Lab3Variant(5, 9100, 23, 4, 2, 7.2),
            new Lab3Variant(6, 9150, 23, 4, 2, 7.2),
            new Lab3Variant(7, 8975, 23, 2, 2, 2.8),
            new Lab3Variant(8, 9075, 23, 2, 2, 7.2)
        };
        
        foreach (var variant in variants)
        {
            Debug.Log($"\n=== Вариант бригады {variant.brigadeNumber} ===");
            
            double a = variant.wallSize / 1000.0;
            double f = variant.frequency * 1e6;
            double tMetal = variant.metalPlateThickness / 1000.0;
            double tDielectric = variant.dielectricPlateThickness / 1000.0;
            
            // Расчеты
            var freqRange = PolarizationCalculator.CalculateFrequencyRange(a);
            double maxThickness = PolarizationCalculator.CalculateMaxMetalThickness(a, f);
            double metalLength = PolarizationCalculator.CalculateMetalPlateLength(a, tMetal, f);
            double dielectricLength = PolarizationCalculator.CalculateDielectricPlateLength(a, tDielectric, variant.dielectricConstant, f);
            
            Debug.Log($"Частота: {variant.frequency} МГц");
            Debug.Log($"Диапазон частот: {freqRange.minFreq/1e9:F2}-{freqRange.maxFreq/1e9:F2} ГГц");
            Debug.Log($"Макс. толщина металла: {maxThickness*1000:F2} мм");
            Debug.Log($"Длина метал. пластины: {metalLength*1000:F2} мм");
            Debug.Log($"Длина диэл. пластины: {dielectricLength*1000:F2} мм");
        }
    }
}