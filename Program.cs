namespace Tryck_tagent
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Skriv ut instruktionen till användaren
            Console.WriteLine("Tryck valfri tangent för att avsluta...");

            // Vänta på att användaren trycker på en tangent
            Console.ReadKey(); // Programmet stannar här tills en knapp trycks

            // Programmet fortsätter först efter knapptryckning
            Console.WriteLine("Programmet avslutas nu. Hej då!");
        }
    }
}
    

