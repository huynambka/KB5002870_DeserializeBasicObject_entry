using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002928 RID: 10536
	internal sealed class HadrAgWsfcResourceState : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B5F RID: 31583
		// (get) Token: 0x060191B9 RID: 102841 RVA: 0x009310D3 File Offset: 0x0092F2D3
		// (set) Token: 0x060191BA RID: 102842 RVA: 0x009310DB File Offset: 0x0092F2DB
		public SqlserverHadrClusterResourceState ResourceState { get; set; }

		// Token: 0x17007B60 RID: 31584
		// (get) Token: 0x060191BB RID: 102843 RVA: 0x009310E4 File Offset: 0x0092F2E4
		// (set) Token: 0x060191BC RID: 102844 RVA: 0x009310EC File Offset: 0x0092F2EC
		public string IdOrName { get; set; }

		// Token: 0x17007B61 RID: 31585
		// (get) Token: 0x060191BD RID: 102845 RVA: 0x009310F5 File Offset: 0x0092F2F5
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_ag_wsfc_resource_state";
			}
		}

		// Token: 0x060191BE RID: 102846 RVA: 0x009310FC File Offset: 0x0092F2FC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ResourceState = (SqlserverHadrClusterResourceState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.IdOrName = value;
				return;
			default:
				return;
			}
		}
	}
}
