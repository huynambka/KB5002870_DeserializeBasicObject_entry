using System;
using System.Diagnostics;
using System.Web.Caching;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Utility;

[DebuggerDisplay("AbsoluteExpiration = {AbsoluteExpiration} SlidingExpiration = {SlidingExpiration}")]
internal sealed class PJCachePolicy
{
	private DateTime absoluteExpiration;

	private TimeSpan slidingExpiration;

	public static TimeSpan DefaultSlidingExpiration = TimeSpan.FromMinutes(3.0);

	public DateTime AbsoluteExpiration => absoluteExpiration;

	public TimeSpan SlidingExpiration => slidingExpiration;

	public static PJCachePolicy GetDefaultPolicy()
	{
		return new PJCachePolicy(Cache.NoAbsoluteExpiration, DefaultSlidingExpiration);
	}

	public PJCachePolicy(DateTime absoluteExpiration)
		: this(absoluteExpiration, Cache.NoSlidingExpiration)
	{
	}

	public PJCachePolicy(TimeSpan slidingExpiration)
		: this(Cache.NoAbsoluteExpiration, slidingExpiration)
	{
	}

	private PJCachePolicy(DateTime absoluteExpiration, TimeSpan slidingExpiration)
	{
		ULS.ShipAssertTag(2160801u, ULSCat.msoulscat_PS_ProjectServerGeneral, absoluteExpiration == Cache.NoAbsoluteExpiration || absoluteExpiration.Kind == DateTimeKind.Utc);
		this.absoluteExpiration = absoluteExpiration;
		this.slidingExpiration = slidingExpiration;
	}
}
