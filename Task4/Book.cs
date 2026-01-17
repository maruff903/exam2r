public class Book
{
    public string Name {get;set;}
    public string Author{get;set;}
    public int Date {get;set;}

    public void ToString()
    {
        Console.WriteLine(( $"Название: {Name} Автор: {Date}  Год:  {Probeg}"));
    }

    public bool IsClassic()
    {
        int d = 2026 - Date;
        if(d > 50)
        {
            return true;

        }
        else
        {
            return false;
        }
    }




}