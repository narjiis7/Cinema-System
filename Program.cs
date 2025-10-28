using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        
        Hall hall1 = new Hall("Hall 1", 3, 5);
        Hall hall2 = new Hall("Hall 2", 4, 6);
        Hall hall3 = new Hall("Hall 3", 5, 8);
        Hall Hall7 = new Hall("Hall7", 6, 10);

        
        Console.Write("Do you have a CinemaDay ticket? (yes/no): ");
        string? hasTicketInput = Console.ReadLine();
        bool hasCinemaDayTicket = hasTicketInput?.ToLower() == "yes";

        
        List<Screen> screens = new List<Screen>
        {
            new Screen("The Godfather", "6:00 PM", hall1, "Monday", false),
            new Screen("Inception", "8:00 PM", hall1, "Tuesday", false),
            new Screen("Interstellar", "5:30 PM", hall1, "Wednesday", false),
            new Screen("Fight Club", "7:00 PM", hall1, "Thursday", false),
            new Screen("The Matrix", "9:00 PM", hall1, "Friday", false),
            new Screen("Tenet", "3:00 PM", Hall7, "Thursday", true),
            new Screen("Blade Runner", "5:30 PM", Hall7, "Monday", true)
        };

        
        List<Screen> availableScreens = screens.FindAll(s => hasCinemaDayTicket || !s.IsCinemaDay);

        // Show available movies
        Console.WriteLine("\nAvailable movie shows:");
        for (int i = 0; i < availableScreens.Count; i++)
        {
            availableScreens[i].DisplayInfo(i);
        }

        
        Console.Write("\nEnter the number of the movie you want to book (1–5): ");
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= availableScreens.Count)
        {
            Screen selectedScreen = availableScreens[choice - 1];
            Console.WriteLine($"\nYou selected: {selectedScreen.MovieTitle} on {selectedScreen.DayOfWeek} at {selectedScreen.Time}");

            Console.Write("\nEnter seat row number: ");
            int? row = int.TryParse(Console.ReadLine(), out int r) ? r : (int?)null;

            Console.Write("Enter seat column number: ");
            int? column = int.TryParse(Console.ReadLine(), out int c) ? c : (int?)null;

            Seat? selectedSeat = selectedScreen.Hall.Seats.Find(s => s.Row == row && s.Column == column);

            if (selectedSeat != null)
            {
                if (!selectedSeat.IsBooked)
                {
                    selectedSeat.IsBooked = true;
                    Console.WriteLine("\n✅ Booking confirmed!");
                    Console.WriteLine($"Movie: {selectedScreen.MovieTitle}");
                    Console.WriteLine($"Time: {selectedScreen.Time}");
                    Console.WriteLine($"Day: {selectedScreen.DayOfWeek}");
                    Console.WriteLine($"Hall: {selectedScreen.Hall.Name}");
                    Console.WriteLine($"Seat: Row {selectedSeat.Row}, Column {selectedSeat.Column}");
                }
                else
                {
                    Console.WriteLine("\n❌ This seat is already booked. Please choose another one.");
                }
            }
            else
            {
                Console.WriteLine("\n❌ Seat does not exist. Please check the row and column numbers.");
            }
        }
    }
}   