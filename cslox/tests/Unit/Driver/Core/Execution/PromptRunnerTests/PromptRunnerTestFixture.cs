using System;
using System.IO;
using System.Linq;
using AwesomeAssertions;
using Lox.Driver.Abstractions.Execution;
using Lox.Driver.Abstractions.IO;
using Lox.Driver.Core.Execution;
using Lox.Tests.Common;
using Moq;
using NUnit.Framework;

namespace Lox.Tests.Unit.Driver.Core.Execution.PromptRunnerTests;

/// <summary>
/// <see cref="PromptRunner"/> test fixture.
/// </summary>
[TestFixture]
public abstract class PromptRunnerTestFixture : CommonTestBase
{
    /// <summary>
    /// The expected prompt string prefix of the system-under-test.
    /// </summary>
    protected const string ExpectedPromptOutputString = "> ";

    /// <summary>
    /// The current line read by the mocked version of <see cref="IInput.ReadLine()"/>.
    /// </summary>
    protected string LineRead { get; private set; } = null!;

    /// <summary>
    /// The <see cref="IInput"/> mock.
    /// </summary>
    protected Mock<IInput> MockInput { get; set; } = null!;

    /// <summary>
    /// The <see cref="ISourceRunner"/> mock.
    /// </summary>
    protected Mock<ISourceRunner> MockSourceRunner { get; set; } = null!;

    /// <summary>
    /// The system-under-test (<see cref="PromptRunner"/>).
    /// </summary>
    protected PromptRunner Sut { get; set; } = null!;


    /// <summary>
    /// Initializes all dependencies used for test-data.
    /// </summary>
    protected void InitializeDataDependencies() => LineRead = Create<string>();

    /// <summary>
    /// Initializes all dependencies of <see cref="PromptRunner"/>.
    /// </summary>
    protected void InitializeMockDependencies()
    {
        MockInput = new Mock<IInput>();
        MockSourceRunner = new Mock<ISourceRunner>();
    }

    /// <summary>
    /// Initializes the Sut (<see cref="PromptRunner"/>).
    /// </summary>
    protected void InitializeSut() => Sut = new PromptRunner(MockInput.Object, MockSourceRunner.Object);

    /// <summary>
    /// Initializes the system-under-test and its dependencies.
    /// </summary>
    protected void InitializeDependencies()
    {
        InitializeDataDependencies();
        InitializeMockDependencies();
        InitializeSut();
    }


    /// <summary>
    /// Arrangement for the <see cref="PromptRunner.Run()"/> unit tests.
    /// <see cref="Console.SetOut(TextWriter)"/> is called to collect standard output expected during the run.
    /// </summary>
    /// <param name="hasOneLineRead">Whether one line was read by <see cref="IInput.ReadLine()"/>.</param>
    /// <param name="hasManyLinesRead">Whether more than one line was read by <see cref="IInput.ReadLine()"/>.</param>
    /// <returns>The expectations of the <see cref="PromptRunner.Run()"/> invocation.</returns>
    protected ExpectedRunArrangement ArrangeForRun(bool hasOneLineRead, bool hasManyLinesRead)
    {
        var expectedMockInputCallCount =
            SetupMockInputReadLineAndDetermineExpectedCallCount(hasOneLineRead, hasManyLinesRead);

        var consoleOutStringWriter = new StringWriter();
        Console.SetOut(consoleOutStringWriter);

        var expectedPromptOutput = Enumerable.Range(0, expectedMockInputCallCount)
            .Select(_ => ExpectedPromptOutputString)
            .Aggregate((accumulator, current) => accumulator + current);

        var expectedMockSourceRunnerCallCount = expectedMockInputCallCount - 1;

        return new ExpectedRunArrangement(expectedMockInputCallCount, expectedMockSourceRunnerCallCount, expectedPromptOutput, consoleOutStringWriter);
    }

    /// <summary>
    /// Runs the <see cref="Action"/> that expects <see cref="PromptRunner"/> initialization.
    /// Asserts whether the <see cref="PromptRunner(IInput, ISourceRunner)"/> throws on initialization based on dependency values being `null`.
    /// </summary>
    /// <param name="initializeAction">The initializer of <see cref="PromptRunner(IInput, ISourceRunner)"/></param>
    /// <param name="isIInputNull">Whether <see cref="IInput"/> is a `null` argument for <see cref="PromptRunner(IInput, ISourceRunner)"/>.</param>
    /// <param name="isISourceRunnerNull">Whether <see cref="ISourceRunner"/> is a `null` argument for <see cref="PromptRunner(IInput, ISourceRunner)"/>.</param>
    protected void RunAndAssertInitializtion(Action initializeAction, bool isIInputNull, bool isISourceRunnerNull)
    {
        var initializeShould = initializeAction.Should();

        if (isIInputNull || isISourceRunnerNull)
        {
            var expectedCount = 0;
            if (isIInputNull)
            {
                expectedCount++;
            }
            if (isISourceRunnerNull)
            {
                expectedCount++;
            }

            var aggregateException = initializeShould.Throw<AggregateException>().Which;
            var innerExceptionsShould = aggregateException.InnerExceptions.Should();
            innerExceptionsShould.HaveCount(expectedCount);
            innerExceptionsShould.ContainItemsAssignableTo<ArgumentNullException>();
        }
        else
        {
            initializeShould.NotThrow();
        }
    }

    /// <summary>
    /// Adds behavior to and determines call count from the mocked <see cref="IInput.ReadLine()"/>.
    /// </summary>
    /// <param name="hasOneLineRead">Whether one line was read by <see cref="IInput.ReadLine()"/>.</param>
    /// <param name="hasManyLinesRead">Whether more than one line was read by <see cref="IInput.ReadLine()"/>.</param>
    /// <returns>The expected call count of <see cref="IInput.ReadLine()"/></returns>
    private int SetupMockInputReadLineAndDetermineExpectedCallCount(bool hasOneLineRead, bool hasManyLinesRead)
    {
        var expectedexpectedCallCount = 1;
        var setupSequence = MockInput.SetupSequence(input => input.ReadLine());

        if (hasOneLineRead)
        {
            setupSequence.Returns(LineRead);
            expectedexpectedCallCount++;
        }
        else if (hasManyLinesRead)
        {
            setupSequence.Returns(LineRead).Returns(LineRead);
            expectedexpectedCallCount += 2;
        }
        setupSequence.Returns((string?)null);

        return expectedexpectedCallCount;
    }

    /// <summary>
    /// The arrangement for expected <see cref="PromptRunner.Run()"/> dependency returns and invocation counts.
    /// </summary>
    /// <param name="ExpectedMockInputCallCount">How many times <see cref="IInput.ReadLine()"/> was called.</param>
    /// <param name="ExpectedMockSourceRunnerCallCount">How many times <see cref="ISourceRunner.Run(string)"/> was called.</param>
    /// <param name="ExpectedPromptOutput">What the expected <see cref="Console.Out"/> value was.</param>
    /// <param name="ConsoleOutStringWriter">The <see cref="StringWriter"/> that collects standard output during <see cref="PromptRunner.Run()"/>.</param>
    protected readonly record struct ExpectedRunArrangement
    (
        int ExpectedMockInputCallCount,
        int ExpectedMockSourceRunnerCallCount,
        string ExpectedPromptOutput,
        StringWriter ConsoleOutStringWriter
    );
}
