namespace Cirreum.SecretsProvider.Tests;

using Cirreum.SecretsProvider.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Trace;

/// <summary>
/// Unit tests for the secrets provider registrar's collection-scoped registration
/// guards: duplicate instance keys and duplicate endpoints are rejected within one
/// composition but never across compositions (multiple hosts in one process are
/// isolated).
/// </summary>
public class SecretsProviderRegistrarTests {

	[Fact]
	public void RegisterInstance_DuplicateKeyInSameCollection_Throws() {
		var services = new ServiceCollection();
		new TestSecretsRegistrar()
			.RegisterInstance("vault", CreateInstance("https://one.vault.example"), services, new ConfigurationBuilder());

		var act = () => new TestSecretsRegistrar()
			.RegisterInstance("vault", CreateInstance("https://two.vault.example"), services, new ConfigurationBuilder());

		act.Should().Throw<InvalidOperationException>()
			.WithMessage("*vault*");
	}

	[Fact]
	public void RegisterInstance_SameKeyInFreshCollection_DoesNotThrow() {
		// Two hosts composed in one process must be isolated: the guard is
		// collection-scoped, not process-global.
		new TestSecretsRegistrar()
			.RegisterInstance("vault", CreateInstance("https://one.vault.example"), new ServiceCollection(), new ConfigurationBuilder());

		var act = () => new TestSecretsRegistrar()
			.RegisterInstance("vault", CreateInstance("https://one.vault.example"), new ServiceCollection(), new ConfigurationBuilder());

		act.Should().NotThrow();
	}

	[Fact]
	public void RegisterInstance_DuplicateEndpointInSameCollection_Throws() {
		var services = new ServiceCollection();
		new TestSecretsRegistrar()
			.RegisterInstance("primary", CreateInstance("https://shared.vault.example"), services, new ConfigurationBuilder());

		var act = () => new TestSecretsRegistrar()
			.RegisterInstance("secondary", CreateInstance("https://shared.vault.example"), services, new ConfigurationBuilder());

		act.Should().Throw<InvalidOperationException>()
			.WithMessage("*endpoint*");
	}

	[Fact]
	public void RegisterInstance_SameEndpointInFreshCollection_DoesNotThrow() {
		new TestSecretsRegistrar()
			.RegisterInstance("primary", CreateInstance("https://shared.vault.example"), new ServiceCollection(), new ConfigurationBuilder());

		var act = () => new TestSecretsRegistrar()
			.RegisterInstance("secondary", CreateInstance("https://shared.vault.example"), new ServiceCollection(), new ConfigurationBuilder());

		act.Should().NotThrow();
	}

	[Theory]
	[InlineData("")]
	[InlineData("   ")]
	public void RegisterInstance_MissingEndpoint_NamesTheInstance(string endpoint) {
		var act = () => new TestSecretsRegistrar()
			.RegisterInstance("vault", CreateInstance(endpoint), new ServiceCollection(), new ConfigurationBuilder());

		act.Should().Throw<InvalidOperationException>()
			.WithMessage("*Endpoint*vault*");
	}

	[Fact]
	public void RegisterInstance_InvalidSettings_AddsNoSecrets() {
		var builder = new ConfigurationBuilder();
		var settings = CreateInstance("https://one.vault.example");
		settings.Identifier = "invalid";

		var act = () => new TestSecretsRegistrar()
			.RegisterInstance("vault", settings, new ServiceCollection(), builder);

		act.Should().Throw<InvalidOperationException>();
		builder.Sources.Should().BeEmpty();
	}

	[Fact]
	public void Register_InstancesBoundFromConfiguration_LastNameWins() {
		var configuration = new ConfigurationManager();
		configuration.AddInMemoryCollection([
			new("Secrets:Instances:zeta:Endpoint", "https://zeta"),
			new("Secrets:Instances:alpha:Endpoint", "https://alpha"),
		]);
		var settings = configuration.GetSection("Secrets").Get<TestSecretsSettings>()!;

		new TestSecretsRegistrar().Register(settings, new ServiceCollection(), configuration);

		configuration["Shared"].Should().Be("https://zeta");
	}

	[Fact]
	public void Register_SecretOverridesAnEarlierValue() {
		var configuration = new ConfigurationManager();
		configuration.AddInMemoryCollection([new("Shared", "from the environment")]);
		var settings = new TestSecretsSettings { Instances = { ["vault"] = CreateInstance("https://one") } };

		new TestSecretsRegistrar().Register(settings, new ServiceCollection(), configuration);

		configuration["Shared"].Should().Be("https://one");
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public void Register_AddsTracingOnlyWhenEnabled(bool tracing) {
		var services = new ServiceCollection();
		var settings = new TestSecretsSettings {
			Tracing = tracing,
			Instances = { ["vault"] = CreateInstance("https://one") },
		};

		new TestSecretsRegistrar().Register(settings, services, new ConfigurationBuilder());

		services.Any(d => d.ServiceType == typeof(TracerProvider)).Should().Be(tracing);
	}

	[Fact]
	public void Register_DisabledInstance_IsSkipped() {
		var configuration = new ConfigurationManager();
		configuration.AddInMemoryCollection([
			new("Secrets:Instances:one:Endpoint", "https://one"),
			new("Secrets:Instances:two:Endpoint", "https://two"),
			new("Secrets:Instances:two:Enabled", "false"),
		]);
		var settings = configuration.GetSection("Secrets").Get<TestSecretsSettings>()!;

		new TestSecretsRegistrar().Register(settings, new ServiceCollection(), configuration);

		configuration["Shared"].Should().Be("https://one");
	}

	[Fact]
	public void Register_DisabledInstance_IsNotValidated() {
		var settings = new TestSecretsSettings {
			Instances = {
				["one"] = CreateInstance("https://one"),
				["same"] = CreateInstance("https://one", enabled: false),
				["blank"] = CreateInstance("", enabled: false),
			}
		};

		var act = () => new TestSecretsRegistrar().Register(settings, new ServiceCollection(), new ConfigurationBuilder());

		act.Should().NotThrow();
	}

	[Fact]
	public void Register_OnlyDisabledInstances_RegistersNothing() {
		var services = new ServiceCollection();
		var builder = new ConfigurationBuilder();
		var settings = new TestSecretsSettings { Instances = { ["vault"] = CreateInstance("https://one", enabled: false) } };

		new TestSecretsRegistrar().Register(settings, services, builder);

		services.Should().BeEmpty();
		builder.Sources.Should().BeEmpty();
	}

	[Fact]
	public void Instance_IsEnabledByDefault() {
		new SecretsProviderInstanceSettings().Enabled.Should().BeTrue();
	}

	[Fact]
	public void Register_NoInstances_RegistersNothing() {
		var services = new ServiceCollection();

		new TestSecretsRegistrar().Register(new TestSecretsSettings(), services, new ConfigurationBuilder());

		services.Should().BeEmpty();
	}

	private static SecretsProviderInstanceSettings CreateInstance(string endpoint, bool enabled = true) => new() {
		Endpoint = endpoint,
		Enabled = enabled,
	};

}
