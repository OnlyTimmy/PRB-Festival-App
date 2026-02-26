namespace PRB99.ASN.Festival.Tim_Harmsen;

public class PointOfSales
{
    private string _importFile;

    public PointOfSales(string importFile)
    {
        _importFile = importFile;
    }

    public List<Visitor> Import()
    {
        List<Visitor> visitors = new List<Visitor>();
        List<string> usedIds = new List<string>();
        string[] lines;


        try
        {
            lines = File.ReadAllLines(_importFile);
        }
        catch
        {
            throw new Exception("Fout bij importeren van bezoekers.");
        }
        
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            string[] parts = line.Split(",");
            if (parts.Length != 3)
                throw new FormatException($"Verkeerd formaat op lijn {i + 1}.");

            string id = parts[0].Trim();
            if (id.Length != 4 || !id.All(char.IsDigit))
                throw new FormatException($"Verkeerd formaat op lijn {i + 1}.");

            if (usedIds.Contains(id))
                    throw new InvalidOperationException($"Code '{id}' bestaat reeds. check lijn {i + 1}");

            usedIds.Add(id); //Id klopt en niet gevonden dan voeg je hem toe aan de lijst.

            string name = parts[1].Trim();
            if (!int.TryParse(parts[2].Trim(), out int age))
                throw new FormatException($"Verkeerd formaat op lijn {i + 1}.");

            visitors.Add(new Visitor(id, name, age,10,120));
        }

        return visitors;
    }

}