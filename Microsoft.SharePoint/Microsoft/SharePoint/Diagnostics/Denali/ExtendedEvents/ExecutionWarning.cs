using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002905 RID: 10501
	internal sealed class ExecutionWarning : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A8F RID: 31375
		// (get) Token: 0x06018FF6 RID: 102390 RVA: 0x0092F3E9 File Offset: 0x0092D5E9
		// (set) Token: 0x06018FF7 RID: 102391 RVA: 0x0092F3F1 File Offset: 0x0092D5F1
		public ulong Duration { get; set; }

		// Token: 0x17007A90 RID: 31376
		// (get) Token: 0x06018FF8 RID: 102392 RVA: 0x0092F3FA File Offset: 0x0092D5FA
		// (set) Token: 0x06018FF9 RID: 102393 RVA: 0x0092F402 File Offset: 0x0092D602
		public SqlserverExecutionWarningType WarningType { get; set; }

		// Token: 0x17007A91 RID: 31377
		// (get) Token: 0x06018FFA RID: 102394 RVA: 0x0092F40B File Offset: 0x0092D60B
		// (set) Token: 0x06018FFB RID: 102395 RVA: 0x0092F413 File Offset: 0x0092D613
		public string ServerMemoryGrants { get; set; }

		// Token: 0x17007A92 RID: 31378
		// (get) Token: 0x06018FFC RID: 102396 RVA: 0x0092F41C File Offset: 0x0092D61C
		public override string EventName
		{
			get
			{
				return "sqlserver.execution_warning";
			}
		}

		// Token: 0x06018FFD RID: 102397 RVA: 0x0092F424 File Offset: 0x0092D624
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.WarningType = (SqlserverExecutionWarningType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ServerMemoryGrants = value;
				return;
			default:
				return;
			}
		}
	}
}
