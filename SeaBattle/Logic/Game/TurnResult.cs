using SeaBattle.Logic.Players;

namespace SeaBattle.Logic.Game;

/// <summary>
/// Підсумок одного ходу: хто стріляв, куди і з яким результатом.
/// Якщо Target дорівнює null, гравець здався.
/// </summary>
public record TurnResult(Player Shooter, Coordinate? Target, ShotResult? Result)
{
    public bool IsSurrender => Target is null;
}
