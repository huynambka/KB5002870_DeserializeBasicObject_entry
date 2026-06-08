using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPObjectCachedItem<T> where T : class
{
	private string name;

	private int sizeInBytes;

	private long timesQueried;

	private long lastQueriedUtcTickCount;

	private SPReaderWriterLock itemSynchronizer;

	private bool doesExpire;

	private T item;

	public int SizeOfItemInBytes => sizeInBytes;

	public bool AllowItemToExpire => doesExpire;

	public bool IsExpired
	{
		get
		{
			using (itemSynchronizer.AcquireReaderLock())
			{
				return null == item;
			}
		}
	}

	public T Item
	{
		get
		{
			using (itemSynchronizer.AcquireReaderLock())
			{
				return item;
			}
		}
	}

	public SPObjectCachedItem(T newItem, string itemName, bool expires, int sizeOfItemInBytes)
	{
		if (newItem == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(963262059u, ULSCat.msoulscat_WSS_ObjectCache, "newItem", typeof(ArgumentNullException));
		}
		if (string.IsNullOrEmpty(itemName))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(963262060u, ULSCat.msoulscat_WSS_ObjectCache, "itemName", typeof(ArgumentNullException));
		}
		item = newItem;
		name = itemName;
		sizeInBytes = sizeOfItemInBytes;
		timesQueried = 0L;
		lastQueriedUtcTickCount = 0L;
		doesExpire = expires;
		itemSynchronizer = new SPReaderWriterLock(itemName);
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ObjectCache, ULSTraceLevel.VerboseEx))
		{
			itemSynchronizer.UlsCategory = ULSCat.msoulscat_WSS_ObjectCache;
		}
		else
		{
			itemSynchronizer.SendUlsLog = false;
		}
	}

	public T Expire()
	{
		T result = null;
		using (itemSynchronizer.AcquireWriterLock())
		{
			if (doesExpire)
			{
				result = item;
				item = null;
			}
		}
		return result;
	}

	public void Resurrect(T value)
	{
		if (value == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(963262061u, ULSCat.msoulscat_WSS_ObjectCache, "value", typeof(ArgumentNullException));
		}
		using (itemSynchronizer.AcquireWriterLock())
		{
			item = value;
			lastQueriedUtcTickCount = DateTimeOffset.UtcNow.UtcTicks;
			timesQueried++;
		}
	}

	public void GetQueriedStatistics(out long frequency, out long ticks)
	{
		using (itemSynchronizer.AcquireReaderLock())
		{
			frequency = timesQueried;
			ticks = lastQueriedUtcTickCount;
		}
	}

	public bool UpdateQueriedStatistics()
	{
		bool result = false;
		using (itemSynchronizer.AcquireWriterLock())
		{
			if (null != item)
			{
				lastQueriedUtcTickCount = DateTimeOffset.UtcNow.UtcTicks;
				timesQueried++;
				result = true;
			}
		}
		return result;
	}

	public void AssignQueriedStatistics(SPObjectCachedItem<T> itemFrom)
	{
		long frequency = 0L;
		long ticks = 0L;
		if (itemFrom == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(963262062u, ULSCat.msoulscat_WSS_ObjectCache, "itemFrom", typeof(ArgumentNullException));
		}
		using (itemSynchronizer.AcquireWriterLock())
		{
			if (null != item)
			{
				itemFrom.GetQueriedStatistics(out frequency, out ticks);
				lastQueriedUtcTickCount = ticks;
				timesQueried = frequency;
			}
		}
	}
}
