using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002964 RID: 10596
	internal sealed class HadrThreadPoolWorkerStart : SqlDenaliExtendedEvent
	{
		// Token: 0x17007CE5 RID: 31973
		// (get) Token: 0x06019501 RID: 103681 RVA: 0x009347DD File Offset: 0x009329DD
		// (set) Token: 0x06019502 RID: 103682 RVA: 0x009347E5 File Offset: 0x009329E5
		public uint WorkerLimit { get; set; }

		// Token: 0x17007CE6 RID: 31974
		// (get) Token: 0x06019503 RID: 103683 RVA: 0x009347EE File Offset: 0x009329EE
		// (set) Token: 0x06019504 RID: 103684 RVA: 0x009347F6 File Offset: 0x009329F6
		public uint IdleWorkers { get; set; }

		// Token: 0x17007CE7 RID: 31975
		// (get) Token: 0x06019505 RID: 103685 RVA: 0x009347FF File Offset: 0x009329FF
		// (set) Token: 0x06019506 RID: 103686 RVA: 0x00934807 File Offset: 0x00932A07
		public uint ActiveWorkers { get; set; }

		// Token: 0x17007CE8 RID: 31976
		// (get) Token: 0x06019507 RID: 103687 RVA: 0x00934810 File Offset: 0x00932A10
		// (set) Token: 0x06019508 RID: 103688 RVA: 0x00934818 File Offset: 0x00932A18
		public bool WorkerStartSuccess { get; set; }

		// Token: 0x17007CE9 RID: 31977
		// (get) Token: 0x06019509 RID: 103689 RVA: 0x00934821 File Offset: 0x00932A21
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_thread_pool_worker_start";
			}
		}

		// Token: 0x0601950A RID: 103690 RVA: 0x00934828 File Offset: 0x00932A28
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.WorkerLimit = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.IdleWorkers = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ActiveWorkers = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.WorkerStartSuccess = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
