using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A03 RID: 10755
	internal sealed class QueryRpcPrepareCmdInsertRow : SqlDenaliExtendedEvent
	{
		// Token: 0x17008164 RID: 33124
		// (get) Token: 0x06019E9E RID: 106142 RVA: 0x0093EFB4 File Offset: 0x0093D1B4
		// (set) Token: 0x06019E9F RID: 106143 RVA: 0x0093EFBC File Offset: 0x0093D1BC
		public ulong Accessor { get; set; }

		// Token: 0x17008165 RID: 33125
		// (get) Token: 0x06019EA0 RID: 106144 RVA: 0x0093EFC5 File Offset: 0x0093D1C5
		// (set) Token: 0x06019EA1 RID: 106145 RVA: 0x0093EFCD File Offset: 0x0093D1CD
		public ulong AccessorBindings { get; set; }

		// Token: 0x17008166 RID: 33126
		// (get) Token: 0x06019EA2 RID: 106146 RVA: 0x0093EFD6 File Offset: 0x0093D1D6
		// (set) Token: 0x06019EA3 RID: 106147 RVA: 0x0093EFDE File Offset: 0x0093D1DE
		public uint AccessorBufferSize { get; set; }

		// Token: 0x17008167 RID: 33127
		// (get) Token: 0x06019EA4 RID: 106148 RVA: 0x0093EFE7 File Offset: 0x0093D1E7
		// (set) Token: 0x06019EA5 RID: 106149 RVA: 0x0093EFEF File Offset: 0x0093D1EF
		public bool UseLocateOrInsert { get; set; }

		// Token: 0x17008168 RID: 33128
		// (get) Token: 0x06019EA6 RID: 106150 RVA: 0x0093EFF8 File Offset: 0x0093D1F8
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_prepare_cmd_insert_row";
			}
		}

		// Token: 0x06019EA7 RID: 106151 RVA: 0x0093F000 File Offset: 0x0093D200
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
				this.UseLocateOrInsert = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
