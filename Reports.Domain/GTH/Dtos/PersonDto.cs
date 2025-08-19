namespace Reports.Domain.GTH.Dtos
{
    public class PersonDto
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
        public string CivilStatus     {get;set;}
        public DateTime BirthDate       {get;set;}
        public string Address         { get; set; }
    }
}
