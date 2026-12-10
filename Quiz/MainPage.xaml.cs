namespace Quiz;

public partial class MainPage : ContentPage
{
     List<Pytanie> pytania = new()
    {
        new Pytanie("zad1.jpg", "Które to schronisko?",
            new[] { "Na Rysiance.", "Na Wielkiej Raczy.", "Na Wielkiej Rycerzowej." }, 1),
        new Pytanie("zad3.jpg", "W oddali są widoczne",
            new[] { "Himalaje.", "Alpy.", "Tatry." }, 2),
        new Pytanie("zad2.jpg", "Zwierzę na zdjęciu to",
            new[] { "owczarek.", "wilk.", "kozica." }, 0),
        new Pytanie("zad3.jpg", "Wybierz liczbe",
            new[] { "1.", "2.", "3." }, 0)
    };

    private RadioButton[] polaOdpowiedzi;
    private int numerPytania = 0;
    private int punkty = 0;

    public MainPage()
    {
        InitializeComponent();
        polaOdpowiedzi = new[] { Odpowiedz1, Odpowiedz2, Odpowiedz3 };
        PokazPytanie();
    }

    private void PokazPytanie()
    {
        Pytanie pytanie = pytania[numerPytania];

        Obraz.Source = pytanie.Obraz;
        TrescPytania.Text = pytanie.Tresc;

        for (int i = 0; i < polaOdpowiedzi.Length; i++)
        {
            polaOdpowiedzi[i].Content = pytanie.Odpowiedzi[i];
            polaOdpowiedzi[i].IsChecked = false;
        }
    }

    private void DalejClicked(object sender, EventArgs e)
    {
        if (polaOdpowiedzi[pytania[numerPytania].Poprawna].IsChecked) punkty++;
        LabelPunkty.Text = $"Punkty: {punkty}";

        numerPytania = (numerPytania + 1) % pytania.Count;
        PokazPytanie();
    }
}