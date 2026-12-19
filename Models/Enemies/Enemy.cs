namespace TowerDefense.Models.Enemies;
public abstract class Enemy
{
    public double Health { get; private set; }
    public double MaxHealth { get; }
    public double Speed { get; }
    public int Reward { get; }
    public int BaseDamage { get; }
    public double Progress { get; private set; }
    private double slowTime;
    public bool ReachedBase { get; private set; }
    public bool IsDead { get { return Health <= 0; } }
    protected Enemy(double health, double speed, int reward, int baseDamage)
    {
        Health = health; MaxHealth = health; Speed = speed;
        Reward = reward; BaseDamage = baseDamage;
    }
    public virtual void TakeDamage(double damage) { Health -= damage; }
    public virtual void Slow(double seconds)
    {
        if (seconds > slowTime) slowTime = seconds;
    }
    public void Update(double seconds, int pathLength)
    {
        if (IsDead || ReachedBase) return;
        double factor = 1;
        if (slowTime > 0) factor = 0.5;
        Progress += Speed * factor * seconds;
        slowTime -= seconds;
        if (slowTime < 0) slowTime = 0;
        if (Progress >= pathLength - 1) ReachedBase = true;
    }
    public double X(GameMap map)
    {
        int i = (int)Progress;
        if (i >= map.Path.Count - 1) return map.Path[map.Path.Count-1].X;
        double fraction = Progress - i;
        return map.Path[i].X + (map.Path[i+1].X-map.Path[i].X)*fraction;
    }
    public double Y(GameMap map)
    {
        int i = (int)Progress;
        if (i >= map.Path.Count - 1) return map.Path[map.Path.Count-1].Y;
        double fraction = Progress - i;
        return map.Path[i].Y + (map.Path[i+1].Y-map.Path[i].Y)*fraction;
    }
}
