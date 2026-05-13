namespace CPMv0.PSO;

public class Particle
{
    public double[] PersonalPosition { get; private set; }
    public double[] PersonalBestPosition { get; private set; }
    public double[] PersonalVelocities { get; private set; }
    public double PersonalBestDuration { get; set; } = double.MaxValue;

    public Particle(int taskCount)
    {
        PersonalBestPosition = new double[taskCount];
        PersonalVelocities = new double[taskCount];
        PersonalPosition = new double[taskCount];
        Array.Copy(PersonalPosition, PersonalBestPosition, taskCount);
        InitializeParticleValues(taskCount);
    }

    private void InitializeParticleValues(int taskCount)
    {
        for (int i = 0; i < taskCount; i++)
        {
            PersonalPosition[i] = Random.Shared.NextDouble();
            PersonalVelocities[i] = (Random.Shared.NextDouble() * 2.0) - 1.0;
        }
    }
    public override string ToString()
    {
        return string.Join(", ", PersonalPosition) + "\n" + string.Join(", ", PersonalVelocities);
    }
}