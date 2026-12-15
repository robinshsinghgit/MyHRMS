using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitOfWorkClassLibrary.UnitOfWorkInterface
{
    public interface IUnitOfWork
    {
        int Complete();

        void BeginTransaction();

        void Commit();

        void Rollback();
    }
}
