using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A01 RID: 10753
	internal sealed class QueryRpcPrepareCmdGetData : SqlDenaliExtendedEvent
	{
		// Token: 0x1700815F RID: 33119
		// (get) Token: 0x06019E92 RID: 106130 RVA: 0x0093EF07 File Offset: 0x0093D107
		// (set) Token: 0x06019E93 RID: 106131 RVA: 0x0093EF0F File Offset: 0x0093D10F
		public ulong Accessor { get; set; }

		// Token: 0x17008160 RID: 33120
		// (get) Token: 0x06019E94 RID: 106132 RVA: 0x0093EF18 File Offset: 0x0093D118
		// (set) Token: 0x06019E95 RID: 106133 RVA: 0x0093EF20 File Offset: 0x0093D120
		public ulong AccessorBindings { get; set; }

		// Token: 0x17008161 RID: 33121
		// (get) Token: 0x06019E96 RID: 106134 RVA: 0x0093EF29 File Offset: 0x0093D129
		// (set) Token: 0x06019E97 RID: 106135 RVA: 0x0093EF31 File Offset: 0x0093D131
		public uint AccessorBufferSize { get; set; }

		// Token: 0x17008162 RID: 33122
		// (get) Token: 0x06019E98 RID: 106136 RVA: 0x0093EF3A File Offset: 0x0093D13A
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_prepare_cmd_get_data";
			}
		}

		// Token: 0x06019E99 RID: 106137 RVA: 0x0093EF44 File Offset: 0x0093D144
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
