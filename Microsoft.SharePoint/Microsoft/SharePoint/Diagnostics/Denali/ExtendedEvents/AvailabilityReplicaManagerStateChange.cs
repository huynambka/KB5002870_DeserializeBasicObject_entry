using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002878 RID: 10360
	internal sealed class AvailabilityReplicaManagerStateChange : SqlDenaliExtendedEvent
	{
		// Token: 0x17007792 RID: 30610
		// (get) Token: 0x0601896F RID: 100719 RVA: 0x00928545 File Offset: 0x00926745
		// (set) Token: 0x06018970 RID: 100720 RVA: 0x0092854D File Offset: 0x0092674D
		public SqlserverAvailabilityReplicaManagerState CurrentState { get; set; }

		// Token: 0x17007793 RID: 30611
		// (get) Token: 0x06018971 RID: 100721 RVA: 0x00928556 File Offset: 0x00926756
		public override string EventName
		{
			get
			{
				return "sqlserver.availability_replica_manager_state_change";
			}
		}

		// Token: 0x06018972 RID: 100722 RVA: 0x00928560 File Offset: 0x00926760
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.CurrentState = (SqlserverAvailabilityReplicaManagerState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
