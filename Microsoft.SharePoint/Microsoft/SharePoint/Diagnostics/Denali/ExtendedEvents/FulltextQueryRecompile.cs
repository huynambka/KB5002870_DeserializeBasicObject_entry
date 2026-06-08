using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200291C RID: 10524
	internal sealed class FulltextQueryRecompile : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B26 RID: 31526
		// (get) Token: 0x0601913B RID: 102715 RVA: 0x00930863 File Offset: 0x0092EA63
		// (set) Token: 0x0601913C RID: 102716 RVA: 0x0093086B File Offset: 0x0092EA6B
		public uint DatabaseId { get; set; }

		// Token: 0x17007B27 RID: 31527
		// (get) Token: 0x0601913D RID: 102717 RVA: 0x00930874 File Offset: 0x0092EA74
		// (set) Token: 0x0601913E RID: 102718 RVA: 0x0093087C File Offset: 0x0092EA7C
		public uint TableId { get; set; }

		// Token: 0x17007B28 RID: 31528
		// (get) Token: 0x0601913F RID: 102719 RVA: 0x00930885 File Offset: 0x0092EA85
		// (set) Token: 0x06019140 RID: 102720 RVA: 0x0093088D File Offset: 0x0092EA8D
		public ulong ObjectId { get; set; }

		// Token: 0x17007B29 RID: 31529
		// (get) Token: 0x06019141 RID: 102721 RVA: 0x00930896 File Offset: 0x0092EA96
		// (set) Token: 0x06019142 RID: 102722 RVA: 0x0093089E File Offset: 0x0092EA9E
		public SqlserverFulltextRecompileReason RecompileReason { get; set; }

		// Token: 0x17007B2A RID: 31530
		// (get) Token: 0x06019143 RID: 102723 RVA: 0x009308A7 File Offset: 0x0092EAA7
		public override string EventName
		{
			get
			{
				return "sqlserver.fulltext_query_recompile";
			}
		}

		// Token: 0x06019144 RID: 102724 RVA: 0x009308B0 File Offset: 0x0092EAB0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.TableId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ObjectId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.RecompileReason = (SqlserverFulltextRecompileReason)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
