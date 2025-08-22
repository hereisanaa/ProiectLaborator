using DataMapper;
using DataMapper.SqlServerDAO;
using DomainModel;
using log4net;
using System;
using System.Collections.Generic;


namespace ServiceLayer.ServiceImplementation
{
    public class DomainServiceImplementation : IDomainService
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(DomainServiceImplementation));
        public bool AddDomain(Domain domain)
        {
            bool entityWasAdded = DAOFactoryMethod.CurrentDAOFactory.DomainDataServices.Add(domain);
            if (entityWasAdded)
            {
                log.Info($"The entity {domain.Name} was added successfully!");
            }
            return entityWasAdded;
        }

        public IEnumerable<Domain> GetAllDomains()
        {
            return DAOFactoryMethod.CurrentDAOFactory.DomainDataServices.GetAll();
        }

        public Domain GetDomainById(int id)
        {
            Domain domain = DAOFactoryMethod.CurrentDAOFactory.DomainDataServices.Get(id);
            if (domain == null)
            {
                log.Info($"The domain with id {id} was not found!");
            }
            return DAOFactoryMethod.CurrentDAOFactory.DomainDataServices.Get(id);
        }

        public Domain GetDomainByName(string name)
        {
            Domain domain = DAOFactoryMethod.CurrentDAOFactory.DomainDataServices.GetDomainByName(name);
            if (domain == null)
            {
                log.Info($"The domain with name {name} was not found!");
            }
            return domain;
        }

        public bool RemoveDomain(Domain domain)
        {
            bool entityWasRemoved = DAOFactoryMethod.CurrentDAOFactory.DomainDataServices.Remove(domain);
            if (entityWasRemoved)
            {
                log.Info($"The entity {domain.Name} with id {domain.Id} was removed successfully!");
            }
            return entityWasRemoved;
        }

        public bool UpdateDomain(Domain domain)
        {
            bool entityWasEdited = DAOFactoryMethod.CurrentDAOFactory.DomainDataServices.Update(domain);
            if (entityWasEdited)
            {
                log.Info($"The entity {domain.Name} with id {domain.Id} was edited successfully!");
            }
            return entityWasEdited;
        }
    }
}
