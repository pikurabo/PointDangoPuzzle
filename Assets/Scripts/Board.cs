public class Board
{
    private int[] currentBoard;

    public int vertical;//縦
    public int horizontal;//横

    public Board(int vertical, int horizontal)
    {
        this.vertical = vertical;
        this.horizontal = horizontal;

        currentBoard = new int[vertical * horizontal];
    }

    public int[] GetCurrentBoard()
    {
        return currentBoard;
    }

    public int GetCurrentSquare(int x, int y)
    {
        return currentBoard[y * horizontal + x];
    }

    public void SetCurrentSquare(int x, int y, int value)
    {
        currentBoard[y * horizontal + x] = value;
    }
}