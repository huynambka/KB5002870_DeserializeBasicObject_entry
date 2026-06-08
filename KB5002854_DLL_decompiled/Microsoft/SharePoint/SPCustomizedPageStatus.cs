using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "CustomizedPageStatus")]
[Flags]
[SubsetCallableType]
public enum SPCustomizedPageStatus
{
	None = 0,
	Uncustomized = 1,
	Customized = 2
}
