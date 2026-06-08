using System;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

[Flags]
public enum DIAggregationFlags : long
{
	None = 0L,
	ShouldAggregate = 1L,
	HighRiskUser = 2L,
	HighValueUser = 4L,
	SensitiveContent = 8L,
	MissedMalware = 0x10L,
	AggregateLogicalOperation = 0x200000L,
	AnomalousPolicy = 0x400000000000000L,
	MalwareFamilyScoped = 0x1000000000000000L,
	UserScoped = 0x2000000000000000L,
	TenantScoped = 0x4000000000000000L
}
