using Autofac;

using Gideon.Automation.RestSharp.Domain.Users;
using Gideon.Automation.RestSharp.Model.Domain.Users;
using Gideon.Automation.RestSharp.Model.Platform.Communication;
using Gideon.Automation.RestSharp.Platform.Communication;

using Microsoft.Extensions.Configuration;

using RestSharp;

namespace Gideon.Automation.RestSharp.Bootstrap;

public static class Bootstrapper
{
    public static void Register(ContainerBuilder builder)
    {
        builder.Register(_ => CreateClient()).As<IRestClient>().InstancePerLifetimeScope();
        builder.RegisterType<Client>().As<IClient>().InstancePerLifetimeScope();
        builder.RegisterType<UsersApiClient>().As<IUsersApiClient>();
        builder.RegisterType<UsersSteps>().As<IUsersSteps>();
    }

    private static RestClient CreateClient()
    {
        var config = new ConfigurationBuilder().AddJsonFile("env.demo.json").Build();
        var options = new RestClientOptions(config["EnvironmentUri"]!);
        var live = Environment.GetEnvironmentVariable("REQRES_LIVE") == "1";
        if (!live)
            options.ConfigureMessageHandler = _ => new UsersHandler();

        var client = new RestClient(options);
        if (live && Environment.GetEnvironmentVariable("REQRES_API_KEY") is { Length: > 0 } key)
            client.AddDefaultHeader("x-api-key", key);
        return client;
    }
}
