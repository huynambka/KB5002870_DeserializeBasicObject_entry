using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class QueuedSemaphore : IValidatable
{
	private object lockObject = new object();

	private LinkedList<AutoResetEvent> list = new LinkedList<AutoResetEvent>();

	private int availableCount;

	private int activeCount;

	private int completedCount;

	private int totalCount;

	private int maximumCount;

	internal int AvailableCount => availableCount;

	internal int ActiveCount => activeCount;

	internal int QueueCount => list.Count;

	public QueuedSemaphore(int initialCount, int maximumCount)
	{
		Verify.ArgumentWithinRangeTag(1717909297u, ULSCat.msoulscat_WSS_General, maximumCount, "maximumCount", 0, int.MaxValue);
		Verify.ArgumentWithinRangeTag(1717909298u, ULSCat.msoulscat_WSS_General, initialCount, "initialCount", 0, maximumCount);
		lock (lockObject)
		{
			using (new ScopedValidator(this))
			{
				activeCount = initialCount;
				availableCount = maximumCount - initialCount;
				this.maximumCount = maximumCount;
				totalCount = initialCount;
			}
		}
	}

	public bool WaitOne()
	{
		return WaitOne(-1);
	}

	public bool WaitOne(int millisecondsTimeout)
	{
		AutoResetEvent autoResetEvent = new AutoResetEvent(initialState: false);
		lock (lockObject)
		{
			using (new ScopedValidator(this))
			{
				list.AddLast(autoResetEvent);
				totalCount++;
				ProcessList();
			}
		}
		bool flag = autoResetEvent.WaitOne(millisecondsTimeout, exitContext: false);
		if (!flag)
		{
			lock (lockObject)
			{
				using (new ScopedValidator(this))
				{
					if (!list.Contains(autoResetEvent))
					{
						flag = true;
					}
					else
					{
						completedCount++;
						list.Remove(autoResetEvent);
						ProcessList();
					}
				}
			}
		}
		return flag;
	}

	public int Release()
	{
		return Release(1);
	}

	public int Release(int releaseCount)
	{
		lock (lockObject)
		{
			using (new ScopedValidator(this))
			{
				Verify.ArgumentWithinRangeTag(0u, ULSCat.msoulscat_WSS_General, releaseCount, "releaseCount", 1, activeCount);
				int result = activeCount;
				activeCount -= releaseCount;
				availableCount += releaseCount;
				completedCount += releaseCount;
				ProcessList();
				return result;
			}
		}
	}

	public void AdjustSemaphoreCount(int amount)
	{
		lock (lockObject)
		{
			using (new ScopedValidator(this))
			{
				availableCount += amount;
				maximumCount += amount;
				ProcessList();
			}
		}
	}

	private void ProcessList()
	{
		while (availableCount > 0 && list.Count > 0)
		{
			list.First.Value.Set();
			list.RemoveFirst();
			availableCount--;
			activeCount++;
		}
	}

	public void Validate()
	{
	}

	[Conditional("DEBUG")]
	private void EnsureValid()
	{
	}
}
