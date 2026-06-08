using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000E3 RID: 227
	internal class QueryBoxDisplay : BaseSlapiEvent
	{
		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000828 RID: 2088 RVA: 0x00088B38 File Offset: 0x00086D38
		// (set) Token: 0x06000829 RID: 2089 RVA: 0x00088B40 File Offset: 0x00086D40
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string WebTemplate { get; private set; }

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x00088B49 File Offset: 0x00086D49
		// (set) Token: 0x0600082B RID: 2091 RVA: 0x00088B51 File Offset: 0x00086D51
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PageTemplate { get; private set; }

		// Token: 0x0600082C RID: 2092 RVA: 0x00088B5C File Offset: 0x00086D5C
		public QueryBoxDisplay(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("WebTemplate", out obj))
			{
				this.WebTemplate = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("PageTemplate", out obj))
			{
				this.PageTemplate = obj as string;
			}
		}
	}
}
