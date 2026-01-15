using _1291263_Repository_C__Project.DI_Test;
using _1291263_Repository_C__Project.Factories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1291263_Repository_C__Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IRepoFactory repoFactory = new RepoFactory();
            TestClass test = new TestClass(repoFactory);
            test.Run();
            Console.ReadKey();
        }
    }
}
