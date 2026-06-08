using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029F2 RID: 10738
	internal sealed class QueryRpcCreateAccessor : SqlDenaliExtendedEvent
	{
		// Token: 0x1700811A RID: 33050
		// (get) Token: 0x06019DF9 RID: 105977 RVA: 0x0093E4BB File Offset: 0x0093C6BB
		// (set) Token: 0x06019DFA RID: 105978 RVA: 0x0093E4C3 File Offset: 0x0093C6C3
		public ulong Accessor { get; set; }

		// Token: 0x1700811B RID: 33051
		// (get) Token: 0x06019DFB RID: 105979 RVA: 0x0093E4CC File Offset: 0x0093C6CC
		// (set) Token: 0x06019DFC RID: 105980 RVA: 0x0093E4D4 File Offset: 0x0093C6D4
		public ulong AccessorBindings { get; set; }

		// Token: 0x1700811C RID: 33052
		// (get) Token: 0x06019DFD RID: 105981 RVA: 0x0093E4DD File Offset: 0x0093C6DD
		// (set) Token: 0x06019DFE RID: 105982 RVA: 0x0093E4E5 File Offset: 0x0093C6E5
		public uint AccessorBufferSize { get; set; }

		// Token: 0x1700811D RID: 33053
		// (get) Token: 0x06019DFF RID: 105983 RVA: 0x0093E4EE File Offset: 0x0093C6EE
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_create_accessor";
			}
		}

		// Token: 0x06019E00 RID: 105984 RVA: 0x0093E4F8 File Offset: 0x0093C6F8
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
