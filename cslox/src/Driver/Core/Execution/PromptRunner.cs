using System;
using System.Collections.Generic;
using System.Linq;
using Lox.Driver.Abstractions.Execution;
using Lox.Driver.Abstractions.IO;

namespace Lox.Driver.Core.Execution;

/// <inheritdoc/>
public class PromptRunner : IPromptRunner
{
    private readonly IInput _input;

    private readonly ISourceRunner _sourceRunner;

    /// <summary>
    /// The <see cref="PromptRunner"/> constructor.
    /// </summary>
    /// <param name="input">The <see cref="IInput"/> implementation used for reading a Lox line</param>
    /// <param name="sourceRunner">The <see cref="ISourceRunner"/> implementation used for running a line of Lox.</param>
    public PromptRunner(IInput input, ISourceRunner sourceRunner)
    {
        GuardAgainstConstructorDependencies(input, sourceRunner);
        _input = input;
        _sourceRunner = sourceRunner;
    }

    /// <inheritdoc/>
    public void Run()
    {
        for (;;)
        {
            Console.Write("> ");
            var lineRead = _input.ReadLine();
            if (lineRead == null)
            {
                break;
            }

            _sourceRunner.Run(lineRead);
        }
    }

    private void GuardAgainstConstructorDependencies(IInput input, ISourceRunner sourceRunner)
    {
        List<ArgumentNullException> argumentNullExceptions = [];
        if (input == null)
        {
            argumentNullExceptions.Add(new ArgumentNullException(nameof(input)));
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
