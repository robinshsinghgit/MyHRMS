using MyAppData.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoriesClassLibrary.RepositoriesInterface
{
    public interface IStateRepositories
    {
        //int? Complete();
        void Add(State state);
        void Update(State state);
        void Delete(State state);
        List<State> GetAllState();
        State GetStateByIds(int? Id);
        State GetStateByCountryId(int? Id);
    }
}
