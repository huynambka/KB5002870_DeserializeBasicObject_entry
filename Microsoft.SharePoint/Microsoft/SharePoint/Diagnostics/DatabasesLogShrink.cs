using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B7C RID: 11132
	internal sealed class DatabasesLogShrink : SqlExtendedEvent
	{
		// Token: 0x17008803 RID: 34819
		// (get) Token: 0x0601AD16 RID: 109846 RVA: 0x0094E4CD File Offset: 0x0094C6CD
		// (set) Token: 0x0601AD17 RID: 109847 RVA: 0x0094E4D5 File Offset: 0x0094C6D5
		public ulong Count { get; set; }

		// Token: 0x17008804 RID: 34820
		// (get) Token: 0x0601AD18 RID: 109848 RVA: 0x0094E4DE File Offset: 0x0094C6DE
		// (set) Token: 0x0601AD19 RID: 109849 RVA: 0x0094E4E6 File Offset: 0x0094C6E6
		public ushort DatabaseId { get; set; }

		// Token: 0x17008805 RID: 34821
		// (get) Token: 0x0601AD1A RID: 109850 RVA: 0x0094E4EF File Offset: 0x0094C6EF
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_log_shrink";
			}
		}

		// Token: 0x0601AD1B RID: 109851 RVA: 0x0094E4F8 File Offset: 0x0094C6F8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
