using DataMapper;
using DomainModel;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.ServiceImplementation
{
    public class DomainSubdomainServiceImplementation : IDomainSubdomainService
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(DomainSubdomainServiceImplementation));
        public bool AddDomainSubdomain(DomainSubdomain domainSubdomain)
        {
            bool entityWasAdded = DAOFactoryMethod.CurrentDAOFactory.DomainSubdomainDataServices.Add(domainSubdomain);
            if (entityWasAdded)
            {
                log.Info($"The entity domainSubdomain was added successfully!");
            }
            return entityWasAdded;
        }

        public IEnumerable<DomainSubdomain> GetAllDomainSubdomains()
        {
            throw new NotImplementedException();
        }

        public DomainSubdomain GetDomainSubdomainById(int id)
        {
            throw new NotImplementedException();
        }

        public bool RemoveDomainSubdomain(DomainSubdomain domainSubdomain)
        {
            throw new NotImplementedException();
        }

        public bool UpdateDomainSubdomain(DomainSubdomain domainSubdomain)
        {
            throw new NotImplementedException();
        }
    }
}
