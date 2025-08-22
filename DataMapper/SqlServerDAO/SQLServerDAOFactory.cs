using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataMapper.SqlServerDAO
{
    internal class SQLServerDAOFactory : IDAOFactory
    {
        private readonly LibraryContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="SQLServerDAOFactory"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <exception cref="System.ArgumentNullException">context</exception>
        public SQLServerDAOFactory(LibraryContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Gets the domain data services.
        /// </summary>
        /// <value>
        /// The domain data services.
        /// </value>
        public IDomainDataServices DomainDataServices
        {
            get { return new SQLDomainDataServices(_context); }
        }

        public IDomainSubdomainDataServices DomainSubdomainDataServices
        {
            get { return new SQLDomainSubdomainDataServices(_context); }
        }
    }
}
