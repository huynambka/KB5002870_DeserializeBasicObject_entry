using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028E2 RID: 10466
	internal sealed class DatabaseTransactionBegin : SqlDenaliExtendedEvent
	{
		// Token: 0x170079EB RID: 31211
		// (get) Token: 0x06018E8B RID: 102027 RVA: 0x0092DBB5 File Offset: 0x0092BDB5
		// (set) Token: 0x06018E8C RID: 102028 RVA: 0x0092DBBD File Offset: 0x0092BDBD
		public ulong Count { get; set; }

		// Token: 0x170079EC RID: 31212
		// (get) Token: 0x06018E8D RID: 102029 RVA: 0x0092DBC6 File Offset: 0x0092BDC6
		public override string EventName
		{
			get
			{
				return "sqlserver.database_transaction_begin";
			}
		}

		// Token: 0x06018E8E RID: 102030 RVA: 0x0092DBD0 File Offset: 0x0092BDD0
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
