using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A27 RID: 10791
	internal sealed class QueryRpcSwitchPartition : SqlDenaliExtendedEvent
	{
		// Token: 0x170081FF RID: 33279
		// (get) Token: 0x06019FF8 RID: 106488 RVA: 0x0094059B File Offset: 0x0093E79B
		// (set) Token: 0x06019FF9 RID: 106489 RVA: 0x009405A3 File Offset: 0x0093E7A3
		public bool UseLocalRowset { get; set; }

		// Token: 0x17008200 RID: 33280
		// (get) Token: 0x06019FFA RID: 106490 RVA: 0x009405AC File Offset: 0x0093E7AC
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_switch_partition";
			}
		}

		// Token: 0x06019FFB RID: 106491 RVA: 0x009405B4 File Offset: 0x0093E7B4
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.UseLocalRowset = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
	}
}
