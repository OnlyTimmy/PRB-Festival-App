namespace PRB99.ASN.Festival.Tim_Harmsen;

public class Stage : Infrastructure // MTR – Inheritance
{
    private bool _hasFireWork;

    public bool HasFireWork
    {
        get { return _hasFireWork; }
        private set { _hasFireWork = value; }
    }
    
    private bool _hasLEDwall;

    public bool HasLEDwall
    {
        get { return _hasLEDwall; }
        private set { _hasLEDwall = value; }
    }

    private bool _isSilentStage;

    public bool IsSilentStage
    {
        get { return _isSilentStage; }
        private set { _isSilentStage = value; }
    }
    
    

    public Stage(string id, string name, string location, int capacity, int costs, int income, bool hasFireWork,
        bool hasLEDwall, bool isSilentStage) : base(id, name, location, capacity, costs, income)
    {
        HasFireWork = hasFireWork;
        HasLEDwall = hasLEDwall;
        IsSilentStage = isSilentStage;
    }

    // MTR – Overriding
    public override string ToString()
    {
        return base.ToString() + $" | Type: Podium | Vuurwerk: {(HasFireWork ? "Ja" : "Nee")} | LED: {(HasLEDwall ? "Ja" : "Nee")} | Stil: {(IsSilentStage ? "Ja" : "Nee")}";
    }

}