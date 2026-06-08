using System.Collections.Generic;
using System.Web.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;

namespace System.Web.OData;

public class DefaultContainerBuilder : IContainerBuilder
{
	private readonly IServiceCollection services = (IServiceCollection)new ServiceCollection();

	public virtual IContainerBuilder AddService(ServiceLifetime lifetime, Type serviceType, Type implementationType)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		if (serviceType == null)
		{
			throw Error.ArgumentNull("serviceType");
		}
		if (implementationType == null)
		{
			throw Error.ArgumentNull("implementationType");
		}
		((ICollection<ServiceDescriptor>)services).Add(new ServiceDescriptor(serviceType, implementationType, TranslateServiceLifetime(lifetime)));
		return (IContainerBuilder)(object)this;
	}

	public IContainerBuilder AddService(ServiceLifetime lifetime, Type serviceType, Func<IServiceProvider, object> implementationFactory)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		if (serviceType == null)
		{
			throw Error.ArgumentNull("serviceType");
		}
		if (implementationFactory == null)
		{
			throw Error.ArgumentNull("implementationFactory");
		}
		((ICollection<ServiceDescriptor>)services).Add(new ServiceDescriptor(serviceType, implementationFactory, TranslateServiceLifetime(lifetime)));
		return (IContainerBuilder)(object)this;
	}

	public virtual IServiceProvider BuildContainer()
	{
		return ServiceCollectionContainerBuilderExtensions.BuildServiceProvider(services);
	}

	private static ServiceLifetime TranslateServiceLifetime(ServiceLifetime lifetime)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected I4, but got Unknown
		return (ServiceLifetime)((int)lifetime switch
		{
			1 => 1, 
			0 => 0, 
			_ => 2, 
		});
	}
}
