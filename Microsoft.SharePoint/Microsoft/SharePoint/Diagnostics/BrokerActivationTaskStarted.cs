using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AFE RID: 11006
	internal sealed class BrokerActivationTaskStarted : SqlExtendedEvent
	{
		// Token: 0x170085A6 RID: 34214
		// (get) Token: 0x0601A7DE RID: 108510 RVA: 0x00948D49 File Offset: 0x00946F49
		// (set) Token: 0x0601A7DF RID: 108511 RVA: 0x00948D51 File Offset: 0x00946F51
		public ulong Count { get; set; }

		// Token: 0x170085A7 RID: 34215
		// (get) Token: 0x0601A7E0 RID: 108512 RVA: 0x00948D5A File Offset: 0x00946F5A
		// (set) Token: 0x0601A7E1 RID: 108513 RVA: 0x00948D62 File Offset: 0x00946F62
		public ushort DatabaseId { get; set; }

		// Token: 0x170085A8 RID: 34216
		// (get) Token: 0x0601A7E2 RID: 108514 RVA: 0x00948D6B File Offset: 0x00946F6B
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_activation_task_started";
			}
		}

		// Token: 0x0601A7E3 RID: 108515 RVA: 0x00948D74 File Offset: 0x00946F74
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
