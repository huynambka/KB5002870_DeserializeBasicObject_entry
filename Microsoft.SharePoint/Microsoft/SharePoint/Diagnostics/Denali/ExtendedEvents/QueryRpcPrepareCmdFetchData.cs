using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A00 RID: 10752
	internal sealed class QueryRpcPrepareCmdFetchData : SqlDenaliExtendedEvent
	{
		// Token: 0x1700815B RID: 33115
		// (get) Token: 0x06019E89 RID: 106121 RVA: 0x0093EE6E File Offset: 0x0093D06E
		// (set) Token: 0x06019E8A RID: 106122 RVA: 0x0093EE76 File Offset: 0x0093D076
		public ulong Accessor { get; set; }

		// Token: 0x1700815C RID: 33116
		// (get) Token: 0x06019E8B RID: 106123 RVA: 0x0093EE7F File Offset: 0x0093D07F
		// (set) Token: 0x06019E8C RID: 106124 RVA: 0x0093EE87 File Offset: 0x0093D087
		public ulong AccessorBindings { get; set; }

		// Token: 0x1700815D RID: 33117
		// (get) Token: 0x06019E8D RID: 106125 RVA: 0x0093EE90 File Offset: 0x0093D090
		// (set) Token: 0x06019E8E RID: 106126 RVA: 0x0093EE98 File Offset: 0x0093D098
		public uint AccessorBufferSize { get; set; }

		// Token: 0x1700815E RID: 33118
		// (get) Token: 0x06019E8F RID: 106127 RVA: 0x0093EEA1 File Offset: 0x0093D0A1
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_prepare_cmd_fetch_data";
			}
		}

		// Token: 0x06019E90 RID: 106128 RVA: 0x0093EEA8 File Offset: 0x0093D0A8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Accessor = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.AccessorBindings = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.AccessorBufferSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
