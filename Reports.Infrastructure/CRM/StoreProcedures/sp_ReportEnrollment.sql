CREATE PROCEDURE [dbo].[sp_ReportEnrollment]
    @RecordOriginId INT,
    @EducationTypeId INT = NULL,
    @AcademicUnitId INT = NULL,
    @CareerId INT = NULL,
    @StartYear INT = NULL,
    @EndYear INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Determine year range
    DECLARE @MinYear INT, @MaxYear INT;

    SELECT @MinYear = ISNULL(@StartYear, MIN(YEAR(psp.CreatedAt))),
           @MaxYear = ISNULL(@EndYear, MAX(YEAR(psp.CreatedAt)))
    FROM SEC.PersonStudyPlan psp
    WHERE psp.PersonId IN (SELECT Id FROM GTH.Person WHERE RecordOriginId = @RecordOriginId)
      AND psp.Status = 1;

    -- If no data found, use current year
    IF @MinYear IS NULL SET @MinYear = YEAR(GETDATE());
    IF @MaxYear IS NULL SET @MaxYear = YEAR(GETDATE());

    -- Check if temp table exists and drop it if it does
    IF OBJECT_ID('tempdb..#YearRange') IS NOT NULL
        DROP TABLE #YearRange;

    -- Create temp table for all years in range
    CREATE TABLE #YearRange (Year INT);

    DECLARE @CurrentYear INT = @MinYear;
    WHILE @CurrentYear <= @MaxYear
    BEGIN
        INSERT INTO #YearRange VALUES (@CurrentYear);
        SET @CurrentYear = @CurrentYear + 1;
    END;

    -- Main query
    IF @CareerId IS NOT NULL
    BEGIN
        -- Case 4: Specific career
        WITH CareerEnrollments AS (
            SELECT 
                YEAR(psp.CreatedAt) AS Year,
                COUNT(psp.Id) AS Enrollments
            FROM SEC.PersonStudyPlan psp
            JOIN MGT.StudyPlan sp ON sp.Id = psp.StudyPlanId
            WHERE sp.CareerId = @CareerId
              AND psp.PersonId IN (SELECT Id FROM GTH.Person WHERE RecordOriginId = @RecordOriginId)
              AND psp.Status = 1
              AND YEAR(psp.CreatedAt) BETWEEN @MinYear AND @MaxYear
            GROUP BY YEAR(psp.CreatedAt)
        ),
        PeakYear AS (
            SELECT MAX(Enrollments) AS MaxEnrollments
            FROM CareerEnrollments
        )
        SELECT 
            c.Id AS EducationId,
            c.Name AS EducationName,
            yr.Year,
            ISNULL(ce.Enrollments, 0) AS Enrollments,
            CASE WHEN ce.Enrollments = py.MaxEnrollments AND ISNULL(ce.Enrollments, 0) > 0 
                 THEN 1 ELSE 0 END AS IsPeakYear
        FROM MGT.Career c
        CROSS JOIN #YearRange yr
        LEFT JOIN CareerEnrollments ce ON ce.Year = yr.Year
        CROSS JOIN PeakYear py
        WHERE c.Id = @CareerId
        ORDER BY yr.Year;
    END
    ELSE IF @AcademicUnitId IS NOT NULL
    BEGIN
        -- Case 3: All careers in academic unit
        WITH CareerEnrollments AS (
            SELECT 
                c.Id AS CareerId,
                YEAR(psp.CreatedAt) AS Year,
                COUNT(psp.Id) AS Enrollments
            FROM MGT.Career c
            JOIN MGT.StudyPlan sp ON sp.CareerId = c.Id
            JOIN SEC.PersonStudyPlan psp ON psp.StudyPlanId = sp.Id
            WHERE c.UnitId = @AcademicUnitId
              AND psp.PersonId IN (SELECT Id FROM GTH.Person WHERE RecordOriginId = @RecordOriginId)
              AND psp.Status = 1
              AND YEAR(psp.CreatedAt) BETWEEN @MinYear AND @MaxYear
            GROUP BY c.Id, YEAR(psp.CreatedAt)
        ),
        PeakYears AS (
            SELECT 
                CareerId,
                Year,
                Enrollments,
                RANK() OVER (PARTITION BY CareerId ORDER BY Enrollments DESC) AS Rank
            FROM CareerEnrollments
        )
        SELECT 
            c.Id AS EducationId,
            c.Name AS EducationName,
            yr.Year,
            ISNULL(ce.Enrollments, 0) AS Enrollments,
            CASE WHEN py.Rank = 1 AND ISNULL(ce.Enrollments, 0) > 0 THEN 1 ELSE 0 END AS IsPeakYear
        FROM MGT.Career c
        CROSS JOIN #YearRange yr
        LEFT JOIN CareerEnrollments ce ON ce.CareerId = c.Id AND ce.Year = yr.Year
        LEFT JOIN PeakYears py ON py.CareerId = c.Id AND py.Year = yr.Year
        WHERE c.UnitId = @AcademicUnitId
        ORDER BY c.Name, yr.Year;
    END
    ELSE IF @EducationTypeId IS NOT NULL
    BEGIN
        -- Case 2: All units in education type
        WITH UnitEnrollments AS (
            SELECT 
                u.Id AS UnitId,
                YEAR(psp.CreatedAt) AS Year,
                COUNT(psp.Id) AS Enrollments
            FROM MGT.AcademicUnit u
            JOIN MGT.Career c ON c.UnitId = u.Id
            JOIN MGT.StudyPlan sp ON sp.CareerId = c.Id
            JOIN SEC.PersonStudyPlan psp ON psp.StudyPlanId = sp.Id
            WHERE u.EducationTypeId = @EducationTypeId
              AND psp.PersonId IN (SELECT Id FROM GTH.Person WHERE RecordOriginId = @RecordOriginId)
              AND psp.Status = 1
              AND YEAR(psp.CreatedAt) BETWEEN @MinYear AND @MaxYear
            GROUP BY u.Id, YEAR(psp.CreatedAt)
        ),
        PeakYears AS (
            SELECT 
                UnitId,
                Year,
                Enrollments,
                RANK() OVER (PARTITION BY UnitId ORDER BY Enrollments DESC) AS Rank
            FROM UnitEnrollments
        )
        SELECT 
            u.Id AS EducationId,
            u.Name AS EducationName,
            yr.Year,
            ISNULL(ue.Enrollments, 0) AS Enrollments,
            CASE WHEN py.Rank = 1 AND ISNULL(ue.Enrollments, 0) > 0 THEN 1 ELSE 0 END AS IsPeakYear
        FROM MGT.AcademicUnit u
        CROSS JOIN #YearRange yr
        LEFT JOIN UnitEnrollments ue ON ue.UnitId = u.Id AND ue.Year = yr.Year
        LEFT JOIN PeakYears py ON py.UnitId = u.Id AND py.Year = yr.Year
        WHERE u.EducationTypeId = @EducationTypeId
        ORDER BY u.Name, yr.Year;
    END
    ELSE
    BEGIN
        -- Case 1: All education types
        WITH EducationTypeEnrollments AS (
            SELECT 
                et.Id AS EducationTypeId,
                YEAR(psp.CreatedAt) AS Year,
                COUNT(psp.Id) AS Enrollments
            FROM MGT.EducationType et
            JOIN MGT.AcademicUnit u ON u.EducationTypeId = et.Id
            JOIN MGT.Career c ON c.UnitId = u.Id
            JOIN MGT.StudyPlan sp ON sp.CareerId = c.Id
            JOIN SEC.PersonStudyPlan psp ON psp.StudyPlanId = sp.Id
            WHERE psp.PersonId IN (SELECT Id FROM GTH.Person WHERE RecordOriginId = @RecordOriginId)
              AND psp.Status = 1
              AND YEAR(psp.CreatedAt) BETWEEN @MinYear AND @MaxYear
            GROUP BY et.Id, YEAR(psp.CreatedAt)
        ),
        PeakYears AS (
            SELECT 
                EducationTypeId,
                Year,
                Enrollments,
                RANK() OVER (PARTITION BY EducationTypeId ORDER BY Enrollments DESC) AS Rank
            FROM EducationTypeEnrollments
        )
        SELECT 
            et.Id AS EducationId,
            et.Name AS EducationName,
            yr.Year,
            ISNULL(ete.Enrollments, 0) AS Enrollments,
            CASE WHEN py.Rank = 1 AND ISNULL(ete.Enrollments, 0) > 0 THEN 1 ELSE 0 END AS IsPeakYear
        FROM MGT.EducationType et
        CROSS JOIN #YearRange yr
        LEFT JOIN EducationTypeEnrollments ete ON ete.EducationTypeId = et.Id AND ete.Year = yr.Year
        LEFT JOIN PeakYears py ON py.EducationTypeId = et.Id AND py.Year = yr.Year
        ORDER BY et.Name, yr.Year;
    END

    -- Clean up
    IF OBJECT_ID('tempdb..#YearRange') IS NOT NULL
        DROP TABLE #YearRange;
END