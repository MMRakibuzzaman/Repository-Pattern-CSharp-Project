using _1291263_Repository_C__Project.Models;
using _1291263_Repository_C__Project.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1291263_Repository_C__Project.Factories
{
    public class RepoFactory : IRepoFactory
    {
        public IRepo<T> CreateRepo<T>() where T : BaseEntry
        {
            return new GenericRepo<T>();
        }
    }
}
