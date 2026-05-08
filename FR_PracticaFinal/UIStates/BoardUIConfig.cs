using System.Numerics;

namespace FR_PracticaFinal.UIStates;

public class BoardUIConfig
{
    public static readonly Vector2 PlayerHandPos = new Vector2(0, 400);
    public static readonly Vector2 DealerHandPos = new Vector2(0, 100);
    public const float PlayerHandScale = 2f;
    public const float DealerHandScale = 1.8f;
    public const int HorizontalCardLimit = 4;
}