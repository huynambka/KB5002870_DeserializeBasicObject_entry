using System;
using System.Collections.Generic;

namespace Microsoft.OData;

internal static class ServiceProviderExtensions
{
	public static T GetService<T>(this IServiceProvider container)
	{
		return (T)container.GetService(typeof(T));
	}

	public static object GetRequiredService(this IServiceProvider container, Type serviceType)
	{
		object service = container.GetService(serviceType);
		if (service == null)
		{
			throw new ODataException(Strings.ServiceProviderExtensions_NoServiceRegistered(serviceType));
		}
		return service;
	}

	public static T GetRequiredService<T>(this IServiceProvider container)
	{
		return (T)container.GetRequiredService(typeof(T));
	}

	public static IEnumerable<T> GetServices<T>(this IServiceProvider container)
	{
		return container.GetRequiredService<IEnumerable<T>>();
	}

	public static IEnumerable<object> GetServices(this IServiceProvider container, Type serviceType)
	{
		Type serviceType2 = typeof(IEnumerable<>).MakeGenericType(serviceType);
		return (IEnumerable<object>)container.GetRequiredService(serviceType2);
	}

	public static TService GetServicePrototype<TService>(this IServiceProvider container)
	{
		return container.GetRequiredService<ServicePrototype<TService>>().Instance;
	}
}
