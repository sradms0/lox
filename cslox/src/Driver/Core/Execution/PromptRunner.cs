using System;
using Lox.Driver.Abstractions.Execution;
using Lox.Driver.Abstractions.IO;

namespace Lox.Driver.Core.Execution;

/// <inheritdoc/>
public class PromptRunner : IPromptRunner
{
    /// <summary>
    /// The <see cref="PromptRunner"/> constructor.
    /// </summary>
    /// <param name="input">The <see cref="IInput"/> implementation used for reading a Lox line</param>
    /// <param name="sourceRunner">The <see cref="ISourceRunner"/> implementation used for running a line of Lox.</param>
    public PromptRunner(IInput input, ISourceRunner sourceRunner) => throw new NotImplementedException();

    /// <inheritdoc/>
    public void Run() => throw new NotImplementedException();
}
