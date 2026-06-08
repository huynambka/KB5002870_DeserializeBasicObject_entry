using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028E3 RID: 10467
	internal sealed class DatabaseTransactionEnd : SqlDenaliExtendedEvent
	{
		// Token: 0x170079ED RID: 31213
		// (get) Token: 0x06018E90 RID: 102032 RVA: 0x0092DBFD File Offset: 0x0092BDFD
		// (set) Token: 0x06018E91 RID: 102033 RVA: 0x0092DC05 File Offset: 0x0092BE05
		public ulong Count { get; set; }

		// Token: 0x170079EE RID: 31214
		// (get) Token: 0x06018E92 RID: 102034 RVA: 0x0092DC0E File Offset: 0x0092BE0E
		public override string EventName
		{
			get
			{
				return "sqlserver.database_transaction_end";
			}
		}

		// Token: 0x06018E93 RID: 102035 RVA: 0x0092DC18 File Offset: 0x0092BE18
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
