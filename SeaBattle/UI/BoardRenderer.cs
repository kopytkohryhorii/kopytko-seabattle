using SeaBattle.Logic.Game;

namespace SeaBattle.UI;

/// <summary>
/// Виводить два ігрові поля поруч: поле користувача і поле суперника.
/// </summary>
public class BoardRenderer
{
    private const int ColumnGap = 8;

    public void Render(Board ownBoard, Board enemyBoard, bool revealEnemyShips)
    {
        ArgumentNullException.ThrowIfNull(ownBoard);
        ArgumentNullException.ThrowIfNull(enemyBoard);

        // Номер рядка займає 3 символи, далі клітинки через пробіл.
        int boardWidth = 3 + ownBoard.Size * 2 - 1;
        string gap = new(' ', ColumnGap);

        Console.WriteLine("Ваше поле".PadRight(boardWidth) + gap + "Поле суперника");
        string letters = "   " + string.Join(" ", Coordinate.ColumnLetters.Take(ownBoard.Size));
        Console.WriteLine(letters.PadRight(boardWidth) + gap + letters);

        for (int row = 0; row < ownBoard.Size; row++)
        {
            WriteRow(ownBoard, row, revealShips: true);
            Console.Write(gap);
            WriteRow(enemyBoard, row, revealEnemyShips);
            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine($"Ваших кораблів на плаву: {ownBoard.ShipsAfloat}".PadRight(boardWidth) + gap +
                          $"Кораблів суперника: {enemyBoard.ShipsAfloat}");
        Console.WriteLine("Позначення: # корабель, X влучання, * промах, . невідома клітинка");
    }

    private static void WriteRow(Board board, int row, bool revealShips)
    {
        Console.Write($"{row + 1,2} ");
        for (int column = 0; column < board.Size; column++)
        {
            var cell = new Coordinate(row, column);
            CellState state = revealShips ? board.GetState(cell) : board.GetVisibleState(cell);
            WriteCell(state);
            if (column < board.Size - 1)
            {
                Console.Write(' ');
            }
        }
    }

    private static void WriteCell(CellState state)
    {
        (char symbol, ConsoleColor color) = state switch
        {
            CellState.Ship => ('#', ConsoleColor.Green),
            CellState.Hit => ('X', ConsoleColor.Red),
            CellState.Sunk => ('X', ConsoleColor.DarkRed),
            CellState.Miss => ('*', ConsoleColor.DarkCyan),
            _ => ('.', ConsoleColor.DarkGray)
        };

        Console.ForegroundColor = color;
        Console.Write(symbol);
        Console.ResetColor();
    }
}
