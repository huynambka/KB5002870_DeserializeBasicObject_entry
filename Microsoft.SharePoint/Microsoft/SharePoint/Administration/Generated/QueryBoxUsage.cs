using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000C7 RID: 199
	internal class QueryBoxUsage : BaseSlapiEvent
	{
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x00086228 File Offset: 0x00084428
		// (set) Token: 0x0600069D RID: 1693 RVA: 0x00086230 File Offset: 0x00084430
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string PageUrl { get; private set; }

		// Token: 0x0600069E RID: 1694 RVA: 0x0008623C File Offset: 0x0008443C
		public QueryBoxUsage(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("PageUrl", out obj))
			{
				this.PageUrl = obj as string;
			}
		}
	}
}
