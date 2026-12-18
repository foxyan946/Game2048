namespace Game2048.Models;

public class EmptyTile : BaseTile
{
    public EmptyTile()
    {
        Value = 0;
    }

    public override bool IsEmpty => true;

    public override string DisplayText => string.Empty;

    public override string BackgroundHex => "#CDC1B4";

    public override string ForegroundHex => "#776E65";

    public override bool CanMergeWith(BaseTile other)
    {
        return false;
    }
}
