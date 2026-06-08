using System;
using Microsoft.SharePoint.Deployment;

namespace Microsoft.SharePoint
{
	// Token: 0x02001666 RID: 5734
	[Serializable]
	public class SPExportMigrationParameters : SPMigrationParameters
	{
		// Token: 0x1700471E RID: 18206
		// (get) Token: 0x0600E8D6 RID: 59606 RVA: 0x005B1F85 File Offset: 0x005B0185
		// (set) Token: 0x0600E8D7 RID: 59607 RVA: 0x005B1F8D File Offset: 0x005B018D
		public Uri[] ExportObjectUris { get; set; }

		// Token: 0x1700471F RID: 18207
		// (get) Token: 0x0600E8D8 RID: 59608 RVA: 0x005B1F96 File Offset: 0x005B0196
		// (set) Token: 0x0600E8D9 RID: 59609 RVA: 0x005B1F9E File Offset: 0x005B019E
		public bool IncludeAlerts { get; set; }

		// Token: 0x17004720 RID: 18208
		// (get) Token: 0x0600E8DA RID: 59610 RVA: 0x005B1FA7 File Offset: 0x005B01A7
		// (set) Token: 0x0600E8DB RID: 59611 RVA: 0x005B1FAF File Offset: 0x005B01AF
		public SPIncludeSecurity IncludeSecurity { get; set; }

		// Token: 0x17004721 RID: 18209
		// (get) Token: 0x0600E8DC RID: 59612 RVA: 0x005B1FB8 File Offset: 0x005B01B8
		// (set) Token: 0x0600E8DD RID: 59613 RVA: 0x005B1FC0 File Offset: 0x005B01C0
		public SPIncludeVersions IncludeVersions { get; set; }
	}
}
