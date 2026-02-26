namespace PRB99.ASN.Festival.Tim_Harmsen;

public class Infrastructure : IIdentifiable
{
    // MTR – Constant
    private const int MinCapacity = 1;
    private const int MaxCapacity = 9999;

    private string _location;

    public string Location
    {
        get { return _location; }
        private set { _location = value; }
    }

    private int _capacity;

    public int Capacity
    {
        get { return _capacity; }
        private set
        {
            if (value < MinCapacity) _capacity = MinCapacity;
            else if (value > MaxCapacity) _capacity = MaxCapacity;
            else _capacity = value;
        }
    }

    private List<Visitor> _currentVisitors;

    public List<Visitor> CurrentVisitors
    {
        get { return _currentVisitors; }
        private set { _currentVisitors = value; }
    }


    public int Count
    {
        get { return CurrentVisitors.Count; }
    }
    
    public string ID { get; set; }
    public string Name { get; set; }
    
    public int Cost { get; set; }
    public int Income { get; set; }

    public Infrastructure(string id, string name, string location, int capacity, int cost, int income)
    {
        ID = id;
        Name = name;
        Location = location;
        Capacity = capacity;
        Cost = cost;
        Income = income;
        
        CurrentVisitors = new List<Visitor>();
    }
    
    public bool Enter(Visitor visitor)
    {
        if (Count >= Capacity)
            return false;

        CurrentVisitors.Add(visitor);
        visitor.EnterInfrastructure(this);
        return true;
    }

    public bool Leave(Visitor visitor)
    {
        if (!CurrentVisitors.Remove(visitor))
            return false;

        visitor.LeaveInfrastructure();
        return true;
    }
    
    // MTR – Overriding
    public override string ToString()
    {
        return $"{ID} | {Name} | Locatie: {Location} | Capaciteit: {Capacity}";
    }



}