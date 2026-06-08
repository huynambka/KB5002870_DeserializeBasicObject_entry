using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A24 RID: 10788
	internal sealed class QueryRpcSetCardinality : SqlDenaliExtendedEvent
	{
		// Token: 0x170081F2 RID: 33266
		// (get) Token: 0x06019FDB RID: 106459 RVA: 0x009403A9 File Offset: 0x0093E5A9
		// (set) Token: 0x06019FDC RID: 106460 RVA: 0x009403B1 File Offset: 0x0093E5B1
		public bool UseLocalRowset { get; set; }

		// Token: 0x170081F3 RID: 33267
		// (get) Token: 0x06019FDD RID: 106461 RVA: 0x009403BA File Offset: 0x0093E5BA
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_set_cardinality";
			}
		}

		// Token: 0x06019FDE RID: 106462 RVA: 0x009403C4 File Offset: 0x0093E5C4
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
