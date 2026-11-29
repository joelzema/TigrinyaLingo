namespace TigrinyaLingo.Models;

public record StoryPrompt(int QuestionId, string Meaning, string Context);
public record TenseStory(string Slug, string Title, StoryPrompt[] Prompts)
{
    public bool IsAvailable(IReadOnlyList<TenseGroupViewModel> groups) =>
        Prompts.All(prompt => groups.Any(group => group.Issues.Count == 0 && group.Words.Any(word =>
            word.Id == prompt.QuestionId && string.Equals(word.Meaning.Trim(), prompt.Meaning, StringComparison.OrdinalIgnoreCase))));

    public static readonly TenseStory[] All = [
        new("middag", "Middag hos dig", [
            new(4014, "Jag köpte bröd", "En vän ser påsen från bageriet. Berätta vad du gjorde på vägen hem."),
            new(4007, "Jag lagar mat just nu", "Din vän vill ringa upp. Du står vid spisen och rör i grytan. Berätta vad du gör."),
            new(2003, "Jag ska äta", "Maten är färdig och din vän undrar vad du tänker göra när ni har lagt på.")]),
        new("bussresa", "På väg till språkcaféet", [
            new(5008, "Jag stängde en dörr", "Du har lämnat lägenheten. Din vän frågar vad du gjorde med dörren innan ni gick."),
            new(5010, "Jag väntar just nu", "Bussen är sen. Din vän ringer från caféet och undrar vad du gör vid hållplatsen."),
            new(4018, "Jag ska tala tigrinja", "Bussen kommer. Berätta på tigrinja vilket språk du planerar att tala när du kommer fram.")]),
        new("rast", "En paus på jobbet", [
            new(4005, "Jag arbetade", "Din rast har precis börjat. Berätta vad du gjorde före pausen."),
            new(4001, "Jag dricker vatten just nu", "En kollega ser din vattenflaska. Berätta vad du gör just nu."),
            new(4012, "Jag ska läsa en bok", "Du har en roman med dig och en kvart kvar på rasten. Berätta vad du tänker göra.")])
    ];
}

