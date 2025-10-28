public class Hall
{
    public string Name { get; set; }
    public List<Seat> Seats { get; set; }

    public Hall(string name, int rows, int seatsPerRow)
    {
        Name = name;
        Seats = new List<Seat>();

        for (int r = 1; r <= rows; r++)
        {
            for (int c = 1; c <= seatsPerRow; c++)
            {
                Seats.Add(new Seat { Row = r, Column = c });
            }
        }
    }
}