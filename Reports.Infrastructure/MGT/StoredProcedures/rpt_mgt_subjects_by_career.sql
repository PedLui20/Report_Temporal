CREATE OR ALTER PROCEDURE [dbo].[rpt_mgt_subjects_by_career]
    @CarreraId INT
AS
BEGIN
SELECT
    s.name AS NombreMateria,
    s.code AS CodigoMateria,
    s.creditAcademic AS Creditos,
    CASE
        WHEN s.isPractical = 1 THEN 'Sí'
        ELSE 'No'
        END AS EsPractica,
    c.name AS NombreCarrera,
    ap.[order] AS Semestre,

            -- Horas semanales por tipo
    ISNULL(SUM(CASE WHEN hft.acronym = 'HT' THEN shd.[value] END), 0) AS HorasTeoricas,
    ISNULL(SUM(CASE WHEN hft.acronym = 'HP' THEN shd.[value] END), 0) AS HorasPracticas,

    ISNULL(SUM(shd.[value]), 0) AS TotalHorasSemanales,
    ISNULL(SUM(shd.[value]), 0) * 20 AS HorasSemestrales,

            -- Código de la materia prerequisito (si existe)
    (
    SELECT TOP 1 spreq.code
    FROM MGT.PrerequisiteSubject ps
    INNER JOIN MGT.Subject spreq ON spreq.id = ps.prerequisiteSubjectId
    WHERE ps.subjectId = s.id
    ) AS Prerequisito

FROM MGT.Subject s
    INNER JOIN MGT.AcademicPeriod ap ON s.academicPeriodId = ap.id
    INNER JOIN MGT.StudyPlan sp ON ap.studyPlanId = sp.id
    INNER JOIN MGT.Career c ON sp.careerId = c.id
    LEFT JOIN MGT.SubjectHourDetail shd ON shd.subjectId = s.id
    LEFT JOIN MGT.StudyPlanHourFieldType sphft ON sphft.id = shd.studyPlanHourFieldTypeId
    LEFT JOIN MGT.HourFieldType hft ON hft.id = sphft.hourFieldTypeId

WHERE
    c.id = @CarreraId

GROUP BY
    s.id, s.name, s.code, s.creditAcademic, s.isPractical,
    c.name, ap.[order]

ORDER BY
    ap.[order], s.name;
END
