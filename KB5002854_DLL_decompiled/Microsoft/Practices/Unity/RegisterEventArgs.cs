using System;

namespace Microsoft.Practices.Unity;

public class RegisterEventArgs : NamedEventArgs
{
	private Type typeFrom;

	private Type typeTo;

	private LifetimeManager lifetimeManager;

	public Type TypeFrom
	{
		get
		{
			return typeFrom;
		}
		set
		{
			typeFrom = value;
		}
	}

	public Type TypeTo
	{
		get
		{
			return typeTo;
		}
		set
		{
			typeTo = value;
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

	public RegisterEventArgs(Type typeFrom, Type typeTo, string name, LifetimeManager lifetimeManager)
		: base(name)
	{
		this.typeFrom = typeFrom;
		this.typeTo = typeTo;
		this.lifetimeManager = lifetimeManager;
	}
}
