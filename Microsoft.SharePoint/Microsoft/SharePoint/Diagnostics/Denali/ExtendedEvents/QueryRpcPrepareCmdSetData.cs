using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A05 RID: 10757
	internal sealed class QueryRpcPrepareCmdSetData : SqlDenaliExtendedEvent
	{
		// Token: 0x1700816A RID: 33130
		// (get) Token: 0x06019EAC RID: 106156 RVA: 0x0093F086 File Offset: 0x0093D286
		// (set) Token: 0x06019EAD RID: 106157 RVA: 0x0093F08E File Offset: 0x0093D28E
		public ulong Accessor { get; set; }

		// Token: 0x1700816B RID: 33131
		// (get) Token: 0x06019EAE RID: 106158 RVA: 0x0093F097 File Offset: 0x0093D297
		// (set) Token: 0x06019EAF RID: 106159 RVA: 0x0093F09F File Offset: 0x0093D29F
		public ulong AccessorBindings { get; set; }

		// Token: 0x1700816C RID: 33132
		// (get) Token: 0x06019EB0 RID: 106160 RVA: 0x0093F0A8 File Offset: 0x0093D2A8
		// (set) Token: 0x06019EB1 RID: 106161 RVA: 0x0093F0B0 File Offset: 0x0093D2B0
		public uint AccessorBufferSize { get; set; }

		// Token: 0x1700816D RID: 33133
		// (get) Token: 0x06019EB2 RID: 106162 RVA: 0x0093F0B9 File Offset: 0x0093D2B9
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_prepare_cmd_set_data";
			}
		}

		// Token: 0x06019EB3 RID: 106163 RVA: 0x0093F0C0 File Offset: 0x0093D2C0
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
