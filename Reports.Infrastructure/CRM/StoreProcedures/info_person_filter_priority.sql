CREATE PROCEDURE [CRM].[GetContactsByPriority]
    @typePriority INT 
AS
BEGIN
    SELECT 
        [id],
        [name]
    FROM 
        [db12716].[CRM].[Contact]
    WHERE 
        [typePriority] = @typePriority 
    ORDER BY 
        [name];  
END