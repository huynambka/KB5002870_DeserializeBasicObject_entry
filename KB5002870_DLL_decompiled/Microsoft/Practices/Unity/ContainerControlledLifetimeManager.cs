using System;

namespace Microsoft.Practices.Unity;

public class ContainerControlledLifetimeManager : SynchronizedLifetimeManager, IDisposable
{
	private object value;

	protected override object SynchronizedGetValue()
	{
		return value;
	}

	protected override void SynchronizedSetValue(object newValue)
	{
		value = newValue;
	}

	public override void RemoveValue()
	{
		Dispose();
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected void Dispose(bool disposing)
	{
		if (value != null)
		{
			if (value is IDisposable)
			{
				((IDisposable)value).Dispose();
			}
			value = null;
		}
	}
}
