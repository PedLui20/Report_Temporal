using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reports.Infrastructure.Helpers
{
    public class DBStringsConn
    {
        public string Hub { get; set; }
        public string Portal { get; set; }   
        public string Restaurant { get; set; }
        public string Crm { get; set; }
        public DBStringsConn(IConfiguration config)
        {
            Hub = config.GetConnectionString("HubConnection");
            Portal = config.GetConnectionString("PortalConnection");
            Restaurant = config.GetConnectionString("restaurantConnection");
            Crm = config.GetConnectionString("CrmConnection");
        }
    }
}
