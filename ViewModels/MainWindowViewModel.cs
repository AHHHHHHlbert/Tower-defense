using System.ComponentModel;
using TowerDefense.Models;
namespace TowerDefense.ViewModels;
public class MainWindowViewModel : INotifyPropertyChanged
{
    public Game Game { get; }
    public MainWindowViewModel(Game game) { Game=game; }
    public string GoldText { get { return "Or : " + Game.Gold; } }
    public string HealthText { get { return "Base : " + Game.BaseHealth; } }
    public string WaveText { get { return "Vague : " + Game.Waves.CurrentWave + "/" + Game.Waves.TotalWaves; } }
    public string ScoreText { get { return "Score : " + Game.Score; } }
    public string StateText { get { return "État : " + Game.State; } }
    private string message="Choisis une tour puis clique sur une case verte.";
    public string Message
    {
        get { return message; }
        set { message=value; Notify("Message"); }
    }
    public event PropertyChangedEventHandler? PropertyChanged;
    private void Notify(string name)
    {
        if (PropertyChanged != null) PropertyChanged(this,new PropertyChangedEventArgs(name));
    }
    public void Refresh()
    {
        Notify("GoldText"); Notify("HealthText"); Notify("WaveText");
        Notify("ScoreText"); Notify("StateText");
    }
}
