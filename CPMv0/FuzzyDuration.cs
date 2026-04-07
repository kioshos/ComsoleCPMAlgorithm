namespace CPMv0;

public struct FuzzyDuration
{
    
    public int Pessimistic {get; init;}
    public int Medium {get; init;}
    public int Optimistic {get; init;}

    public FuzzyDuration(int medium)
    {
        Pessimistic = (int)(medium * 1.5);
        Medium = medium;
        Optimistic = (int)(medium * 0.8);
    }
    
    private FuzzyDuration(int pessimistic, int medium, int optimistic)
    {
        Optimistic = optimistic;
        Medium = medium;
        Pessimistic = pessimistic;
    }
    public static FuzzyDuration operator +(FuzzyDuration a, FuzzyDuration b) 
        => new FuzzyDuration(a.Pessimistic + b.Pessimistic, a.Medium+b.Medium, a.Optimistic+b.Optimistic);
    
    public static FuzzyDuration operator -(FuzzyDuration a, FuzzyDuration b) 
        => new FuzzyDuration(a.Pessimistic - b.Pessimistic, a.Medium-b.Medium, a.Optimistic-b.Optimistic);

    public override string ToString()
    {
        return $"{Pessimistic}-{Medium}-{Optimistic}";
    }
}