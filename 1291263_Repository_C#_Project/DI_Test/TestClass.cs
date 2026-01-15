using _1291263_Repository_C__Project.Factories;
using _1291263_Repository_C__Project.Models;
using _1291263_Repository_C__Project.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1291263_Repository_C__Project.DI_Test
{
    public class TestClass
    {
        IRepoFactory factory;
        public TestClass(IRepoFactory factory)
        {
            this.factory = factory;
        }

        public void Run()
        {
            IRepo<Teams> repoT = factory.CreateRepo<Teams>();
            repoT.AddRange(new Teams[]
            {
                new Teams{Id=1,Name="Bangladesh"},
                new Teams{Id=2,Name="Pakistan"},
                new Teams{Id=3,Name="India"},
            });

            Console.WriteLine("===============Teams===============");
            //Get All
            Console.WriteLine("==============GetAll===============");
            Console.WriteLine();
            repoT.GetAll().ToList()
                          .ForEach(t => Console.WriteLine($"Id : {t.Id}, Name: {t.Name}"));
            Console.WriteLine();

            Console.WriteLine("==============Get===============");
            var tm = repoT.Get(1);
            Console.WriteLine($"Id : {tm.Id}, Name: {tm.Name}");
            Console.WriteLine();

            Console.WriteLine("==============Players===============");
            IRepo<Players> repoP = factory.CreateRepo<Players>();
            repoP.AddRange(new Players[]
            {
                new Players{Id=1,   Name="Mehidy Hasan Miraz",  Run=1003,  Wickets=97, TeamID=1},
                new Players{Id=2,   Name="Shaheen Shah Afridi",       Run=272,  Wickets=131, TeamID=2},
                new Players{Id=3,   Name="Shubman Gill",  Run=2752,  Wickets=0, TeamID=3},
            });

            //Get All
            Console.WriteLine("==============GetAll===============");
            repoP.GetAll().ToList()
                 .ForEach(p => Console.WriteLine($"Id : {p.Id}, Name : {p.Name}, Run : {p.Run}, Wickets : {p.Wickets}, TeamID : {p.TeamID}"));
            Console.WriteLine();
            //Get
            Console.WriteLine("==============Get===============");
            var pr = repoP.Get(3);
            Console.WriteLine($"Id : {pr.Id}, Name : {pr.Name}, Run : {pr.Run}, Wickets : {pr.Wickets}, TeamID : {pr.TeamID}");
            Console.WriteLine();

            //Update
            Console.WriteLine("==============Update===============");
            pr.Run = 2818;
            repoP.Update(pr);
            Console.WriteLine($"Id : {pr.Id}, Name : {pr.Name}, Run : {pr.Run}(new!), Wickets : {pr.Wickets}, TeamID : {pr.TeamID}");
            Console.WriteLine();

            //Delete
            Console.WriteLine("==============Delete===============");
            repoP.Delete(3);
            repoP.GetAll().ToList()
                 .ForEach(p => Console.WriteLine($"Id : {p.Id}, Name : {p.Name}, Run : {p.Run}, Wickets : {p.Wickets}, TeamID : {p.TeamID}"));
        }
    }
}
