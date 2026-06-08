using System;

namespace Microsoft.Office.Project.Server.Library;

[CLSCompliant(true)]
public enum ProjectDataType
{
	Project,
	Global,
	Task,
	TaskSaved,
	TaskSubmitted,
	Resource,
	EnterpriseResource,
	Assignment,
	AssignmentSaved,
	AssignmentSubmitted,
	Calendar,
	EnterpriseCalendar,
	AssignmentsForTask,
	AssignmentsForResource,
	ActiveAssignmentsForResource,
	AssignmentsSavedForTask,
	AssignmentsSavedForResource,
	ActiveAssignmentsSavedForResource,
	TaskChildren,
	ProjectsList,
	ProjectItems,
	AllEnterpriseCalendars,
	ProjectSchedulingData,
	ProjectsForResource,
	TopLevelSummaryTasksForProject,
	AssignmentBaselines,
	TaskBaselines,
	ResourceBaselines,
	Link,
	AllPreds,
	AllSucc,
	Engagement
}
