using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A0B RID: 10763
	internal sealed class QueryRpcProcessCmdDeleteRow : SqlDenaliExtendedEvent
	{
		// Token: 0x1700817F RID: 33151
		// (get) Token: 0x06019EDC RID: 106204 RVA: 0x0093F375 File Offset: 0x0093D575
		// (set) Token: 0x06019EDD RID: 106205 RVA: 0x0093F37D File Offset: 0x0093D57D
		public ulong Accessor { get; set; }

		// Token: 0x17008180 RID: 33152
		// (get) Token: 0x06019EDE RID: 106206 RVA: 0x0093F386 File Offset: 0x0093D586
		// (set) Token: 0x06019EDF RID: 106207 RVA: 0x0093F38E File Offset: 0x0093D58E
		public ulong Row { get; set; }

		// Token: 0x17008181 RID: 33153
		// (get) Token: 0x06019EE0 RID: 106208 RVA: 0x0093F397 File Offset: 0x0093D597
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_process_cmd_delete_row";
			}
		}

		// Token: 0x06019EE1 RID: 106209 RVA: 0x0093F3A0 File Offset: 0x0093D5A0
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
