namespace TowerDefense.Models.Enemies;
public class FastEnemy : Enemy
{
    public FastEnemy() : base(35, 1.5, 12, 1) { }
}
public class TankEnemy : Enemy
{
    public TankEnemy() : base(120, 0.65, 25, 3) { }
    public override void TakeDamage(double damage) { base.TakeDamage(damage * 0.7); }
}
public class FlyingEnemy : Enemy
{
    public FlyingEnemy() : base(55, 1.9, 18, 2) { }
    public override void Slow(double seconds) { } // Immunisé au ralentissement.
}
public class BossEnemy : Enemy
{
    public BossEnemy() : base(400, 0.5, 100, 5) { }
}
