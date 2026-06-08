using System;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

[Flags]
internal enum ChangeType
{
	None = 0,
	VirtualListView = 1,
	VirtualListFile = 2,
	Model = 4
}
