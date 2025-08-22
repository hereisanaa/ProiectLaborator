using DomainModel;
using System;
using ServiceLayer;
using ServiceLayer.ServiceImplementation;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace LibraryConsole
{
    internal class Program
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(Program));
        static void Main(string[] args)
        {
            log4net.Config.XmlConfigurator.Configure();
            log.Info("Application started");
            DomainServiceImplementation domainService = new DomainServiceImplementation();

            Domain domain = new Domain()
            {
                Name = "Stiinta",
            };
            addDomain(domain);

            domain = new Domain()
            {
                Name = "Informatica",
            };
            addDomain(domain);

            domain = new Domain()
            {
                Name = "Matematica",
            };
            addDomain(domain);

            domain = new Domain()
            {
                Name = "Algoritmi",
            };
            addDomain(domain);

            domain = new Domain()
            {
                Name = "Algoritmica grafurilor",
            };
            addDomain(domain);

            domain = new Domain()
            {
                Name = "Fizica",
            };
            addDomain(domain);

            domain = new Domain()
            {
                Name = "Chimie",
            };
            addDomain(domain);

            domain = new Domain()
            {
                Name = "Integrale",
            };
            addDomain(domain);

            DomainSubdomain subdomain = new DomainSubdomain()
            {
                DomainId = -1,
                SubdomainId = domainService.GetDomainByName("Stiinta").Id
            };
            addDomainSubdomain(subdomain);

            subdomain = new DomainSubdomain()
            {
                DomainId = domainService.GetDomainByName("Stiinta").Id,
                SubdomainId = domainService.GetDomainByName("Informatica").Id
            };
            addDomainSubdomain(subdomain);
            //domain = domainService.GetDomainByName("Stiinta");

            //Subdomains = new List<Subdomain> {
            //        new Subdomain(){ Name = "Algoritmi"},
            //        new Subdomain() {Name = "Programare"},
            //        new Subdomain() {Name = "Baze de date"}
            //    }

            //Domain domain3 = new Domain()
            //{
            //    Name = "Algoritmi",
            //};
            //Subdomains = new List<Subdomain> {
            //        new Subdomain(){ Name = "Algoritmica grafurilor"},
            //        new Subdomain() {Name = "Algoritmi cuantici"}
            //    }


            //addDomain(domain2);
            //addDomain(domain3);
            Console.WriteLine("After add:");
            listAllDomains();
            //updateDomain(domain);
            //Console.WriteLine("After update:");
            //listAllDomains();
            //removeDomain(domain);
            //Console.WriteLine("After remove:");
            //listAllDomains();
        }

        private static void removeDomain(Domain domain)
        {
            IDomainService serivce = new DomainServiceImplementation();
            //domain.Id = 19;
            serivce.RemoveDomain(domain);
        }

        private static void updateDomain(Domain domain)
        {
            IDomainService serivce = new DomainServiceImplementation();
            domain.Name = "Ceva nou";
            serivce.UpdateDomain(domain);
        }

        private static void listAllDomains()
        {
            IDomainService service = new DomainServiceImplementation();

            foreach (var item in service.GetAllDomains())
            {
                Console.WriteLine(item.Name);
            }
        }

        private static void addDomain(Domain domain)
        {
            IDomainService serivce = new DomainServiceImplementation();
            serivce.AddDomain(domain);
        }

        private static void addDomainSubdomain(DomainSubdomain domainSubdomain)
        {
            IDomainSubdomainService serivce = new DomainSubdomainServiceImplementation();
            serivce.AddDomainSubdomain(domainSubdomain);
        }
    }
}
