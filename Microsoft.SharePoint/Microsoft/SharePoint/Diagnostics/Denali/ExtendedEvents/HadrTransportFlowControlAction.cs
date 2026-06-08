using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002967 RID: 10599
	internal sealed class HadrTransportFlowControlAction : SqlDenaliExtendedEvent
	{
		// Token: 0x17007CFB RID: 31995
		// (get) Token: 0x06019530 RID: 103728 RVA: 0x00934B0D File Offset: 0x00932D0D
		// (set) Token: 0x06019531 RID: 103729 RVA: 0x00934B15 File Offset: 0x00932D15
		public SqlserverDbmFlowControlAction ControlAction { get; set; }

		// Token: 0x17007CFC RID: 31996
		// (get) Token: 0x06019532 RID: 103730 RVA: 0x00934B1E File Offset: 0x00932D1E
		// (set) Token: 0x06019533 RID: 103731 RVA: 0x00934B26 File Offset: 0x00932D26
		public ulong Duration { get; set; }

		// Token: 0x17007CFD RID: 31997
		// (get) Token: 0x06019534 RID: 103732 RVA: 0x00934B2F File Offset: 0x00932D2F
		// (set) Token: 0x06019535 RID: 103733 RVA: 0x00934B37 File Offset: 0x00932D37
		public Guid AvailabilityGroupId { get; set; }

		// Token: 0x17007CFE RID: 31998
		// (get) Token: 0x06019536 RID: 103734 RVA: 0x00934B40 File Offset: 0x00932D40
		// (set) Token: 0x06019537 RID: 103735 RVA: 0x00934B48 File Offset: 0x00932D48
		public Guid LocalAvailabilityReplicaId { get; set; }

		// Token: 0x17007CFF RID: 31999
		// (get) Token: 0x06019538 RID: 103736 RVA: 0x00934B51 File Offset: 0x00932D51
		// (set) Token: 0x06019539 RID: 103737 RVA: 0x00934B59 File Offset: 0x00932D59
		public Guid TargetAvailabilityReplicaId { get; set; }

		// Token: 0x17007D00 RID: 32000
		// (get) Token: 0x0601953A RID: 103738 RVA: 0x00934B62 File Offset: 0x00932D62
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_transport_flow_control_action";
			}
		}

		// Token: 0x0601953B RID: 103739 RVA: 0x00934B6C File Offset: 0x00932D6C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ControlAction = (SqlserverDbmFlowControlAction)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.AvailabilityGroupId = Guid.Parse(value);
				return;
			case 3:
				this.LocalAvailabilityReplicaId = Guid.Parse(value);
				return;
			case 4:
				this.TargetAvailabilityReplicaId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
