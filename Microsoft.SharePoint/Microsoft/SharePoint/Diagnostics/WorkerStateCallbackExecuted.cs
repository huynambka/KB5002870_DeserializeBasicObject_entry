using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AF8 RID: 11000
	internal sealed class WorkerStateCallbackExecuted : SqlExtendedEvent
	{
		// Token: 0x1700857D RID: 34173
		// (get) Token: 0x0601A786 RID: 108422 RVA: 0x00948739 File Offset: 0x00946939
		// (set) Token: 0x0601A787 RID: 108423 RVA: 0x00948741 File Offset: 0x00946941
		public SqlosEventOpcode Opcode { get; set; }

		// Token: 0x1700857E RID: 34174
		// (get) Token: 0x0601A788 RID: 108424 RVA: 0x0094874A File Offset: 0x0094694A
		// (set) Token: 0x0601A789 RID: 108425 RVA: 0x00948752 File Offset: 0x00946952
		public long WorkerAddress { get; set; }

		// Token: 0x1700857F RID: 34175
		// (get) Token: 0x0601A78A RID: 108426 RVA: 0x0094875B File Offset: 0x0094695B
		// (set) Token: 0x0601A78B RID: 108427 RVA: 0x00948763 File Offset: 0x00946963
		public SqlosWorkerCallbackType CallbackType { get; set; }

		// Token: 0x17008580 RID: 34176
		// (get) Token: 0x0601A78C RID: 108428 RVA: 0x0094876C File Offset: 0x0094696C
		public override string EventName
		{
			get
			{
				return "sqlos.worker_state_callback_executed";
			}
		}

		// Token: 0x0601A78D RID: 108429 RVA: 0x00948774 File Offset: 0x00946974
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Opcode = (SqlosEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.WorkerAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.CallbackType = (SqlosWorkerCallbackType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
