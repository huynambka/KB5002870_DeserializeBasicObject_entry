using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029F9 RID: 10745
	internal sealed class QueryRpcGoDormant : SqlDenaliExtendedEvent
	{
		// Token: 0x1700813B RID: 33083
		// (get) Token: 0x06019E42 RID: 106050 RVA: 0x0093E9B3 File Offset: 0x0093CBB3
		// (set) Token: 0x06019E43 RID: 106051 RVA: 0x0093E9BB File Offset: 0x0093CBBB
		public bool InCloneLoop { get; set; }

		// Token: 0x1700813C RID: 33084
		// (get) Token: 0x06019E44 RID: 106052 RVA: 0x0093E9C4 File Offset: 0x0093CBC4
		// (set) Token: 0x06019E45 RID: 106053 RVA: 0x0093E9CC File Offset: 0x0093CBCC
		public bool UseLocalRowset { get; set; }

		// Token: 0x1700813D RID: 33085
		// (get) Token: 0x06019E46 RID: 106054 RVA: 0x0093E9D5 File Offset: 0x0093CBD5
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_go_dormant";
			}
		}

		// Token: 0x06019E47 RID: 106055 RVA: 0x0093E9DC File Offset: 0x0093CBDC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.InCloneLoop = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.UseLocalRowset = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
