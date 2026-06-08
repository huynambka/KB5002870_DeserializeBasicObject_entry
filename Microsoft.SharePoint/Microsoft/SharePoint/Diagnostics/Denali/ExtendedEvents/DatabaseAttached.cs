using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028DA RID: 10458
	internal sealed class DatabaseAttached : SqlDenaliExtendedEvent
	{
		// Token: 0x170079CB RID: 31179
		// (get) Token: 0x06018E43 RID: 101955 RVA: 0x0092D735 File Offset: 0x0092B935
		// (set) Token: 0x06018E44 RID: 101956 RVA: 0x0092D73D File Offset: 0x0092B93D
		public uint DatabaseId { get; set; }

		// Token: 0x170079CC RID: 31180
		// (get) Token: 0x06018E45 RID: 101957 RVA: 0x0092D746 File Offset: 0x0092B946
		public override string EventName
		{
			get
			{
				return "sqlserver.database_attached";
			}
		}

		// Token: 0x06018E46 RID: 101958 RVA: 0x0092D750 File Offset: 0x0092B950
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
