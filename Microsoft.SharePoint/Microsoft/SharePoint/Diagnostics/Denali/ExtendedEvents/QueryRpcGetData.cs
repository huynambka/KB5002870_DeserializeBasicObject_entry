using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029F8 RID: 10744
	internal sealed class QueryRpcGetData : SqlDenaliExtendedEvent
	{
		// Token: 0x17008135 RID: 33077
		// (get) Token: 0x06019E35 RID: 106037 RVA: 0x0093E8C9 File Offset: 0x0093CAC9
		// (set) Token: 0x06019E36 RID: 106038 RVA: 0x0093E8D1 File Offset: 0x0093CAD1
		public ulong Accessor { get; set; }

		// Token: 0x17008136 RID: 33078
		// (get) Token: 0x06019E37 RID: 106039 RVA: 0x0093E8DA File Offset: 0x0093CADA
		// (set) Token: 0x06019E38 RID: 106040 RVA: 0x0093E8E2 File Offset: 0x0093CAE2
		public ulong AccessorBindings { get; set; }

		// Token: 0x17008137 RID: 33079
		// (get) Token: 0x06019E39 RID: 106041 RVA: 0x0093E8EB File Offset: 0x0093CAEB
		// (set) Token: 0x06019E3A RID: 106042 RVA: 0x0093E8F3 File Offset: 0x0093CAF3
		public uint AccessorBufferSize { get; set; }

		// Token: 0x17008138 RID: 33080
		// (get) Token: 0x06019E3B RID: 106043 RVA: 0x0093E8FC File Offset: 0x0093CAFC
		// (set) Token: 0x06019E3C RID: 106044 RVA: 0x0093E904 File Offset: 0x0093CB04
		public bool UseLocalRowset { get; set; }

		// Token: 0x17008139 RID: 33081
		// (get) Token: 0x06019E3D RID: 106045 RVA: 0x0093E90D File Offset: 0x0093CB0D
		// (set) Token: 0x06019E3E RID: 106046 RVA: 0x0093E915 File Offset: 0x0093CB15
		public bool AfterUpdate { get; set; }

		// Token: 0x1700813A RID: 33082
		// (get) Token: 0x06019E3F RID: 106047 RVA: 0x0093E91E File Offset: 0x0093CB1E
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_get_data";
			}
		}

		// Token: 0x06019E40 RID: 106048 RVA: 0x0093E928 File Offset: 0x0093CB28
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
			case 4:
				this.AfterUpdate = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
