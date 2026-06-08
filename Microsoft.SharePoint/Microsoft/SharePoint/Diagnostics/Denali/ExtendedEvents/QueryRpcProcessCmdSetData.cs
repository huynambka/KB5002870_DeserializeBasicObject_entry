using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A12 RID: 10770
	internal sealed class QueryRpcProcessCmdSetData : SqlDenaliExtendedEvent
	{
		// Token: 0x1700818C RID: 33164
		// (get) Token: 0x06019EFD RID: 106237 RVA: 0x0093F521 File Offset: 0x0093D721
		// (set) Token: 0x06019EFE RID: 106238 RVA: 0x0093F529 File Offset: 0x0093D729
		public ulong Accessor { get; set; }

		// Token: 0x1700818D RID: 33165
		// (get) Token: 0x06019EFF RID: 106239 RVA: 0x0093F532 File Offset: 0x0093D732
		// (set) Token: 0x06019F00 RID: 106240 RVA: 0x0093F53A File Offset: 0x0093D73A
		public ulong Row { get; set; }

		// Token: 0x1700818E RID: 33166
		// (get) Token: 0x06019F01 RID: 106241 RVA: 0x0093F543 File Offset: 0x0093D743
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_process_cmd_set_data";
			}
		}

		// Token: 0x06019F02 RID: 106242 RVA: 0x0093F54C File Offset: 0x0093D74C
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
