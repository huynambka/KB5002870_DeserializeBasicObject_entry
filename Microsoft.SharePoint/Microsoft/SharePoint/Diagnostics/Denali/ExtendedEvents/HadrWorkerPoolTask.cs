using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200296B RID: 10603
	internal sealed class HadrWorkerPoolTask : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D10 RID: 32016
		// (get) Token: 0x0601955E RID: 103774 RVA: 0x00934E0D File Offset: 0x0093300D
		// (set) Token: 0x0601955F RID: 103775 RVA: 0x00934E15 File Offset: 0x00933015
		public string TaskId { get; set; }

		// Token: 0x17007D11 RID: 32017
		// (get) Token: 0x06019560 RID: 103776 RVA: 0x00934E1E File Offset: 0x0093301E
		// (set) Token: 0x06019561 RID: 103777 RVA: 0x00934E26 File Offset: 0x00933026
		public uint ThreadId { get; set; }

		// Token: 0x17007D12 RID: 32018
		// (get) Token: 0x06019562 RID: 103778 RVA: 0x00934E2F File Offset: 0x0093302F
		// (set) Token: 0x06019563 RID: 103779 RVA: 0x00934E37 File Offset: 0x00933037
		public uint Status { get; set; }

		// Token: 0x17007D13 RID: 32019
		// (get) Token: 0x06019564 RID: 103780 RVA: 0x00934E40 File Offset: 0x00933040
		// (set) Token: 0x06019565 RID: 103781 RVA: 0x00934E48 File Offset: 0x00933048
		public uint WaitTime { get; set; }

		// Token: 0x17007D14 RID: 32020
		// (get) Token: 0x06019566 RID: 103782 RVA: 0x00934E51 File Offset: 0x00933051
		// (set) Token: 0x06019567 RID: 103783 RVA: 0x00934E59 File Offset: 0x00933059
		public SqlserverHadrThreadPoolTaskType TaskType { get; set; }

		// Token: 0x17007D15 RID: 32021
		// (get) Token: 0x06019568 RID: 103784 RVA: 0x00934E62 File Offset: 0x00933062
		// (set) Token: 0x06019569 RID: 103785 RVA: 0x00934E6A File Offset: 0x0093306A
		public SqlserverHadrThreadPoolTaskState TaskState { get; set; }

		// Token: 0x17007D16 RID: 32022
		// (get) Token: 0x0601956A RID: 103786 RVA: 0x00934E73 File Offset: 0x00933073
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_worker_pool_task";
			}
		}

		// Token: 0x0601956B RID: 103787 RVA: 0x00934E7C File Offset: 0x0093307C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.TaskId = value;
				return;
			case 1:
				this.ThreadId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Status = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.WaitTime = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.TaskType = (SqlserverHadrThreadPoolTaskType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.TaskState = (SqlserverHadrThreadPoolTaskState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
