using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BB8 RID: 11192
	internal sealed class PlanCacheCacheHit : SqlExtendedEvent
	{
		// Token: 0x170089B5 RID: 35253
		// (get) Token: 0x0601B0B6 RID: 110774 RVA: 0x009523ED File Offset: 0x009505ED
		// (set) Token: 0x0601B0B7 RID: 110775 RVA: 0x009523F5 File Offset: 0x009505F5
		public ulong Count { get; set; }

		// Token: 0x170089B6 RID: 35254
		// (get) Token: 0x0601B0B8 RID: 110776 RVA: 0x009523FE File Offset: 0x009505FE
		// (set) Token: 0x0601B0B9 RID: 110777 RVA: 0x00952406 File Offset: 0x00950606
		public ulong CacheEntryType { get; set; }

		// Token: 0x170089B7 RID: 35255
		// (get) Token: 0x0601B0BA RID: 110778 RVA: 0x0095240F File Offset: 0x0095060F
		public override string EventName
		{
			get
			{
				return "sqlserver.plan_cache_cache_hit";
			}
		}

		// Token: 0x0601B0BB RID: 110779 RVA: 0x00952418 File Offset: 0x00950618
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CacheEntryType = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
