using System;
using Microsoft.Office.Project.DataEdit.Contours;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

internal interface ITaskNodeConsistency
{
	bool IsDirty { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Task, 0, "guid", "TASK_UID")]
	Guid guid { get; set; }

	double costRegular { get; set; }

	Int64ContourEx hwdtb { get; set; }

	Int64ContourEx hawdtb { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Task, 1, "fSummary", "TASK_IS_SUMMARY")]
	bool fSummary { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Task, 9, "name", "TASK_NAME")]
	string name { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Task, 7, "durFormat", "TASK_SCHED_DUR_FMT")]
	short durFormat { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Task, 2, "fSubProj", "TASK_IS_SUBPROJ")]
	bool fSubProj { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Task, 3, "fMilestone", "TASK_IS_MILESTONE")]
	bool fMilestone { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Task, 8, "fNull", "TASK_IS_NULL")]
	bool fNull { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Task, 4, "parentGuid", "TASK_PARENT_UID")]
	Guid parentGuid { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Task, 6, "publishedGuid", "TASK_PUBLISHED_UID")]
	Guid publishedGuid { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Task, 5, "fCostIsValid", "TASK_COST_IS_VALID")]
	bool fCostIsValid { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Task, 10, "freeformStartString", "TASK_START_TXT")]
	string freeformStartString { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Task, 11, "freeformFinishString", "TASK_FINISH_TXT")]
	string freeformFinishString { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Task, 12, "freeformDurationString", "TASK_DUR_TXT")]
	string freeformDurationString { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Task, 13, "durFreeformFormat", "TASK_DUR_FMT")]
	short durFreeformFormat { get; set; }

	Guid mgrGuid { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Task, 14, "dtConstraint", "TASK_CONSTRAINT_DATE")]
	DateTime dtConstraint { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Task, 15, "consType", "TASK_CONSTRAINT_TYPE")]
	short consType { get; set; }
}
