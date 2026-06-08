using System.Threading;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity;

public abstract class SynchronizedLifetimeManager : LifetimeManager, IRequiresRecovery
{
	private object lockObj = new object();

	public override object GetValue()
	{
		Monitor.Enter(lockObj);
		object obj = SynchronizedGetValue();
		if (obj != null)
		{
			Monitor.Exit(lockObj);
		}
		return obj;
	}

	protected abstract object SynchronizedGetValue();

	public override void SetValue(object newValue)
	{
		SynchronizedSetValue(newValue);
		TryExit();
	}

	protected abstract void SynchronizedSetValue(object newValue);

	public override void RemoveValue()
	{
	}

	public void Recover()
	{
		TryExit();
	}

	private void TryExit()
	{
		try
		{
			Monitor.Exit(lockObj);
		}
		catch (SynchronizationLockException)
		{
		}
	}
}
