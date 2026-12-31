namespace Lox.Driver.Abstractions.Execution;

/// <summary>
/// Run Lox source code.
/// </summary>
public interface ISourceRunner
{
    /// <summary>
    /// Runs Lox source code.
    /// </summary>
    /// <param name="source">The source code to run.</param>
    void Run(string source);
}


