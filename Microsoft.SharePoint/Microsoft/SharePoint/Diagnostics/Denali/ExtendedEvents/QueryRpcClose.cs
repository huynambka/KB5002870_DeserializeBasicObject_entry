using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029F1 RID: 10737
	internal sealed class QueryRpcClose : SqlDenaliExtendedEvent
	{
		// Token: 0x17008116 RID: 33046
		// (get) Token: 0x06019DF0 RID: 105968 RVA: 0x0093E421 File Offset: 0x0093C621
		// (set) Token: 0x06019DF1 RID: 105969 RVA: 0x0093E429 File Offset: 0x0093C629
		public ulong Accessor { get; set; }

		// Token: 0x17008117 RID: 33047
		// (get) Token: 0x06019DF2 RID: 105970 RVA: 0x0093E432 File Offset: 0x0093C632
		// (set) Token: 0x06019DF3 RID: 105971 RVA: 0x0093E43A File Offset: 0x0093C63A
		public ulong AccessorBindings { get; set; }

		// Token: 0x17008118 RID: 33048
		// (get) Token: 0x06019DF4 RID: 105972 RVA: 0x0093E443 File Offset: 0x0093C643
		// (set) Token: 0x06019DF5 RID: 105973 RVA: 0x0093E44B File Offset: 0x0093C64B
		public uint AccessorBufferSize { get; set; }

		// Token: 0x17008119 RID: 33049
		// (get) Token: 0x06019DF6 RID: 105974 RVA: 0x0093E454 File Offset: 0x0093C654
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_close";
			}
		}

		// Token: 0x06019DF7 RID: 105975 RVA: 0x0093E45C File Offset: 0x0093C65C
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
