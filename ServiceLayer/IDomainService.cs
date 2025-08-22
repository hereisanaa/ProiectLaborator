using DomainModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer
{
    public interface IDomainService
    {
        IEnumerable<Domain> GetAllDomains();
        bool AddDomain(Domain domain);
        bool UpdateDomain(Domain domain);
        bool RemoveDomain(Domain domain);
        Domain GetDomainById(int id);
        Domain GetDomainByName(string name);
    }
}
