using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029FA RID: 10746
	internal sealed class QueryRpcInsertIndexRow : SqlDenaliExtendedEvent
	{
		// Token: 0x1700813E RID: 33086
		// (get) Token: 0x06019E49 RID: 106057 RVA: 0x0093EA25 File Offset: 0x0093CC25
		// (set) Token: 0x06019E4A RID: 106058 RVA: 0x0093EA2D File Offset: 0x0093CC2D
		public ulong Accessor { get; set; }

		// Token: 0x1700813F RID: 33087
		// (get) Token: 0x06019E4B RID: 106059 RVA: 0x0093EA36 File Offset: 0x0093CC36
		// (set) Token: 0x06019E4C RID: 106060 RVA: 0x0093EA3E File Offset: 0x0093CC3E
		public ulong AccessorBindings { get; set; }

		// Token: 0x17008140 RID: 33088
		// (get) Token: 0x06019E4D RID: 106061 RVA: 0x0093EA47 File Offset: 0x0093CC47
		// (set) Token: 0x06019E4E RID: 106062 RVA: 0x0093EA4F File Offset: 0x0093CC4F
		public uint AccessorBufferSize { get; set; }

		// Token: 0x17008141 RID: 33089
		// (get) Token: 0x06019E4F RID: 106063 RVA: 0x0093EA58 File Offset: 0x0093CC58
		// (set) Token: 0x06019E50 RID: 106064 RVA: 0x0093EA60 File Offset: 0x0093CC60
		public bool UseLocalRowset { get; set; }

		// Token: 0x17008142 RID: 33090
		// (get) Token: 0x06019E51 RID: 106065 RVA: 0x0093EA69 File Offset: 0x0093CC69
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_insert_index_row";
			}
		}

		// Token: 0x06019E52 RID: 106066 RVA: 0x0093EA70 File Offset: 0x0093CC70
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
