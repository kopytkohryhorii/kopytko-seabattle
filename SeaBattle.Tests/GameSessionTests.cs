using SeaBattle.Logic.Game;
using SeaBattle.Logic.Players;
using SeaBattle.Logic.Strategies;

namespace SeaBattle.Tests;

public class GameSessionTests
{
    [Fact]
    public void PlayTurn_Miss_PassesTurnToOpponent()
    {
        var human = new ScriptedPlayer("user", new Coordinate?[] { new Coordinate(9, 9) });
        var computer = new ScriptedPlayer("cpu", Array.Empty<Coordinate?>());
        var session = new GameSession(human, computer, new FixedFleetPlacer(), FleetConfiguration.Classic);

        TurnResult turn = session.PlayTurn();

        Assert.Equal(ShotResult.Miss, turn.Result);
        Assert.Same(computer, session.CurrentPlayer);
    }

    [Fact]
    public void PlayTurn_Hit_KeepsTurn()
    {
        var human = new ScriptedPlayer("user", new Coordinate?[] { new Coordinate(0, 0) });
        var computer = new ScriptedPlayer("cpu", Array.Empty<Coordinate?>());
        var session = new GameSession(human, computer, new FixedFleetPlacer(), FleetConfiguration.Classic);

        TurnResult turn = session.PlayTurn();

        Assert.Equal(ShotResult.Hit, turn.Result);
        Assert.Same(human, session.CurrentPlayer);
        Assert.Equal(1, human.Hits);
    }

    [Fact]
    public void PlayTurn_Surrender_OpponentWins()
    {
        var human = new ScriptedPlayer("user", new Coordinate?[] { null });
        var computer = new ScriptedPlayer("cpu", Array.Empty<Coordinate?>());
        var session = new GameSession(human, computer, new FixedFleetPlacer(), FleetConfiguration.Classic);

        TurnResult turn = session.PlayTurn();

        Assert.True(turn.IsSurrender);
        Assert.True(session.IsSurrendered);
        Assert.Same(computer, session.Winner);
    }

    [Fact]
    public void ComputerVsComputer_GameAlwaysFinishes()
    {
        var random = new Random(42);
        var first = new ComputerPlayer("A", new Board(), new HuntShotStrategy(random));
        var second = new ComputerPlayer("B", new Board(), new RandomShotStrategy(random));
        var session = new GameSession(first, second, new RandomFleetPlacer(random), FleetConfiguration.Classic);

        int turns = 0;
        while (!session.IsFinished && turns < 300)
        {
            session.PlayTurn();
            turns++;
        }

        Assert.True(session.IsFinished);
        Assert.True(session.GetOpponent(session.Winner!).Board.AllShipsSunk);
    }

    [Fact]
    public void RearrangeHumanFleet_AfterFirstShot_Throws()
    {
        var human = new ScriptedPlayer("user", new Coordinate?[] { new Coordinate(9, 9) });
        var computer = new ScriptedPlayer("cpu", Array.Empty<Coordinate?>());
        var session = new GameSession(human, computer, new FixedFleetPlacer(), FleetConfiguration.Classic);

        session.PlayTurn();

        Assert.Throws<InvalidOperationException>(() => session.RearrangeHumanFleet());
    }
}
