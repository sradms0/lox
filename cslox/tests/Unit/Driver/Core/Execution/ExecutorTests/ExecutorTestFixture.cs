using System;
using AwesomeAssertions;
using Lox.Driver.Abstractions.Execution;
using Lox.Driver.Abstractions.IO;
using Lox.Driver.Core.Execution;
using Lox.Tests.Common;
using Moq;
using NUnit.Framework;

namespace Lox.Tests.Unit.Driver.Core.Execution.ExecutorTests;

/// <summary>
/// The <see cref="Executor"/> test fixture.
/// </summary>
[TestFixture]
public abstract class ExecutorTestFixture : CommonTestBase
{
    /// <summary>
    /// The args to pass to <see cref="Executor.Execute(string[])"/>.
    /// </summary>
    protected string[] Args { get; set; } = null!;

    /// <summary>
    /// The mocked <see cref="IExitHandler"/>.
    /// </summary>
    protected Mock<IExitHandler> MockExitHandler { get; set; } = null!;

    /// <summary>
    /// The mocked <see cref="IPromptRunner"/>.
    /// </summary>
    protected Mock<IPromptRunner> MockPromptRunner { get; set; } = null!;

    /// <summary>
    /// The mocked <see cref="ISourceRunner"/>.
    /// </summary>
    protected Mock<ISourceRunner> MockSourceRunner { get; set; } = null!;

    /// <summary>
    /// The system-under-test (<see cref="Executor"/>)
    /// </summary>
    protected Executor Sut { get; set; } = null!;

    /// <summary>
    /// Initializes all dependencies used for test-data.
    /// </summary>
    protected void InitializeDataDependencies() => Args = [..CreateMany<string>()];

    /// <summary>
    /// Initializes all dependencies of <see cref="Executor"/>.
    /// </summary>
    protected void InitializeMockDependencies()
    {
        MockExitHandler = new Mock<IExitHandler>();
        MockPromptRunner = new Mock<IPromptRunner>();
        MockSourceRunner = new Mock<ISourceRunner>();
    }

    /// <summary>
    /// Initializes the Sut (<see cref="Executor"/>).
    /// </summary>
    protected void InitializeSystemUnderTest()
    {
        Sut = new Executor(MockExitHandler.Object, MockPromptRunner.Object, MockSourceRunner.Object);
    }

    /// <summary>
    /// Initializes the Sut (<see cref="Executor"/>).
    /// </summary>
    protected void InitializeDependencies()
    {
        InitializeDataDependencies();
        InitializeMockDependencies();
        InitializeSystemUnderTest();
    }

    /// <summary>
    /// Runs the <see cref="Action"/> that expects <see cref="Executor"/> initialization.
    /// Asserts whether the <see cref="Executor(IExitHandler, IPromptRunner, ISourceRunner)"/> throws on initialization based on dependency values being `null`.
    /// </summary>
    /// <param name="initializeAction">The initializer of <see cref="PromptRunner(IInput, ISourceRunner)"/></param>
    /// <param name="isIExitHandlerNull">Whether <see cref="IExitHandler"/> is a `null` argument for <see cref="Executor(IExitHandler, IPromptRunner, ISourceRunner)"/>.</param>
    /// <param name="isIPromptRunnerNull">Whether <see cref="IPromptRunner"/> is a `null` argument for <see cref="Executor(IExitHandler, IPromptRunner, ISourceRunner)"/>.</param>
    /// <param name="isISourceRunnerNull">Whether <see cref="ISourceRunner"/> is a `null` argument for <see cref="Executor(IExitHandler, IPromptRunner, ISourceRunner)"/>.</param>
    protected void RunAndAssertInitialization(Action initializeAction, bool isIExitHandlerNull, bool isIPromptRunnerNull,bool isISourceRunnerNull)
    {
        var initializeShould = initializeAction.Should();

        if (isIExitHandlerNull || isIPromptRunnerNull || isISourceRunnerNull)
        {
            var expectedCount = 0;
            if (isIExitHandlerNull)
            {
                expectedCount++;
            }
            if (isIPromptRunnerNull)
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
}
