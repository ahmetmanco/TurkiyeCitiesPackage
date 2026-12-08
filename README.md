# 🇹🇷 TurkiyeCitiesPackage

Türkiye'deki **81 il**, **976 ilçe** ve **31.000+ mahalle/köy** bilgilerini içeren kapsamlı bir .NET paketidir.

[![NuGet](https://img.shields.io/nuget/v/TurkiyeCitiesPackage.svg)](https://www.nuget.org/packages/TurkiyeCitiesPackage)
[![NuGet Downloads](https://img.shields.io/nuget/dt/TurkiyeCitiesPackage.svg)](https://www.nuget.org/packages/TurkiyeCitiesPackage)
[![.NET](https://img.shields.io/badge/.NET-10.0-blue.svg)](https://dotnet.microsoft.com/)

---

## 📦 Kurulum

### NuGet Package Manager
```powershell
Install-Package TurkiyeCitiesPackage
```

### .NET CLI
```bash
dotnet add package TurkiyeCitiesPackage
```

### PackageReference
```xml
<PackageReference Include="TurkiyeCitiesPackage" Version="2.0.0" />
```

---

## 🚀 Kullanım

### Başlangıç

```csharp
using TurkiyeCitiesPackage;

var cityServices = new CityServices();
```

### Tüm İlleri Getirme

```csharp
var cities = cityServices.GetAllCities();

foreach (var city in cities)
{
    Console.WriteLine($"{city.PlateCode} - {city.Name}");
}
// Çıktı: 01 - Adana, 02 - Adıyaman, ... 81 - Düzce
```

### İl Bilgisi Getirme

```csharp
// ID ile
var istanbul = cityServices.GetCityById(34);
Console.WriteLine(istanbul.Name); // İstanbul

// Plaka kodu ile
var ankara = cityServices.GetCityByPlateCode("06");
Console.WriteLine(ankara.Name); // Ankara

// İsim ile arama
var sonuclar = cityServices.SearchCityByName("ank");
// Ankara, Şanlıurfa gibi "ank" içeren iller
```

### İlçeleri Getirme

```csharp
// İstanbul'un ilçeleri (CityId: 34)
var ilceler = cityServices.GetDistrictsByCityId(34);

foreach (var ilce in ilceler)
{
    Console.WriteLine($"{ilce.Id} - {ilce.Name}");
}
// Çıktı: Adalar, Arnavutköy, Ataşehir, ...

// Belirli bir ilçeyi getirme
var besiktas = cityServices.GetDistrictById(34, 4); // cityId, districtId
Console.WriteLine(besiktas.Name); // Beşiktaş
```

### Mahalle / Köyleri Getirme

```csharp
// Beşiktaş'ın mahalleleri
var mahalleler = cityServices.GetNeighborhoodsByDistrictId(34, 4); // cityId, districtId

foreach (var mahalle in mahalleler)
{
    Console.WriteLine(mahalle.Name);
}
// Çıktı: Abbasağa Mah., Arnavutköy Mah., Bebek Mah., ...
```

### ASP.NET MVC Örnek Kullanım

#### Controller
```csharp
public class AddressController : Controller
{
    private readonly CityServices _cityServices = new CityServices();

    public IActionResult Index()
    {
        var cities = _cityServices.GetAllCities()
            .Select(city => new SelectListItem
            {
                Value = city.Id.ToString(),
                Text = city.Name
            }).ToList();

        ViewBag.Cities = cities;
        return View();
    }

    [HttpGet]
    public JsonResult GetDistricts(int cityId)
    {
        var districts = _cityServices.GetDistrictsByCityId(cityId)
            .Select(d => new { d.Id, d.Name });
        return Json(districts);
    }

    [HttpGet]
    public JsonResult GetNeighborhoods(int cityId, int districtId)
    {
        var neighborhoods = _cityServices.GetNeighborhoodsByDistrictId(cityId, districtId)
            .Select(n => new { n.Id, n.Name });
        return Json(neighborhoods);
    }
}
```

#### View (.cshtml)
```html
<div class="mb-3">
    <label class="form-label">İl</label>
    <select id="citySelect" class="form-select" asp-items="ViewBag.Cities">
        <option value="">İl Seçiniz</option>
    </select>
</div>

<div class="mb-3">
    <label class="form-label">İlçe</label>
    <select id="districtSelect" class="form-select">
        <option value="">Önce il seçiniz</option>
    </select>
</div>

<div class="mb-3">
    <label class="form-label">Mahalle / Köy</label>
    <select id="neighborhoodSelect" class="form-select">
        <option value="">Önce ilçe seçiniz</option>
    </select>
</div>

@section Scripts {
<script>
    $('#citySelect').change(function () {
        var cityId = $(this).val();
        $.getJSON('/Address/GetDistricts?cityId=' + cityId, function (data) {
            var select = $('#districtSelect');
            select.empty().append('<option value="">İlçe Seçiniz</option>');
            $.each(data, function (i, item) {
                select.append('<option value="' + item.id + '">' + item.name + '</option>');
            });
            $('#neighborhoodSelect').empty().append('<option value="">Önce ilçe seçiniz</option>');
        });
    });

    $('#districtSelect').change(function () {
        var cityId = $('#citySelect').val();
        var districtId = $(this).val();
        $.getJSON('/Address/GetNeighborhoods?cityId=' + cityId + '&districtId=' + districtId, function (data) {
            var select = $('#neighborhoodSelect');
            select.empty().append('<option value="">Mahalle Seçiniz</option>');
            $.each(data, function (i, item) {
                select.append('<option value="' + item.id + '">' + item.name + '</option>');
            });
        });
    });
</script>
}
```

---

## 📖 API Referansı

### CityServices

| Metod | Parametre | Dönüş Tipi | Açıklama |
|-------|-----------|-------------|----------|
| `GetAllCities()` | - | `List<City>` | Tüm illeri getirir |
| `GetCityById(int id)` | İl ID | `City?` | ID ile il getirir |
| `GetCityByPlateCode(string plateCode)` | Plaka kodu ("01", "34") | `City?` | Plaka kodu ile il getirir |
| `SearchCityByName(string name)` | Aranacak metin | `List<City>` | İsme göre il arar |
| `GetDistrictsByCityId(int cityId)` | İl ID | `List<District>` | İlin ilçelerini getirir |
| `GetDistrictById(int cityId, int districtId)` | İl ID, İlçe ID | `District?` | Belirli bir ilçeyi getirir |
| `GetNeighborhoodsByDistrictId(int cityId, int districtId)` | İl ID, İlçe ID | `List<Neighborhood>` | İlçenin mahallelerini getirir |

### Modeller

**City**
| Property | Tip | Açıklama |
|----------|-----|----------|
| `Id` | `int` | İl ID (1-81) |
| `Name` | `string` | İl adı |
| `PlateCode` | `string` | Plaka kodu ("01", "34", "81") |
| `Districts` | `List<District>` | İlçe listesi |

**District**
| Property | Tip | Açıklama |
|----------|-----|----------|
| `Id` | `int` | İlçe ID |
| `Name` | `string` | İlçe adı |
| `CityId` | `int` | Bağlı olduğu il ID |
| `Neighborhoods` | `List<Neighborhood>` | Mahalle/köy listesi |

**Neighborhood**
| Property | Tip | Açıklama |
|----------|-----|----------|
| `Id` | `int` | Mahalle ID |
| `Name` | `string` | Mahalle/köy adı |
| `DistrictId` | `int` | Bağlı olduğu ilçe ID |

---

## 📍 İlgili Paketler

- **[TurkiyeCitiesPackage.Geolocation](https://github.com/ahmetmanco/TurkiyeCitiesPackage.Geolocation):** `TurkiyeCitiesPackage` ile entegre çalışan çevrimdışı Türkiye il/ilçe konum doğrulama ve ASP.NET Core sürekli doğrulama kütüphanesi.

---

## 📊 İstatistikler

| Veri | Sayı |
|------|------|
| İl | 81 |
| İlçe | 976 |
| Mahalle / Köy | 31.000+ |

---

## 📋 Versiyon Geçmişi

| Versiyon | Tarih | Değişiklikler |
|----------|-------|---------------|
| **2.0.0** | 2026 | 🆕 Mahalle/köy verileri eklendi, .NET 10.0 desteği, PlateCode özelliği, yeni arama metodları |
| 1.0.3 | 2024 | İl ve ilçe verileri |

---

## 📧 İletişim

Sorularınız veya önerileriniz için: **emekliogretmen13@gmail.com**

## 📜 Lisans

Copyright 2024-2026 Ahmet Gündüz
