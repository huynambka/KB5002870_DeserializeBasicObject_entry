using System;

namespace Microsoft.Office.Project.Server.Administration;

[Flags]
public enum ProjectProvisionResultsType : long
{
	Successful = 0L,
	BiCenterNotCreated = 1L,
	PostProvisioningStepIsIncomplete = 4L,
	Failed = 0x10000000L,
	Deprovisioned = 0x8000000L
}
