using SeaBattle.Logic.Game;

namespace SeaBattle.Tests;

public class BoardTests
{
    [Fact]
    public void CanPlaceShip_TouchingAnotherShip_ReturnsFalse()
    {
        var board = new Board();
        board.PlaceShip(new Ship(new Coordinate(0, 0), 3, Orientation.Horizontal));

        var diagonalNeighbour = new Ship(new Coordinate(1, 3), 2, Orientation.Vertical);

        Assert.False(board.CanPlaceShip(diagonalNeighbour));
    }

    [Fact]
    public void CanPlaceShip_OutsideBoard_ReturnsFalse()
    {
        var board = new Board();

        Assert.False(board.CanPlaceShip(new Ship(new Coordinate(0, 8), 3, Orientation.Horizontal)));
    }

    [Fact]
    public void ReceiveShot_ReturnsMissHitSunkAndAlreadyShot()
    {
        var board = new Board();
        board.PlaceShip(new Ship(new Coordinate(2, 2), 2, Orientation.Horizontal));

        Assert.Equal(ShotResult.Miss, board.ReceiveShot(new Coordinate(5, 5)));
        Assert.Equal(ShotResult.Hit, board.ReceiveShot(new Coordinate(2, 2)));
        Assert.Equal(ShotResult.AlreadyShot, board.ReceiveShot(new Coordinate(2, 2)));
        Assert.Equal(ShotResult.Sunk, board.ReceiveShot(new Coordinate(2, 3)));
        Assert.True(board.AllShipsSunk);
    }

    [Fact]
    public void ReceiveShot_SunkShip_MarksSurroundingCellsAsMiss()
    {
        var board = new Board();
        board.PlaceShip(new Ship(new Coordinate(4, 4), 1, Orientation.Horizontal));

        board.ReceiveShot(new Coordinate(4, 4));

        Assert.Equal(CellState.Sunk, board.GetState(new Coordinate(4, 4)));
        foreach (Coordinate neighbour in new Coordinate(4, 4).GetSurrounding())
        {
            Assert.Equal(CellState.Miss, board.GetState(neighbour));
        }
    }

    [Fact]
    public void GetVisibleState_HidesUndamagedShips()
    {
        var board = new Board();
        board.PlaceShip(new Ship(new Coordinate(0, 0), 2, Orientation.Vertical));

        Assert.Equal(CellState.Ship, board.GetState(new Coordinate(0, 0)));
        Assert.Equal(CellState.Empty, board.GetVisibleState(new Coordinate(0, 0)));
    }

    [Fact]
    public void RandomFleetPlacer_PlacesClassicFleetWithoutTouching()
    {
        var board = new Board();
        new RandomFleetPlacer(new Random(1)).PlaceFleet(board, FleetConfiguration.Classic);

        Assert.Equal(10, board.Ships.Count);
        Assert.Equal(20, board.Ships.Sum(s => s.Size));

        foreach (Ship ship in board.Ships)
        {
            IEnumerable<Coordinate> around = ship.Cells
                .SelectMany(c => c.GetSurrounding())
                .Where(c => !ship.Occupies(c));
            Assert.DoesNotContain(board.Ships.Where(s => s != ship), other => around.Any(other.Occupies));
        }
    }
}
