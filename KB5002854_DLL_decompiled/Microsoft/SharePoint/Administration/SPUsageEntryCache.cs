using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPUsageEntryCache
{
	private const int DefaultCacheSize = 1000;

	private Dictionary<Guid, List<SPUsageEntry>> m_Cache;

	private int m_CacheSize;

	private int m_MaxCacheSize;

	internal bool IsFull => m_CacheSize >= m_MaxCacheSize;

	internal int Count => m_CacheSize;

	internal bool IsEmpty => m_CacheSize == 0;

	internal List<SPUsageEntry> this[Guid definitionGuid] => m_Cache[definitionGuid];

	internal ICollection<Guid> Keys => m_Cache.Keys;

	internal SPUsageEntryCache()
		: this(1000)
	{
	}

	internal SPUsageEntryCache(int cacheSize)
	{
		if (cacheSize <= 0)
		{
			throw new ArgumentOutOfRangeException("cacheSize");
		}
		m_Cache = new Dictionary<Guid, List<SPUsageEntry>>();
		m_MaxCacheSize = cacheSize;
	}

	internal void Add(SPUsageEntry entry, Guid providerId)
	{
		if (entry != null)
		{
			Guid key = Guid.Empty;
			if (entry.ParentType != null)
			{
				key = providerId;
			}
			if (!m_Cache.ContainsKey(key))
			{
				m_Cache[key] = new List<SPUsageEntry>();
			}
			ULS.SendTraceTag(1680894072u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Adding usageEntry to import cache of type {0} with correlationID {1}", key.ToString(), entry.CorrelationId);
			m_Cache[key].Add(entry);
			m_CacheSize++;
			ULS.SendTraceTag(1680894073u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Successfully added usageEntry to import cache of type {0} with correlationID {1}", key.ToString(), entry.CorrelationId);
		}
	}

	internal void Clear()
	{
		ULS.SendTraceTag(943010163u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Flushing usage entry cache (current size={0}).", m_CacheSize);
		m_Cache.Clear();
		m_CacheSize = 0;
		ULS.SendTraceTag(943010164u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Flushed usage entry cache.");
	}

	internal bool TryGetValue(Guid definitionGuid, out List<SPUsageEntry> entries)
	{
		return m_Cache.TryGetValue(definitionGuid, out entries);
	}
}
