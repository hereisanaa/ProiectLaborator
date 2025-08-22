using DomainModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer
{
    public interface IDomainSubdomainService
    {
        IEnumerable<DomainSubdomain> GetAllDomainSubdomains();
        bool AddDomainSubdomain(DomainSubdomain domainSubdomain);
        bool UpdateDomainSubdomain(DomainSubdomain domainSubdomain);
        bool RemoveDomainSubdomain(DomainSubdomain domainSubdomain);
        DomainSubdomain GetDomainSubdomainById(int id);
    }
}
