using System;

namespace Microsoft.Practices.Unity;

public class RegisterInstanceEventArgs : NamedEventArgs
{
	private Type registeredType;

	private object instance;

	private LifetimeManager lifetimeManager;

	public Type RegisteredType
	{
		get
		{
			return registeredType;
		}
		set
		{
			registeredType = value;
		}
	}

	public object Instance
	{
		get
		{
			return instance;
		}
		set
		{
			instance = value;
		}
	}

	public LifetimeManager LifetimeManager
	{
		get
		{
			return lifetimeManager;
		}
		set
		{
			lifetimeManager = value;
		}
	}

	public RegisterInstanceEventArgs()
	{
	}

	public RegisterInstanceEventArgs(Type registeredType, object instance, string name, LifetimeManager lifetimeManager)
		: base(name)
	{
		this.registeredType = registeredType;
		this.instance = instance;
		this.lifetimeManager = lifetimeManager;
	}
}
