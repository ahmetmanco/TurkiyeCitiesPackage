namespace TurkiyeCitiesPackage;

public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PlateCode => Id.ToString("D2"); // "01", "34", "81" gibi
    public List<District> Districts { get; set; } = new();
}
