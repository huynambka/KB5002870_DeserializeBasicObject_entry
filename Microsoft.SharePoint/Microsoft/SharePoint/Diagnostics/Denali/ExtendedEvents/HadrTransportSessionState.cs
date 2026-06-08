using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002968 RID: 10600
	internal sealed class HadrTransportSessionState : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D01 RID: 32001
		// (get) Token: 0x0601953D RID: 103741 RVA: 0x00934BE8 File Offset: 0x00932DE8
		// (set) Token: 0x0601953E RID: 103742 RVA: 0x00934BF0 File Offset: 0x00932DF0
		public bool Success { get; set; }

		// Token: 0x17007D02 RID: 32002
		// (get) Token: 0x0601953F RID: 103743 RVA: 0x00934BF9 File Offset: 0x00932DF9
		// (set) Token: 0x06019540 RID: 103744 RVA: 0x00934C01 File Offset: 0x00932E01
		public SqlserverHadrSessionState CurrentState { get; set; }

		// Token: 0x17007D03 RID: 32003
		// (get) Token: 0x06019541 RID: 103745 RVA: 0x00934C0A File Offset: 0x00932E0A
		// (set) Token: 0x06019542 RID: 103746 RVA: 0x00934C12 File Offset: 0x00932E12
		public SqlserverHadrSessionState TargetState { get; set; }

		// Token: 0x17007D04 RID: 32004
		// (get) Token: 0x06019543 RID: 103747 RVA: 0x00934C1B File Offset: 0x00932E1B
		// (set) Token: 0x06019544 RID: 103748 RVA: 0x00934C23 File Offset: 0x00932E23
		public Guid AvailabilityGroupId { get; set; }

		// Token: 0x17007D05 RID: 32005
		// (get) Token: 0x06019545 RID: 103749 RVA: 0x00934C2C File Offset: 0x00932E2C
		// (set) Token: 0x06019546 RID: 103750 RVA: 0x00934C34 File Offset: 0x00932E34
		public Guid LocalAvailabilityReplicaId { get; set; }

		// Token: 0x17007D06 RID: 32006
		// (get) Token: 0x06019547 RID: 103751 RVA: 0x00934C3D File Offset: 0x00932E3D
		// (set) Token: 0x06019548 RID: 103752 RVA: 0x00934C45 File Offset: 0x00932E45
		public Guid TargetAvailabilityReplicaId { get; set; }

		// Token: 0x17007D07 RID: 32007
		// (get) Token: 0x06019549 RID: 103753 RVA: 0x00934C4E File Offset: 0x00932E4E
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_transport_session_state";
			}
		}

		// Token: 0x0601954A RID: 103754 RVA: 0x00934C58 File Offset: 0x00932E58
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Success = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CurrentState = (SqlserverHadrSessionState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.TargetState = (SqlserverHadrSessionState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.AvailabilityGroupId = Guid.Parse(value);
				return;
			case 4:
				this.LocalAvailabilityReplicaId = Guid.Parse(value);
				return;
			case 5:
				this.TargetAvailabilityReplicaId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
