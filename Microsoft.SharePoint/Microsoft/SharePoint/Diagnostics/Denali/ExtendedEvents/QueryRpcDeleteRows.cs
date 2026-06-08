using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029F4 RID: 10740
	internal sealed class QueryRpcDeleteRows : SqlDenaliExtendedEvent
	{
		// Token: 0x17008122 RID: 33058
		// (get) Token: 0x06019E0B RID: 105995 RVA: 0x0093E5F3 File Offset: 0x0093C7F3
		// (set) Token: 0x06019E0C RID: 105996 RVA: 0x0093E5FB File Offset: 0x0093C7FB
		public bool UseLocalRowset { get; set; }

		// Token: 0x17008123 RID: 33059
		// (get) Token: 0x06019E0D RID: 105997 RVA: 0x0093E604 File Offset: 0x0093C804
		// (set) Token: 0x06019E0E RID: 105998 RVA: 0x0093E60C File Offset: 0x0093C80C
		public bool RowDeleted { get; set; }

		// Token: 0x17008124 RID: 33060
		// (get) Token: 0x06019E0F RID: 105999 RVA: 0x0093E615 File Offset: 0x0093C815
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_delete_rows";
			}
		}

		// Token: 0x06019E10 RID: 106000 RVA: 0x0093E61C File Offset: 0x0093C81C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.UseLocalRowset = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.RowDeleted = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
