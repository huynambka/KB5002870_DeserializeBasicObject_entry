using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B6A RID: 11114
	internal sealed class DatabaseAttached : SqlExtendedEvent
	{
		// Token: 0x170087CE RID: 34766
		// (get) Token: 0x0601AC9A RID: 109722 RVA: 0x0094DCF1 File Offset: 0x0094BEF1
		// (set) Token: 0x0601AC9B RID: 109723 RVA: 0x0094DCF9 File Offset: 0x0094BEF9
		public ushort DatabaseId { get; set; }

		// Token: 0x170087CF RID: 34767
		// (get) Token: 0x0601AC9C RID: 109724 RVA: 0x0094DD02 File Offset: 0x0094BF02
		public override string EventName
		{
			get
			{
				return "sqlserver.database_attached";
			}
		}

		// Token: 0x0601AC9D RID: 109725 RVA: 0x0094DD0C File Offset: 0x0094BF0C
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
		}
	}
}
