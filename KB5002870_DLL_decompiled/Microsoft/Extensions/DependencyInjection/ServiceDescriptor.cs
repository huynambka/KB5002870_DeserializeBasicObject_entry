using System;
using System.Diagnostics;

namespace Microsoft.Extensions.DependencyInjection;

[DebuggerDisplay("Lifetime = {Lifetime}, ServiceType = {ServiceType}, ImplementationType = {ImplementationType}")]
public class ServiceDescriptor
{
	public ServiceLifetime Lifetime { get; }

	public Type ServiceType { get; }

	public Type ImplementationType { get; }

	public object ImplementationInstance { get; }

	public Func<IServiceProvider, object> ImplementationFactory { get; }

	public ServiceDescriptor(Type serviceType, Type implementationType, ServiceLifetime lifetime)
		: this(serviceType, lifetime)
	{
		if ((object)serviceType == null)
		{
			throw new ArgumentNullException("serviceType");
		}
		if ((object)implementationType == null)
		{
			throw new ArgumentNullException("implementationType");
		}
		ImplementationType = implementationType;
	}

	public ServiceDescriptor(Type serviceType, object instance)
		: this(serviceType, ServiceLifetime.Singleton)
	{
		if ((object)serviceType == null)
		{
			throw new ArgumentNullException("serviceType");
		}
		if (instance == null)
		{
			throw new ArgumentNullException("instance");
		}
		ImplementationInstance = instance;
	}

	public ServiceDescriptor(Type serviceType, Func<IServiceProvider, object> factory, ServiceLifetime lifetime)
		: this(serviceType, lifetime)
	{
		if ((object)serviceType == null)
		{
			throw new ArgumentNullException("serviceType");
		}
		if (factory == null)
		{
			throw new ArgumentNullException("factory");
		}
		ImplementationFactory = factory;
	}

	private ServiceDescriptor(Type serviceType, ServiceLifetime lifetime)
	{
		Lifetime = lifetime;
		ServiceType = serviceType;
	}

	internal Type GetImplementationType()
	{
		if ((object)ImplementationType != null)
		{
			return ImplementationType;
		}
		if (ImplementationInstance != null)
		{
			return ImplementationInstance.GetType();
		}
		if (ImplementationFactory != null)
		{
			return ImplementationFactory.GetType().GenericTypeArguments[1];
		}
		return null;
	}

	public static ServiceDescriptor Transient<TService, TImplementation>() where TService : class where TImplementation : class, TService
	{
		return Describe<TService, TImplementation>(ServiceLifetime.Transient);
	}

	public static ServiceDescriptor Transient(Type service, Type implementationType)
	{
		if ((object)service == null)
		{
			throw new ArgumentNullException("service");
		}
		if ((object)implementationType == null)
		{
			throw new ArgumentNullException("implementationType");
		}
		return Describe(service, implementationType, ServiceLifetime.Transient);
	}

	public static ServiceDescriptor Transient<TService, TImplementation>(Func<IServiceProvider, TImplementation> implementationFactory) where TService : class where TImplementation : class, TService
	{
		if (implementationFactory == null)
		{
			throw new ArgumentNullException("implementationFactory");
		}
		return Describe(typeof(TService), implementationFactory, ServiceLifetime.Transient);
	}

	public static ServiceDescriptor Transient<TService>(Func<IServiceProvider, TService> implementationFactory) where TService : class
	{
		if (implementationFactory == null)
		{
			throw new ArgumentNullException("implementationFactory");
		}
		return Describe(typeof(TService), implementationFactory, ServiceLifetime.Transient);
	}

	public static ServiceDescriptor Transient(Type service, Func<IServiceProvider, object> implementationFactory)
	{
		if ((object)service == null)
		{
			throw new ArgumentNullException("service");
		}
		if (implementationFactory == null)
		{
			throw new ArgumentNullException("implementationFactory");
		}
		return Describe(service, implementationFactory, ServiceLifetime.Transient);
	}

	public static ServiceDescriptor Scoped<TService, TImplementation>() where TService : class where TImplementation : class, TService
	{
		return Describe<TService, TImplementation>(ServiceLifetime.Scoped);
	}

	public static ServiceDescriptor Scoped(Type service, Type implementationType)
	{
		return Describe(service, implementationType, ServiceLifetime.Scoped);
	}

	public static ServiceDescriptor Scoped<TService, TImplementation>(Func<IServiceProvider, TImplementation> implementationFactory) where TService : class where TImplementation : class, TService
	{
		if (implementationFactory == null)
		{
			throw new ArgumentNullException("implementationFactory");
		}
		return Describe(typeof(TService), implementationFactory, ServiceLifetime.Scoped);
	}

	public static ServiceDescriptor Scoped<TService>(Func<IServiceProvider, TService> implementationFactory) where TService : class
	{
		if (implementationFactory == null)
		{
			throw new ArgumentNullException("implementationFactory");
		}
		return Describe(typeof(TService), implementationFactory, ServiceLifetime.Scoped);
	}

	public static ServiceDescriptor Scoped(Type service, Func<IServiceProvider, object> implementationFactory)
	{
		if ((object)service == null)
		{
			throw new ArgumentNullException("service");
		}
		if (implementationFactory == null)
		{
			throw new ArgumentNullException("implementationFactory");
		}
		return Describe(service, implementationFactory, ServiceLifetime.Scoped);
	}

	public static ServiceDescriptor Singleton<TService, TImplementation>() where TService : class where TImplementation : class, TService
	{
		return Describe<TService, TImplementation>(ServiceLifetime.Singleton);
	}

	public static ServiceDescriptor Singleton(Type service, Type implementationType)
	{
		if ((object)service == null)
		{
			throw new ArgumentNullException("service");
		}
		if ((object)implementationType == null)
		{
			throw new ArgumentNullException("implementationType");
		}
		return Describe(service, implementationType, ServiceLifetime.Singleton);
	}

	public static ServiceDescriptor Singleton<TService, TImplementation>(Func<IServiceProvider, TImplementation> implementationFactory) where TService : class where TImplementation : class, TService
	{
		if (implementationFactory == null)
		{
			throw new ArgumentNullException("implementationFactory");
		}
		return Describe(typeof(TService), implementationFactory, ServiceLifetime.Singleton);
	}

	public static ServiceDescriptor Singleton<TService>(Func<IServiceProvider, TService> implementationFactory) where TService : class
	{
		if (implementationFactory == null)
		{
			throw new ArgumentNullException("implementationFactory");
		}
		return Describe(typeof(TService), implementationFactory, ServiceLifetime.Singleton);
	}

	public static ServiceDescriptor Singleton(Type serviceType, Func<IServiceProvider, object> implementationFactory)
	{
		if ((object)serviceType == null)
		{
			throw new ArgumentNullException("serviceType");
		}
		if (implementationFactory == null)
		{
			throw new ArgumentNullException("implementationFactory");
		}
		return Describe(serviceType, implementationFactory, ServiceLifetime.Singleton);
	}

	public static ServiceDescriptor Singleton<TService>(TService implementationInstance) where TService : class
	{
		if (implementationInstance == null)
		{
			throw new ArgumentNullException("implementationInstance");
		}
		return Singleton(typeof(TService), implementationInstance);
	}

	public static ServiceDescriptor Singleton(Type serviceType, object implementationInstance)
	{
		if ((object)serviceType == null)
		{
			throw new ArgumentNullException("serviceType");
		}
		if (implementationInstance == null)
		{
			throw new ArgumentNullException("implementationInstance");
		}
		return new ServiceDescriptor(serviceType, implementationInstance);
	}

	private static ServiceDescriptor Describe<TService, TImplementation>(ServiceLifetime lifetime) where TService : class where TImplementation : class, TService
	{
		return Describe(typeof(TService), typeof(TImplementation), lifetime);
	}

	public static ServiceDescriptor Describe(Type serviceType, Type implementationType, ServiceLifetime lifetime)
	{
		return new ServiceDescriptor(serviceType, implementationType, lifetime);
	}

	public static ServiceDescriptor Describe(Type serviceType, Func<IServiceProvider, object> implementationFactory, ServiceLifetime lifetime)
	{
		return new ServiceDescriptor(serviceType, implementationFactory, lifetime);
	}
}
