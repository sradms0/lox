using System;
using Lox.Driver.Abstractions.Execution;
using Lox.Driver.Abstractions.IO;

namespace Lox.Driver.Core.Execution;

/// <summary>
/// <inheritdoc/>
/// </summary>
/// <param name="exitHandler">The <see cref="IExitHandler"/> implementation for graceful exiting.</param>
/// <param name="promptRunner">The <see cref="IPromptRunner"/> implementation for running Lox prompts.</param>
/// <param name="sourceRunner">The <see cref="ISourceRunner"/> implementation for running Lox source-code.</param>
#pragma warning disable
public class Executor(IExitHandler exitHandler, IPromptRunner promptRunner, ISourceRunner sourceRunner) : IExecutor
{
    /// <inheritdoc/>
    public void Execute(string[] args) => throw new NotImplementedException();
}


