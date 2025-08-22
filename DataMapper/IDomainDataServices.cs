using DomainModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataMapper
{
    public interface IDomainDataServices : IDataServices<Domain>
    {
        Domain GetDomainByName(string name);
    }
}
