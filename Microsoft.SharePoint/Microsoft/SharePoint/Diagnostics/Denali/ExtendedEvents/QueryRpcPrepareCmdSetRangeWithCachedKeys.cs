using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A08 RID: 10760
	internal sealed class QueryRpcPrepareCmdSetRangeWithCachedKeys : SqlDenaliExtendedEvent
	{
		// Token: 0x17008174 RID: 33140
		// (get) Token: 0x06019EC3 RID: 106179 RVA: 0x0093F1F1 File Offset: 0x0093D3F1
		// (set) Token: 0x06019EC4 RID: 106180 RVA: 0x0093F1F9 File Offset: 0x0093D3F9
		public ulong Accessor { get; set; }

		// Token: 0x17008175 RID: 33141
		// (get) Token: 0x06019EC5 RID: 106181 RVA: 0x0093F202 File Offset: 0x0093D402
		// (set) Token: 0x06019EC6 RID: 106182 RVA: 0x0093F20A File Offset: 0x0093D40A
		public ulong AccessorBindings { get; set; }

		// Token: 0x17008176 RID: 33142
		// (get) Token: 0x06019EC7 RID: 106183 RVA: 0x0093F213 File Offset: 0x0093D413
		// (set) Token: 0x06019EC8 RID: 106184 RVA: 0x0093F21B File Offset: 0x0093D41B
		public uint AccessorBufferSize { get; set; }

		// Token: 0x17008177 RID: 33143
		// (get) Token: 0x06019EC9 RID: 106185 RVA: 0x0093F224 File Offset: 0x0093D424
		// (set) Token: 0x06019ECA RID: 106186 RVA: 0x0093F22C File Offset: 0x0093D42C
		public bool OneRow { get; set; }

		// Token: 0x17008178 RID: 33144
		// (get) Token: 0x06019ECB RID: 106187 RVA: 0x0093F235 File Offset: 0x0093D435
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_prepare_cmd_set_range_with_cached_keys";
			}
		}

		// Token: 0x06019ECC RID: 106188 RVA: 0x0093F23C File Offset: 0x0093D43C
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
