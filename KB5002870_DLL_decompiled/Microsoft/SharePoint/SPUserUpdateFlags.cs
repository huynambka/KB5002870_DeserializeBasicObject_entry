using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[Flags]
[SubsetCallableTreatAsExternalType]
public enum SPUserUpdateFlags
{
	None = 0,
	IgnoreRegionalSetting = 1
}
