using System;
using System.Collections.Generic;
using System.Linq;
using Lox.Driver.Abstractions.Execution;
using Lox.Driver.Abstractions.IO;

namespace Lox.Driver.Core.Execution;

/// <summary>
/// <inheritdoc/>
/// </summary>
public class Executor : IExecutor
{
    private readonly IExitHandler _exitHandler;

    private readonly IPromptRunner _promptRunner;

    private readonly ISourceRunner _sourceRunner;

    /// <summary>
    /// The <see cref="Executor"/> constructor.
    /// </summary>
    /// <param name="exitHandler">The <see cref="IExitHandler"/> implementation for graceful exiting.</param>
    /// <param name="promptRunner">The <see cref="IPromptRunner"/> implementation for running Lox prompts.</param>
    /// <param name="sourceRunner">The <see cref="ISourceRunner"/> implementation for running Lox source-code.</param>
    public Executor(IExitHandler exitHandler, IPromptRunner promptRunner, ISourceRunner sourceRunner)
    {
        GuardAgainstConstructorDependencies(exitHandler, promptRunner, sourceRunner);
        _exitHandler = exitHandler;
        _promptRunner = promptRunner;
        _sourceRunner = sourceRunner;
    }

    /// <inheritdoc/>
    public void Execute(string[] args)
    {
        if (args.Length > 1)
        {
            Console.WriteLine("Usage: cslox [script]");
            const int InvalidUsageCode = 64;
            _exitHandler.Exit(InvalidUsageCode);
        }
        else if (args.Length == 1)
        {
            _sourceRunner.Run(args[0]);
        }
        else
        {
            _promptRunner.Run();
        }
    }

    private void GuardAgainstConstructorDependencies(IExitHandler exitHandler, IPromptRunner promptRunner, ISourceRunner sourceRunner)
    {
        List<ArgumentNullException> argumentNullExceptions = [];
        if (exitHandler == null)
        {
            argumentNullExceptions.Add(new ArgumentNullException(nameof(exitHandler)));
        }

        if (promptRunner == null)
        {
            argumentNullExceptions.Add(new ArgumentNullException(nameof(promptRunner)));
        }

        if (sourceRunner == null)
        {
            argumentNullExceptions.Add(new ArgumentNullException(nameof(sourceRunner)));
        }

        if (argumentNullExceptions.Any())
        {
            throw new AggregateException(argumentNullExceptions);
        }
    }
}
