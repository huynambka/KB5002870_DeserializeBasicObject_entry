using System;

namespace Microsoft.SharePoint.WebPartPages;

[Flags]
public enum PathPattern
{
	None = 0,
	File = 1,
	Folder = 2,
	URL = 4,
	RelativeURL = 8,
	All = 0xF
}
