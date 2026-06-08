using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A48 RID: 10824
	internal sealed class SecurityCacheDatabaseObjectRemoval : SqlDenaliExtendedEvent
	{
		// Token: 0x1700828E RID: 33422
		// (get) Token: 0x0601A137 RID: 106807 RVA: 0x00941A43 File Offset: 0x0093FC43
		// (set) Token: 0x0601A138 RID: 106808 RVA: 0x00941A4B File Offset: 0x0093FC4B
		public uint DatabaseId { get; set; }

		// Token: 0x1700828F RID: 33423
		// (get) Token: 0x0601A139 RID: 106809 RVA: 0x00941A54 File Offset: 0x0093FC54
		// (set) Token: 0x0601A13A RID: 106810 RVA: 0x00941A5C File Offset: 0x0093FC5C
		public uint SecurableClass { get; set; }

		// Token: 0x17008290 RID: 33424
		// (get) Token: 0x0601A13B RID: 106811 RVA: 0x00941A65 File Offset: 0x0093FC65
		// (set) Token: 0x0601A13C RID: 106812 RVA: 0x00941A6D File Offset: 0x0093FC6D
		public uint SecurableId { get; set; }

		// Token: 0x17008291 RID: 33425
		// (get) Token: 0x0601A13D RID: 106813 RVA: 0x00941A76 File Offset: 0x0093FC76
		public override string EventName
		{
			get
			{
				return "sqlserver.security_cache_database_object_removal";
			}
		}

		// Token: 0x0601A13E RID: 106814 RVA: 0x00941A80 File Offset: 0x0093FC80
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.SecurableClass = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.SecurableId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
