using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B6B RID: 11115
	internal sealed class DatabaseDetached : SqlExtendedEvent
	{
		// Token: 0x170087D0 RID: 34768
		// (get) Token: 0x0601AC9F RID: 109727 RVA: 0x0094DD39 File Offset: 0x0094BF39
		// (set) Token: 0x0601ACA0 RID: 109728 RVA: 0x0094DD41 File Offset: 0x0094BF41
		public ushort DatabaseId { get; set; }

		// Token: 0x170087D1 RID: 34769
		// (get) Token: 0x0601ACA1 RID: 109729 RVA: 0x0094DD4A File Offset: 0x0094BF4A
		public override string EventName
		{
			get
			{
				return "sqlserver.database_detached";
			}
		}

		// Token: 0x0601ACA2 RID: 109730 RVA: 0x0094DD54 File Offset: 0x0094BF54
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
