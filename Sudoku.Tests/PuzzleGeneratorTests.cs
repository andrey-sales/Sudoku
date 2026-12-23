using Sudoku.Gameplay;

namespace Sudoku.Tests;

public class PuzzleGeneratorTests
{
    public static IEnumerable<object[]> Cases() =>
        from difficulty in Enum.GetValues<Difficulty>()
        from seed in Enumerable.Range(1, 5)
        select new object[] { difficulty, seed };

    [Theory]
    [MemberData(nameof(Cases))]
    public void GeraTabuleiroValidoComSolucaoUnica(Difficulty difficulty, int seed)
    {
        Puzzle puzzle = new PuzzleGenerator(new Random(seed)).Generate(difficulty);

        AssertValidSolution(puzzle.Solution);
        Assert.True(new SudokuSolver().HasUniqueSolution(puzzle.Clues));
        Assert.Equal(puzzle.Solution, new SudokuSolver().Solve(puzzle.Clues));
        Assert.InRange(puzzle.ClueCount, difficulty.TargetClues(), difficulty.TargetClues() + 3);
    }

    [Fact]
    public void MesmaSementeGeraOMesmoTabuleiro()
    {
        Puzzle first = new PuzzleGenerator(new Random(42)).Generate(Difficulty.Medium);
        Puzzle second = new PuzzleGenerator(new Random(42)).Generate(Difficulty.Medium);

        Assert.Equal(first.Clues, second.Clues);
    }

    [Fact]
    public void SementesDiferentesGeramTabuleirosDiferentes()
    {
        Puzzle first = new PuzzleGenerator(new Random(1)).Generate(Difficulty.Medium);
        Puzzle second = new PuzzleGenerator(new Random(2)).Generate(Difficulty.Medium);

        Assert.NotEqual(first.Solution, second.Solution);
    }

    [Fact]
    public void DificuldadeMaiorTemMenosPistas()
    {
        int[] targets = Enum.GetValues<Difficulty>().Select(d => d.TargetClues()).ToArray();

        Assert.Equal(targets.OrderByDescending(t => t).Distinct(), targets);
    }

    static void AssertValidSolution(int[] solution)
    {
        int[] digits = Enumerable.Range(1, 9).ToArray();
        for (int unit = 0; unit < 9; unit++)
        {
            Assert.Equal(digits, solution.Where((_, i) => i / 9 == unit).Order());
            Assert.Equal(digits, solution.Where((_, i) => i % 9 == unit).Order());
            Assert.Equal(digits, solution.Where((_, i) => i / 27 * 3 + i % 9 / 3 == unit).Order());
        }
    }
}
