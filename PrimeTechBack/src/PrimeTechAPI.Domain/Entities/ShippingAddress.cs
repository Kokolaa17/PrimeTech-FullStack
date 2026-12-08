namespace PrimeTechAPI.Domain.Entities;
public class ShippingAddress
{
    private ShippingAddress() { }
    public int Id { get; private set; }
    public int UserId { get; private set; } 
    public string Street { get; private set; }
    public string City { get; private set; }
    public string Country { get; private set; }
    public string ZipCode { get; private set; }

    public static ShippingAddress Create(
        int userId,
        string street,
        string city,
        string country,
        string zipCode)
    {
        return new ShippingAddress
        {
            UserId = userId,  
            Street = street,
            City = city,
            Country = country,
            ZipCode = zipCode
        };
    }
}