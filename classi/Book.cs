public class Book
{
    public string? Tittle {get;set;}
    public string? Author {get;set;}
    public int Year {get;set;}

    public Book(string Tittle , string Author , int Year)
    {
        this.Tittle = Tittle;
        this.Author = Author;
        this.Year = Year;
    }

    public void Getinfo()
    {
        System.Console.WriteLine($"title : {Tittle} mualif: {Tittle} soli nashr: {Year}");
    }

    public bool IsPublishedRecently()
    {
       return Year > 2010;
    }
}