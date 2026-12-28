using System.Collections.Generic;
using AutoFixture;

namespace Lox.Tests.Common;

/// <summary>
/// A test base to inherit for testing assistance, such as hydrated instantiations.
/// </summary>
public abstract class CommonTestBase
{
    private readonly IFixture _fixture = new Fixture();

    /// <summary>
    /// Creates a hydrated instance of T.
    /// </summary>
    /// <typeparam name="T">The type of instance to create.</typeparam>
    /// <returns>The instance of T.</returns>
    protected T Create<T>() => _fixture.Create<T>();

    /// <summary>
    /// Creates a hydrated enumerable of T.
    /// </summary>
    /// <typeparam name="T">The enumerable type of instance to create.</typeparam>
    /// <param name="count">The amount of T instances to create; default is 3.</param>
    /// <returns>The enumerable instance of T.</returns>
    protected IEnumerable<T> CreateMany<T>(int count = 3) => _fixture.CreateMany<T>(count);

    /// <summary>
    /// Adds customization to what T is allowed to generate.
    /// </summary>
    /// <typeparam name="T">The type of instance that is customized.</typeparam>
    /// <param name="source">The allowed customization instances.</param>
    protected void AddCustomization<T>(IEnumerable<T> source)
    {
        _fixture.Customizations.Add(new ElementsBuilder<T>(source));
    }

    /// <summary>
    /// Clears all customizations of all types.
    /// </summary>
    protected void ClearCustomizations() => _fixture.Customizations.Clear();
}
