using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "MoveOperations")]
[Flags]
[SubsetCallableType]
public enum SPMoveOperations
{
	None = 0,
	Overwrite = 1,
	AllowBrokenThickets = 8,
	BypassApprovePermission = 0x40
}
