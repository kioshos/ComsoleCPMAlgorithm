namespace CPMv0;

public class Resource
{
    private static int _nextId = 0;
    public int Id { get; private set; }
    public string Name { get; set; }
    
    public string Description { get; set; }
    public double Amount { get; set; }
    public double ReservedAmount { get; set; }
    
    public double Availability
    {
        get { return Amount - ReservedAmount; }
    }

    public Resource()
    {
        Id = _nextId++;
    }
  
}