using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200010B RID: 267
	internal class PerfEnsureListItemData : BaseSlapiEvent
	{
		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000C10 RID: 3088 RVA: 0x0008F4C0 File Offset: 0x0008D6C0
		// (set) Token: 0x06000C11 RID: 3089 RVA: 0x0008F4C8 File Offset: 0x0008D6C8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool UseManagedPipe { get; private set; }

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000C12 RID: 3090 RVA: 0x0008F4D1 File Offset: 0x0008D6D1
		// (set) Token: 0x06000C13 RID: 3091 RVA: 0x0008F4D9 File Offset: 0x0008D6D9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int RowCount { get; private set; }

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000C14 RID: 3092 RVA: 0x0008F4E2 File Offset: 0x0008D6E2
		// (set) Token: 0x06000C15 RID: 3093 RVA: 0x0008F4EA File Offset: 0x0008D6EA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ColumnCount { get; private set; }

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000C16 RID: 3094 RVA: 0x0008F4F3 File Offset: 0x0008D6F3
		// (set) Token: 0x06000C17 RID: 3095 RVA: 0x0008F4FB File Offset: 0x0008D6FB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ListInternalName { get; private set; }

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000C18 RID: 3096 RVA: 0x0008F504 File Offset: 0x0008D704
		// (set) Token: 0x06000C19 RID: 3097 RVA: 0x0008F50C File Offset: 0x0008D70C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ViewName { get; private set; }

		// Token: 0x06000C1A RID: 3098 RVA: 0x0008F518 File Offset: 0x0008D718
		public PerfEnsureListItemData(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("UseManagedPipe", out obj) && obj is bool)
			{
				this.UseManagedPipe = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("RowCount", out obj) && obj is int)
			{
				this.RowCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ColumnCount", out obj) && obj is int)
			{
				this.ColumnCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ListInternalName", out obj))
			{
				this.ListInternalName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ViewName", out obj))
			{
				this.ViewName = obj as string;
			}
		}
	}
}
