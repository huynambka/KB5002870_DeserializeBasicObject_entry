using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Internal
{
	// Token: 0x0200149E RID: 5278
	internal interface IPowerAppsFormInfo
	{
		// Token: 0x17004164 RID: 16740
		// (get) Token: 0x0600D5E7 RID: 54759
		// (set) Token: 0x0600D5E8 RID: 54760
		string AppId { get; set; }

		// Token: 0x17004165 RID: 16741
		// (get) Token: 0x0600D5E9 RID: 54761
		// (set) Token: 0x0600D5EA RID: 54762
		AppRenderInfo AppRenderInfo { get; set; }

		// Token: 0x17004166 RID: 16742
		// (get) Token: 0x0600D5EB RID: 54763
		// (set) Token: 0x0600D5EC RID: 54764
		string AdditionalData { get; set; }

		// Token: 0x17004167 RID: 16743
		// (get) Token: 0x0600D5ED RID: 54765
		// (set) Token: 0x0600D5EE RID: 54766
		Dictionary<string, PowerAppsFormState> ContentTypeStates { get; set; }

		// Token: 0x17004168 RID: 16744
		// (get) Token: 0x0600D5EF RID: 54767
		// (set) Token: 0x0600D5F0 RID: 54768
		int Version { get; set; }
	}
}
