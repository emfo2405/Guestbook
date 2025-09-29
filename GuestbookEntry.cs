//En fil för att hantera alla inlägg 
//Använd System.Text.Json för att kunna bearbeta data i JSON-format
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

//Använder namespacet guestbook i alla filer
namespace guestbook
{
    //Skapa en klass för GuestbookOptions
    public class Guestbook
    {
        //Skapar en lista för inlägg och en fil för inläggen att sparas i
        private string guestbookFile = @"guestbook.json";
        private List<GuestbookPost> entries = new List<GuestbookPost>();

        //Skapar en konstruktor
        public Guestbook()
        {
            //Om det finns en fil som heter guestbookFile läses innehållet, texten görs till en lista
            //Om något går fel skapas en tom lista
            if (File.Exists(guestbookFile))
            {
                string jsonString = File.ReadAllText(guestbookFile);
                entries = JsonSerializer.Deserialize<List<GuestbookPost>>(jsonString) ?? new List<GuestbookPost>();
            }
        }

        //AddEntry skapar ett nytt inlägg enligt GuestbookPost med argumenten author och post
        public GuestbookPost AddEntry(string author, string post)
        {
            var entry = new GuestbookPost { Author = author, Post = post };
            //Det nya inlägget sparas i listan coh sparas till filen
            entries.Add(entry);
            Save();
            //Inlägget returnernas
            return entry;
        }

        //Skapas för att kunna ta bort ett inlägg
        public int DeleteEntry(int index)
        {
            //Inlägg tas bort med ett specifikt index och filen sparas
            entries.RemoveAt(index);
            Save();
            //Index returnernas
            return index;
        }

        //Skapas för att hämta alla inlägg
        public List<GuestbookPost> GetEntries()
        {
            //returnerar alla inlägg
            return entries;
        }

        //Skapas för att kunna spara alla inlägg till filen
        private void Save()
        {
            //Entries görs om till JSON-format
            var jsonString = JsonSerializer.Serialize(entries);
            //JSON-texten sparas i filen guestbookFile
            File.WriteAllText(guestbookFile, jsonString);
        }
    }
}


