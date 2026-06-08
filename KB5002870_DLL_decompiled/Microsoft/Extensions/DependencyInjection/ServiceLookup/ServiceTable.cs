using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.Extensions.DependencyInjection.ServiceLookup;

internal class ServiceTable
{
	private readonly object _sync = new object();

	private readonly Dictionary<Type, ServiceEntry> _services;

	private readonly Dictionary<Type, List<IGenericService>> _genericServices;

	private readonly ConcurrentDictionary<Type, Func<ServiceProvider, object>> _realizedServices = new ConcurrentDictionary<Type, Func<ServiceProvider, object>>();

	public ConcurrentDictionary<Type, Func<ServiceProvider, object>> RealizedServices => _realizedServices;

	public ServiceTable(IEnumerable<ServiceDescriptor> descriptors)
	{
		_services = new Dictionary<Type, ServiceEntry>();
		_genericServices = new Dictionary<Type, List<IGenericService>>();
		foreach (ServiceDescriptor descriptor in descriptors)
		{
			if (descriptor.ServiceType.GetTypeInfo().IsGenericTypeDefinition)
			{
				TypeInfo typeInfo = descriptor.ImplementationType?.GetTypeInfo();
				if ((object)typeInfo == null || !typeInfo.IsGenericTypeDefinition)
				{
					throw new ArgumentException(Resources.FormatOpenGenericServiceRequiresOpenGenericImplementation(descriptor.ServiceType), "descriptors");
				}
				if (typeInfo.IsAbstract || typeInfo.IsInterface)
				{
					throw new ArgumentException(Resources.FormatTypeCannotBeActivated(descriptor.ImplementationType, descriptor.ServiceType));
				}
				Add(descriptor.ServiceType, new GenericService(descriptor));
			}
			else if (descriptor.ImplementationInstance != null)
			{
				Add(descriptor.ServiceType, new InstanceService(descriptor));
			}
			else if (descriptor.ImplementationFactory != null)
			{
				Add(descriptor.ServiceType, new FactoryService(descriptor));
			}
			else
			{
				TypeInfo typeInfo2 = descriptor.ImplementationType.GetTypeInfo();
				if (typeInfo2.IsGenericTypeDefinition || typeInfo2.IsAbstract || typeInfo2.IsInterface)
				{
					throw new ArgumentException(Resources.FormatTypeCannotBeActivated(descriptor.ImplementationType, descriptor.ServiceType));
				}
				Add(descriptor.ServiceType, new Service(descriptor));
			}
		}
	}

	public bool TryGetEntry(Type serviceType, out ServiceEntry entry)
	{
		lock (_sync)
		{
			if (_services.TryGetValue(serviceType, out entry))
			{
				return true;
			}
			if (serviceType.GetTypeInfo().IsGenericType)
			{
				Type genericTypeDefinition = serviceType.GetGenericTypeDefinition();
				if (_genericServices.TryGetValue(genericTypeDefinition, out var value))
				{
					foreach (IGenericService item in value)
					{
						IService service = item.GetService(serviceType);
						if (service != null)
						{
							Add(serviceType, service);
						}
					}
					return _services.TryGetValue(serviceType, out entry);
				}
			}
		}
		return false;
	}

	public void Add(Type serviceType, IService service)
	{
		lock (_sync)
		{
			if (_services.TryGetValue(serviceType, out var value))
			{
				value.Add(service);
			}
			else
			{
				_services[serviceType] = new ServiceEntry(service);
			}
		}
	}

	public void Add(Type serviceType, IGenericService genericService)
	{
		lock (_sync)
		{
			if (!_genericServices.TryGetValue(serviceType, out var value))
			{
				value = new List<IGenericService>();
				_genericServices[serviceType] = value;
			}
			value.Add(genericService);
		}
	}
}
