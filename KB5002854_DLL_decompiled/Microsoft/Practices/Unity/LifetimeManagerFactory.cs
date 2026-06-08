using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity;

public class LifetimeManagerFactory : ILifetimeFactoryPolicy, IBuilderPolicy
{
	private readonly ExtensionContext containerContext;

	public Type LifetimeType { get; private set; }

	public LifetimeManagerFactory(ExtensionContext containerContext, Type lifetimeType)
	{
		this.containerContext = containerContext;
		LifetimeType = lifetimeType;
	}

	public ILifetimePolicy CreateLifetimePolicy()
	{
		LifetimeManager lifetimeManager = (LifetimeManager)containerContext.Container.Resolve(LifetimeType);
		if (lifetimeManager is IDisposable)
		{
			containerContext.Lifetime.Add(lifetimeManager);
		}
		lifetimeManager.InUse = true;
		return lifetimeManager;
	}
}
