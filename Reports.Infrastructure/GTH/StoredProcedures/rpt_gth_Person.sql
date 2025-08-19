
CREATE OR ALTER  PROCEDURE [dbo].[rpt_gth_person]
    @filter                     VARCHAR(50),
    @bornDateFrom               DATE,
    @bornDateTo                 DATE
AS
BEGIN   

    SELECT 
        PersonId        =       p.id, 
        FullName        =       p.lastNameFather+' '+p.lastNameMother+' '+p.name,
        [Name]          =       p.name, 
        LastNameFather  =       p.lastNameFather, 
        lastNameMother  =       p.lastNameMother, 
        IdentityCard    =       p.IdentifyCard, 
        Gender          =       g.name, 
        Email           =       p.email, 
        Phone           =       p.phone, 
        CivilStatus     =       cs.name,
        BirthDate       =       p.birthDate,
        [Address]         =       p.address
    FROM [GTH].[Person] p 
    INNER JOIN [GTH].[Gender] g on g.id = p.genderId
    INNER JOIN [GTH].[CivilStatus] cs on cs.id = p.civilStatusId

    WHERE (p.lastNameFather+' '+p.lastNameMother+' '+p.name) like  '%'+@filter+'%'          
END