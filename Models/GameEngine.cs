namespace Game2048.Models;

public class GameEngine
{
    public const int Size = 4;

    private readonly BaseTile[,] _board = new BaseTile[Size, Size];
    private readonly Random _random = new Random();
    private readonly IRecordStorage _storage;
    private bool _winNotified;

    public int Score { get; private set; }

    public int BestScore { get; private set; }

    public bool IsGameOver { get; private set; }

    public event Action? BoardChanged;

    public event Action? GameWon;

    public event Action? GameOver;

    public GameEngine(IRecordStorage storage)
    {
        _storage = storage ?? throw new ArgumentNullException(nameof(storage));
        BestScore = _storage.LoadBestScore();
        ClearBoard();
    }

    public BaseTile GetTile(int row, int col)
    {
        return _board[row, col];
    }

    public void StartNewGame()
    {
        ClearBoard();
        Score = 0;
        IsGameOver = false;
        _winNotified = false;

        SpawnRandomTile();
        SpawnRandomTile();

        BoardChanged?.Invoke();
    }

    public bool Move(Direction direction)
    {
        if (IsGameOver)
        {
            return false;
        }

        bool moved = false;
        int gainedScore = 0;

        for (int i = 0; i < Size; i++)
        {
            BaseTile[] line = GetLine(direction, i);
            BaseTile[] merged = MergeLine(line, out int lineScore);
            gainedScore += lineScore;

            for (int k = 0; k < Size; k++)
            {
                if (line[k].Value != merged[k].Value)
                {
                    moved = true;
                    break;
                }
            }

            SetLine(direction, i, merged);
        }

        if (!moved)
        {
            return false;
        }

        Score += gainedScore;
        if (Score > BestScore)
        {
            BestScore = Score;
            _storage.SaveBestScore(BestScore);
        }

        SpawnRandomTile();

        bool wonNow = false;
        if (!_winNotified && HasTileWithValue(2048))
        {
            _winNotified = true;
            wonNow = true;
        }

        if (!HasAvailableMoves())
        {
            IsGameOver = true;
        }

        BoardChanged?.Invoke();

        if (wonNow)
        {
            GameWon?.Invoke();
        }

        if (IsGameOver)
        {
            GameOver?.Invoke();
        }

        return true;
    }

    private void ClearBoard()
    {
        for (int row = 0; row < Size; row++)
        {
            for (int col = 0; col < Size; col++)
            {
                _board[row, col] = new EmptyTile();
            }
        }
    }

    private BaseTile[] GetLine(Direction direction, int index)
    {
        BaseTile[] line = new BaseTile[Size];

        for (int k = 0; k < Size; k++)
        {
            line[k] = direction switch
            {
                Direction.Left => _board[index, k],
                Direction.Right => _board[index, Size - 1 - k],
                Direction.Up => _board[k, index],
                Direction.Down => _board[Size - 1 - k, index],
                _ => throw new ArgumentOutOfRangeException(nameof(direction))
            };
        }

        return line;
    }

    private void SetLine(Direction direction, int index, BaseTile[] line)
    {
        for (int k = 0; k < Size; k++)
        {
            switch (direction)
            {
                case Direction.Left:
                    _board[index, k] = line[k];
                    break;
                case Direction.Right:
                    _board[index, Size - 1 - k] = line[k];
                    break;
                case Direction.Up:
                    _board[k, index] = line[k];
                    break;
                case Direction.Down:
                    _board[Size - 1 - k, index] = line[k];
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(direction));
            }
        }
    }

    private BaseTile[] MergeLine(BaseTile[] line, out int gainedScore)
    {
        gainedScore = 0;
        List<BaseTile> nonEmpty = new List<BaseTile>(Size);

        for (int i = 0; i < Size; i++)
        {
            if (!line[i].IsEmpty)
            {
                nonEmpty.Add(line[i]);
            }
        }

        BaseTile[] result = new BaseTile[Size];
        int targetIndex = 0;

        for (int j = 0; j < nonEmpty.Count; j++)
        {
            if (j + 1 < nonEmpty.Count && nonEmpty[j].CanMergeWith(nonEmpty[j + 1]))
            {
                int mergedValue = nonEmpty[j].Value * 2;
                result[targetIndex++] = new NumberTile(mergedValue);
                gainedScore += mergedValue;
                j++;
            }
            else
            {
                result[targetIndex++] = nonEmpty[j];
            }
        }

        while (targetIndex < Size)
        {
            result[targetIndex++] = new EmptyTile();
        }

        return result;
    }

    private void SpawnRandomTile()
    {
        List<(int Row, int Col)> emptyCells = new List<(int Row, int Col)>();

        for (int row = 0; row < Size; row++)
        {
            for (int col = 0; col < Size; col++)
            {
                if (_board[row, col].IsEmpty)
                {
                    emptyCells.Add((row, col));
                }
            }
        }

        if (emptyCells.Count == 0)
        {
            return;
        }

        (int Row, int Col) cell = emptyCells[_random.Next(emptyCells.Count)];
        int value = _random.Next(10) == 0 ? 4 : 2;
        _board[cell.Row, cell.Col] = new NumberTile(value);
    }

    private bool HasTileWithValue(int targetValue)
    {
        for (int row = 0; row < Size; row++)
        {
            for (int col = 0; col < Size; col++)
            {
                if (_board[row, col].Value == targetValue)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private bool HasAvailableMoves()
    {
        for (int row = 0; row < Size; row++)
        {
            for (int col = 0; col < Size; col++)
            {
                BaseTile current = _board[row, col];
                if (current.IsEmpty)
                {
                    return true;
                }

                if (col + 1 < Size && current.CanMergeWith(_board[row, col + 1]))
                {
                    return true;
                }

                if (row + 1 < Size && current.CanMergeWith(_board[row + 1, col]))
                {
                    return true;
                }
            }
        }

        return false;
    }
}
