using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[Flags]
[SubsetCallableType]
public enum SPCopyOperations
{
	None = 0,
	Overwrite = 1,
	IncludeVersions = 0x80
}
