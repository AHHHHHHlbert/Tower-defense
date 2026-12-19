using TowerDefense.Models.Enemies;
using TowerDefense.Models.Targeting;
namespace TowerDefense.Models.Towers;
public abstract class Tower
{
    public int X { get; }
    public int Y { get; }
    public int Level { get; private set; } = 1;
    public int Paid { get; private set; }
    public int UpgradeCost { get { return 20 * Level; } }
    public int SellValue { get { return Paid / 2; } }
    public double Range { get; }
    public double Damage { get; private set; }
    private double cooldown;
    private double remaining;
    public ITargetStrategy Strategy { get; set; } = new ClosestStrategy();
    protected Tower(int x, int y, int price, double range, double damage, double cooldown)
    {
        X=x; Y=y; Paid=price; Range=range; Damage=damage; this.cooldown=cooldown;
    }
    public void Upgrade()
    {
        Paid += UpgradeCost; Level++; Damage += 8; cooldown *= 0.92;
    }
    public void Update(double seconds, List<Enemy> enemies, GameMap map)
    {
        remaining -= seconds;
        if (remaining > 0) return;
        List<Enemy> nearby = new List<Enemy>();
        foreach (Enemy enemy in enemies)
        {
            if (enemy.IsDead || enemy.ReachedBase) continue;
            double dx=enemy.X(map)-X; double dy=enemy.Y(map)-Y;
            if (dx*dx+dy*dy <= Range*Range) nearby.Add(enemy);
        }
        Enemy? target = Strategy.Select(nearby,X,Y,map);
        if (target != null)
        {
            Attack(target,nearby,map);
            remaining = cooldown;
        }
    }
    protected abstract void Attack(Enemy target,List<Enemy> nearby,GameMap map);
}
