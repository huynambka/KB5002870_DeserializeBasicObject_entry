using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B6D RID: 11117
	internal sealed class DatabaseStopped : SqlExtendedEvent
	{
		// Token: 0x170087D4 RID: 34772
		// (get) Token: 0x0601ACA9 RID: 109737 RVA: 0x0094DDC9 File Offset: 0x0094BFC9
		// (set) Token: 0x0601ACAA RID: 109738 RVA: 0x0094DDD1 File Offset: 0x0094BFD1
		public ushort DatabaseId { get; set; }

		// Token: 0x170087D5 RID: 34773
		// (get) Token: 0x0601ACAB RID: 109739 RVA: 0x0094DDDA File Offset: 0x0094BFDA
		public override string EventName
		{
			get
			{
				return "sqlserver.database_stopped";
			}
		}

		// Token: 0x0601ACAC RID: 109740 RVA: 0x0094DDE4 File Offset: 0x0094BFE4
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
