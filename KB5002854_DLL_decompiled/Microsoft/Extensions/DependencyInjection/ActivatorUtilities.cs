using System;
using Microsoft.Extensions.Internal;

namespace Microsoft.Extensions.DependencyInjection;

public static class ActivatorUtilities
{
	public static object CreateInstance(IServiceProvider provider, Type instanceType, params object[] parameters)
	{
		return Microsoft.Extensions.Internal.ActivatorUtilities.CreateInstance(provider, instanceType, parameters);
	}

	public static ObjectFactory CreateFactory(Type instanceType, Type[] argumentTypes)
	{
		return Microsoft.Extensions.Internal.ActivatorUtilities.CreateFactory(instanceType, argumentTypes).Invoke;
	}

	public static T CreateInstance<T>(IServiceProvider provider, params object[] parameters)
	{
		return Microsoft.Extensions.Internal.ActivatorUtilities.CreateInstance<T>(provider, parameters);
	}

	public static T GetServiceOrCreateInstance<T>(IServiceProvider provider)
	{
		return Microsoft.Extensions.Internal.ActivatorUtilities.GetServiceOrCreateInstance<T>(provider);
	}

	public static object GetServiceOrCreateInstance(IServiceProvider provider, Type type)
	{
		return Microsoft.Extensions.Internal.ActivatorUtilities.GetServiceOrCreateInstance(provider, type);
	}
}
