using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029F5 RID: 10741
	internal sealed class QueryRpcEndUpdate : SqlDenaliExtendedEvent
	{
		// Token: 0x17008125 RID: 33061
		// (get) Token: 0x06019E12 RID: 106002 RVA: 0x0093E665 File Offset: 0x0093C865
		// (set) Token: 0x06019E13 RID: 106003 RVA: 0x0093E66D File Offset: 0x0093C86D
		public bool UseLocalRowset { get; set; }

		// Token: 0x17008126 RID: 33062
		// (get) Token: 0x06019E14 RID: 106004 RVA: 0x0093E676 File Offset: 0x0093C876
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_end_update";
			}
		}

		// Token: 0x06019E15 RID: 106005 RVA: 0x0093E680 File Offset: 0x0093C880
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
