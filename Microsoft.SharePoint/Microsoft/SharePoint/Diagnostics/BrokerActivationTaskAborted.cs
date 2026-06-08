using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AFC RID: 11004
	internal sealed class BrokerActivationTaskAborted : SqlExtendedEvent
	{
		// Token: 0x170085A0 RID: 34208
		// (get) Token: 0x0601A7D0 RID: 108496 RVA: 0x00948C61 File Offset: 0x00946E61
		// (set) Token: 0x0601A7D1 RID: 108497 RVA: 0x00948C69 File Offset: 0x00946E69
		public ulong Count { get; set; }

		// Token: 0x170085A1 RID: 34209
		// (get) Token: 0x0601A7D2 RID: 108498 RVA: 0x00948C72 File Offset: 0x00946E72
		// (set) Token: 0x0601A7D3 RID: 108499 RVA: 0x00948C7A File Offset: 0x00946E7A
		public ushort DatabaseId { get; set; }

		// Token: 0x170085A2 RID: 34210
		// (get) Token: 0x0601A7D4 RID: 108500 RVA: 0x00948C83 File Offset: 0x00946E83
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_activation_task_aborted";
			}
		}

		// Token: 0x0601A7D5 RID: 108501 RVA: 0x00948C8C File Offset: 0x00946E8C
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
