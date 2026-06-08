using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029C1 RID: 10689
	internal sealed class MissingColumnStatistics : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FBB RID: 32699
		// (get) Token: 0x06019B0A RID: 105226 RVA: 0x0093B253 File Offset: 0x00939453
		// (set) Token: 0x06019B0B RID: 105227 RVA: 0x0093B25B File Offset: 0x0093945B
		public string ColumnList { get; set; }

		// Token: 0x17007FBC RID: 32700
		// (get) Token: 0x06019B0C RID: 105228 RVA: 0x0093B264 File Offset: 0x00939464
		public override string EventName
		{
			get
			{
				return "sqlserver.missing_column_statistics";
			}
		}

		// Token: 0x06019B0D RID: 105229 RVA: 0x0093B26C File Offset: 0x0093946C
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.ColumnList = value;
		}
	}
}
