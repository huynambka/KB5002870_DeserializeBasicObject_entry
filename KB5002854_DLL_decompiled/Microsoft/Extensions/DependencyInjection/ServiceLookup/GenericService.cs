using System;
using System.Reflection;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal class GenericService : IGenericService
{
	private readonly ServiceDescriptor _descriptor;

	public ServiceLifetime Lifetime => _descriptor.Lifetime;

	public GenericService(ServiceDescriptor descriptor)
	{
		_descriptor = descriptor;
	}

	public IService GetService(Type closedServiceType)
	{
		Type[] genericTypeArguments = closedServiceType.GetTypeInfo().GenericTypeArguments;
		Type implementationType = _descriptor.ImplementationType.MakeGenericType(genericTypeArguments);
		return new Service(new ServiceDescriptor(closedServiceType, implementationType, Lifetime));
	}
}
