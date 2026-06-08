using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A11 RID: 10769
	internal sealed class QueryRpcProcessCmdPrepareToDelete : SqlDenaliExtendedEvent
	{
		// Token: 0x17008189 RID: 33161
		// (get) Token: 0x06019EF6 RID: 106230 RVA: 0x0093F4AC File Offset: 0x0093D6AC
		// (set) Token: 0x06019EF7 RID: 106231 RVA: 0x0093F4B4 File Offset: 0x0093D6B4
		public ulong Accessor { get; set; }

		// Token: 0x1700818A RID: 33162
		// (get) Token: 0x06019EF8 RID: 106232 RVA: 0x0093F4BD File Offset: 0x0093D6BD
		// (set) Token: 0x06019EF9 RID: 106233 RVA: 0x0093F4C5 File Offset: 0x0093D6C5
		public ulong Row { get; set; }

		// Token: 0x1700818B RID: 33163
		// (get) Token: 0x06019EFA RID: 106234 RVA: 0x0093F4CE File Offset: 0x0093D6CE
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_process_cmd_prepare_to_delete";
			}
		}

		// Token: 0x06019EFB RID: 106235 RVA: 0x0093F4D8 File Offset: 0x0093D6D8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Accessor = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Row = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
