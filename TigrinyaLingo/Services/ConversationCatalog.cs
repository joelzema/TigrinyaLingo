using Domain.Entities;

namespace TigrinyaLingo.Services;

// Svenskt samtalsstöd. Tigrinjasvaren hämtas alltid från de aktuella fraserna i databasen.
// Om en svensk betydelse byts måste scenen granskas innan den kan användas igen.
internal record ConversationTurnDefinition(string Meaning, string Situation, string PartnerLine, PhraseAudience Audience = PhraseAudience.Automatic);
internal record ConversationDefinition(string Id, string Title, string Description, int LessonId, List<ConversationTurnDefinition> Turns);
internal static class ConversationCatalog
{
    public static readonly IReadOnlyList<ConversationDefinition> Scenes = new List<ConversationDefinition> {
        new("first-meeting", "Ett första möte", "Hälsa, välkomna en vän, tacka och säg hej då.", 1, new() {
            new("Hej", "Du möter en vän på stan. Hälsa tillbaka.", "Hej! Vad roligt att se dig."),
            new("Välkommen", "Ni kommer hem till dig. Välkomna din vän.", "Tack för att jag får komma på besök."),
            new("Tack", "Din vän ger dig en liten present. Visa din uppskattning.", "Den här är till dig!"),
            new("Hej då", "Besöket är slut. Säg hej då till din vän.", "Nu behöver jag gå. Vi ses!")
        }),
        new("ask-for-help", "När du behöver hjälp", "Berätta om du förstår, be om ursäkt och säg när du inte vet.", 3, new() {
            new("Förlåt", "Du behöver avbryta personen artigt innan du ställer din fråga.", "Jag är på väg till busshållplatsen."),
            new("Jag förstår inte", "Personen förklarar snabbt. Berätta att du inte förstår.", "Ta andra gatan, sedan höger efter korsningen och fortsätt förbi hållplatsen …"),
            new("Jag förstår", "Personen förklarar igen, lugnare. Nu hänger du med.", "Vi tar det en gång till: gå rakt fram. Hållplatsen ligger på höger sida."),
            new("Jag vet inte", "Personen ställer en fråga som du inte kan svaret på. Svara ärligt.", "Vet du vilket nummer bussen har?")
        }),
        new("at-the-table", "Middag hos en vän", "Berätta vad du behöver och vad du tycker om maten.", 3001, new() {
            new("Jag är hungrig", "Du har inte ätit sedan frukost. Berätta hur du känner dig.", "Ska vi sätta oss och äta?"),
            new("Jag är törstig", "Du skulle gärna dricka något till maten.", "Vill du ha vatten också?"),
            new("Det är gott", "Du har smakat på grytan och vill ge en komplimang.", "Vad tycker du om maten?"),
            new("Jag är mätt", "Du har ätit färdigt. Förklara varför du avstår.", "Vill du ha lite till?")
        }),
        new("market-visit", "Handla på marknaden", "Fråga efter vägen och välj bland varorna.", 3002, new() {
            new("Var ligger marknaden?", "Du vill handla men behöver hitta dit först.", "Vad letar du efter?"),
            new("Jag vill ha den här", "Vid ståndet pekar du på varan du vill köpa.", "Vilken vill du ha?"),
            new("Det är dyrt", "Priset är högre än du tänkt dig. Kommentera det.", "Den stora kostar dubbelt så mycket."),
            new("Jag vill inte ha den", "Försäljaren visar en annan vara som du vill tacka nej till.", "Vill du köpa den här också?")
        }),
        new("directions", "Vägen till busshållplatsen", "Turas om att fråga om avståndet och visa vägen.", 3003, new() {
            new("Är det långt?", "Du funderar på om ni hinner gå dit före nästa avgång. Fråga om avståndet.", "Vi kan gå till hållplatsen tillsammans."),
            new("Rakt fram", "Du öppnar kartan. Pilen följer samma gata förbi torget.", "Vart ska vi när vi kommer till torget?"),
            new("Till vänster", "Bageriet ligger på er vänstra sida. På kartan ser du att ni ska in på den lilla gatan precis före bageriet.", "Här delar sig vägen. Åt vilket håll ska vi svänga?"),
            new("Till höger", "Ni är framme. Du ser bussen på gatans högra sida.", "På vilken sida ligger hållplatsen?")
        }),
        new("plan-a-visit", "Bestäm en dag för besöket", "Red ut vilken dag ni menar och fråga sedan efter klockslaget.", 3004, new() {
            new("I går", "Det är tisdag. Du var där i måndags. Svara med ett tidsord.", "När var du senast hos din kusin?"),
            new("I dag", "Din kusin ringde i morse. Svara med den dag som samtalet ägde rum.", "Vilken dag ringde din kusin för att bjuda oss?"),
            new("I morgon", "Ni ska dit på onsdag och det är fortfarande tisdag.", "Vilken dag ska vi åka dit då?"),
            new("Vad är klockan?", "Nästa dag står ni redo att gå. Din mobil är urladdad. Fråga vad klockan är nu.", "Bussen till din kusin går klockan tre.")
        }),
        new("language-exchange", "Vilket språk pratar du?", "På ett språkcafé ställer du samma fråga till olika personer. Välj form efter vem du talar med.", 1001, new() {
            new("Pratar du tigrinja?", "Du möter en kvinna vid första bordet. Fråga om hon talar språket du övar på.", "Hej! Söker du någon att öva med?", PhraseAudience.Woman),
            new("Pratar du engelska?", "Du vill kunna förklara ett svårt ord. Fråga samma kvinna om hon talar engelska.", "Ibland behöver vi ett annat språk för att förklara.", PhraseAudience.Woman),
            new("Pratar du tigrinja?", "En man sätter sig bredvid er. Fråga honom om han talar tigrinja.", "Hej! Får jag vara med?", PhraseAudience.Man),
            new("Pratar du engelska?", "Vänd dig till mannen och fråga om också han talar engelska.", "Vilket annat språk brukar ni använda här?", PhraseAudience.Man)
        }),
        new("through-the-day", "Hälsningar under dagen", "Välj en hälsning som passar tiden på dagen. Du pratar med en man.", 5, new() {
            new("God morgon", "Det är morgon och du möter din vän. Hälsa på honom.", "God morgon! Redo för en ny dag?", PhraseAudience.Man),
            new("God eftermiddag", "Ni ses igen efter lunch. Välj en eftermiddagshälsning.", "Nu är lunchen slut. Hur går dagen?", PhraseAudience.Man),
            new("God kväll", "Det har blivit kväll när ni träffas. Hälsa på din vän.", "Vad trevligt att ses här i kväll.", PhraseAudience.Man),
            new("God natt", "Dagen är slut och din vän ska sova. Önska honom god natt.", "Nu går jag och lägger mig. Vi ses i morgon!")
        })
    };
}
