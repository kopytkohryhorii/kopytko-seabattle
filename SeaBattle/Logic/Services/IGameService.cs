using SeaBattle.Data.Entities;
using SeaBattle.Logic.Game;
using SeaBattle.Logic.Models;
using SeaBattle.Logic.Players;

namespace SeaBattle.Logic.Services;

public interface IGameService
{
    GameSession StartGame(int userId, Difficulty difficulty, ITargetInput input);

    GameSummary FinishGame(int userId, GameSession session);

    IReadOnlyList<GameHistoryItem> GetHistory(int userId);
}
