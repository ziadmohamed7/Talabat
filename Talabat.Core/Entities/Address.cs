namespace Talabat.Core.Entities;

public class Address
{
    public int Id { get; set; }

    public string FName { get; set; }
    public string LName { get; set; }

    public string Street { get; set; }
    
    public string City { get; set; }
    
    public string Country { get; set; }
    
    
    // there are optional relation between AppUser and address
    
    // make forigen Key 
    public string AppUserId { get; set; }
}