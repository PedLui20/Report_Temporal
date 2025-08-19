
CREATE OR ALTER  PROCEDURE [dbo].[rpt_gth_employee]
    @filter                     VARCHAR(50),
    @bornDateFrom               DATE,
    @bornDateTo                 DATE,
    @includeAllPersons		    BIT = 0
AS
BEGIN   

    if @bornDateFrom IS NULL
        SET @bornDateFrom = '1900-01-01'
    IF @bornDateTo IS NULL
        SET @bornDateTo= GETDATE()

    SELECT 
        PersonId        =       p.id, 
        FullName        =       p.lastNameFather+' '+p.lastNameMother+' '+p.name,
        [Name]          =       p.name, 
        LastNameFather  =       p.lastNameFather, 
        LastNameMother  =       p.lastNameMother, 
        IdentityCard    =       p.IdentifyCard, 
        Gender          =       g.name, 
        Email           =       p.email, 
        Phone           =       p.phone,         
        BirthDate       =       p.birthDate,
        Age             =       DATEDIFF(YEAR, birthDate, GETDATE()),
        [Address]       =       p.address,
        JobFunction     =       dp.JobFunction,
        JobProfile      =       dp.jobProfile,
        Department      =       d.acronym+' - '+d.name   
    
    FROM [GTH].[Person] p
    INNER JOIN [GTH].[Gender] g on g.id = p.genderId
    LEFT JOIN [GTH].[Employee] e ON e.personId = p.id    
    LEFT JOIN [GTH].[DepartmentPosition] dp ON dp.id = e.departmentPositionId
    LEFT JOIN [GTH].[Department] d ON d.id = dp.departmentId    
    WHERE ((@includeAllPersons = 0 AND e.id is not null) OR (@includeAllPersons = 1))
    AND (p.lastNameFather+' '+p.lastNameMother+' '+p.name) like  '%'+@filter+'%'
    AND p.birthDate BETWEEN @bornDateFrom AND @bornDateTo
    ORDER BY department
   
END