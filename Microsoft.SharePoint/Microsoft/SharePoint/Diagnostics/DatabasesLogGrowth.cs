using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B7B RID: 11131
	internal sealed class DatabasesLogGrowth : SqlExtendedEvent
	{
		// Token: 0x17008800 RID: 34816
		// (get) Token: 0x0601AD0F RID: 109839 RVA: 0x0094E459 File Offset: 0x0094C659
		// (set) Token: 0x0601AD10 RID: 109840 RVA: 0x0094E461 File Offset: 0x0094C661
		public ulong Count { get; set; }

		// Token: 0x17008801 RID: 34817
		// (get) Token: 0x0601AD11 RID: 109841 RVA: 0x0094E46A File Offset: 0x0094C66A
		// (set) Token: 0x0601AD12 RID: 109842 RVA: 0x0094E472 File Offset: 0x0094C672
		public ushort DatabaseId { get; set; }

		// Token: 0x17008802 RID: 34818
		// (get) Token: 0x0601AD13 RID: 109843 RVA: 0x0094E47B File Offset: 0x0094C67B
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_log_growth";
			}
		}

		// Token: 0x0601AD14 RID: 109844 RVA: 0x0094E484 File Offset: 0x0094C684
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
