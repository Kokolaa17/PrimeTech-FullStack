namespace PrimeTechAPI.Domain.Entities;
public class Category
{
    private Category() { }
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string? Image { get; private set; }

    public static Category Create(string name, string? image)
    {
        return new Category
        {
            Name = name,
            Image = image
        };
    }

    public void ChangeName(string name) => Name = name;
    public void ChangeImage(string? image) => Image = image;
}