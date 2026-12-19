namespace TowerDefense.Models.Towers;
public class BasicTowerCreator : ITowerCreator
{
    public string Name { get { return "basic"; } }
    public Tower Create(int x,int y) { return new BasicTower(x,y); }
}
public class SplashTowerCreator : ITowerCreator
{
    public string Name { get { return "splash"; } }
    public Tower Create(int x,int y) { return new SplashTower(x,y); }
}
public class SlowTowerCreator : ITowerCreator
{
    public string Name { get { return "slow"; } }
    public Tower Create(int x,int y) { return new SlowTower(x,y); }
}
