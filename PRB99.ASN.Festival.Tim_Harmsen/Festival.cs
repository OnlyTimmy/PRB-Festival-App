using System.Diagnostics.Metrics;

namespace PRB99.ASN.Festival.Tim_Harmsen;

public class Festival: IProfitable
{
    private string _name;

    public string Name
    {
        get { return _name; }
        private set { _name = value; }
    }

    private DateTime _start;

    public DateTime Start
    {
        get { return _start; }
        private set { _start = value; }
    }

    private DateTime _end;

    public DateTime End
    {
        get { return _end; }
        private set { _end = value; }
    }
    
    public int Cost { get; set; }
    public int Income { get; set; }
    
    // MTR – Polymorphism
    private List<IIdentifiable> _festivalEntities = new();

    public List<IIdentifiable> FestivalEntities
    {
        get { return _festivalEntities; }
        private set { _festivalEntities = value; }
    }
    
    // MTR – List<> of Dictionary<> of Stack<> of Queue<>
    private Dictionary<string, IIdentifiable> _entitiesById = new();

    public Festival(string name, DateTime start, DateTime end)
    {
        Name = name;
        Start = start;
        End = end;
    }

    public void RegisterFestivalEntity(IIdentifiable entity)
    {
        if (CodeExists(entity.ID))
            throw new InvalidOperationException($"Code '{entity.ID}' bestaat reeds.");
        FestivalEntities.Add(entity);
        _entitiesById[entity.ID] = entity;
    }

    public bool CodeExists(string id)
    {
        return _entitiesById.ContainsKey(id);
    }
    

    public IIdentifiable? GetFestivalEntity(string id)
    {
        _entitiesById.TryGetValue(id, out var entity);
        return entity;    
    }

    public string Scan(string infra, string visitor, bool enter)
    {
        var infraEntity = GetFestivalEntity(infra);
        if (infraEntity is not Infrastructure infrastructure)
            return "Infrastructuur bestaat niet.";
        
        var visitorEntity = GetFestivalEntity(visitor);
        if (visitorEntity is not Visitor currentVisitor)
            return "Bezoeker bestaat niet.";
        if (enter)
        {
            if (currentVisitor.CurrentLocation != null)
                return "Scan mislukt, bezoeker is al (elders) aangemeld.";

            if (!infrastructure.Enter(currentVisitor))
                return "Scan mislukt, locatie volzet.";

            return $"{currentVisitor.Name} heeft {infrastructure.Name} zone betreden";
        }
        else
        {
            if (currentVisitor.CurrentLocation == null ||
                currentVisitor.CurrentLocation.ID != infrastructure.ID)
                return "Scan mislukt, bezoeker is hier niet aangemeld.";

            infrastructure.Leave(currentVisitor);
            return $"{currentVisitor.Name} heeft {infrastructure.Name} zone verlaten";
        }
    }
    
    public int GetCost(Festival festival)
    {
        int totalCost = 0;
        foreach (var entity in festival.FestivalEntities)
        {
            totalCost += entity.Cost;
        }
        return totalCost;
    }
    public int GetIncome(Festival festival)
    {
        int totalIncome = 0;
        foreach (var entity in festival.FestivalEntities)
        {
            totalIncome += entity.Income;
        }
        return totalIncome;
    }

}