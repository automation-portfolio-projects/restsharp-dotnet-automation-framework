using Autofac;

using Gideon.Automation.RestSharp.Bootstrap;

using Reqnroll;
using Reqnroll.Autofac;

namespace Gideon.Automation.RestSharp.Tests.Hooks;

public static class TestDependencies
{
    [ScenarioDependencies]
    public static ContainerBuilder CreateContainerBuilder()
    {
        var builder = new ContainerBuilder();
        Bootstrapper.Register(builder);
        builder.RegisterAssemblyTypes(typeof(TestDependencies).Assembly)
            .Where(type => type.IsDefined(typeof(BindingAttribute), false))
            .InstancePerLifetimeScope();
        return builder;
    }
}
