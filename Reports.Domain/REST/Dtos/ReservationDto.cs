namespace Reports.Domain.REST.Dtos
{
    public class ReservationDto
    {
        public int RowNumber { get; set; }
        public int Id { get; set; }                  
        public int ReservationId { get; set; }           
        public string MenuDate { get; set; }             
        public string PaymentMethod { get; set; }       
        public int PersonId { get; set; }                
        public string UserRoleName { get; set; }       
        public string LoungeName { get; set; }          
        public string MealTypeGroup { get; set; }       
        public string PersonTypesSummary { get; set; }   
        public int Quantity { get; set; }                
        public decimal Subtotal { get; set; }            
        public decimal TotalAmount { get; set; }       
        public bool Status { get; set; }                 
        public string ReservationCode { get; set; }    
        public string PlanName { get; set; }            
    }
}
