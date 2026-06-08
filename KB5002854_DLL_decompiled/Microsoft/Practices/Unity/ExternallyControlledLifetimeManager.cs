using System;

namespace Microsoft.Practices.Unity;

public class ExternallyControlledLifetimeManager : LifetimeManager
{
	private WeakReference value = new WeakReference(null);

	public override object GetValue()
	{
		return value.Target;
	}

	public override void SetValue(object newValue)
	{
		value = new WeakReference(newValue);
	}

	public override void RemoveValue()
	{
	}
}
