using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002879 RID: 10361
	internal sealed class AvailabilityReplicaStateChange : SqlDenaliExtendedEvent
	{
		// Token: 0x17007794 RID: 30612
		// (get) Token: 0x06018974 RID: 100724 RVA: 0x0092858D File Offset: 0x0092678D
		// (set) Token: 0x06018975 RID: 100725 RVA: 0x00928595 File Offset: 0x00926795
		public SqlserverAvailabilityReplicaState PreviousState { get; set; }

		// Token: 0x17007795 RID: 30613
		// (get) Token: 0x06018976 RID: 100726 RVA: 0x0092859E File Offset: 0x0092679E
		// (set) Token: 0x06018977 RID: 100727 RVA: 0x009285A6 File Offset: 0x009267A6
		public SqlserverAvailabilityReplicaState CurrentState { get; set; }

		// Token: 0x17007796 RID: 30614
		// (get) Token: 0x06018978 RID: 100728 RVA: 0x009285AF File Offset: 0x009267AF
		// (set) Token: 0x06018979 RID: 100729 RVA: 0x009285B7 File Offset: 0x009267B7
		public Guid AvailabilityGroupId { get; set; }

		// Token: 0x17007797 RID: 30615
		// (get) Token: 0x0601897A RID: 100730 RVA: 0x009285C0 File Offset: 0x009267C0
		// (set) Token: 0x0601897B RID: 100731 RVA: 0x009285C8 File Offset: 0x009267C8
		public string AvailabilityGroupName { get; set; }

		// Token: 0x17007798 RID: 30616
		// (get) Token: 0x0601897C RID: 100732 RVA: 0x009285D1 File Offset: 0x009267D1
		// (set) Token: 0x0601897D RID: 100733 RVA: 0x009285D9 File Offset: 0x009267D9
		public Guid AvailabilityReplicaId { get; set; }

		// Token: 0x17007799 RID: 30617
		// (get) Token: 0x0601897E RID: 100734 RVA: 0x009285E2 File Offset: 0x009267E2
		public override string EventName
		{
			get
			{
				return "sqlserver.availability_replica_state_change";
			}
		}

		// Token: 0x0601897F RID: 100735 RVA: 0x009285EC File Offset: 0x009267EC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.PreviousState = (SqlserverAvailabilityReplicaState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CurrentState = (SqlserverAvailabilityReplicaState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.AvailabilityGroupId = Guid.Parse(value);
				return;
			case 3:
				this.AvailabilityGroupName = value;
				return;
			case 4:
				this.AvailabilityReplicaId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
