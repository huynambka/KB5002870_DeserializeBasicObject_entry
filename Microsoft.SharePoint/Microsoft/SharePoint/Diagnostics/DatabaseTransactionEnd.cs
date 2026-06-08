using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B6F RID: 11119
	internal sealed class DatabaseTransactionEnd : SqlExtendedEvent
	{
		// Token: 0x170087D8 RID: 34776
		// (get) Token: 0x0601ACB3 RID: 109747 RVA: 0x0094DE59 File Offset: 0x0094C059
		// (set) Token: 0x0601ACB4 RID: 109748 RVA: 0x0094DE61 File Offset: 0x0094C061
		public ulong Count { get; set; }

		// Token: 0x170087D9 RID: 34777
		// (get) Token: 0x0601ACB5 RID: 109749 RVA: 0x0094DE6A File Offset: 0x0094C06A
		public override string EventName
		{
			get
			{
				return "sqlserver.database_transaction_end";
			}
		}

		// Token: 0x0601ACB6 RID: 109750 RVA: 0x0094DE74 File Offset: 0x0094C074
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
	}
}
