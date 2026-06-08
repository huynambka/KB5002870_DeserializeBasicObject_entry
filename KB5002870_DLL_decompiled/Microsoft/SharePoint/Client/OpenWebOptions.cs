using System;

namespace Microsoft.SharePoint.Client;

[Flags]
public enum OpenWebOptions
{
	None = 0,
	InitNavigationCache = 1
}
