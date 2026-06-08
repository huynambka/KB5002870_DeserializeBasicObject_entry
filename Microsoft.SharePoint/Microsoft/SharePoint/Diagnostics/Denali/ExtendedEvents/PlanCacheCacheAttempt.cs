using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029DB RID: 10715
	internal sealed class PlanCacheCacheAttempt : SqlDenaliExtendedEvent
	{
		// Token: 0x17008097 RID: 32919
		// (get) Token: 0x06019CDC RID: 105692 RVA: 0x0093D221 File Offset: 0x0093B421
		// (set) Token: 0x06019CDD RID: 105693 RVA: 0x0093D229 File Offset: 0x0093B429
		public ulong Count { get; set; }

		// Token: 0x17008098 RID: 32920
		// (get) Token: 0x06019CDE RID: 105694 RVA: 0x0093D232 File Offset: 0x0093B432
		// (set) Token: 0x06019CDF RID: 105695 RVA: 0x0093D23A File Offset: 0x0093B43A
		public ulong CacheEntryType { get; set; }

		// Token: 0x17008099 RID: 32921
		// (get) Token: 0x06019CE0 RID: 105696 RVA: 0x0093D243 File Offset: 0x0093B443
		public override string EventName
		{
			get
			{
				return "sqlserver.plan_cache_cache_attempt";
			}
		}

		// Token: 0x06019CE1 RID: 105697 RVA: 0x0093D24C File Offset: 0x0093B44C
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
