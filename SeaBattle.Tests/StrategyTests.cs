using SeaBattle.Logic.Game;
using SeaBattle.Logic.Strategies;

namespace SeaBattle.Tests;

public class StrategyTests
{
    [Fact]
    public void RandomStrategy_NeverShootsTheSameCellTwice()
    {
        var board = new Board();
        var strategy = new RandomShotStrategy(new Random(5));
        var used = new HashSet<Coordinate>();

        for (int i = 0; i < board.Size * board.Size; i++)
        {
            Coordinate target = strategy.ChooseTarget(board);
            Assert.True(used.Add(target));
            board.ReceiveShot(target);
        }
    }

    [Fact]
    public void HuntStrategy_AfterHit_ShootsOrthogonalNeighbour()
    {
        var board = new Board();
        board.PlaceShip(new Ship(new Coordinate(5, 5), 3, Orientation.Horizontal));
        board.ReceiveShot(new Coordinate(5, 6));

        Coordinate target = new HuntShotStrategy(new Random(3)).ChooseTarget(board);

        Assert.Contains(target, new Coordinate(5, 6).GetOrthogonalNeighbours());
    }

    [Fact]
    public void HuntStrategy_AfterTwoHitsInRow_ContinuesTheLine()
    {
        var board = new Board();
        board.PlaceShip(new Ship(new Coordinate(3, 2), 4, Orientation.Horizontal));
        board.ReceiveShot(new Coordinate(3, 3));
        board.ReceiveShot(new Coordinate(3, 4));

        Coordinate target = new HuntShotStrategy(new Random(7)).ChooseTarget(board);

        Assert.Contains(target, new[] { new Coordinate(3, 2), new Coordinate(3, 5) });
    }
}
