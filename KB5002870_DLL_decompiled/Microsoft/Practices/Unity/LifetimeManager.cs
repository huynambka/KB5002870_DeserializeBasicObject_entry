using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity;

public abstract class LifetimeManager : ILifetimePolicy, IBuilderPolicy
{
	private bool inUse;

	internal bool InUse
	{
		get
		{
			return inUse;
		}
		set
		{
			inUse = value;
		}
	}

	public abstract object GetValue();

	public abstract void SetValue(object newValue);

	public abstract void RemoveValue();
}
