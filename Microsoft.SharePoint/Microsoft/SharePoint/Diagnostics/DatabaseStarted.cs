using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B6C RID: 11116
	internal sealed class DatabaseStarted : SqlExtendedEvent
	{
		// Token: 0x170087D2 RID: 34770
		// (get) Token: 0x0601ACA4 RID: 109732 RVA: 0x0094DD81 File Offset: 0x0094BF81
		// (set) Token: 0x0601ACA5 RID: 109733 RVA: 0x0094DD89 File Offset: 0x0094BF89
		public ushort DatabaseId { get; set; }

		// Token: 0x170087D3 RID: 34771
		// (get) Token: 0x0601ACA6 RID: 109734 RVA: 0x0094DD92 File Offset: 0x0094BF92
		public override string EventName
		{
			get
			{
				return "sqlserver.database_started";
			}
		}

		// Token: 0x0601ACA7 RID: 109735 RVA: 0x0094DD9C File Offset: 0x0094BF9C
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
