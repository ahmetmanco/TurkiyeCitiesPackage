using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TurkiyeCitiesPackage;

public class City
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string PlateCode => Id.ToString("D2"); // "01", "34", "81" gibi
    public List<District> Districts { get; set; }
}
