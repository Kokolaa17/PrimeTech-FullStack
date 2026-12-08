
namespace PrimeTechAPI.Domain.Entities;

public class Brand
{
    private Brand() { }
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public static Brand Create(string name)
    {
        return new Brand
        {
            Name = name,
        };
    }

    public void ChangeName(string name)
    {
        Name = name;
    }
}
