using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000B3 RID: 179
	internal class DarkDeployment_FeatureRequest : BaseSlapiEvent
	{
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x00083E88 File Offset: 0x00082088
		// (set) Token: 0x0600053D RID: 1341 RVA: 0x00083E90 File Offset: 0x00082090
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string FeatureName { get; private set; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x00083E99 File Offset: 0x00082099
		// (set) Token: 0x0600053F RID: 1343 RVA: 0x00083EA1 File Offset: 0x000820A1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ReturnedValue { get; private set; }

		// Token: 0x06000540 RID: 1344 RVA: 0x00083EAC File Offset: 0x000820AC
		public DarkDeployment_FeatureRequest(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("FeatureName", out obj))
			{
				this.FeatureName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ReturnedValue", out obj))
			{
				this.ReturnedValue = obj as string;
			}
		}
	}
}
