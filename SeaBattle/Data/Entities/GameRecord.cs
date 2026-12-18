using System.Text.Json.Serialization;

namespace SeaBattle.Data.Entities;

/// <summary>
/// Запис історії про одну зіграну партію.
/// </summary>
public class GameRecord : EntityBase
{
    public GameRecord(int userId, DateTime playedAt, Difficulty difficulty, GameOutcome outcome,
        int shotsFired, int hits, int ratingChange, int ratingAfter)
        : this(0, userId, playedAt, difficulty, outcome, shotsFired, hits, ratingChange, ratingAfter)
    {
    }

    [JsonConstructor]
    public GameRecord(int id, int userId, DateTime playedAt, Difficulty difficulty, GameOutcome outcome,
        int shotsFired, int hits, int ratingChange, int ratingAfter)
        : base(id)
    {
        if (shotsFired < 0 || hits < 0 || hits > shotsFired)
        {
            throw new ArgumentException("Некоректна статистика пострілів.");
        }

        UserId = userId;
        PlayedAt = playedAt;
        Difficulty = difficulty;
        Outcome = outcome;
        ShotsFired = shotsFired;
        Hits = hits;
        RatingChange = ratingChange;
        RatingAfter = ratingAfter;
    }

    public int UserId { get; }

    public DateTime PlayedAt { get; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Difficulty Difficulty { get; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public GameOutcome Outcome { get; }

    public int ShotsFired { get; }

    public int Hits { get; }

    public int RatingChange { get; }

    public int RatingAfter { get; }
}
