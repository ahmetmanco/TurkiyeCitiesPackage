using Newtonsoft.Json;
using System.Reflection;

namespace TurkiyeCitiesPackage
{
    public class CityServices
    {
        private readonly List<City> _cityList;

        public CityServices()
        {
            var assembly = typeof(CityServices).Assembly;
            var resourceName = "TurkiyeCitiesPackage.Cities.json"; // Dosya yolunu belirtin

            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                {
                    throw new Exception($"Resource {resourceName} not found.");
                }

                using (StreamReader reader = new StreamReader(stream))
                {
                    var citiesJson = reader.ReadToEnd();
                    _cityList = JsonConvert.DeserializeObject<List<City>>(citiesJson);
                }
            }
        }

        public List<City> GetAllCities()
        {
            return _cityList;
        }

        public City GetCityById(int id)
        {
            return _cityList.FirstOrDefault(x => x.Id == id);
        }

        public List<District> GetDistrictsByCityId(int cityId)
        {
            var city = _cityList.FirstOrDefault(c => c.Id == cityId);

            if (city == null)
            {
                Console.WriteLine($"City with ID {cityId} not found.");
                return new List<District>(); // Null yerine boş liste döndür
            }

            if (city.Districts == null || !city.Districts.Any())
            {
                Console.WriteLine($"No districts found for city with ID {cityId}.");
            }

            return city.Districts ?? new List<District>();
        }
    }
}