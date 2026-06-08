using System;
using System.Collections.Concurrent;
using System.IO;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Search.Utilities;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Common;

internal class StaticMsodsTenantIdGetter : IMsodsTenantIdGetter
{
	private readonly ConcurrentDictionary<Guid, Guid> cache = new ConcurrentDictionary<Guid, Guid>();

	private readonly ISiteSubscriptionLookup staticLookup;

	private readonly IMsodsTenantIdGetter fallbackGetter;

	public StaticMsodsTenantIdGetter(ISiteSubscriptionLookup staticLookup, IMsodsTenantIdGetter fallbackGetter)
	{
		this.staticLookup = staticLookup;
		this.fallbackGetter = fallbackGetter;
	}

	public Guid GetMsodsTenantId(Guid spSiteSubscriptionId)
	{
		if (cache.TryGetValue(spSiteSubscriptionId, out var value))
		{
			return value;
		}
		try
		{
			value = staticLookup.GetOrgId(spSiteSubscriptionId);
			cache.TryAdd(spSiteSubscriptionId, value);
			return value;
		}
		catch (InvalidDataException ex)
		{
			ULS.SendTraceTag(25809346u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "MsodsTenantIdGetter: Failed to get MSODS tenant Id from the site subscription lookup with exception: {0}. Falling back to the default getter", new object[1] { ex });
		}
		value = fallbackGetter.GetMsodsTenantId(spSiteSubscriptionId);
		if (value == Guid.Empty)
		{
			throw new MsodsTenantIdGetterException("Empty response");
		}
		cache.TryAdd(spSiteSubscriptionId, value);
		return value;
	}
}
