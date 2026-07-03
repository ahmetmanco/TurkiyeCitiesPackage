namespace TurkiyeCitiesPackage;

public class District
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CityId { get; set; }
    public List<Neighborhood> Neighborhoods { get; set; } = new();
}
