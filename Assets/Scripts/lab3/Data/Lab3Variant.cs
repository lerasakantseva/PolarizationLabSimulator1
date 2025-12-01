[System.Serializable]
public class Lab3Variant
{
    public int brigadeNumber;
    public double frequency; // в МГц
    public double wallSize; // в мм
    public double metalPlateThickness; // в мм
    public double dielectricPlateThickness; // в мм
    public double dielectricConstant;
    
    public Lab3Variant(int number, double freq, double wall, double metalThick, double dielectricThick, double epsilon)
    {
        brigadeNumber = number;
        frequency = freq;
        wallSize = wall;
        metalPlateThickness = metalThick;
        dielectricPlateThickness = dielectricThick;
        dielectricConstant = epsilon;
    }
}