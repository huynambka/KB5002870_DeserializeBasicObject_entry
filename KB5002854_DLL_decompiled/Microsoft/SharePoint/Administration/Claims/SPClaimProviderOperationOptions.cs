using System;

namespace Microsoft.SharePoint.Administration.Claims;

[Flags]
public enum SPClaimProviderOperationOptions
{
	None = 0,
	OverrideContextRules = 1,
	OverrideDefaultFlag = 2,
	AllZones = 4,
	WindowsRequired = 8,
	OverrideVisibleConfiguration = 0x10,
	DisableHierarchyAugmentation = 0x20
}
