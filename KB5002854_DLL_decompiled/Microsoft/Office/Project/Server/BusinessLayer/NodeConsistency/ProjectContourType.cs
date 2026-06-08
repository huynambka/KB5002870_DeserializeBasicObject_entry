using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

[Flags]
internal enum ProjectContourType : long
{
	AssignmentRemainingWork = 1L,
	AssignmentActualWork = 2L,
	AssignmentActualOvertimeWork = 4L,
	SummaryResourceActualWork = 8L,
	SummaryResourceActualOvertimeWork = 0x10L,
	AssignmentBudgetWork = 0x20L,
	AssignmentBudgetCost = 0x40L,
	AssignmentActualCost = 0x80L
}
