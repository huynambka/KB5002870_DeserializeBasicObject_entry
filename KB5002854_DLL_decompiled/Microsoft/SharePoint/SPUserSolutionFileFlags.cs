using System;

namespace Microsoft.SharePoint;

[Flags]
internal enum SPUserSolutionFileFlags
{
	None = 0,
	SolutionFileTypeManifest = 1,
	SolutionFileTypeFeatureElement = 2,
	SolutionFileTypeFeatureFile = 4,
	SolutionFileTypeMask = 0xF
}
