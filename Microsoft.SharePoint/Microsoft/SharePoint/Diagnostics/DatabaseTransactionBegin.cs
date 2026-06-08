using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B6E RID: 11118
	internal sealed class DatabaseTransactionBegin : SqlExtendedEvent
	{
		// Token: 0x170087D6 RID: 34774
		// (get) Token: 0x0601ACAE RID: 109742 RVA: 0x0094DE11 File Offset: 0x0094C011
		// (set) Token: 0x0601ACAF RID: 109743 RVA: 0x0094DE19 File Offset: 0x0094C019
		public ulong Count { get; set; }

		// Token: 0x170087D7 RID: 34775
		// (get) Token: 0x0601ACB0 RID: 109744 RVA: 0x0094DE22 File Offset: 0x0094C022
		public override string EventName
		{
			get
			{
				return "sqlserver.database_transaction_begin";
			}
		}

		// Token: 0x0601ACB1 RID: 109745 RVA: 0x0094DE2C File Offset: 0x0094C02C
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
