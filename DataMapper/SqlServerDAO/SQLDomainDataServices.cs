using DomainModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataMapper.SqlServerDAO
{
    public class SQLDomainDataServices : DataServices<Domain>, IDomainDataServices
    {
        private readonly LibraryContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="SQLDomainDataServices"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <exception cref="System.ArgumentNullException">context</exception>
        public SQLDomainDataServices(LibraryContext context) : base(context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public Domain GetDomainByName(string name)
        {
            return _context.Domains.Where(d => d.Name == name).FirstOrDefault();
        }
    }
}
