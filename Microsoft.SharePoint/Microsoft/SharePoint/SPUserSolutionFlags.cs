using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001236 RID: 4662
	[Flags]
	internal enum SPUserSolutionFlags
	{
		// Token: 0x04006D39 RID: 27961
		None = 0,
		// Token: 0x04006D3A RID: 27962
		FormatMiniCab = 1,
		// Token: 0x04006D3B RID: 27963
		FormatSolutionFiles = 2,
		// Token: 0x04006D3C RID: 27964
		FormatMask = 15,
		// Token: 0x04006D3D RID: 27965
		HasFeatureDefinitions = 16
	}
}
