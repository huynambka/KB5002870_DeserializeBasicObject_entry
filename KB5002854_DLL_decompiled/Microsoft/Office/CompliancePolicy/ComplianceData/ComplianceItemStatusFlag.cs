using System;

namespace Microsoft.Office.CompliancePolicy.ComplianceData;

[Flags]
public enum ComplianceItemStatusFlag : uint
{
	None = 0u,
	Preserved = 1u,
	Archived = 2u,
	Recycled = 4u
}
