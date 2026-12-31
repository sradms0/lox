namespace Lox.Driver.Abstractions.Execution;

/// <summary>
/// Runs Lox prompts.
/// </summary>
public interface IPromptRunner
{
    /// <summary>
    /// Runs an Interactive prompt, awaiting a Lox-based response.
    /// </summary>
    void Run();
}
