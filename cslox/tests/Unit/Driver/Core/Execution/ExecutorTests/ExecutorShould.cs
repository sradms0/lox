using System;
using System.IO;
using AwesomeAssertions;
using Lox.Driver.Abstractions.Execution;
using Lox.Driver.Abstractions.IO;
using Lox.Driver.Core.Execution;
using Moq;
using NUnit.Framework;

namespace Lox.Tests.Unit.Driver.Core.Execution.ExecutorTests;

/// <summary>
/// <see cref="Executor"/> unit tests.
/// </summary>
public class ExecutorShould : ExecutorTestFixture
{
    /// <summary>
    /// Sets dependencies for <see cref="Executor"/> unit tests.
    /// </summary>
    [SetUp]
    public void SetUp() => InitializeDependencies();
    /// <summary>
    /// <see cref="Executor(IExitHandler, IPromptRunner, ISourceRunner)"/> unit tests.
    /// </summary>
    /// <param name="isIExitHandlerNull">Whether <see cref="IExitHandler"/> is a `null` argument for <see cref="Executor(IExitHandler, IPromptRunner, ISourceRunner)"/>.</param>
    /// <param name="isIPromptRunnerNull">Whether <see cref="IPromptRunner"/> is a `null` argument for <see cref="Executor(IExitHandler, IPromptRunner, ISourceRunner)"/>.</param>
    /// <param name="isISourceRunnerNull">Whether <see cref="ISourceRunner"/> is a `null` argument for <see cref="Executor(IExitHandler, IPromptRunner, ISourceRunner)"/>.</param>
    [TestCase(false, false, false)]
    [TestCase(true, false, false)]
    [TestCase(false, true, false)]
    [TestCase(false, false, true)]
    public void Initialize(bool isIExitHandlerNull,bool isIPromptRunnerNull,bool isISourceRunnerNull)
    {
        // Arrange
        // Act (define)
        void initialize()
        {
            Sut = new Executor
            (
                isIExitHandlerNull ? null! : MockExitHandler.Object,
                isIPromptRunnerNull ? null! : MockPromptRunner.Object,
                isISourceRunnerNull ? null! : MockSourceRunner.Object
            );
        }

        // Assert
        RunAndAssertInitialization(initialize, isIExitHandlerNull, isIPromptRunnerNull, isISourceRunnerNull);
    }

    /// <summary>
    /// <see cref="Executor.Execute(string[])"/> unit test with <see cref="IExitHandler"/> expectations.
    /// </summary>
    [Test]
    public void Execute_And_Exit_With_Output()
    {
        // Arrange
        var consoleOutStringWriter = new StringWriter();
        Console.SetOut(consoleOutStringWriter);

        const string ExpectedStandardOutput = "Usage: cslox [script]\n";
        string? resultingStandardOutput = null;
        const int ExpectedExitCode = 64;

        // Act (define)
        var execute = () => Sut.Execute(Args);

        // Assert
        execute.Should().NotThrow();
        resultingStandardOutput = consoleOutStringWriter.ToString();
        Console.SetOut(Console.Out);
        resultingStandardOutput.Should().Be(ExpectedStandardOutput);

        MockExitHandler.Verify(exitHandler => exitHandler.Exit(ExpectedExitCode), Times.Once);
        MockExitHandler.VerifyNoOtherCalls();
        MockPromptRunner.VerifyNoOtherCalls();
        MockSourceRunner.VerifyNoOtherCalls();
    }

    /// <summary>
    /// <see cref="Executor.Execute(string[])"/> unit test with <see cref="IPromptRunner"/> expectations.
    /// </summary>
    [Test]
    public void Execute_Prompt()
    {
        // Arrange
        Args = [];

        // Act (define)
        var execute = () => Sut.Execute(Args);

        // Assert
        execute.Should().NotThrow();
        MockPromptRunner.Verify(promptRunner => promptRunner.Run(), Times.Once);
        MockPromptRunner.VerifyNoOtherCalls();
        MockExitHandler.VerifyNoOtherCalls();
        MockSourceRunner.VerifyNoOtherCalls();
    }

    /// <summary>
    /// <see cref="Executor.Execute(string[])"/> unit test with <see cref="ISourceRunner"/> expectations.
    /// </summary>
    [Test]
    public void Execute_Source()
    {
        // Arrange
        var source = Args[0];
        Args = [source];

        // Act (define)
        var execute = () => Sut.Execute(Args);

        // Assert
        execute.Should().NotThrow();
        MockSourceRunner.Verify(sourceRunner => sourceRunner.Run(source), Times.Once);
        MockSourceRunner.VerifyNoOtherCalls();
        MockExitHandler.VerifyNoOtherCalls();
        MockPromptRunner.VerifyNoOtherCalls();
    }
}
