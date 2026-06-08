using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B74 RID: 11124
	internal sealed class DatabasesDbccLogicalScan : SqlExtendedEvent
	{
		// Token: 0x170087E9 RID: 34793
		// (get) Token: 0x0601ACDA RID: 109786 RVA: 0x0094E0E5 File Offset: 0x0094C2E5
		// (set) Token: 0x0601ACDB RID: 109787 RVA: 0x0094E0ED File Offset: 0x0094C2ED
		public ulong Count { get; set; }

		// Token: 0x170087EA RID: 34794
		// (get) Token: 0x0601ACDC RID: 109788 RVA: 0x0094E0F6 File Offset: 0x0094C2F6
		// (set) Token: 0x0601ACDD RID: 109789 RVA: 0x0094E0FE File Offset: 0x0094C2FE
		public long Increment { get; set; }

		// Token: 0x170087EB RID: 34795
		// (get) Token: 0x0601ACDE RID: 109790 RVA: 0x0094E107 File Offset: 0x0094C307
		// (set) Token: 0x0601ACDF RID: 109791 RVA: 0x0094E10F File Offset: 0x0094C30F
		public ushort DatabaseId { get; set; }

		// Token: 0x170087EC RID: 34796
		// (get) Token: 0x0601ACE0 RID: 109792 RVA: 0x0094E118 File Offset: 0x0094C318
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_dbcc_logical_scan";
			}
		}

		// Token: 0x0601ACE1 RID: 109793 RVA: 0x0094E120 File Offset: 0x0094C320
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Increment = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
