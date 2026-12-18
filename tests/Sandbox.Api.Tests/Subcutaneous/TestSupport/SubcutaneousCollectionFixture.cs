using System.Text.RegularExpressions;
using NSubstitute;
using Sandbox.Email;

namespace Sandbox.Api.Tests.Subcutaneous.TestSupport;

[CollectionDefinition(nameof(SubcutaneousCollectionFixture))]
public sealed class SubcutaneousCollectionFixture : ICollectionFixture<SandboxWebApplicationFactory>;
