namespace PRB99.ASN.Festival.Tim_Harmsen;

public class Booth : Infrastructure
{

    private EntertainmentTheme _theme;

    public EntertainmentTheme Theme
    {
        get { return _theme; }
        private set { _theme = value; }
    }

    private string _sponsor;

    public string Sponsor
    {
        get { return _sponsor; }
        private set { _sponsor = value; }
    }

    public Booth(string id, string name, string location, int capacity, int costs, int income, EntertainmentTheme theme,
        string sponsor) : base(id, name, location, capacity, costs, income)
    {
        Theme = theme;
        Sponsor = sponsor;
    }

    // MTR – Overriding
    public override string ToString()
    {
        return base.ToString() + $" | Type: Booth | Thema: {Theme} | Sponsor: {Sponsor}";
    }

}