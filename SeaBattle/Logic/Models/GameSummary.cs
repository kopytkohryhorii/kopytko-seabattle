using SeaBattle.Data.Entities;

namespace SeaBattle.Logic.Models;

/// <summary>
/// Підсумок завершеної партії, який показується після гри.
/// </summary>
public record GameSummary(GameOutcome Outcome, int ShotsFired, int Hits, int RatingChange, int NewRating);
