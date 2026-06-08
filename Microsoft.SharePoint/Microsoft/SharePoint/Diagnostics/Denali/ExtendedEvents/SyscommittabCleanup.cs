using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A66 RID: 10854
	internal sealed class SyscommittabCleanup : SqlDenaliExtendedEvent
	{
		// Token: 0x17008358 RID: 33624
		// (get) Token: 0x0601A2E9 RID: 107241 RVA: 0x00943799 File Offset: 0x00941999
		// (set) Token: 0x0601A2EA RID: 107242 RVA: 0x009437A1 File Offset: 0x009419A1
		public uint DatabaseId { get; set; }

		// Token: 0x17008359 RID: 33625
		// (get) Token: 0x0601A2EB RID: 107243 RVA: 0x009437AA File Offset: 0x009419AA
		// (set) Token: 0x0601A2EC RID: 107244 RVA: 0x009437B2 File Offset: 0x009419B2
		public int RowsDeleted { get; set; }

		// Token: 0x1700835A RID: 33626
		// (get) Token: 0x0601A2ED RID: 107245 RVA: 0x009437BB File Offset: 0x009419BB
		// (set) Token: 0x0601A2EE RID: 107246 RVA: 0x009437C3 File Offset: 0x009419C3
		public DateTime CleanedUptoDate { get; set; }

		// Token: 0x1700835B RID: 33627
		// (get) Token: 0x0601A2EF RID: 107247 RVA: 0x009437CC File Offset: 0x009419CC
		public override string EventName
		{
			get
			{
				return "sqlserver.syscommittab_cleanup";
			}
		}

		// Token: 0x0601A2F0 RID: 107248 RVA: 0x009437D4 File Offset: 0x009419D4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.RowsDeleted = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.CleanedUptoDate = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
