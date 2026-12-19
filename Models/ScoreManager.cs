namespace TowerDefense.Models;
public class ScoreManager
{
    private readonly string filename;
    public ScoreManager(string filename) { this.filename=filename; }
    public List<int> Load()
    {
        List<int> scores = new List<int>();
        if (File.Exists(filename))
        {
            foreach (string line in File.ReadAllLines(filename))
            {
                int value;
                if (int.TryParse(line,out value)) scores.Add(value);
            }
        }
        scores.Sort(); scores.Reverse(); return scores;
    }
    public void Save(int score)
    {
        List<int> scores=Load(); scores.Add(score); scores.Sort(); scores.Reverse();
        while (scores.Count > 5) scores.RemoveAt(scores.Count-1);
        List<string> lines=new List<string>();
        foreach (int value in scores) lines.Add(value.ToString());
        File.WriteAllLines(filename,lines);
    }
}
