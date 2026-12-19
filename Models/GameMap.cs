namespace TowerDefense.Models;
public class GameMap
{
    private readonly char[,] cells;
    public int Width { get; }
    public int Height { get; }
    public List<MapPosition> Path { get; } = new List<MapPosition>();
    public GameMap(string filename)
    {
        string[] lines = File.ReadAllLines(filename);
        if (lines.Length == 0) throw new Exception("Carte vide");
        Height = lines.Length;
        Width = lines[0].Length;
        cells = new char[Height, Width];
        MapPosition? start = null;
        MapPosition? finish = null;
        for (int y = 0; y < Height; y++)
        {
            if (lines[y].Length != Width) throw new Exception("Carte non rectangulaire");
            for (int x = 0; x < Width; x++)
            {
                char c = lines[y][x];
                if (c != '.' && c != '#' && c != 'S' && c != 'B') throw new Exception("Case inconnue");
                cells[y,x] = c;
                if (c == 'S') start = new MapPosition(x,y);
                if (c == 'B') finish = new MapPosition(x,y);
            }
        }
        if (start == null || finish == null) throw new Exception("Départ ou base manquant");
        bool[,] visited = new bool[Height, Width];
        MapPosition current = start;
        while (true)
        {
            Path.Add(current);
            visited[current.Y,current.X] = true;
            if (current.X == finish.X && current.Y == finish.Y) break;
            List<MapPosition> next = new List<MapPosition>();
            int[] dx = {1,-1,0,0};
            int[] dy = {0,0,1,-1};
            for (int i = 0; i < 4; i++)
            {
                int x = current.X + dx[i]; int y = current.Y + dy[i];
                if (x >= 0 && y >= 0 && x < Width && y < Height && !visited[y,x])
                {
                    if (cells[y,x] == '#' || cells[y,x] == 'B') next.Add(new MapPosition(x,y));
                }
            }
            if (next.Count != 1) throw new Exception("Chemin non continu ou avec embranchement");
            current = next[0];
        }
    }
    public char GetCell(int x, int y) { return cells[y,x]; }
    public bool CanBuild(int x, int y)
    {
        return x >= 0 && y >= 0 && x < Width && y < Height && cells[y,x] == '.';
    }
}
