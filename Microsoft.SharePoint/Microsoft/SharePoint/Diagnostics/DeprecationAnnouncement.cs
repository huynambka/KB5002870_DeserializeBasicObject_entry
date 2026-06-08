using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B84 RID: 11140
	internal sealed class DeprecationAnnouncement : SqlExtendedEvent
	{
		// Token: 0x1700883E RID: 34878
		// (get) Token: 0x0601AD94 RID: 109972 RVA: 0x0094EDB7 File Offset: 0x0094CFB7
		// (set) Token: 0x0601AD95 RID: 109973 RVA: 0x0094EDBF File Offset: 0x0094CFBF
		public string Feature { get; set; }

		// Token: 0x1700883F RID: 34879
		// (get) Token: 0x0601AD96 RID: 109974 RVA: 0x0094EDC8 File Offset: 0x0094CFC8
		// (set) Token: 0x0601AD97 RID: 109975 RVA: 0x0094EDD0 File Offset: 0x0094CFD0
		public string Message { get; set; }

		// Token: 0x17008840 RID: 34880
		// (get) Token: 0x0601AD98 RID: 109976 RVA: 0x0094EDD9 File Offset: 0x0094CFD9
		public override string EventName
		{
			get
			{
				return "sqlserver.deprecation_announcement";
			}
		}

		// Token: 0x0601AD99 RID: 109977 RVA: 0x0094EDE0 File Offset: 0x0094CFE0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Feature = value;
				return;
			case 1:
				this.Message = value;
				return;
			default:
				return;
			}
		}
	}
}
