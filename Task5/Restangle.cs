public class Restangle
{
    public double Width{get;set;}
    public double Heigth{get;set;}

    public Restangle(double width,double height)
    {
        Width = width;
        Heigth = height;
    }

    public double GetArea(double width,double height)
    {
        return Width * Heigth;
    }
    public double GetPerimeter()
    {
        return (Width + Heigth)/2;
    }

    public bool IsSquare()
    {
        return true;
    }

}