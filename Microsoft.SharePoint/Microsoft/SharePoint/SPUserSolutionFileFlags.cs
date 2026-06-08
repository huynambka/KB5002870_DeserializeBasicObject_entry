using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001238 RID: 4664
	[Flags]
	internal enum SPUserSolutionFileFlags
	{
		// Token: 0x04006D55 RID: 27989
		None = 0,
		// Token: 0x04006D56 RID: 27990
		SolutionFileTypeManifest = 1,
		// Token: 0x04006D57 RID: 27991
		SolutionFileTypeFeatureElement = 2,
		// Token: 0x04006D58 RID: 27992
		SolutionFileTypeFeatureFile = 4,
		// Token: 0x04006D59 RID: 27993
		SolutionFileTypeMask = 15
	}
}
