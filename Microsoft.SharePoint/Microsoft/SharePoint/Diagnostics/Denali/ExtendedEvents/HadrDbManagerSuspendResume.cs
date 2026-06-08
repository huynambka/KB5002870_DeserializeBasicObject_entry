using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002947 RID: 10567
	internal sealed class HadrDbManagerSuspendResume : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C30 RID: 31792
		// (get) Token: 0x0601937A RID: 103290 RVA: 0x00932E34 File Offset: 0x00931034
		// (set) Token: 0x0601937B RID: 103291 RVA: 0x00932E3C File Offset: 0x0093103C
		public uint DatabaseId { get; set; }

		// Token: 0x17007C31 RID: 31793
		// (get) Token: 0x0601937C RID: 103292 RVA: 0x00932E45 File Offset: 0x00931045
		// (set) Token: 0x0601937D RID: 103293 RVA: 0x00932E4D File Offset: 0x0093104D
		public SqlserverHadrSuspendResume SuspendStatus { get; set; }

		// Token: 0x17007C32 RID: 31794
		// (get) Token: 0x0601937E RID: 103294 RVA: 0x00932E56 File Offset: 0x00931056
		// (set) Token: 0x0601937F RID: 103295 RVA: 0x00932E5E File Offset: 0x0093105E
		public SqlserverHadrSuspendResumeSource SuspendSource { get; set; }

		// Token: 0x17007C33 RID: 31795
		// (get) Token: 0x06019380 RID: 103296 RVA: 0x00932E67 File Offset: 0x00931067
		// (set) Token: 0x06019381 RID: 103297 RVA: 0x00932E6F File Offset: 0x0093106F
		public Guid GroupId { get; set; }

		// Token: 0x17007C34 RID: 31796
		// (get) Token: 0x06019382 RID: 103298 RVA: 0x00932E78 File Offset: 0x00931078
		// (set) Token: 0x06019383 RID: 103299 RVA: 0x00932E80 File Offset: 0x00931080
		public Guid ReplicaId { get; set; }

		// Token: 0x17007C35 RID: 31797
		// (get) Token: 0x06019384 RID: 103300 RVA: 0x00932E89 File Offset: 0x00931089
		// (set) Token: 0x06019385 RID: 103301 RVA: 0x00932E91 File Offset: 0x00931091
		public Guid AgDatabaseId { get; set; }

		// Token: 0x17007C36 RID: 31798
		// (get) Token: 0x06019386 RID: 103302 RVA: 0x00932E9A File Offset: 0x0093109A
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_manager_suspend_resume";
			}
		}

		// Token: 0x06019387 RID: 103303 RVA: 0x00932EA4 File Offset: 0x009310A4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.SuspendStatus = (SqlserverHadrSuspendResume)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.SuspendSource = (SqlserverHadrSuspendResumeSource)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.GroupId = Guid.Parse(value);
				return;
			case 4:
				this.ReplicaId = Guid.Parse(value);
				return;
			case 5:
				this.AgDatabaseId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
