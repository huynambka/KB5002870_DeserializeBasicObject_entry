using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002969 RID: 10601
	internal sealed class HadrTransportUcsConnectionInfo : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D08 RID: 32008
		// (get) Token: 0x0601954C RID: 103756 RVA: 0x00934CEA File Offset: 0x00932EEA
		// (set) Token: 0x0601954D RID: 103757 RVA: 0x00934CF2 File Offset: 0x00932EF2
		public Guid AvailabilityGroupId { get; set; }

		// Token: 0x17007D09 RID: 32009
		// (get) Token: 0x0601954E RID: 103758 RVA: 0x00934CFB File Offset: 0x00932EFB
		// (set) Token: 0x0601954F RID: 103759 RVA: 0x00934D03 File Offset: 0x00932F03
		public Guid LocalAvailabilityReplicaId { get; set; }

		// Token: 0x17007D0A RID: 32010
		// (get) Token: 0x06019550 RID: 103760 RVA: 0x00934D0C File Offset: 0x00932F0C
		// (set) Token: 0x06019551 RID: 103761 RVA: 0x00934D14 File Offset: 0x00932F14
		public Guid TargetAvailabilityReplicaId { get; set; }

		// Token: 0x17007D0B RID: 32011
		// (get) Token: 0x06019552 RID: 103762 RVA: 0x00934D1D File Offset: 0x00932F1D
		// (set) Token: 0x06019553 RID: 103763 RVA: 0x00934D25 File Offset: 0x00932F25
		public Guid UcsConnectionId { get; set; }

		// Token: 0x17007D0C RID: 32012
		// (get) Token: 0x06019554 RID: 103764 RVA: 0x00934D2E File Offset: 0x00932F2E
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_transport_ucs_connection_info";
			}
		}

		// Token: 0x06019555 RID: 103765 RVA: 0x00934D38 File Offset: 0x00932F38
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.AvailabilityGroupId = Guid.Parse(value);
				return;
			case 1:
				this.LocalAvailabilityReplicaId = Guid.Parse(value);
				return;
			case 2:
				this.TargetAvailabilityReplicaId = Guid.Parse(value);
				return;
			case 3:
				this.UcsConnectionId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
