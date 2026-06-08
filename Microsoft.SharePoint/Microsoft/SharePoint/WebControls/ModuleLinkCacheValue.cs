using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002210 RID: 8720
	internal sealed class ModuleLinkCacheValue
	{
		// Token: 0x170065CD RID: 26061
		// (get) Token: 0x0601568D RID: 87693 RVA: 0x0083B771 File Offset: 0x00839971
		// (set) Token: 0x0601568E RID: 87694 RVA: 0x0083B779 File Offset: 0x00839979
		public string RequireJsConfigScriptBlock { get; set; }

		// Token: 0x170065CE RID: 26062
		// (get) Token: 0x0601568F RID: 87695 RVA: 0x0083B782 File Offset: 0x00839982
		// (set) Token: 0x06015690 RID: 87696 RVA: 0x0083B78A File Offset: 0x0083998A
		public string LoaderContextScriptBlock { get; set; }

		// Token: 0x170065CF RID: 26063
		// (get) Token: 0x06015691 RID: 87697 RVA: 0x0083B793 File Offset: 0x00839993
		// (set) Token: 0x06015692 RID: 87698 RVA: 0x0083B79B File Offset: 0x0083999B
		public List<string> ParallelDownloadScripts { get; set; }

		// Token: 0x170065D0 RID: 26064
		// (get) Token: 0x06015693 RID: 87699 RVA: 0x0083B7A4 File Offset: 0x008399A4
		// (set) Token: 0x06015694 RID: 87700 RVA: 0x0083B7AC File Offset: 0x008399AC
		public string RequirePath { get; set; }

		// Token: 0x170065D1 RID: 26065
		// (get) Token: 0x06015695 RID: 87701 RVA: 0x0083B7B5 File Offset: 0x008399B5
		// (set) Token: 0x06015696 RID: 87702 RVA: 0x0083B7BD File Offset: 0x008399BD
		public string ModuleNameMappingJSONString { get; set; }
	}
}
