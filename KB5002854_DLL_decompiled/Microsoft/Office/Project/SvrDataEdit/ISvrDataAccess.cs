using System;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.Office.Project.SvrDataEdit;

internal interface ISvrDataAccess
{
	bool UseSavedStore { get; set; }

	IProjData GetProjData(Guid docGuid);

	Guid GetGlobalDocGuid();

	ProjDataAll GetAllProjectData(Guid docGuid, int lcid);

	IProjData[] GetAllProjects();

	ITaskData GetDataForTask(Guid docGuid, Guid guidTask);

	ITaskData GetBaselinesForTask(Guid docGuid, Guid guidTask);

	IRscData GetDataForResource(Guid docGuid, Guid guidRsc);

	IRscData GetDataForEnterpriseResource(Guid guidRsc);

	IRscData GetBaselinesForResource(Guid docGuid, Guid guidRsc);

	ICalData GetDataForCalendar(Guid docGuid, Guid guidCal);

	ICalData GetDataForEnterpriseCalendar(Guid guidCal);

	Guid GetGlobalStandardCalendarGuid();

	IAssnData GetDataForAssignment(Guid docGuid, Guid guidAssn);

	IAssnData GetDataForSummaryResourceAssignment(Guid resPlanGuid, Guid guidAssn);

	IAssnData GetDataForResourcePlanAssignment(Guid docGuid, Guid guidItem, bool byResourceUid);

	Guid[] GetAllResourcesInResourcePlan(Guid resPlanGuid);

	IAssnData GetBaselinesForAssignment(Guid docGuid, Guid guidAssn);

	IResourcePlanHeaderData GetDataForResourcePlanHeader(Guid docGuid);

	ILinkData GetDataForLink(Guid docGuid, Guid linkGuid);

	IEngagementData GetDataForEngagement(Guid docGuid, Guid engagementGuid);

	int CreateAssignment(Guid docGuid, IAssnData data);

	int UpdateAssignment(IAssnData data);

	int UpdateSummaryResourceAssignments(IAssnData[] assignments);

	int DeleteAssignment(Guid docGuid, Guid guidAssn);

	int DeleteSummaryResourceAssignment(Guid docGuid, Guid rscGuid);

	Guid[] GetAllAssnForTask(Guid docGuid, Guid guidTask);

	List<Guid> GetTaskChildren(Guid docGuid, Guid guidTask);

	Guid[] GetLinksWhereTaskIsSuccessor(Guid docGuid, Guid guidTask);

	Guid[] GetLinksWhereTaskIsPredecessor(Guid docGuid, Guid guidTask);

	Guid[] GetAllAssnForRsc(Guid docGuid, Guid guidRsc);

	Guid[] GetActiveAssnForRsc(Guid docGuid, Guid guidRsc);

	Guid[] GetAllProjectLevelSummaryResourceAssignmentsForResource(Guid guidRsc, bool includeProposedBookings);

	Guid GetSummaryResourceAssignmentUid(Guid docGuid, Guid guidRsc);

	DataSet GetSummaryResourceAssignmentUids(Guid docGuid, Guid[] guidRscList);

	Guid LockServerLevelSummaryResourceAssignment(Guid guidRsc);

	void Release(Guid docGuid);

	ChangeLog GetChangeLog(Guid docGuid, int entityID, Guid guid);

	int SetTaskParentGuid(Guid projUid, Guid newParentUid, Guid oldParentUid, Guid taskUid);
}
