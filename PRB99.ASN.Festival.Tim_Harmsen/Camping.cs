namespace PRB99.ASN.Festival.Tim_Harmsen;

public class Camping : Infrastructure
{
    public Camping(string id, string name, string location, int capacity, int costs, int income) : base(id, name,
        location, capacity, costs, income)
    {
    }

// MTR – Overriding
    public override string ToString()
    {
        return base.ToString() + $" | Type: Camping";
    }

}