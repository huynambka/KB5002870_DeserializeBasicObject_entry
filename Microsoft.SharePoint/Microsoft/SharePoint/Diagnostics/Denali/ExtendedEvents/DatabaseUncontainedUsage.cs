using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028E4 RID: 10468
	internal sealed class DatabaseUncontainedUsage : SqlDenaliExtendedEvent
	{
		// Token: 0x170079EF RID: 31215
		// (get) Token: 0x06018E95 RID: 102037 RVA: 0x0092DC45 File Offset: 0x0092BE45
		// (set) Token: 0x06018E96 RID: 102038 RVA: 0x0092DC4D File Offset: 0x0092BE4D
		public int MajorId { get; set; }

		// Token: 0x170079F0 RID: 31216
		// (get) Token: 0x06018E97 RID: 102039 RVA: 0x0092DC56 File Offset: 0x0092BE56
		// (set) Token: 0x06018E98 RID: 102040 RVA: 0x0092DC5E File Offset: 0x0092BE5E
		public int StatementLineNumber { get; set; }

		// Token: 0x170079F1 RID: 31217
		// (get) Token: 0x06018E99 RID: 102041 RVA: 0x0092DC67 File Offset: 0x0092BE67
		// (set) Token: 0x06018E9A RID: 102042 RVA: 0x0092DC6F File Offset: 0x0092BE6F
		public int StatementOffsetBegin { get; set; }

		// Token: 0x170079F2 RID: 31218
		// (get) Token: 0x06018E9B RID: 102043 RVA: 0x0092DC78 File Offset: 0x0092BE78
		// (set) Token: 0x06018E9C RID: 102044 RVA: 0x0092DC80 File Offset: 0x0092BE80
		public string DatabaseName { get; set; }

		// Token: 0x170079F3 RID: 31219
		// (get) Token: 0x06018E9D RID: 102045 RVA: 0x0092DC89 File Offset: 0x0092BE89
		// (set) Token: 0x06018E9E RID: 102046 RVA: 0x0092DC91 File Offset: 0x0092BE91
		public string StatementType { get; set; }

		// Token: 0x170079F4 RID: 31220
		// (get) Token: 0x06018E9F RID: 102047 RVA: 0x0092DC9A File Offset: 0x0092BE9A
		// (set) Token: 0x06018EA0 RID: 102048 RVA: 0x0092DCA2 File Offset: 0x0092BEA2
		public string StatementInfo { get; set; }

		// Token: 0x170079F5 RID: 31221
		// (get) Token: 0x06018EA1 RID: 102049 RVA: 0x0092DCAB File Offset: 0x0092BEAB
		// (set) Token: 0x06018EA2 RID: 102050 RVA: 0x0092DCB3 File Offset: 0x0092BEB3
		public string FeatureName { get; set; }

		// Token: 0x170079F6 RID: 31222
		// (get) Token: 0x06018EA3 RID: 102051 RVA: 0x0092DCBC File Offset: 0x0092BEBC
		// (set) Token: 0x06018EA4 RID: 102052 RVA: 0x0092DCC4 File Offset: 0x0092BEC4
		public string FeatureTypeName { get; set; }

		// Token: 0x170079F7 RID: 31223
		// (get) Token: 0x06018EA5 RID: 102053 RVA: 0x0092DCCD File Offset: 0x0092BECD
		public override string EventName
		{
			get
			{
				return "sqlserver.database_uncontained_usage";
			}
		}

		// Token: 0x06018EA6 RID: 102054 RVA: 0x0092DCD4 File Offset: 0x0092BED4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.MajorId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.StatementLineNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.StatementOffsetBegin = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.DatabaseName = value;
				return;
			case 4:
				this.StatementType = value;
				return;
			case 5:
				this.StatementInfo = value;
				return;
			case 6:
				this.FeatureName = value;
				return;
			case 7:
				this.FeatureTypeName = value;
				return;
			default:
				return;
			}
		}
	}
}
