using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Game2048.Models;

namespace Game2048;

public partial class MainWindow : Window
{
    private readonly GameEngine _engine;
    private readonly Border[,] _cellBorders = new Border[GameEngine.Size, GameEngine.Size];
    private readonly TextBlock[,] _cellTexts = new TextBlock[GameEngine.Size, GameEngine.Size];
    private readonly Dictionary<string, Brush> _brushCache = new Dictionary<string, Brush>();

    public MainWindow()
    {
        InitializeComponent();
        CreateBoardCells();

        IRecordStorage storage = new JsonRecordStorage();
        _engine = new GameEngine(storage);
        _engine.BoardChanged += UpdateView;
        _engine.GameWon += OnGameWon;
        _engine.GameOver += OnGameOver;

        _engine.StartNewGame();
    }

    private void CreateBoardCells()
    {
        for (int row = 0; row < GameEngine.Size; row++)
        {
            for (int col = 0; col < GameEngine.Size; col++)
            {
                TextBlock textBlock = new TextBlock
                {
                    FontWeight = FontWeights.Bold,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };

                Border border = new Border
                {
                    CornerRadius = new CornerRadius(4),
                    Margin = new Thickness(4),
                    Child = textBlock
                };

                _cellBorders[row, col] = border;
                _cellTexts[row, col] = textBlock;
                BoardGrid.Children.Add(border);
            }
        }
    }

    private void UpdateView()
    {
        ScoreText.Text = _engine.Score.ToString();
        BestScoreText.Text = _engine.BestScore.ToString();

        for (int row = 0; row < GameEngine.Size; row++)
        {
            for (int col = 0; col < GameEngine.Size; col++)
            {
                BaseTile tile = _engine.GetTile(row, col);
                _cellBorders[row, col].Background = GetBrush(tile.BackgroundHex);
                _cellTexts[row, col].Text = tile.DisplayText;
                _cellTexts[row, col].Foreground = GetBrush(tile.ForegroundHex);
                _cellTexts[row, col].FontSize = GetFontSize(tile.Value);
            }
        }
    }

    private Brush GetBrush(string hex)
    {
        if (!_brushCache.TryGetValue(hex, out Brush? brush))
        {
            Color color = (Color)ColorConverter.ConvertFromString(hex)!;
            SolidColorBrush solidBrush = new SolidColorBrush(color);
            solidBrush.Freeze();
            brush = solidBrush;
            _brushCache[hex] = brush;
        }

        return brush;
    }

    private static double GetFontSize(int value)
    {
        return value switch
        {
            >= 1000 => 22,
            >= 100 => 26,
            _ => 32
        };
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        Direction? direction = e.Key switch
        {
            Key.Left or Key.A => Direction.Left,
            Key.Right or Key.D => Direction.Right,
            Key.Up or Key.W => Direction.Up,
            Key.Down or Key.S => Direction.Down,
            _ => null
        };

        if (direction.HasValue)
        {
            _engine.Move(direction.Value);
            e.Handled = true;
        }
    }

    private void NewGameButton_Click(object sender, RoutedEventArgs e)
    {
        _engine.StartNewGame();
    }

    private void OnGameWon()
    {
        MessageBox.Show(
            this,
            "Поздравляем! Вы собрали плитку 2048. Можно продолжить игру.",
            "Победа",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    private void OnGameOver()
    {
        MessageBox.Show(
            this,
            $"Ходов больше нет. Ваш счёт: {_engine.Score}.",
            "Игра окончена",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}
