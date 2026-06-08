using System;
using System.Threading;

namespace Microsoft.AnalysisServices.Streaming.Internal;

internal abstract class Lock
{
	private sealed class Spin : Lock
	{
		private class LockToken : IDisposable
		{
			private Spin parent;

			public LockToken(Spin parent)
			{
				this.parent = parent;
			}

			public void Dispose()
			{
				if (parent != null)
				{
					parent.slock.Exit();
					parent = null;
				}
			}
		}

		private Func<bool> acquirePreondition;

		private SpinLock slock;

		public Spin()
			: this(null)
		{
		}

		public Spin(Func<bool> acquirePrecondition)
		{
			acquirePreondition = acquirePrecondition;
			slock = new SpinLock(enableThreadOwnerTracking: false);
		}

		public override IDisposable Acquire()
		{
			if (acquirePreondition != null && !acquirePreondition())
			{
				throw new InvalidOperationException("Lock acquisition failed; precondition not met.");
			}
			IDisposable disposable = AcquireSpinLock();
			if (acquirePreondition != null && !acquirePreondition())
			{
				if (disposable != null)
				{
					disposable.Dispose();
					disposable = null;
				}
				throw new InvalidOperationException("Lock acquisition failed; postcondition not met.");
			}
			return disposable;
		}

		private IDisposable AcquireSpinLock()
		{
			bool lockTaken = false;
			try
			{
				slock.Enter(ref lockTaken);
				if (lockTaken)
				{
					return new LockToken(this);
				}
				return null;
			}
			catch
			{
				if (lockTaken)
				{
					slock.Exit();
				}
				throw;
			}
		}
	}

	public abstract IDisposable Acquire();

	public static Lock CreateSpinLock()
	{
		return new Spin();
	}

	public static Lock CreateSpinLock(Func<bool> acquireConditionCallback)
	{
		return new Spin(acquireConditionCallback);
	}
}
