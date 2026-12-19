using TowerDefense.Models.Enemies;
namespace TowerDefense.Models.Towers;
public class BasicTower : Tower
{
    public BasicTower(int x,int y) : base(x,y,30,2.7,20,0.65) { }
    protected override void Attack(Enemy target,List<Enemy> nearby,GameMap map)
    { target.TakeDamage(Damage); }
}
public class SplashTower : Tower
{
    public SplashTower(int x,int y) : base(x,y,50,2.3,16,1.3) { }
    protected override void Attack(Enemy target,List<Enemy> nearby,GameMap map)
    {
        foreach (Enemy enemy in nearby)
        {
            double dx=enemy.X(map)-target.X(map);
            double dy=enemy.Y(map)-target.Y(map);
            if (dx*dx+dy*dy <= 2.25) enemy.TakeDamage(Damage);
        }
    }
}
public class SlowTower : Tower
{
    public SlowTower(int x,int y) : base(x,y,40,2.8,8,1.1) { }
    protected override void Attack(Enemy target,List<Enemy> nearby,GameMap map)
    {
        target.TakeDamage(Damage);
        target.Slow(2);
    }
}
