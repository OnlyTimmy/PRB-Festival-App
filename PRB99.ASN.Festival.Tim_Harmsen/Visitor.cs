namespace PRB99.ASN.Festival.Tim_Harmsen;

public class Visitor : IIdentifiable
{
    private int _age;

    public int Age
    {
        get { return _age; }
       private set { _age = value; }
    }
    
    public string ID { get; set; }
    public string Name { get; set; }
    public int Cost { get; set; }
    public int Income { get; set; }

    
    private Infrastructure? _currentLocation;

    public Infrastructure? CurrentLocation
    {
        get { return _currentLocation; }
        private set { _currentLocation = value; }
    }
    
    public void EnterInfrastructure(Infrastructure infrastructure)
    {
        CurrentLocation = infrastructure;
    }

    public void LeaveInfrastructure()
    {
        CurrentLocation = null;
    }
    
    public Visitor(string id, string name, int age, int  costs, int income)
    {
        ID = id;
        Name = name;
        Age = age;
        Cost = costs;
        Income = income;
    }

    // MTR – Overriding
    public override string ToString()
    {
        string location = CurrentLocation == null
            ? "Onbekend"
            : CurrentLocation.Name;
        return $"{ID} | {Name} | Leeftijd: {Age} | Locatie: {location}";
    }

   
}