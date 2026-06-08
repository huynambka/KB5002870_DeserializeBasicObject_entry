using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A0D RID: 10765
	internal sealed class QueryRpcProcessCmdGetData : SqlDenaliExtendedEvent
	{
		// Token: 0x17008184 RID: 33156
		// (get) Token: 0x06019EE8 RID: 106216 RVA: 0x0093F431 File Offset: 0x0093D631
		// (set) Token: 0x06019EE9 RID: 106217 RVA: 0x0093F439 File Offset: 0x0093D639
		public ulong Accessor { get; set; }

		// Token: 0x17008185 RID: 33157
		// (get) Token: 0x06019EEA RID: 106218 RVA: 0x0093F442 File Offset: 0x0093D642
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_process_cmd_get_data";
			}
		}

		// Token: 0x06019EEB RID: 106219 RVA: 0x0093F44C File Offset: 0x0093D64C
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
