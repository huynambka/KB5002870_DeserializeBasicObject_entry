using System;
using System.Data;
using Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.SvrDataEdit;

internal interface ISvrEditSRA
{
	bool UpdateSummaryResourceAssignments(Guid docGuid, Guid rscGuid, bool fProjBeingDeleted);

	bool UpdateSummaryResourceAssignmentsFromTimephasedData(Guid docGuid, Guid rscGuid, SRATimephasedData sraTimePhasedData);

	bool RecreateServerLevelSummaryResourceAssignment(Guid rscGuid);

	void GetResUsageAndAvailability(Guid[] rscUIDs, DataSet ds, bool includeProposedBookings, bool includeResPlanUtilization, short timescale);

	bool UpdateResourcePlan(Guid projGuid, ResourcePlanDataSet ds, bool timephasedFTE, int revisionRank, int revisionCounter);

	bool PublishResourcePlan(Guid projGuid, DataStoreEnum store);

	Guid[] ReadResourcesInResourcePlan(Guid projGuid);

	void AddTimephasedDataToResourcePlansDS(Guid projGuid, ResourcePlanDataSet ds, DateTime startDate, DateTime endDate, short timeScale, bool timephasedFTE);
}
