using System;
using AwesomeAssertions;
using Lox.Driver.Abstractions.Execution;
using Lox.Driver.Abstractions.IO;
using Lox.Driver.Core.Execution;
using Moq;
using NUnit.Framework;

namespace Lox.Tests.Unit.Driver.Core.Execution.PromptRunnerTests;

/// <summary>
/// <see cref="PromptRunner"/> unit tests.
/// </summary>
public class PromptRunnerShould : PromptRunnerTestFixture
{
    /// <summary>
    /// Sets dependencies for <see cref="PromptRunner"/> unit tests.
    /// </summary>
    [SetUp]
    public void SetUp() => InitializeDependencies();

    /// <summary>
    /// <see cref="PromptRunner(IInput, ISourceRunner)"/> unit tests.
    /// <param name="isIInputNull">Whether <see cref="IInput"/> is a `null` argument for <see cref="PromptRunner(IInput, ISourceRunner)"/>.</param>
    /// <param name="isISourceRunnerNull">Whether <see cref="ISourceRunner"/> is a `null` argument for <see cref="PromptRunner(IInput, ISourceRunner)"/>.</param>
    /// </summary>
    [TestCase(false, false)]
    [TestCase(true, false)]
    [TestCase(false, true)]
    [TestCase(true, true)]
    public void Initialize(bool isIInputNull, bool isISourceRunnerNull)
    {
        // Arrange
        // Act (define)
        void initialize()
        {
            Sut = new PromptRunner(isIInputNull ? null! : MockInput.Object,
                    isISourceRunnerNull ? null! : MockSourceRunner.Object);
        }

        // Assert
        RunAndAssertInitializtion(initialize, isIInputNull, isISourceRunnerNull);
    }

    /// <summary>
    /// <see cref="PromptRunner.Run"/> unit tests.
    /// </summary>
    /// <param name="hasOneLineRead">Whether one line was read by <see cref="IInput.ReadLine()"/>.</param>
    /// <param name="hasManyLinesRead">Whether more than one line was read by <see cref="IInput.ReadLine()"/>.</param>
    [TestCase(false, false)]
    [TestCase(true, false)]
    [TestCase(false, true)]
    public void Run(bool hasOneLineRead, bool hasManyLinesRead)
    {
        // Arrange
        var expectedRunArrangement = ArrangeForRun(hasOneLineRead, hasManyLinesRead);
        string? resultingStandardOutput = null;

        // Act (define)
        var run = Sut.Run;

        // Assert
        run.Should().NotThrow();
        resultingStandardOutput = expectedRunArrangement.ConsoleOutStringWriter.ToString();
        Console.SetOut(Console.Out);
        resultingStandardOutput.Should().Be(expectedRunArrangement.ExpectedPromptOutput);

        MockInput.Verify(input => input.ReadLine(), Times.Exactly(expectedRunArrangement.ExpectedMockInputCallCount));
        MockInput.VerifyNoOtherCalls();
        MockSourceRunner.Verify(sourceRunner => sourceRunner.Run(LineRead), Times.Exactly(expectedRunArrangement.ExpectedMockSourceRunnerCallCount));
        MockSourceRunner.VerifyNoOtherCalls();
    }
}
