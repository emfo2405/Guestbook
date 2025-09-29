//Fil för att skapa klassen för varje inlägg i gästboken
namespace guestbook
{
    //Klassnamn och gör den public så att man kan komma åt den från andra filer
    public class GuestbookPost

    //I varje inlägg ska ägare och text för inlägget synas
    //get och set för att kunna skriva eller läsa ett meddelande
    {
        public string? Author
        {
            get; set;
        }
        public string? Post
        {
            get; set;
        }

    }
}
