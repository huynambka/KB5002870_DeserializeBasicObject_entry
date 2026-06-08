using System;

namespace Microsoft.BusinessData.Runtime;

public sealed class OperationMode : MarshalByRefObject
{
	private static OperationMode online = new OperationMode(CacheUsage.Online);

	private static OperationMode offline = new OperationMode(CacheUsage.Offline);

	private static OperationMode cachedWithImmediateRefresh = new OperationMode(CacheUsage.Cached, new TimeSpan(0L));

	private static OperationMode cachedWithoutRefresh = new OperationMode(CacheUsage.Cached);

	private CacheUsage cacheUsage;

	private TimeSpan freshness;

	private bool allowPartialData;

	private bool doNotDetectConflicts;

	public static OperationMode Online => online;

	public static OperationMode Offline => offline;

	public static OperationMode CachedWithImmediateRefresh => cachedWithImmediateRefresh;

	public static OperationMode CachedWithoutRefresh => cachedWithoutRefresh;

	public bool AllowPartialData => allowPartialData;

	public TimeSpan Freshness => freshness;

	public CacheUsage CacheUsage => cacheUsage;

	public bool DoNotDetectConflicts
	{
		get
		{
			return doNotDetectConflicts;
		}
		set
		{
			doNotDetectConflicts = value;
		}
	}

	public OperationMode()
	{
		cacheUsage = CacheUsage.Default;
		freshness = TimeSpan.MaxValue;
	}

	public OperationMode(CacheUsage cacheUsage)
		: this()
	{
		this.cacheUsage = cacheUsage;
	}

	public OperationMode(CacheUsage cacheUsage, bool allowPartialData)
		: this()
	{
		this.cacheUsage = cacheUsage;
		this.allowPartialData = allowPartialData;
	}

	public OperationMode(CacheUsage cacheUsage, TimeSpan freshness)
		: this()
	{
		if (freshness.Ticks < 0)
		{
			throw new ArgumentOutOfRangeException("freshness");
		}
		this.cacheUsage = cacheUsage;
		this.freshness = freshness;
	}

	public OperationMode(CacheUsage cacheUsage, TimeSpan freshness, bool allowPartialData)
		: this()
	{
		if (freshness.Ticks < 0)
		{
			throw new ArgumentOutOfRangeException("freshness");
		}
		this.cacheUsage = cacheUsage;
		this.freshness = freshness;
		this.allowPartialData = allowPartialData;
	}

	public OperationMode(CacheUsage cacheUsage, TimeSpan freshness, bool allowPartialData, bool doNotDetectConflicts)
		: this()
	{
		if (freshness.Ticks < 0)
		{
			throw new ArgumentOutOfRangeException("freshness");
		}
		this.cacheUsage = cacheUsage;
		this.freshness = freshness;
		this.allowPartialData = allowPartialData;
		this.doNotDetectConflicts = doNotDetectConflicts;
	}

	public OperationMode(bool allowPartialData)
		: this()
	{
		this.allowPartialData = allowPartialData;
	}

	public OperationMode(bool allowPartialData, bool doNotDetectConflicts)
		: this()
	{
		this.allowPartialData = allowPartialData;
		this.doNotDetectConflicts = doNotDetectConflicts;
	}
}
