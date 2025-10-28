public class Screen {
    public string MovieTitle { get; set; }
    public string Time { get; set; }
    public Hall Hall { get; set; }
    public bool IsCinemaDay { get; set; }
    public string DayOfWeek { get; set; }
    
    public Screen(string title, string time, Hall hall,  string day, bool isCinemaDay=false) {
        MovieTitle = title;
        Time = time;
        Hall = hall;
        IsCinemaDay = isCinemaDay;
        DayOfWeek = day;
    
    }

    public void DisplayInfo(int index) {
        Console.WriteLine($"{index + 1}. 🎬 {MovieTitle} - 🕒 {Time} - 🏛️ {Hall.Name} [IsCinemaDay Only]  {DayOfWeek} ");
    }
}