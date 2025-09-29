using System;

//Använder samma namespace i alla filer
namespace guestbook
{
    class Program
    {
        static void Main(string[] args)
        {
            //Skapar en gästbok och laddar inläggen från filen
            Guestbook book = new Guestbook();

            //Den skapade menyn kommer att visas så länge användaren inte trycker för att avsluta
            while (true)
            {
                //Konsollen rensas och en meny med val för användaren visas
                Console.Clear();
                Console.CursorVisible = false;
                Console.WriteLine("Välkommen till Emmas gästbok!");
                Console.WriteLine("1. Visa alla inlägg");
                Console.WriteLine("2. Lägg till ett inlägg");
                Console.WriteLine("3. Ta bort inlägg");
                Console.WriteLine("X. Avsluta\n");

                //Användarens tangenttryck sparas som keyInput
                int keyInput = (int)Console.ReadKey(true).Key;

                //Baserat på vilken tangen användaren klickar på startar en av funktionerna i switch-satsen
                switch (keyInput)
                {
                    //Alla inlägg läses in och visas
                    case '1':
                        GetEntries(book);
                        break;
                    //Ett nytt inlägg kan skapas
                    case '2':
                        AddEntry(book);
                        break;
                    //Ett inlägg kan tas bort
                    case '3':
                        DeleteEntry(book);
                        break;
                    //Användaren kan avsluta
                    case 'x':
                    case 'X':
                        Environment.Exit(0);
                        break;
                }
            }
        }

        //Skapas för att visa alla inlägg
        static void GetEntries(Guestbook book)
        {
            //Konsollen rensas och meddelande skrivs ut
            Console.Clear();
            Console.WriteLine("Tidigare inlägg:\n");

            //Inlägg hämtas och sparas i variabeln entries
            var entries = book.GetEntries();
            //Om listan är tom skrivs ett meddelande ut 
            if (entries.Count == 0)
                Console.WriteLine("Det finns inga inlägg att visa.");
            //Om listan innehåller inlägg skrivs de ut i konsollen
            else
                for (int i = 0; i < entries.Count; i++)
                    Console.WriteLine($"[{i}] {entries[i].Author}: {entries[i].Post}");

            //För att komma tillbaka till menyn kan en valfri tangent tryckas på
            Console.WriteLine("\nTryckpå valfri tangent för att gå tillbaka till menyn");
            Console.ReadKey();
        }

        //Skapas för att kunna skapa ett nytt inlägg i gästboken
        static void AddEntry(Guestbook book)
        {
            //Konsollen rensas 
            Console.Clear();
            Console.CursorVisible = true;

            //Tom variabel skapas
            string author;
            //Så länge author inte innehåller något körs loopen
            do
            {
                //Meddelande till användaren för att de ska skriva in sitt namn
                Console.Write("Ange namn: ");
                //author blir antingen det användaren skrivit eller tomt om de trycker på något fel
                author = Console.ReadLine() ?? "";
                //Om author är tom visas ett felmeddelande
                if (string.IsNullOrEmpty(author))
                    Console.WriteLine("Du måste ange ett namn");
                //Så länge strängen är tom fortsätter loopen
            } while (string.IsNullOrEmpty(author));

            //Tom variabel skapas
            string post;
            //Så länge post inte innehåller något körs loopen
            do
            {
                //Meddelande till användaren för att de ska skriva in sitt inlägg
                Console.Write("Skriv ditt inlägg: ");
                //post blir antingen det användaren skrivit eller tomt om de trycker på något fel
                post = Console.ReadLine() ?? "";
                //Om post är tom visas ett felmeddelande
                if (string.IsNullOrEmpty(post))
                    Console.WriteLine("Du måste skriva ett inlägg");
                    //Så länge strängen är tom fortsätter loopen
            } while (string.IsNullOrEmpty(post));

            //Inlägget läggs till i listan och ett meddelande skrivs ut till användaren
            book.AddEntry(author, post);
            Console.WriteLine("\nEtt nytt inlägg har skapats, tryck på valfri tangent för att gå tillbaka till menyn");
            Console.ReadKey();

        }

        //Skapas för att kunna radera inlägg från gästboken
        static void DeleteEntry(Guestbook book)
        {
            //Rensar konsollen
            Console.Clear();
            Console.CursorVisible = true;

            //Hämtar alla sparade inlägg och sparar dem i entries
            var entries = book.GetEntries();
            //Om det inte finns några inlägg i listan visas ett felmeddelande
            if (entries.Count == 0)
            {
                Console.WriteLine("Det finns inga inlägg att ta bort, tryck på valfri tangent för att gå tillbaka till menyn");
                Console.ReadKey();
                return;
            }

            //Om det finns inlägg skrivs dessa ut så användaren kan se vilket index de vill ta bort
            Console.WriteLine("Ange index att ta bort: ");
            for (int i = 0; i < entries.Count; i++)
            {
                //Inlägg skrivs ut
                Console.WriteLine($"[{i}] {entries[i].Author}: {entries[i].Post}");
            }

            //Användaren får skriva in ett index som ska raderas
            Console.Write("Index: ");
            //input blir det användaren skrev in
            string? input = Console.ReadLine();

            //Input ska göras om till ett heltal, om lyckas sparas det i index annars skrivs ett felmeddelande
            if (int.TryParse(input, out int index))
            {
                //Inlägget tas bort med book.DeleteEntry med det inmatade indexet och meddelande skrivs ut som bekräftelse
                try
                {
                    book.DeleteEntry(index);
                    Console.WriteLine("Inlägget har raderats");
                }
                //Om index är fel eller inte finns skrivs ett felmeddelande ut
                catch (IndexOutOfRangeException)
                {
                    Console.WriteLine("Ogiltigt index!");
                }
            }
            //Om index inte är ett heltal skrivs ett felmeddelande
            else
            {
                Console.WriteLine("Ogiltig inmatning!");
            }

            //Meddelande skrivs ut till användaren som kan gå tillbaka till menyn
            Console.WriteLine("Tryck på valfri tangent för att gå tillbaka till menyn");
            Console.ReadKey();
        }
    }
}

