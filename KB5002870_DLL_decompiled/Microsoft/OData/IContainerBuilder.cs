using System;

namespace Microsoft.OData;

public interface IContainerBuilder
{
	IContainerBuilder AddService(ServiceLifetime lifetime, Type serviceType, Type implementationType);

	IContainerBuilder AddService(ServiceLifetime lifetime, Type serviceType, Func<IServiceProvider, object> implementationFactory);

	IServiceProvider BuildContainer();
}
