using Sudoku.Gameplay;

namespace Sudoku.Tests;

static class TestPuzzles
{
    public const string Clues =
        "530070000600195000098000060800060003400803001700020006060000280000419005000080079";

    public const string Solution =
        "534678912672195348198342567859761423426853791713924856961537284287419635345286179";

    public static int[] Parse(string text) => text.Select(c => c - '0').ToArray();

    public static Puzzle Classic() => new Puzzle(Parse(Clues), Parse(Solution));

    public static GameSession Session() => new GameSession(Classic(), Difficulty.Easy, new Random(1));

    public static GameSession AlmostSolved(params int[] emptyIndexes)
    {
        int[] clues = Parse(Solution);
        foreach (int index in emptyIndexes)
            clues[index] = 0;
        return new GameSession(new Puzzle(clues, Parse(Solution)), Difficulty.Easy, new Random(1));
    }
}
