using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002932 RID: 10546
	internal sealed class HadrDatabaseFlowControlAction : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B8C RID: 31628
		// (get) Token: 0x0601921D RID: 102941 RVA: 0x0093173C File Offset: 0x0092F93C
		// (set) Token: 0x0601921E RID: 102942 RVA: 0x00931744 File Offset: 0x0092F944
		public SqlserverDbmFlowControlAction ControlAction { get; set; }

		// Token: 0x17007B8D RID: 31629
		// (get) Token: 0x0601921F RID: 102943 RVA: 0x0093174D File Offset: 0x0092F94D
		// (set) Token: 0x06019220 RID: 102944 RVA: 0x00931755 File Offset: 0x0092F955
		public ulong Duration { get; set; }

		// Token: 0x17007B8E RID: 31630
		// (get) Token: 0x06019221 RID: 102945 RVA: 0x0093175E File Offset: 0x0092F95E
		// (set) Token: 0x06019222 RID: 102946 RVA: 0x00931766 File Offset: 0x0092F966
		public Guid AvailabilityGroupId { get; set; }

		// Token: 0x17007B8F RID: 31631
		// (get) Token: 0x06019223 RID: 102947 RVA: 0x0093176F File Offset: 0x0092F96F
		// (set) Token: 0x06019224 RID: 102948 RVA: 0x00931777 File Offset: 0x0092F977
		public Guid LocalAvailabilityReplicaId { get; set; }

		// Token: 0x17007B90 RID: 31632
		// (get) Token: 0x06019225 RID: 102949 RVA: 0x00931780 File Offset: 0x0092F980
		// (set) Token: 0x06019226 RID: 102950 RVA: 0x00931788 File Offset: 0x0092F988
		public Guid DatabaseReplicaId { get; set; }

		// Token: 0x17007B91 RID: 31633
		// (get) Token: 0x06019227 RID: 102951 RVA: 0x00931791 File Offset: 0x0092F991
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_database_flow_control_action";
			}
		}

		// Token: 0x06019228 RID: 102952 RVA: 0x00931798 File Offset: 0x0092F998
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
				this.DatabaseReplicaId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
