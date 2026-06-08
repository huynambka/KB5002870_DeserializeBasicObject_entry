using System;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F63 RID: 8035
	[Serializable]
	internal sealed class SPWebPartManagerData
	{
		// Token: 0x0400CFCD RID: 53197
		internal string PageUrl;

		// Token: 0x0400CFCE RID: 53198
		internal string ServerRelativeUrl;

		// Token: 0x0400CFCF RID: 53199
		internal byte PageView;

		// Token: 0x0400CFD0 RID: 53200
		internal byte InitialUserMode;

		// Token: 0x0400CFD1 RID: 53201
		internal bool ForRender;

		// Token: 0x0400CFD2 RID: 53202
		internal bool CanCustomizePages;

		// Token: 0x0400CFD3 RID: 53203
		internal bool CanPersonalizeWebParts;

		// Token: 0x0400CFD4 RID: 53204
		internal bool CanAddDeleteWebParts;

		// Token: 0x0400CFD5 RID: 53205
		internal bool InDesignMode;
	}
}
