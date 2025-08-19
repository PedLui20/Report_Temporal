namespace Reports.Domain.GTH.Dtos;

public class NaturalPersonDto
{
    public Guid Id { get; set; }
    public string Code { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime BirthDate { get; set; }

    public decimal FirstQuarterValue { get; set; }
    public decimal SecondQuarterValue { get; set; }
    public decimal ThirdQuarterValue { get; set; }

    //to do
}