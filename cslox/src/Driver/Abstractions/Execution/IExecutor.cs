namespace Lox.Driver.Abstractions.Execution;

/// <summary>
/// The entry point for running Lox source-code.
/// </summary>
public interface IExecutor
{

    /// <summary>
    /// Decides how Lox source-code is executed. This may be through a script or through a prompt.
    /// </summary>
    /// <param name="args">The args to determine how Lox code will be executed.</param>
    void Execute(string[] args);
}
