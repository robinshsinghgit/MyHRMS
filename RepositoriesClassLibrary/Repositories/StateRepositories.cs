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
    public class StateRepositories: IStateRepositories
    {
        private readonly AppDbContext _context;

        public StateRepositories(AppDbContext context)
        {
            _context = context;
        }

        //public int? Complete()
        //{
        //    return _context.SaveChanges();
        //}
        public void Add(State state)
        {
             _context.States.Add(state);
        }
        public void Update(State state)
        {
            _context.States.Update(state);
        }
        public void Delete(State state)
        {
            _context.States.Remove(state);
        }
        public List<State> GetAllState()
        {
            return _context.States.Where(x=>x.IsActive == true).ToList();
        }
        public State GetStateByIds(int? Id)
        {
            return _context.States.Where(x=>x.StateId==Id && x.IsActive == true).FirstOrDefault();
        }
        public State GetStateByCountryId(int? Id)
        {
            return _context.States.Where(x => x.StateId == Id && x.IsActive == true).FirstOrDefault();
        }
    }
}
