using System;

namespace Microsoft.Office.Project.Server.Schema;

[Flags]
public enum ResourceAvailabilityFields
{
	ResourceAvailabilitiesRES_AVAIL_FROM = 0,
	ResourceAvailabilitiesRES_AVAIL_TO = 1,
	ResourceAvailabilitiesRES_AVAIL_UNITS = 2,
	ResourceAvailabilitiesRES_UID = 3
}
