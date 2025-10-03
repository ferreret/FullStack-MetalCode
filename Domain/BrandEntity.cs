namespace Domain;

public class BrandEntity
{
    private string _name = "";
    public int? Id { get; private set; }
    public string Name
    {
        get { return _name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentNullException(nameof(value), "Name cannot be null or empty");
            _name = value;
        }
    }

    public BrandEntity(string name)
    {
        Name = name;
    }

    public BrandEntity(int id, string name)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), "Id must be greater than 0");

        Id = id;
        Name = name;
    }
}



