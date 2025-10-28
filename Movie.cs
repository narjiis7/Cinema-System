using System.Data;
using System.Security.Cryptography.X509Certificates;


public class Movies
{
public string Title { get; set; }
    public DateTime ShowTime { get; set; }

    public Movies(string title, DateTime showTime)
    {
        Title = title;
        ShowTime = showTime;
    }
}

    



