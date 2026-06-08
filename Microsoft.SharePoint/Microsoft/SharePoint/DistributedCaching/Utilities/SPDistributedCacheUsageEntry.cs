using System;
using System.Security.Permissions;
using Cil;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A59 RID: 6745
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPDistributedCacheUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06010E98 RID: 69272 RVA: 0x0068D454 File Offset: 0x0068B654
		internal SPDistributedCacheUsageEntry()
		{
		}

		// Token: 0x06010E99 RID: 69273 RVA: 0x0068D45C File Offset: 0x0068B65C
		internal SPDistributedCacheUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<string>("DistributedCacheName", out this.m_distributedCacheName);
			info.TryGetValue<string>("DistributedCacheApiName", out this.m_distributedCacheApiName);
			info.TryGetValue<long>("DistributedCacheApiDuration", out this.m_distributedCacheApiDuration);
			info.TryGetValue<long>("DistributedCacheObjectSize", out this.m_distributedCacheObjectSize);
			info.TryGetValue<long>("DistributedCacheMisses", out this.m_distributedCacheMisses);
			info.TryGetValue<long>("DistributedCacheHits", out this.m_distributedCacheHits);
			info.TryGetValue<long>("DistributedCacheFailures", out this.m_distributedCacheFailures);
			info.TryGetValue<long>("DistributedCacheObjectsRequested", out this.m_distributedCacheObjectsRequested);
			info.TryGetValue<string>("DistributedCacheFailedRequestEndPoint", out this.m_distributedCacheFailedRequestEndPoint);
		}

		// Token: 0x06010E9A RID: 69274 RVA: 0x0068D514 File Offset: 0x0068B714
		public SPDistributedCacheUsageEntry(object[] value)
			: base(value)
		{
			this.m_distributedCacheName = (string)value[SPUsageEntry.CommonColumnCount];
			this.m_distributedCacheApiName = (string)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_distributedCacheApiDuration = (long)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_distributedCacheObjectSize = (long)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_distributedCacheMisses = (long)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_distributedCacheHits = (long)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_distributedCacheFailures = (long)value[SPUsageEntry.CommonColumnCount + 6];
			this.m_distributedCacheObjectsRequested = (long)value[SPUsageEntry.CommonColumnCount + 7];
			this.m_distributedCacheFailedRequestEndPoint = (string)value[SPUsageEntry.CommonColumnCount + 8];
		}

		// Token: 0x17005374 RID: 21364
		// (get) Token: 0x06010E9B RID: 69275 RVA: 0x0068D5DA File Offset: 0x0068B7DA
		public override Type ParentType
		{
			get
			{
				return typeof(SPDistributedCacheCallUsageProvider);
			}
		}

		// Token: 0x17005375 RID: 21365
		// (get) Token: 0x06010E9C RID: 69276 RVA: 0x0068D5E6 File Offset: 0x0068B7E6
		// (set) Token: 0x06010E9D RID: 69277 RVA: 0x0068D5EE File Offset: 0x0068B7EE
		public string DistributedCacheName
		{
			get
			{
				return this.m_distributedCacheName;
			}
			set
			{
				this.m_distributedCacheName = value;
			}
		}

		// Token: 0x17005376 RID: 21366
		// (get) Token: 0x06010E9E RID: 69278 RVA: 0x0068D5F7 File Offset: 0x0068B7F7
		// (set) Token: 0x06010E9F RID: 69279 RVA: 0x0068D5FF File Offset: 0x0068B7FF
		public string DistributedCacheApiName
		{
			get
			{
				return this.m_distributedCacheApiName;
			}
			set
			{
				this.m_distributedCacheApiName = value;
			}
		}

		// Token: 0x17005377 RID: 21367
		// (get) Token: 0x06010EA0 RID: 69280 RVA: 0x0068D608 File Offset: 0x0068B808
		// (set) Token: 0x06010EA1 RID: 69281 RVA: 0x0068D610 File Offset: 0x0068B810
		public long DistributedCacheApiDuration
		{
			get
			{
				return this.m_distributedCacheApiDuration;
			}
			set
			{
				this.m_distributedCacheApiDuration = value;
			}
		}

		// Token: 0x17005378 RID: 21368
		// (get) Token: 0x06010EA2 RID: 69282 RVA: 0x0068D619 File Offset: 0x0068B819
		// (set) Token: 0x06010EA3 RID: 69283 RVA: 0x0068D621 File Offset: 0x0068B821
		public long DistributedCacheObjectSize
		{
			get
			{
				return this.m_distributedCacheObjectSize;
			}
			set
			{
				this.m_distributedCacheObjectSize = value;
			}
		}

		// Token: 0x17005379 RID: 21369
		// (get) Token: 0x06010EA4 RID: 69284 RVA: 0x0068D62A File Offset: 0x0068B82A
		// (set) Token: 0x06010EA5 RID: 69285 RVA: 0x0068D632 File Offset: 0x0068B832
		public long DistributedCacheMisses
		{
			get
			{
				return this.m_distributedCacheMisses;
			}
			set
			{
				this.m_distributedCacheMisses = value;
			}
		}

		// Token: 0x1700537A RID: 21370
		// (get) Token: 0x06010EA6 RID: 69286 RVA: 0x0068D63B File Offset: 0x0068B83B
		// (set) Token: 0x06010EA7 RID: 69287 RVA: 0x0068D643 File Offset: 0x0068B843
		public long DistributedCacheHits
		{
			get
			{
				return this.m_distributedCacheHits;
			}
			set
			{
				this.m_distributedCacheHits = value;
			}
		}

		// Token: 0x1700537B RID: 21371
		// (get) Token: 0x06010EA8 RID: 69288 RVA: 0x0068D64C File Offset: 0x0068B84C
		// (set) Token: 0x06010EA9 RID: 69289 RVA: 0x0068D654 File Offset: 0x0068B854
		public long DistributedCacheFailures
		{
			get
			{
				return this.m_distributedCacheFailures;
			}
			set
			{
				this.m_distributedCacheFailures = value;
			}
		}

		// Token: 0x1700537C RID: 21372
		// (get) Token: 0x06010EAA RID: 69290 RVA: 0x0068D65D File Offset: 0x0068B85D
		// (set) Token: 0x06010EAB RID: 69291 RVA: 0x0068D665 File Offset: 0x0068B865
		public long DistributedCacheObjectsRequested
		{
			get
			{
				return this.m_distributedCacheObjectsRequested;
			}
			set
			{
				this.m_distributedCacheObjectsRequested = value;
			}
		}

		// Token: 0x1700537D RID: 21373
		// (get) Token: 0x06010EAC RID: 69292 RVA: 0x0068D66E File Offset: 0x0068B86E
		// (set) Token: 0x06010EAD RID: 69293 RVA: 0x0068D676 File Offset: 0x0068B876
		[LoggingField(LogProperty = true)]
		internal string DistributedCacheFailedRequestEndPoint
		{
			get
			{
				return this.m_distributedCacheFailedRequestEndPoint;
			}
			set
			{
				this.m_distributedCacheFailedRequestEndPoint = value;
			}
		}

		// Token: 0x06010EAE RID: 69294 RVA: 0x0068D680 File Offset: 0x0068B880
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("DistributedCacheName", this.m_distributedCacheName);
			info.AddValue("DistributedCacheApiName", this.m_distributedCacheApiName);
			info.AddValue("DistributedCacheApiDuration", this.m_distributedCacheApiDuration);
			info.AddValue("DistributedCacheObjectSize", this.m_distributedCacheObjectSize);
			info.AddValue("DistributedCacheMisses", this.m_distributedCacheMisses);
			info.AddValue("DistributedCacheHits", this.m_distributedCacheHits);
			info.AddValue("DistributedCacheFailures", this.m_distributedCacheFailures);
			info.AddValue("DistributedCacheObjectsRequested", this.m_distributedCacheObjectsRequested);
			info.AddValue("DistributedCacheFailedRequestEndPoint", this.m_distributedCacheFailedRequestEndPoint);
		}

		// Token: 0x0400AD66 RID: 44390
		private string m_distributedCacheName;

		// Token: 0x0400AD67 RID: 44391
		private string m_distributedCacheApiName;

		// Token: 0x0400AD68 RID: 44392
		private long m_distributedCacheApiDuration;

		// Token: 0x0400AD69 RID: 44393
		private long m_distributedCacheMisses;

		// Token: 0x0400AD6A RID: 44394
		private long m_distributedCacheObjectSize;

		// Token: 0x0400AD6B RID: 44395
		private long m_distributedCacheHits;

		// Token: 0x0400AD6C RID: 44396
		private long m_distributedCacheFailures;

		// Token: 0x0400AD6D RID: 44397
		private long m_distributedCacheObjectsRequested;

		// Token: 0x0400AD6E RID: 44398
		private string m_distributedCacheFailedRequestEndPoint;
	}
}
