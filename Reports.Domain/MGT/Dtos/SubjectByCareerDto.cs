namespace Reports.Domain.MGT.Dtos
{
    public class SubjectByCareerDto
    {
        public string NombreMateria { get; set; }
        public string CodigoMateria { get; set; }
        public int Creditos { get; set; }
        public string EsPractica { get; set; }
        public string NombreCarrera { get; set; }
        public int Semestre { get; set; }
        public int HorasTeoricas { get; set; }
        public int HorasPracticas { get; set; }
        public int TotalHorasSemanales { get; set; }
        public int HorasSemestrales { get; set; }
        public string Prerequisito { get; set; }
    }
}