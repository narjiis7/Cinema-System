using System.Collections.Generic;

public static class CinemaDay
{
    public static Hall Hall1 = new Hall("Hall 1", 5, 10);
    public static Hall Hall2 = new Hall("Hall 2", 6, 12);
    public static Hall Hall3 = new Hall("Hall 3", 4, 8);
    public static Hall Hall7 = new Hall("Hall7", 6, 10);

    public static List<Screen> Screens = new List<Screen>
    {
        new Screen("Inception", "10:00 AM",Hall1, "Sunday"),
        new Screen("Interstellar", "12:30 PM",Hall1, "Sunday"),
        new Screen("Oppenheimer", "3:00 PM",Hall1 ,"Monday" ),
        new Screen("Dune", "6:00 PM" ,Hall1,"Monday"),
        new Screen("The Matrix", "8:30 PM", Hall1,"Tuesday"),
        new Screen("Interstellar", "2:00 PM",Hall2,"Friday" ),
        new Screen("Dune", "5:00 PM",Hall2, "Friday" ),
        new Screen("The Matrix", "8:00 PM",Hall2,"Wednesday" ),
        new Screen("Inception", "1:00 PM" ,Hall3, "Wednesday"  ),
        new Screen("Oppenheimer", "4:00 PM" , Hall3,"Monday" ),
        new Screen("The Matrix", "7:00 PM" , Hall3 ,"Monday"),
        new Screen("Tenet", "3:00 PM", Hall7, "Thursday", true),         // CinemaDay فقط
        new Screen("Blade Runner", "5:30 PM", Hall7, "Monday"  ,true)  
    };
}