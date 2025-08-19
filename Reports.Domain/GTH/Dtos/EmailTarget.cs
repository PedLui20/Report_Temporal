namespace Reports.Domain.GTH.Dtos
{
    public class EmailTarget
    {
        public string Subject { get; set; }
        public string Body { get; set; }
        public List<string> ToList { get; set; }
    }
}
