using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200220F RID: 8719
	[ClientCallableType(Name = "ResourceManifestInformation", ServerTypeId = "{4FAA3FED-379C-4F9F-B0C7-FE0451DDAB7E}", IsBeta = true)]
	internal class ResourceManifestInformation
	{
		// Token: 0x170065CA RID: 26058
		// (get) Token: 0x06015686 RID: 87686 RVA: 0x0083B736 File Offset: 0x00839936
		// (set) Token: 0x06015687 RID: 87687 RVA: 0x0083B73E File Offset: 0x0083993E
		[ClientCallableProperty(SetProperty = false)]
		public string RequireJsScriptBlock { get; internal set; }

		// Token: 0x170065CB RID: 26059
		// (get) Token: 0x06015688 RID: 87688 RVA: 0x0083B747 File Offset: 0x00839947
		// (set) Token: 0x06015689 RID: 87689 RVA: 0x0083B74F File Offset: 0x0083994F
		[ClientCallableProperty(SetProperty = false)]
		public IDictionary<string, string> ScenarioMapping { get; internal set; }

		// Token: 0x170065CC RID: 26060
		// (get) Token: 0x0601568A RID: 87690 RVA: 0x0083B758 File Offset: 0x00839958
		// (set) Token: 0x0601568B RID: 87691 RVA: 0x0083B760 File Offset: 0x00839960
		internal string BaseUrl { get; set; }
	}
}
