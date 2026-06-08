using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000FA RID: 250
	internal class FieldsTrackLog : BaseSlapiEvent
	{
		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600093F RID: 2367 RVA: 0x0008A7A8 File Offset: 0x000889A8
		// (set) Token: 0x06000940 RID: 2368 RVA: 0x0008A7B0 File Offset: 0x000889B0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ActionType { get; private set; }

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000941 RID: 2369 RVA: 0x0008A7B9 File Offset: 0x000889B9
		// (set) Token: 0x06000942 RID: 2370 RVA: 0x0008A7C1 File Offset: 0x000889C1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string TypeName { get; private set; }

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000943 RID: 2371 RVA: 0x0008A7CA File Offset: 0x000889CA
		// (set) Token: 0x06000944 RID: 2372 RVA: 0x0008A7D2 File Offset: 0x000889D2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string HostAgent { get; private set; }

		// Token: 0x06000945 RID: 2373 RVA: 0x0008A7DC File Offset: 0x000889DC
		public FieldsTrackLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("ActionType", out obj))
			{
				this.ActionType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TypeName", out obj))
			{
				this.TypeName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("HostAgent", out obj))
			{
				this.HostAgent = obj as string;
			}
		}
	}
}
