namespace AnroveTeledoc.IntegrationTests.Infrastructure;

[CollectionDefinition(Name)]
public sealed class IntegrationTestSuite : ICollectionFixture<IntegrationTestsWebFactory>
{
    public const string Name = "Integration tests";
}
