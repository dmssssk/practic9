using ChessExample;

namespace Chess.Tests;

public class UnitTest1
{
    public static IEnumerable<object[]> GetMoveData() =>
    [
        [new Knight(), "B1", "A3"],
        [new Knight(), "A3", "B5"],
        [new Bishop(), "C1", "A3"],
        [new King(), "B1", "B2"],
        [new King(), "C4", "B4"],
        [new Queen(), "D1", "A4"]
    ];
    
    
    [Theory]
    [InlineData("rt")]
    [InlineData("8U")]
    [InlineData("2F")]
    [InlineData("mv")]
    public void PositionIsIncorrect(string? s)
    {
        CheckerBoardPosition.TryParse(s, null, out var result);
        Assert.Null(result);
    }
    
    [Theory]
    [InlineData("E2")]
    [InlineData("A1")]
    [InlineData("B6")]
    [InlineData("C3")]
    public void PositionIscorrect(string? s)
    {
        CheckerBoardPosition.TryParse(s, null, out var result);
        Assert.NotNull(result);
    }
    
    
    [Theory]
    [InlineData("слан")]
    [InlineData("ферз")]
    [InlineData("кароль")]
    public void FigureIsNull(string? figureName)
    {
        ChessFigure? figure = figureName switch
        {
            "конь" => new Knight(),
            "слон" => new Bishop(),
            "ладья" => new Rook(),
            "ферзь" => new Queen(),
            "король" => new King(),
            _ => null
        };

        Assert.Null(figure);
    }

    [Theory]
    [MemberData(nameof(GetMoveData))]
    public void ValidFigureMove(ChessFigure figure, string start, string end)
    {
        CheckerBoardPosition.TryParse(start, null, out var resultStart);
        Assert.NotNull(resultStart);
        
        CheckerBoardPosition.TryParse(end, null, out var resultEnd);
        Assert.NotNull(resultEnd);
        
        bool result = figure.IsValidMove(resultStart, resultEnd);
        Assert.True(result);
    }
    
}