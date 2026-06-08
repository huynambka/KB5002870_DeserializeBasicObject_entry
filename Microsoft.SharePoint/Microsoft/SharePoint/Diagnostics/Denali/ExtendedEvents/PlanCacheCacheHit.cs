using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029DC RID: 10716
	internal sealed class PlanCacheCacheHit : SqlDenaliExtendedEvent
	{
		// Token: 0x1700809A RID: 32922
		// (get) Token: 0x06019CE3 RID: 105699 RVA: 0x0093D295 File Offset: 0x0093B495
		// (set) Token: 0x06019CE4 RID: 105700 RVA: 0x0093D29D File Offset: 0x0093B49D
		public ulong Count { get; set; }

		// Token: 0x1700809B RID: 32923
		// (get) Token: 0x06019CE5 RID: 105701 RVA: 0x0093D2A6 File Offset: 0x0093B4A6
		// (set) Token: 0x06019CE6 RID: 105702 RVA: 0x0093D2AE File Offset: 0x0093B4AE
		public ulong CacheEntryType { get; set; }

		// Token: 0x1700809C RID: 32924
		// (get) Token: 0x06019CE7 RID: 105703 RVA: 0x0093D2B7 File Offset: 0x0093B4B7
		public override string EventName
		{
			get
			{
				return "sqlserver.plan_cache_cache_hit";
			}
		}

		// Token: 0x06019CE8 RID: 105704 RVA: 0x0093D2C0 File Offset: 0x0093B4C0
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
