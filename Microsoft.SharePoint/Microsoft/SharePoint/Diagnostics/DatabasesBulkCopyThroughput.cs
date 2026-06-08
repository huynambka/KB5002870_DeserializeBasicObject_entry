using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B72 RID: 11122
	internal sealed class DatabasesBulkCopyThroughput : SqlExtendedEvent
	{
		// Token: 0x170087E2 RID: 34786
		// (get) Token: 0x0601ACCA RID: 109770 RVA: 0x0094DFD7 File Offset: 0x0094C1D7
		// (set) Token: 0x0601ACCB RID: 109771 RVA: 0x0094DFDF File Offset: 0x0094C1DF
		public ulong Count { get; set; }

		// Token: 0x170087E3 RID: 34787
		// (get) Token: 0x0601ACCC RID: 109772 RVA: 0x0094DFE8 File Offset: 0x0094C1E8
		// (set) Token: 0x0601ACCD RID: 109773 RVA: 0x0094DFF0 File Offset: 0x0094C1F0
		public long Increment { get; set; }

		// Token: 0x170087E4 RID: 34788
		// (get) Token: 0x0601ACCE RID: 109774 RVA: 0x0094DFF9 File Offset: 0x0094C1F9
		// (set) Token: 0x0601ACCF RID: 109775 RVA: 0x0094E001 File Offset: 0x0094C201
		public ushort DatabaseId { get; set; }

		// Token: 0x170087E5 RID: 34789
		// (get) Token: 0x0601ACD0 RID: 109776 RVA: 0x0094E00A File Offset: 0x0094C20A
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_bulk_copy_throughput";
			}
		}

		// Token: 0x0601ACD1 RID: 109777 RVA: 0x0094E014 File Offset: 0x0094C214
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
