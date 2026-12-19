using TowerDefense.Models.Enemies;
using TowerDefense.Models.Towers;
namespace TowerDefense.Models;
public interface ITowerCreator
{
    string Name { get; }
    Tower Create(int x,int y);
}
public interface IEnemyCreator
{
    string Name { get; }
    Enemy Create();
}
public class TowerFactory
{
    private readonly List<ITowerCreator> creators = new List<ITowerCreator>();
    public void Register(ITowerCreator creator) { creators.Add(creator); }
    public List<string> Names
    {
        get
        {
            List<string> names = new List<string>();
            foreach (ITowerCreator creator in creators) names.Add(creator.Name);
            return names;
        }
    }
    public Tower Create(string name,int x,int y)
    {
        foreach (ITowerCreator creator in creators)
            if (creator.Name == name) return creator.Create(x,y);
        throw new Exception("Tour inconnue : " + name);
    }
}
public class EnemyFactory
{
    private readonly List<IEnemyCreator> creators = new List<IEnemyCreator>();
    public void Register(IEnemyCreator creator) { creators.Add(creator); }
    public Enemy Create(string name)
    {
        foreach (IEnemyCreator creator in creators)
            if (creator.Name == name) return creator.Create();
        throw new Exception("Ennemi inconnu : " + name);
    }
}
