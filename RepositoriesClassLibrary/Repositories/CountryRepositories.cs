using MyAppData.Context;
using MyAppData.Entities;
using RepositoriesClassLibrary.RepositoriesInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoriesClassLibrary.Repositories
{
    public class CountryRepositories: ICountryRepositories
    {
        private readonly AppDbContext _context;
        public CountryRepositories(AppDbContext context)
        {
            _context = context;
        }
        public void Add(Country country)
        {
            _context.Countries.Add(country);
        }
        public void Update(Country country)
        {
            _context.Countries.Update(country);
        }
        public void Delete(Country country)
        {
            _context.Countries.Remove(country);
        }
        public List<Country> GetAllCountries()
        {
            return _context.Countries.ToList();
        }
        public Country? GetCountriesByIds(int? Id)
        {
            return _context.Countries.Where(x => x.CountryId == Id).FirstOrDefault();
        }
    }
}
