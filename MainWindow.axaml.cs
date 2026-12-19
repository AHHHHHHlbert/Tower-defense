using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using TowerDefense.Models;
using TowerDefense.Models.Enemies;
using TowerDefense.Models.Towers;
using TowerDefense.ViewModels;
namespace TowerDefense;
public partial class MainWindow : Window
{
    private const int Size=48;
    private Game game;
    private MainWindowViewModel vm;
    private readonly ScoreManager scores;
    private readonly string mapFile;
    private readonly string wavesFile;
    private int selectedX=-1,selectedY=-1;
    private bool saved;
    public MainWindow()
    {
        InitializeComponent();
        string data=System.IO.Path.Combine(AppContext.BaseDirectory,"Data");
        mapFile=System.IO.Path.Combine(data,"map.txt");
        wavesFile=System.IO.Path.Combine(data,"waves.txt");
        string scoreFile=System.IO.Path.Combine(AppContext.BaseDirectory,"Data","scores.txt");
        scores=new ScoreManager(scoreFile);
        game=new Game(mapFile,wavesFile);
        vm=new MainWindowViewModel(game);
        SetupGame();
        DispatcherTimer timer=new DispatcherTimer();
        timer.Interval=TimeSpan.FromMilliseconds(50);
        timer.Tick+=TimerTick;
        timer.Start();
    }
    private void SetupGame()
    {
        DataContext=vm;
        TowerChoice.Items.Clear();
        foreach (string type in game.TowerTypes)
        {
            TowerChoice.Items.Add(new ComboBoxItem { Content=type, Tag=type });
        }
        TowerChoice.SelectedIndex=0;
        Board.Width=game.Map.Width*Size;
        Board.Height=game.Map.Height*Size;
        selectedX=-1; selectedY=-1; saved=false;
        ShowScores(); Draw(); vm.Refresh();
    }
    private void RestartClicked(object? sender,RoutedEventArgs e)
    {
        game=new Game(mapFile,wavesFile);
        vm=new MainWindowViewModel(game);
        SetupGame();
        vm.Message="Nouvelle partie ! Sélectionne une tour ou lance une vague.";
    }
    private void TimerTick(object? sender,EventArgs e)
    {
        game.Update(0.05);
        if (!saved && (game.State == "Victoire" || game.State == "Défaite"))
        {
            scores.Save(game.Score);
            saved=true;
            ShowScores();
            vm.Message=game.State + " ! Score : " + game.Score + ". Clique sur Recommencer pour rejouer.";
        }
        vm.Refresh(); Draw();
    }
    private void ShowScores()
    {
        List<int> list=scores.Load();
        if (list.Count == 0) BestScores.Text="Meilleurs scores : aucun";
        else BestScores.Text="Meilleurs scores : " + string.Join(", ",list);
    }
    private void StartWaveClicked(object? sender,RoutedEventArgs e)
    {
        if (game.State == "Victoire" || game.State == "Défaite")
            vm.Message="Partie terminée. Clique sur Recommencer.";
        else if (game.StartWave()) vm.Message="Vague lancée !";
        else if (game.Waves.CurrentWave >= game.Waves.TotalWaves)
            vm.Message="Toutes les vagues ont été lancées.";
        else vm.Message="Attends la fin de la vague actuelle.";
        vm.Refresh();
    }
    private void BoardPressed(object? sender,PointerPressedEventArgs e)
    {
        Point p=e.GetPosition(Board);
        int x=(int)(p.X/Size); int y=(int)(p.Y/Size);
        if (x<0 || y<0 || x>=game.Map.Width || y>=game.Map.Height) return;
        selectedX=x; selectedY=y;
        Tower? existing=game.FindTower(x,y);
        if (existing != null) vm.Message="Tour niveau " + existing.Level + ", amélioration : " + existing.UpgradeCost + " or.";
        else
        {
            ComboBoxItem? item=TowerChoice.SelectedItem as ComboBoxItem;
            string type="basic";
            if (item != null && item.Tag != null) type=item.Tag.ToString() ?? "basic";
            if (game.Build(type,x,y)) vm.Message="Tour construite !";
            else vm.Message="Construction impossible (case ou or).";
        }
        vm.Refresh(); Draw();
    }
    private void UpgradeClicked(object? sender,RoutedEventArgs e)
    {
        if (game.Upgrade(selectedX,selectedY)) vm.Message="Tour améliorée !";
        else vm.Message="Sélectionne une tour et vérifie ton or.";
        vm.Refresh(); Draw();
    }
    private void SellClicked(object? sender,RoutedEventArgs e)
    {
        if (game.Sell(selectedX,selectedY)) vm.Message="Tour revendue !";
        else vm.Message="Sélectionne une tour.";
        vm.Refresh(); Draw();
    }
    private void StrategyChanged(object? sender,SelectionChangedEventArgs e)
    {
        if (game == null || StrategyChoice == null) return;
        ComboBoxItem? item=StrategyChoice.SelectedItem as ComboBoxItem;
        if (item != null && item.Tag != null)
            game.ChangeStrategy(selectedX,selectedY,item.Tag.ToString() ?? "closest");
    }
    private void Draw()
    {
        Board.Children.Clear();
        for (int y=0;y<game.Map.Height;y++)
        {
            for (int x=0;x<game.Map.Width;x++)
            {
                char c=game.Map.GetCell(x,y);
                IBrush color=Brushes.DarkSeaGreen;
                if (c == '#') color=Brushes.SlateGray;
                if (c == 'S') color=Brushes.SteelBlue;
                if (c == 'B') color=Brushes.IndianRed;
                Rectangle cell=new Rectangle { Width=Size-2,Height=Size-2,Fill=color };
                Canvas.SetLeft(cell,x*Size); Canvas.SetTop(cell,y*Size); Board.Children.Add(cell);
            }
        }
        foreach (Tower tower in game.Towers)
        {
            IBrush color=Brushes.Gold;
            if (tower is SplashTower) color=Brushes.Orange;
            if (tower is SlowTower) color=Brushes.LightSkyBlue;
            Ellipse circle=new Ellipse { Width=30,Height=30,Fill=color,Stroke=Brushes.Black,StrokeThickness=2 };
            Canvas.SetLeft(circle,tower.X*Size+9); Canvas.SetTop(circle,tower.Y*Size+9); Board.Children.Add(circle);
        }
        foreach (Enemy enemy in game.Enemies)
        {
            IBrush color=Brushes.White;
            if (enemy is TankEnemy) color=Brushes.DarkRed;
            if (enemy is FlyingEnemy) color=Brushes.Cyan;
            if (enemy is BossEnemy) color=Brushes.Purple;
            double x=enemy.X(game.Map)*Size; double y=enemy.Y(game.Map)*Size;
            Ellipse circle=new Ellipse { Width=23,Height=23,Fill=color,Stroke=Brushes.Black,StrokeThickness=1 };
            Canvas.SetLeft(circle,x+12); Canvas.SetTop(circle,y+12); Board.Children.Add(circle);
            double width=30*enemy.Health/enemy.MaxHealth;
            if (width < 0) width=0;
            Rectangle bar=new Rectangle { Width=width,Height=4,Fill=Brushes.LimeGreen };
            Canvas.SetLeft(bar,x+9); Canvas.SetTop(bar,y+6); Board.Children.Add(bar);
        }
        if (selectedX >= 0 && selectedY >= 0)
        {
            Rectangle mark=new Rectangle { Width=Size-2,Height=Size-2,Stroke=Brushes.Yellow,StrokeThickness=3,Fill=Brushes.Transparent };
            Canvas.SetLeft(mark,selectedX*Size); Canvas.SetTop(mark,selectedY*Size); Board.Children.Add(mark);
        }
    }
}
