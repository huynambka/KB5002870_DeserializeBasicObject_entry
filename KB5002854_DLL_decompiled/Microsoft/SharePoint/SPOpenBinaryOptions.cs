using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
[Flags]
public enum SPOpenBinaryOptions
{
	None = 0,
	Unprotected = 2,
	SkipVirusScan = 4,
	MinimizeProcessing = 1
}
