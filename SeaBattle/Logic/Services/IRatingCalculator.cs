using SeaBattle.Data.Entities;

namespace SeaBattle.Logic.Services;

public interface IRatingCalculator
{
    int Calculate(GameOutcome outcome, Difficulty difficulty, double accuracy);
}
