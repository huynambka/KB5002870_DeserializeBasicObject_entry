using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000E6 RID: 230
	internal class StackTraceHash : BaseSlapiEvent
	{
		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x0008919C File Offset: 0x0008739C
		// (set) Token: 0x06000868 RID: 2152 RVA: 0x000891A4 File Offset: 0x000873A4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string StackTrace { get; private set; }

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x000891AD File Offset: 0x000873AD
		// (set) Token: 0x0600086A RID: 2154 RVA: 0x000891B5 File Offset: 0x000873B5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string HashValue { get; private set; }

		// Token: 0x0600086B RID: 2155 RVA: 0x000891C0 File Offset: 0x000873C0
		public StackTraceHash(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("StackTrace", out obj))
			{
				this.StackTrace = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("HashValue", out obj))
			{
				this.HashValue = obj as string;
			}
		}
	}
}
