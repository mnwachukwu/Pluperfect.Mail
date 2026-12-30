using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Shouldly;

namespace Pluperfect.Mail.Tests;

[TestFixture]
public sealed class RegistrationTests
{
    [Test]
    public void Registration_selects_Postmark_when_only_a_server_token_is_set()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddPluperfectMail(Configuration(("Mail:ServerToken", "not-a-real-token")));

        using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<IMailer>().ShouldBeOfType<PostmarkMailer>();
    }

    [Test]
    public void Registration_refuses_a_configuration_with_no_transport_at_all()
    {
        var services = new ServiceCollection();
        services.AddLogging();

        Should.Throw<InvalidOperationException>(
            () => services.AddPluperfectMail(Configuration()));
    }

    private static IConfiguration Configuration(params (string Key, string Value)[] values) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(values.Select(v => new KeyValuePair<string, string?>(v.Key, v.Value)))
            .Build();
}
