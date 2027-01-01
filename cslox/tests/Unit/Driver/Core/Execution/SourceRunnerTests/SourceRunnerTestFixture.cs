using System.Collections.Generic;
using Lox.Driver.Core.Execution;
using Lox.Frontend.Abstractions.Lexing;
using Lox.Frontend.Abstractions.Syntax;
using Lox.Tests.Common;
using Moq;
using NUnit.Framework;

namespace Lox.Tests.Unit.Driver.Core.Execution.SourceRunnerTests;

/// <summary>
/// The <see cref="SourceRunner"/> test fixture.
/// </summary>
[TestFixture]
public abstract class SourceRunnerTestFixture : CommonTestBase
{
    /// <summary>
    /// The source to pass to the mocked <see cref="ILexer.ReadTokens(string)"/>.
    /// </summary>
    protected string Source { get; private set; } = null!;


    /// <summary>
    /// The series of <see cref="Token"/>s for a mocked <see cref="ILexer.ReadTokens(string)"/> to return.
    /// </summary>
    protected List<Token> Tokens { get; private set; } = null!;

    /// <summary>
    /// The <see cref="ILexer"/> mock.
    /// </summary>
    protected Mock<ILexer> MockLexer { get; private set; } = null!;

    /// <summary>
    /// The system-under-test (<see cref="SourceRunner"/>).
    /// </summary>
    protected SourceRunner Sut { get; set; } = null!;

    /// <summary>
    /// Initializes all dependencies used for test-data.
    /// </summary>
    protected void InitializeDataDependencies()
    {
        Source = Create<string>();
        Tokens = [..CreateMany<Token>()];
    }

    /// <summary>
    /// Initializes all dependencies of <see cref="SourceRunner"/>.
    /// </summary>
    protected void InitializeMockDependencies() => MockLexer = new Mock<ILexer>();

    /// <summary>
    /// Sets up all mock dependency behaviors.
    /// </summary>
    protected void SetupMockBehaviors()
    {
        MockLexer
            .Setup(lexer => lexer.ReadTokens(Source))
            .Returns(() => Tokens);
    }

    /// <summary>
    /// Initializes the Sut (<see cref="SourceRunner"/>).
    /// </summary>
    protected void InitializeSut() => Sut = new SourceRunner(MockLexer.Object);

    /// <summary>
    /// Initializes the system-under-test and its dependencies.
    /// </summary>
    protected void InitializeDependencies()
    {
        InitializeDataDependencies();
        InitializeMockDependencies();
        SetupMockBehaviors();
        InitializeSut();
    }

    /// <summary>
    /// Arranges how many tokens are populated to the <see cref="Tokens"/> collection.
    /// </summary>
    /// <param name="hasNoTokens">Whether no tokens are created.</param>
    /// <param name="hasOneToken">Whether one token is created.</param>
    /// <param name="hasManyTokens">Whether many tokens are created.</param>
    protected void ArrangeTokenCreation(bool hasNoTokens, bool hasOneToken, bool hasManyTokens)
    {
        if (hasNoTokens)
        {
            Tokens = [];
        }
        else if (hasOneToken)
        {
            Tokens = [Tokens[0]];
        }
        else if (hasManyTokens)
        {
            Tokens = Tokens[..^1];
        }
    }
}
