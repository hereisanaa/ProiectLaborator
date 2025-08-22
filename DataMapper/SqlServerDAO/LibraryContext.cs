using DomainModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataMapper.SqlServerDAO
{
    [ExcludeFromCodeCoverage]
    public class LibraryContext: DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryContext"/> class.
        /// </summary>
        public LibraryContext(): base("connectionString") { }

        public virtual DbSet<Domain> Domains { get; set; }
        public virtual DbSet<Book> Books { get; set; }
        public virtual DbSet<BookDomain> BookDomains { get; set; }
        public virtual DbSet<DomainSubdomain> DomainSubdomains { get; set; }
    }
}
