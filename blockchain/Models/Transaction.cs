namespace blockchain.Models
{
    public class Transaction
    {
        public int Id { get; set; }                  
        public string ProductIdentifier { get; set; }  
        public string Description { get; set; }       
        public string Origin { get; set; }             
        public double Weight { get; set; }            
        public double Volume { get; set; }             
        public string SafetyParameters { get; set; }   
        public string Status { get; set; }             
        public string MovementDetails { get; set; }    
        public string Documentation { get; set; }      
        public string DeliveryMethod { get; set; }     
        public string TransportCompany { get; set; }    
        public string Participants { get; set; }       
    }
}
