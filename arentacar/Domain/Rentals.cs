namespace Domain;

public class Rentals
{
    public int RentalId { get; set; }
    public int CarID { get; set; }
    public int CustomerId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal TotalCost { get; set; }
}
