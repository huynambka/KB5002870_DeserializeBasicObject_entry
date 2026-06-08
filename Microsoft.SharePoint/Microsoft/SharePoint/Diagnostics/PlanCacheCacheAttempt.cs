using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BB7 RID: 11191
	internal sealed class PlanCacheCacheAttempt : SqlExtendedEvent
	{
		// Token: 0x170089B2 RID: 35250
		// (get) Token: 0x0601B0AF RID: 110767 RVA: 0x00952379 File Offset: 0x00950579
		// (set) Token: 0x0601B0B0 RID: 110768 RVA: 0x00952381 File Offset: 0x00950581
		public ulong Count { get; set; }

		// Token: 0x170089B3 RID: 35251
		// (get) Token: 0x0601B0B1 RID: 110769 RVA: 0x0095238A File Offset: 0x0095058A
		// (set) Token: 0x0601B0B2 RID: 110770 RVA: 0x00952392 File Offset: 0x00950592
		public ulong CacheEntryType { get; set; }

		// Token: 0x170089B4 RID: 35252
		// (get) Token: 0x0601B0B3 RID: 110771 RVA: 0x0095239B File Offset: 0x0095059B
		public override string EventName
		{
			get
			{
				return "sqlserver.plan_cache_cache_attempt";
			}
		}

		// Token: 0x0601B0B4 RID: 110772 RVA: 0x009523A4 File Offset: 0x009505A4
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
