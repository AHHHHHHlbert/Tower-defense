using TowerDefense.Models.Enemies;
namespace TowerDefense.Models;
public class WaveManager
{
    private readonly List<List<string>> waves = new List<List<string>>();
    private readonly EnemyFactory factory;
    private int nextEnemy;
    private double timeUntilSpawn;
    public int CurrentWave { get; private set; }
    public int TotalWaves { get { return waves.Count; } }
    public bool Spawning { get; private set; }
    public bool Finished { get { return CurrentWave == TotalWaves && !Spawning; } }
    public WaveManager(string filename, EnemyFactory factory)
    {
        this.factory=factory;
        foreach (string line in File.ReadAllLines(filename))
        {
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#")) continue;
            string[] parts=line.Split(';');
            if (parts.Length != 3) throw new Exception("Vague incorrecte : " + line);
            int number=int.Parse(parts[0]); int quantity=int.Parse(parts[2]);
            if (number < 1 || quantity < 1) throw new Exception("Vague ou quantité incorrecte");
            while (waves.Count < number) waves.Add(new List<string>());
            for (int i=0;i<quantity;i++) waves[number-1].Add(parts[1]);
        }
        if (waves.Count == 0) throw new Exception("Pas de vagues");
        foreach (List<string> wave in waves) if (wave.Count == 0) throw new Exception("Vague vide");
    }
    public bool StartNext()
    {
        if (Spawning || CurrentWave >= TotalWaves) return false;
        CurrentWave++; nextEnemy=0; timeUntilSpawn=0; Spawning=true; return true;
    }
    public void Update(double seconds,List<Enemy> enemies)
    {
        if (!Spawning) return;
        timeUntilSpawn -= seconds;
        if (timeUntilSpawn > 0) return;
        List<string> wave = waves[CurrentWave-1];
        enemies.Add(factory.Create(wave[nextEnemy]));
        nextEnemy++; timeUntilSpawn=0.8;
        if (nextEnemy >= wave.Count) Spawning=false;
    }
}
