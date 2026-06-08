using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A0C RID: 10764
	internal sealed class QueryRpcProcessCmdFetchData : SqlDenaliExtendedEvent
	{
		// Token: 0x17008182 RID: 33154
		// (get) Token: 0x06019EE3 RID: 106211 RVA: 0x0093F3E9 File Offset: 0x0093D5E9
		// (set) Token: 0x06019EE4 RID: 106212 RVA: 0x0093F3F1 File Offset: 0x0093D5F1
		public ulong Accessor { get; set; }

		// Token: 0x17008183 RID: 33155
		// (get) Token: 0x06019EE5 RID: 106213 RVA: 0x0093F3FA File Offset: 0x0093D5FA
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_process_cmd_fetch_data";
			}
		}

		// Token: 0x06019EE6 RID: 106214 RVA: 0x0093F404 File Offset: 0x0093D604
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.Accessor = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
	}
}
