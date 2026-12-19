using TowerDefense.Models.Enemies;
using TowerDefense.Models.Towers;
using TowerDefense.Models.Targeting;
namespace TowerDefense.Models;
public class Game
{
    public GameMap Map { get; }
    public List<Tower> Towers { get; } = new List<Tower>();
    public List<Enemy> Enemies { get; } = new List<Enemy>();
    public WaveManager Waves { get; }
    public int Gold { get; private set; } = 100;
    public int BaseHealth { get; private set; } = 20;
    public int Score { get; private set; }
    public string State { get; private set; } = "En attente";
    private readonly TowerFactory towerFactory = new TowerFactory();
    public List<string> TowerTypes { get { return towerFactory.Names; } }
    public Game(string mapFile,string wavesFile)
    {
        Map=new GameMap(mapFile);
        towerFactory.Register(new BasicTowerCreator());
        towerFactory.Register(new SplashTowerCreator());
        towerFactory.Register(new SlowTowerCreator());
        EnemyFactory enemyFactory=new EnemyFactory();
        enemyFactory.Register(new FastEnemyCreator());
        enemyFactory.Register(new TankEnemyCreator());
        enemyFactory.Register(new FlyingEnemyCreator());
        enemyFactory.Register(new BossEnemyCreator());
        Waves=new WaveManager(wavesFile,enemyFactory);
    }
    public bool StartWave()
    {
        if (State == "Victoire" || State == "Défaite" || Enemies.Count > 0 || Waves.Spawning) return false;
        bool started=Waves.StartNext();
        if (started) State="En cours";
        return started;
    }
    public Tower? FindTower(int x,int y)
    {
        foreach (Tower tower in Towers) if (tower.X == x && tower.Y == y) return tower;
        return null;
    }
    public bool Build(string type,int x,int y)
    {
        if (State == "Victoire" || State == "Défaite") return false;
        if (!Map.CanBuild(x,y) || FindTower(x,y) != null) return false;
        Tower tower=towerFactory.Create(type,x,y);
        if (Gold < tower.Paid) return false;
        Gold-=tower.Paid; Towers.Add(tower); return true;
    }
    public bool Upgrade(int x,int y)
    {
        Tower? tower=FindTower(x,y);
        if (tower == null || Gold < tower.UpgradeCost || State == "Victoire" || State == "Défaite") return false;
        int price=tower.UpgradeCost; tower.Upgrade(); Gold-=price; return true;
    }
    public bool Sell(int x,int y)
    {
        Tower? tower=FindTower(x,y);
        if (tower == null || State == "Victoire" || State == "Défaite") return false;
        Gold+=tower.SellValue; Towers.Remove(tower); return true;
    }
    public void ChangeStrategy(int x,int y,string name)
    {
        Tower? tower=FindTower(x,y);
        if (tower == null) return;
        if (name == "weakest") tower.Strategy=new WeakestStrategy();
        else if (name == "advanced") tower.Strategy=new AdvancedStrategy();
        else tower.Strategy=new ClosestStrategy();
    }
    public void Update(double seconds)
    {
        if (State != "En cours") return;
        Waves.Update(seconds,Enemies);
        foreach (Enemy enemy in Enemies) enemy.Update(seconds,Map.Path.Count);
        foreach (Tower tower in Towers) tower.Update(seconds,Enemies,Map);
        for (int i=Enemies.Count-1;i>=0;i--)
        {
            Enemy enemy=Enemies[i];
            if (enemy.IsDead)
            {
                Gold+=enemy.Reward; Score+=enemy.Reward; Enemies.RemoveAt(i);
            }
            else if (enemy.ReachedBase)
            {
                BaseHealth-=enemy.BaseDamage; Enemies.RemoveAt(i);
            }
        }
        if (BaseHealth <= 0) { BaseHealth=0; State="Défaite"; }
        else if (Waves.Finished && Enemies.Count == 0) { State="Victoire"; Score+=BaseHealth*10; }
        else if (!Waves.Spawning && Enemies.Count == 0) State="Entre les vagues";
    }
}
