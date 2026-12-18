namespace Game2048.Models;

public class NumberTile : BaseTile
{
    public NumberTile(int value)
    {
        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Значение плитки должно быть положительным.");
        }

        Value = value;
    }

    public override bool IsEmpty => false;

    public override string DisplayText => Value.ToString();

    public override string BackgroundHex => Value switch
    {
        2 => "#EEE4DA",
        4 => "#EDE0C8",
        8 => "#F2B179",
        16 => "#F59563",
        32 => "#F67C5F",
        64 => "#F65E3B",
        128 => "#EDCF72",
        256 => "#EDCC61",
        512 => "#EDC850",
        1024 => "#EDC53F",
        2048 => "#EDC22E",
        _ => "#3C3A32"
    };

    public override string ForegroundHex => Value <= 4 ? "#776E65" : "#F9F6F2";

    public override bool CanMergeWith(BaseTile other)
    {
        return other is NumberTile numberTile && numberTile.Value == Value;
    }
}
