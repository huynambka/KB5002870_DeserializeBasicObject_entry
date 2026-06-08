using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

[ComVisible(false)]
internal enum TaskPropertyOrdinal
{
	Guid,
	IsSummary,
	IsSubProject,
	IsMilestone,
	ParentGuid,
	CostIsValid,
	PublishedGuid,
	DurFormat,
	IsNull,
	Name,
	FreeformStartString,
	FreeformFinishString,
	FreeformDurationString,
	DurFreeformFormat,
	ConstraintDate,
	ConstraintType,
	Count
}
