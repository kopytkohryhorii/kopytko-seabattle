using SeaBattle.Data.Entities;

namespace SeaBattle.Logic.Models;

/// <summary>
/// Рядок історії ігор для відображення користувачу.
/// </summary>
public record GameHistoryItem(DateTime PlayedAt, Difficulty Difficulty, GameOutcome Outcome,
    int ShotsFired, int Hits, int RatingChange, int RatingAfter);
