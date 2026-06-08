using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000C8 RID: 200
	internal class PeopleSearchInstrumentation : BaseSlapiEvent
	{
		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x00086270 File Offset: 0x00084470
		// (set) Token: 0x060006A0 RID: 1696 RVA: 0x00086278 File Offset: 0x00084478
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SubFeature { get; private set; }

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x00086281 File Offset: 0x00084481
		// (set) Token: 0x060006A2 RID: 1698 RVA: 0x00086289 File Offset: 0x00084489
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string AnalysisResult { get; private set; }

		// Token: 0x060006A3 RID: 1699 RVA: 0x00086294 File Offset: 0x00084494
		public PeopleSearchInstrumentation(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("SubFeature", out obj))
			{
				this.SubFeature = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("AnalysisResult", out obj))
			{
				this.AnalysisResult = obj as string;
			}
		}
	}
}
