# Description
Bu Türkiye'nin illerinin ve ilçelerinin bulunduğu paket dosyasıdır.

#install 

Bu paketi Nuget Package Manager üzerinden "TurkiyeCitiesPackage" aratarak,MVC (UI) Katmanına indiriniz.

Paketi kullanmak için ilgili Controller'a ekleyiniz. 
Hangi ActionMetod içinde kullanacaksanız o metod içinde paketi kullanabilirsiniz.

Örnek kullanım =>

var cities = _cityServices.GetAllCities()
                .Select(city => new SelectListItem
                {
                    Value = city.Id.ToString(),
                    Text = city.Name
                }).ToList();

            ViewBag.cities = cities;

ilgili actionmetodun View .cshtml sayfasında düzenleyebilirsiniz.

Örnek kullanım =>

<div class="mb-3">
    <label class="form-label" for="basic-icon-default">İl</label>
    <div class="input-group input-group-merge">
        <span class="input-group-text"><i class="bx bx-water"></i></span>
        <td>
            <selectaspfor="CityId"class="formselect"aspitems="ViewBag.cities">
                <option value="">İl Seçiniz</option>
            </select>
        </td>
    </div>
</div>


İyi çalışmalar
#contact

ahmetmanco07@gmail.com üzerinden benimle iletişime geçebilirsiniz.