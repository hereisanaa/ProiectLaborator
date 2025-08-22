using DataMapper.SqlServerDAO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataMapper
{
    public static class DAOFactoryMethod
    {
        private static IDAOFactory _currentDAOFactory;

        /// <summary>
        /// Initializes the <see cref="DAOFactoryMethod"/> class.
        /// </summary>
        static DAOFactoryMethod()
        {
            InitializeDAOFactory();
        }

        /// <summary>
        /// Initializes the DAO factory.
        /// </summary>
        private static void InitializeDAOFactory()
        {
            string currentDataProvider = ConfigurationManager.AppSettings["dataProvider"];

            if (String.IsNullOrWhiteSpace(currentDataProvider))
            {
                _currentDAOFactory = null;
            }
            else
            {
                switch (currentDataProvider.ToLower().Trim())
                {
                    case "sqlserver":
                        _currentDAOFactory = new SQLServerDAOFactory(new LibraryContext());
                        break;
                    case "oracle":
                        _currentDAOFactory = null;//de fapt ar trebui un new OracleDaoFactory, dar care nu e inca scris
                        return;
                    default:
                        _currentDAOFactory = new SQLServerDAOFactory(new LibraryContext());
                        break;
                }
            }
        }

        /// <summary>
        /// Gets or sets the current DAO factory.
        /// </summary>
        /// <value>
        /// The current DAO factory.
        /// </value>
        public static IDAOFactory CurrentDAOFactory
        {
            get
            {
                if (_currentDAOFactory == null)
                {
                    InitializeDAOFactory();
                }
                return _currentDAOFactory;
            }
            set { _currentDAOFactory = value; }
        }
    }
}
