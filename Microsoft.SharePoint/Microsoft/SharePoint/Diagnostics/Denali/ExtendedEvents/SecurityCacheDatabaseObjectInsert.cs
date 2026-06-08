using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A47 RID: 10823
	internal sealed class SecurityCacheDatabaseObjectInsert : SqlDenaliExtendedEvent
	{
		// Token: 0x1700828A RID: 33418
		// (get) Token: 0x0601A12E RID: 106798 RVA: 0x009419A9 File Offset: 0x0093FBA9
		// (set) Token: 0x0601A12F RID: 106799 RVA: 0x009419B1 File Offset: 0x0093FBB1
		public uint DatabaseId { get; set; }

		// Token: 0x1700828B RID: 33419
		// (get) Token: 0x0601A130 RID: 106800 RVA: 0x009419BA File Offset: 0x0093FBBA
		// (set) Token: 0x0601A131 RID: 106801 RVA: 0x009419C2 File Offset: 0x0093FBC2
		public uint SecurableClass { get; set; }

		// Token: 0x1700828C RID: 33420
		// (get) Token: 0x0601A132 RID: 106802 RVA: 0x009419CB File Offset: 0x0093FBCB
		// (set) Token: 0x0601A133 RID: 106803 RVA: 0x009419D3 File Offset: 0x0093FBD3
		public uint SecurableId { get; set; }

		// Token: 0x1700828D RID: 33421
		// (get) Token: 0x0601A134 RID: 106804 RVA: 0x009419DC File Offset: 0x0093FBDC
		public override string EventName
		{
			get
			{
				return "sqlserver.security_cache_database_object_insert";
			}
		}

		// Token: 0x0601A135 RID: 106805 RVA: 0x009419E4 File Offset: 0x0093FBE4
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
