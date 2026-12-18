namespace Game2048.Models;

public abstract class BaseTile
{
    public int Value { get; protected set; }

    public abstract bool IsEmpty { get; }

    public abstract string DisplayText { get; }

    public abstract string BackgroundHex { get; }

    public abstract string ForegroundHex { get; }

    public abstract bool CanMergeWith(BaseTile other);
}
