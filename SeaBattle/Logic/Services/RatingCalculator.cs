using SeaBattle.Data.Entities;

namespace SeaBattle.Logic.Services;

/// <summary>
/// Правила зміни рейтингу після партії.
/// </summary>
public class RatingCalculator : IRatingCalculator
{
    public const int WinPoints = 20;
    public const int NormalDifficultyBonus = 10;
    public const int AccuracyBonus = 5;
    public const double AccuracyThreshold = 0.5;
    public const int LossPointsEasy = -15;
    public const int LossPointsNormal = -10;
    public const int SurrenderPoints = -20;

    public int Calculate(GameOutcome outcome, Difficulty difficulty, double accuracy)
    {
        return outcome switch
        {
            GameOutcome.Win => WinPoints
                + (difficulty == Difficulty.Normal ? NormalDifficultyBonus : 0)
                + (accuracy >= AccuracyThreshold ? AccuracyBonus : 0),
            GameOutcome.Loss => difficulty == Difficulty.Normal ? LossPointsNormal : LossPointsEasy,
            GameOutcome.Surrender => SurrenderPoints,
            _ => throw new ArgumentOutOfRangeException(nameof(outcome))
        };
    }
}
