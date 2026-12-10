namespace Quiz;

public class Pytanie(string obraz, string tresc, string[] odpowiedzi, int poprawna)
{
    public string Obraz { get; } = obraz;
    public string Tresc { get; } = tresc;
    public string[] Odpowiedzi { get; } = odpowiedzi;
    public int Poprawna { get; } = poprawna;
}