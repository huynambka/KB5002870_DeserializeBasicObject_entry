using System;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

[Flags]
public enum GirContentOptions
{
	All = 0x7FF,
	Default = 0x4FF,
	Title = 1,
	DocumentAuthor = 2,
	DocumentLastModifier = 4,
	Workload = 8,
	MatchedItem = 0x10,
	RulesMatched = 0x20,
	Detections = 0x40,
	Severity = 0x80,
	DetectionContext = 0x100,
	OriginalContent = 0x200,
	Label = 0x400
}
