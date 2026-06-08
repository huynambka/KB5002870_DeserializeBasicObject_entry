using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029F6 RID: 10742
	internal sealed class QueryRpcFetchNextRow : SqlDenaliExtendedEvent
	{
		// Token: 0x17008127 RID: 33063
		// (get) Token: 0x06019E17 RID: 106007 RVA: 0x0093E6AD File Offset: 0x0093C8AD
		// (set) Token: 0x06019E18 RID: 106008 RVA: 0x0093E6B5 File Offset: 0x0093C8B5
		public ulong Accessor { get; set; }

		// Token: 0x17008128 RID: 33064
		// (get) Token: 0x06019E19 RID: 106009 RVA: 0x0093E6BE File Offset: 0x0093C8BE
		// (set) Token: 0x06019E1A RID: 106010 RVA: 0x0093E6C6 File Offset: 0x0093C8C6
		public ulong AccessorBindings { get; set; }

		// Token: 0x17008129 RID: 33065
		// (get) Token: 0x06019E1B RID: 106011 RVA: 0x0093E6CF File Offset: 0x0093C8CF
		// (set) Token: 0x06019E1C RID: 106012 RVA: 0x0093E6D7 File Offset: 0x0093C8D7
		public uint AccessorBufferSize { get; set; }

		// Token: 0x1700812A RID: 33066
		// (get) Token: 0x06019E1D RID: 106013 RVA: 0x0093E6E0 File Offset: 0x0093C8E0
		// (set) Token: 0x06019E1E RID: 106014 RVA: 0x0093E6E8 File Offset: 0x0093C8E8
		public bool UseLocalRowset { get; set; }

		// Token: 0x1700812B RID: 33067
		// (get) Token: 0x06019E1F RID: 106015 RVA: 0x0093E6F1 File Offset: 0x0093C8F1
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_fetch_next_row";
			}
		}

		// Token: 0x06019E20 RID: 106016 RVA: 0x0093E6F8 File Offset: 0x0093C8F8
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
				this.UseLocalRowset = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
