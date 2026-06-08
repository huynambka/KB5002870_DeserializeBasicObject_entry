using System;

namespace Microsoft.SharePoint.Publishing;

[Flags]
internal enum VersionToUse
{
	NoVersion = 0,
	CheckedOutVersion = 1,
	DraftVersion = 2,
	PublishedVersion = 4
}
