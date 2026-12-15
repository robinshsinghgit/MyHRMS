using MyAppData.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoriesClassLibrary.RepositoriesInterface
{
    public interface ICountryRepositories
    {
        void Add(Country Depart);
        void Update(Country Depart);
        void Delete(Country Depart);
        List<Country> GetAllCountries();
        Country? GetCountriesByIds(int? Id);
    }
}
