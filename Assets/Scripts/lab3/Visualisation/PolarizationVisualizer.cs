using UnityEngine;
using System;  

public class PolarizationVisualizer : MonoBehaviour
{
    [Header("Параметры поляризации")]
    public double Emx = 1.0; // Амплитуда по X
    public double Emy = 1.0; // Амплитуда по Y  
    public double phaseShift = 90.0; // Сдвиг фаз в градусах
    
    [Header("Визуализация")]
    public int pointsCount = 100;
    public LineRenderer lineRenderer;
    
    void Start()
    {
        if (lineRenderer == null)
            lineRenderer = GetComponent<LineRenderer>();
            
        UpdatePolarizationEllipse();
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            UpdatePolarizationEllipse();
        }
    }
    
    public void UpdatePolarizationEllipse()
    {
        if (lineRenderer == null) return;
        
        lineRenderer.positionCount = pointsCount;
        
        double phaseRad = phaseShift * Mathf.Deg2Rad;
        
        for (int i = 0; i < pointsCount; i++)
        {
            double angle = 2 * Mathf.PI * i / pointsCount;
            
            // Уравнения эллипса поляризации
            double Ex = Emx * Math.Cos(angle);
            double Ey = Emy * Math.Cos(angle + phaseRad);
            
            Vector3 point = new Vector3((float)Ex, (float)Ey, 0);
            lineRenderer.SetPosition(i, point);
        }
        
        // Расчет параметров эллипса
        double ellipticity = PolarizationCalculator.CalculateEllipticityCoefficient(Math.Min(Emx, Emy), Math.Max(Emx, Emy));
        double ellipseAngle = PolarizationCalculator.CalculateEllipseAngle(Emx, Emy, phaseRad);
        
        Debug.Log($"Коэффициент эллиптичности: {ellipticity:F3}");
        Debug.Log($"Угол наклона эллипса: {ellipseAngle:F1}°");
    }
}