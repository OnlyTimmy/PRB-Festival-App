namespace PRB99.ASN.Festival.Tim_Harmsen;

public class Camping : Infrastructure
{
    public Camping(string id, string name, string location, int capacity) : base(id, name, location, capacity) {}    
    
    // MTR – Overriding
    public override string ToString()
    {
        return base.ToString() + $" | Type: Camping";
    }

}