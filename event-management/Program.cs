using EventManagement;

public static class Program
{
    public static void Main()
    {
        // Exceeds requirements by separating every event class into its own C# source file
        // and organizing shared and type-specific details in dedicated methods.
        Event[] events =
        [
            new Lecture(
                "Designing for Everyone",
                "A talk about accessible and inclusive design.",
                new DateTime(2026, 10, 14),
                new TimeSpan(18, 30, 0),
                new Address("100 University Avenue", "Rexburg", "Idaho", "USA"),
                "Dr. Morgan Lee",
                180),
            new Reception(
                "Community Arts Reception",
                "An evening to celebrate local artists and their work.",
                new DateTime(2026, 10, 18),
                new TimeSpan(19, 0, 0),
                new Address("25 Gallery Road", "Rexburg", "Idaho", "USA"),
                "rsvp@example.com"),
            new OutdoorGathering(
                "Autumn Garden Festival",
                "Enjoy food, music, and seasonal activities in the garden.",
                new DateTime(2026, 10, 24),
                new TimeSpan(11, 0, 0),
                new Address("8 Garden Lane", "Boise", "Idaho", "USA"),
                "Partly sunny, around 18 C, with light winds.")
        ];

        foreach (Event eventItem in events)
        {
            Console.WriteLine("Standard Details:");
            Console.WriteLine(eventItem.GetStandardDetails());
            Console.WriteLine();
            Console.WriteLine("Full Details:");
            Console.WriteLine(eventItem.GetFullDetails());
            Console.WriteLine();
            Console.WriteLine("Short Description:");
            Console.WriteLine(eventItem.GetShortDescription());
            Console.WriteLine();
            Console.WriteLine(new string('-', 50));
        }
    }
}
