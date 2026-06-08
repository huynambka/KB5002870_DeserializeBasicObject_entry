using System;
using System.Collections.Generic;
using Microsoft.Practices.ServiceLocation;

namespace Microsoft.Practices.Unity;

public class UnityServiceLocator : ServiceLocatorImplBase, IDisposable
{
	private IUnityContainer container;

	public UnityServiceLocator(IUnityContainer container)
	{
		this.container = container;
		container.RegisterInstance<IServiceLocator>((IServiceLocator)(object)this, new ExternallyControlledLifetimeManager());
	}

	public void Dispose()
	{
		if (container != null)
		{
			container.Dispose();
			container = null;
		}
	}

	protected override object DoGetInstance(Type serviceType, string key)
	{
		if (container == null)
		{
			throw new ObjectDisposedException("container");
		}
		return container.Resolve(serviceType, key);
	}

	protected override IEnumerable<object> DoGetAllInstances(Type serviceType)
	{
		if (container == null)
		{
			throw new ObjectDisposedException("container");
		}
		return container.ResolveAll(serviceType);
	}
}
