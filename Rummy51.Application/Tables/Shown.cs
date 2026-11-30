namespace Rummy51.Application.Tables;

/// <summary>Rule 11.7: what a table is being shown of the hand that has ended.</summary>
public enum Shown
{
    Nothing,

    /// <summary>The table as the last turn left it, with nothing laid over it.</summary>
    Board,

    /// <summary>What everybody was still holding.</summary>
    Hands
}
