using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "OpenWebOptions")]
[Flags]
[SubsetCallableType]
public enum SPSiteOpenWebOptions
{
	None = 0,
	InitNavigationCache = 1
}
