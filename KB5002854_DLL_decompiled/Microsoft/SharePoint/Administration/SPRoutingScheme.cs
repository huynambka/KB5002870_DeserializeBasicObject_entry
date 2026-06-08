using System;

namespace Microsoft.SharePoint.Administration;

[Flags]
public enum SPRoutingScheme
{
	Default = 0,
	StaticMachineWeight = 1,
	HealthBased = 2
}
