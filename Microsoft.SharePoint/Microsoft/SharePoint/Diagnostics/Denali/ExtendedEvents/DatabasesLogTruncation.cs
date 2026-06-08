using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028F4 RID: 10484
	internal sealed class DatabasesLogTruncation : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A2C RID: 31276
		// (get) Token: 0x06018F1F RID: 102175 RVA: 0x0092E549 File Offset: 0x0092C749
		// (set) Token: 0x06018F20 RID: 102176 RVA: 0x0092E551 File Offset: 0x0092C751
		public ulong Count { get; set; }

		// Token: 0x17007A2D RID: 31277
		// (get) Token: 0x06018F21 RID: 102177 RVA: 0x0092E55A File Offset: 0x0092C75A
		// (set) Token: 0x06018F22 RID: 102178 RVA: 0x0092E562 File Offset: 0x0092C762
		public uint DatabaseId { get; set; }

		// Token: 0x17007A2E RID: 31278
		// (get) Token: 0x06018F23 RID: 102179 RVA: 0x0092E56B File Offset: 0x0092C76B
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_log_truncation";
			}
		}

		// Token: 0x06018F24 RID: 102180 RVA: 0x0092E574 File Offset: 0x0092C774
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
