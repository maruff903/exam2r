


public class Car
{
    public string Make{get; set;}
    public int Date{get; set;}
    public double Probeg{get;set;}

    public Car(string make,int date,double probeg)
    {
        Make = make;
        Date = date;
        Probeg = probeg;
    }

    public void ShowInfo()
    {
        Console.WriteLine( $"Марка: {Make} Год: {Date} Пробег: {Probeg}");
    }

    public bool IsOld()
    {
        int d = 2026 - Date;
        if (d > 10)
        {
            return true;
        }
        else
        {
            return false;
        }
        
    }
}