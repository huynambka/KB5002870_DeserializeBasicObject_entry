using System;

namespace Microsoft.SharePoint;

[Flags]
internal enum SPUserSolutionFlags
{
	None = 0,
	FormatMiniCab = 1,
	FormatSolutionFiles = 2,
	FormatMask = 0xF,
	HasFeatureDefinitions = 0x10
}
