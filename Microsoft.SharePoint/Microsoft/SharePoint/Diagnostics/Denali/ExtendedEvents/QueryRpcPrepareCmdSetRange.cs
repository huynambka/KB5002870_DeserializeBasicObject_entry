using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A07 RID: 10759
	internal sealed class QueryRpcPrepareCmdSetRange : SqlDenaliExtendedEvent
	{
		// Token: 0x1700816F RID: 33135
		// (get) Token: 0x06019EB8 RID: 106168 RVA: 0x0093F130 File Offset: 0x0093D330
		// (set) Token: 0x06019EB9 RID: 106169 RVA: 0x0093F138 File Offset: 0x0093D338
		public ulong Accessor { get; set; }

		// Token: 0x17008170 RID: 33136
		// (get) Token: 0x06019EBA RID: 106170 RVA: 0x0093F141 File Offset: 0x0093D341
		// (set) Token: 0x06019EBB RID: 106171 RVA: 0x0093F149 File Offset: 0x0093D349
		public ulong AccessorBindings { get; set; }

		// Token: 0x17008171 RID: 33137
		// (get) Token: 0x06019EBC RID: 106172 RVA: 0x0093F152 File Offset: 0x0093D352
		// (set) Token: 0x06019EBD RID: 106173 RVA: 0x0093F15A File Offset: 0x0093D35A
		public uint AccessorBufferSize { get; set; }

		// Token: 0x17008172 RID: 33138
		// (get) Token: 0x06019EBE RID: 106174 RVA: 0x0093F163 File Offset: 0x0093D363
		// (set) Token: 0x06019EBF RID: 106175 RVA: 0x0093F16B File Offset: 0x0093D36B
		public bool OneRow { get; set; }

		// Token: 0x17008173 RID: 33139
		// (get) Token: 0x06019EC0 RID: 106176 RVA: 0x0093F174 File Offset: 0x0093D374
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_prepare_cmd_set_range";
			}
		}

		// Token: 0x06019EC1 RID: 106177 RVA: 0x0093F17C File Offset: 0x0093D37C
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
			case 3:
				this.OneRow = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
