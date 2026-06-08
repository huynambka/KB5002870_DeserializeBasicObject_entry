using System;

namespace Microsoft.SharePoint.Utilities;

[Flags]
public enum PageModes
{
	All = 0xFFFF,
	Normal = 1,
	Design = 2
}
