using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AFD RID: 11005
	internal sealed class BrokerActivationTaskLimitReached : SqlExtendedEvent
	{
		// Token: 0x170085A3 RID: 34211
		// (get) Token: 0x0601A7D7 RID: 108503 RVA: 0x00948CD5 File Offset: 0x00946ED5
		// (set) Token: 0x0601A7D8 RID: 108504 RVA: 0x00948CDD File Offset: 0x00946EDD
		public ulong Count { get; set; }

		// Token: 0x170085A4 RID: 34212
		// (get) Token: 0x0601A7D9 RID: 108505 RVA: 0x00948CE6 File Offset: 0x00946EE6
		// (set) Token: 0x0601A7DA RID: 108506 RVA: 0x00948CEE File Offset: 0x00946EEE
		public ushort DatabaseId { get; set; }

		// Token: 0x170085A5 RID: 34213
		// (get) Token: 0x0601A7DB RID: 108507 RVA: 0x00948CF7 File Offset: 0x00946EF7
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_activation_task_limit_reached";
			}
		}

		// Token: 0x0601A7DC RID: 108508 RVA: 0x00948D00 File Offset: 0x00946F00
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
