using System;

namespace Microsoft.Office.CompliancePolicy.ComplianceData;

[Flags]
public enum ComplianceUserNotificationOption
{
	None = 0,
	Notify = 1,
	Block = 2,
	BlockSharing = 4
}
