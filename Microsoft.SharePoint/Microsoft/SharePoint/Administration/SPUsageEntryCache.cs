using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C14 RID: 3092
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPUsageEntryCache
	{
		// Token: 0x06008555 RID: 34133 RVA: 0x003B6689 File Offset: 0x003B4889
		internal SPUsageEntryCache()
			: this(1000)
		{
		}

		// Token: 0x06008556 RID: 34134 RVA: 0x003B6696 File Offset: 0x003B4896
		internal SPUsageEntryCache(int cacheSize)
		{
			if (cacheSize <= 0)
			{
				throw new ArgumentOutOfRangeException("cacheSize");
			}
			this.m_Cache = new Dictionary<Guid, List<SPUsageEntry>>();
			this.m_MaxCacheSize = cacheSize;
		}

		// Token: 0x170027B5 RID: 10165
		// (get) Token: 0x06008557 RID: 34135 RVA: 0x003B66BF File Offset: 0x003B48BF
		internal bool IsFull
		{
			get
			{
				return this.m_CacheSize >= this.m_MaxCacheSize;
			}
		}

		// Token: 0x170027B6 RID: 10166
		// (get) Token: 0x06008558 RID: 34136 RVA: 0x003B66D2 File Offset: 0x003B48D2
		internal int Count
		{
			get
			{
				return this.m_CacheSize;
			}
		}

		// Token: 0x170027B7 RID: 10167
		// (get) Token: 0x06008559 RID: 34137 RVA: 0x003B66DA File Offset: 0x003B48DA
		internal bool IsEmpty
		{
			get
			{
				return this.m_CacheSize == 0;
			}
		}

		// Token: 0x170027B8 RID: 10168
		internal List<SPUsageEntry> this[Guid definitionGuid]
		{
			get
			{
				return this.m_Cache[definitionGuid];
			}
		}

		// Token: 0x170027B9 RID: 10169
		// (get) Token: 0x0600855B RID: 34139 RVA: 0x003B66F3 File Offset: 0x003B48F3
		internal ICollection<Guid> Keys
		{
			get
			{
				return this.m_Cache.Keys;
			}
		}

		// Token: 0x0600855C RID: 34140 RVA: 0x003B6700 File Offset: 0x003B4900
		internal void Add(SPUsageEntry entry, Guid providerId)
		{
			if (entry == null)
			{
				return;
			}
			Guid guid = Guid.Empty;
			if (entry.ParentType != null)
			{
				guid = providerId;
			}
			if (!this.m_Cache.ContainsKey(guid))
			{
				this.m_Cache[guid] = new List<SPUsageEntry>();
			}
			ULS.SendTraceTag(1680894072U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Adding usageEntry to import cache of type {0} with correlationID {1}", new object[]
			{
				guid.ToString(),
				entry.CorrelationId
			});
			this.m_Cache[guid].Add(entry);
			this.m_CacheSize++;
			ULS.SendTraceTag(1680894073U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Successfully added usageEntry to import cache of type {0} with correlationID {1}", new object[]
			{
				guid.ToString(),
				entry.CorrelationId
			});
		}

		// Token: 0x0600855D RID: 34141 RVA: 0x003B67E0 File Offset: 0x003B49E0
		internal void Clear()
		{
			ULS.SendTraceTag(943010163U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Flushing usage entry cache (current size={0}).", new object[] { this.m_CacheSize });
			this.m_Cache.Clear();
			this.m_CacheSize = 0;
			ULS.SendTraceTag(943010164U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Flushed usage entry cache.");
		}

		// Token: 0x0600855E RID: 34142 RVA: 0x003B6841 File Offset: 0x003B4A41
		internal bool TryGetValue(Guid definitionGuid, out List<SPUsageEntry> entries)
		{
			return this.m_Cache.TryGetValue(definitionGuid, out entries);
		}

		// Token: 0x04004AC1 RID: 19137
		private const int DefaultCacheSize = 1000;

		// Token: 0x04004AC2 RID: 19138
		private Dictionary<Guid, List<SPUsageEntry>> m_Cache;

		// Token: 0x04004AC3 RID: 19139
		private int m_CacheSize;

		// Token: 0x04004AC4 RID: 19140
		private int m_MaxCacheSize;
	}
}
