using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A0A RID: 10762
	internal sealed class QueryRpcPrepareToDelete : SqlDenaliExtendedEvent
	{
		// Token: 0x1700817D RID: 33149
		// (get) Token: 0x06019ED7 RID: 106199 RVA: 0x0093F32D File Offset: 0x0093D52D
		// (set) Token: 0x06019ED8 RID: 106200 RVA: 0x0093F335 File Offset: 0x0093D535
		public bool UseLocalRowset { get; set; }

		// Token: 0x1700817E RID: 33150
		// (get) Token: 0x06019ED9 RID: 106201 RVA: 0x0093F33E File Offset: 0x0093D53E
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_prepare_to_delete";
			}
		}

		// Token: 0x06019EDA RID: 106202 RVA: 0x0093F348 File Offset: 0x0093D548
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.UseLocalRowset = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
	}
}
