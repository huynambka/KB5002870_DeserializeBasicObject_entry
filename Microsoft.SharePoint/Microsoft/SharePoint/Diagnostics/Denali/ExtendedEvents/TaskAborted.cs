using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002865 RID: 10341
	internal sealed class TaskAborted : SqlDenaliExtendedEvent
	{
		// Token: 0x1700772D RID: 30509
		// (get) Token: 0x06018892 RID: 100498 RVA: 0x009276FD File Offset: 0x009258FD
		// (set) Token: 0x06018893 RID: 100499 RVA: 0x00927705 File Offset: 0x00925905
		public string TaskAddress { get; set; }

		// Token: 0x1700772E RID: 30510
		// (get) Token: 0x06018894 RID: 100500 RVA: 0x0092770E File Offset: 0x0092590E
		// (set) Token: 0x06018895 RID: 100501 RVA: 0x00927716 File Offset: 0x00925916
		public SqlosTaskAbortState State { get; set; }

		// Token: 0x1700772F RID: 30511
		// (get) Token: 0x06018896 RID: 100502 RVA: 0x0092771F File Offset: 0x0092591F
		public override string EventName
		{
			get
			{
				return "sqlos.task_aborted";
			}
		}

		// Token: 0x06018897 RID: 100503 RVA: 0x00927728 File Offset: 0x00925928
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.TaskAddress = value;
				return;
			case 1:
				this.State = (SqlosTaskAbortState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
