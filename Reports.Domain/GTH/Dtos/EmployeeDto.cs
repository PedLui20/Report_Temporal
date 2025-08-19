using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reports.Domain.Dtos.GTH
{
    public class EmployeeDto
    {
        public int PersonId   {get;set;}
        public string FullName        {get;set;}
        public string Name            {get;set;}
        public string LastNameFather  {get;set;}
        public string LastNameMother  {get;set;}
        public string IdentityCard    {get;set;}
        public string Gender          {get;set;}
        public string Email           {get;set;}
        public string Phone           {get;set;}        
        public DateTime BirthDate       {get;set;}
        public int Age { get; set; }
        public string Address         { get; set; }
        public string JobFunction { get; set; }
        public string JobProfile { get; set; }
        public string Department { get; set; }
    }
}
