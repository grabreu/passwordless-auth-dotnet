using System.Text.RegularExpressions;
using NSubstitute;
using Sandbox.Email;

namespace Sandbox.SubcutaneousTests.TestSupport;

[CollectionDefinition(nameof(SubcutaneousCollectionFixture))]
public sealed class SubcutaneousCollectionFixture : ICollectionFixture<SandboxWebApplicationFactory>;
