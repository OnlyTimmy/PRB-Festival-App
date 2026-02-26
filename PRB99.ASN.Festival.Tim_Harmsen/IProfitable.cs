namespace PRB99.ASN.Festival.Tim_Harmsen;

public interface IProfitable : IFinanceable
{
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