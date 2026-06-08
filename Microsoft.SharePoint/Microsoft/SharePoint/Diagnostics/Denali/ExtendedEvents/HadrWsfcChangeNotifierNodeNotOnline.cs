using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200296D RID: 10605
	internal sealed class HadrWsfcChangeNotifierNodeNotOnline : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D1B RID: 32027
		// (get) Token: 0x06019576 RID: 103798 RVA: 0x00934FAF File Offset: 0x009331AF
		// (set) Token: 0x06019577 RID: 103799 RVA: 0x00934FB7 File Offset: 0x009331B7
		public SqlserverHadrAgccClusterNodeState LocalNodeState { get; set; }

		// Token: 0x17007D1C RID: 32028
		// (get) Token: 0x06019578 RID: 103800 RVA: 0x00934FC0 File Offset: 0x009331C0
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_wsfc_change_notifier_node_not_online";
			}
		}

		// Token: 0x06019579 RID: 103801 RVA: 0x00934FC8 File Offset: 0x009331C8
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.LocalNodeState = (SqlserverHadrAgccClusterNodeState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
