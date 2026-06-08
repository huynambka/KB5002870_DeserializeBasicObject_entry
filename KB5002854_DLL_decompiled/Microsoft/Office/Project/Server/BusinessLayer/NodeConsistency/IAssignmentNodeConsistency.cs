using System;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

internal interface IAssignmentNodeConsistency
{
	bool IsDirty { get; set; }

	ProjectContourType ContourChanges { get; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Assignment, 0, "guid", "ASSN_UID")]
	Guid guid { get; set; }

	double costRegular { get; set; }

	ContourExceptions actualExcept { get; set; }

	ContourExceptions remainingExcept { get; set; }

	CturCost hcostActual { get; set; }

	CturRate rateCost { get; set; }

	bool fMaterial { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Assignment, 1, "levelingDelay", "ASSN_LEVELING_DELAY")]
	RelTime levelingDelay { get; set; }

	bool fWork { get; set; }

	bool fCost { get; set; }

	int trackingMode { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Assignment, 2, "fCostIsValid", "ASSN_COST_IS_VALID")]
	bool fCostIsValid { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Assignment, 3, "mgrGuid", "WRES_UID_MANAGER")]
	Guid mgrGuid { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Assignment, 4, "mgrUpdated", "WASSN_MGR_UPDATED")]
	bool mgrUpdated { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Assignment, 5, "ownerGuid", "RES_UID_OWNER")]
	Guid ownerGuid { get; set; }

	void ContourChanged(ProjectContourType contourChange);
}
