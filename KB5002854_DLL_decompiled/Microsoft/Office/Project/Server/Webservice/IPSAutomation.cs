using System;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("PSAutomation")]
public interface IPSAutomation
{
	[BusinessObjectName("PcsManagerWeb")]
	[PSIWebMethod("IsWorkerAlive", "ViewProjectCenter", IsReadOnlySafeMethod = true)]
	bool IsWorkerAlive(Guid serverUid, Guid workerGuid);

	[BusinessObjectName("PcsManagerWeb")]
	[PSIWebMethod("GetWorkerInfo", "ViewProjectCenter", IsReadOnlySafeMethod = true)]
	PcsWorkerData GetWorkerInfo(Guid workerGuid);

	[BusinessObjectName("PcsManagerWeb")]
	[PSIWebMethod("GetAllActiveWorkers", "ViewProjectCenter", IsReadOnlySafeMethod = true)]
	PcsWorkerData[] GetAllActiveWorkers();

	[BusinessObjectName("PcsManagerWeb")]
	[PSIWebMethod("SetWorkerInRecoveryMode", "ViewProjectCenter", IsReadOnlySafeMethod = false)]
	void SetWorkerInRecoveryMode(Guid projectUid);

	[BusinessObjectName("PcsManagerWeb")]
	[PSIWebMethod("DeleteWorkerCache", "ViewProjectCenter", IsReadOnlySafeMethod = false)]
	void DeleteWorkerCache(Guid projectUid);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Deletes the named user from the current site collection", "ManageSecurity")]
	void DeleteSharePointUser(string accountName);

	[BusinessObjectName("Project")]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Creates existing project entities and keeps project checked out.", "CustomPermissions")]
	void QueueCreateProjectAndCheckOut(Guid jobUid, Guid sessionUid, string sessionDescription, ProjectDataSet dataset, bool validateOnly);

	[BusinessObjectName("Project")]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Creates existing project entities.", "CustomPermissions")]
	void QueueAddToProject(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly);

	[BusinessObjectName("Project")]
	[PSIWebMethod("Deletes existing project entities.", "CustomPermissions")]
	void QueueDeleteFromProject(Guid jobUid, Guid sessionUid, Guid projectUid, Guid[] projectEntityUids);

	[BusinessObjectName("Project")]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Update existing project team.", "CustomPermissions")]
	void QueueUpdateProjectTeam(Guid JobUid, Guid sessionUid, Guid projectUid, ProjectTeamDataSet dataset);

	[BusinessObjectName("Project")]
	[PSIWebMethod("Synchronize the WSS data of the given project in the Report database.", "CustomPermissions")]
	void QueueSynchronizeProjectWorkspace(Guid jobUid, Guid projectUid, bool forceFullSync);

	[BusinessObjectName("Project")]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Creates existing project entities.", "CustomPermissions")]
	void QueueCreateProject(Guid jobUid, ProjectDataSet dataset, bool validateOnly);

	[BusinessObjectName("Project")]
	[PSIWebMethod("Returns information about a project and its associated entities.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectDataSet ReadProject(Guid projectUid, DataStoreEnum dataStore);

	[BusinessObjectName("Project")]
	[PSIWebMethod("Returns information about a project team.", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectTeamDataSet ReadProjectTeam(Guid projectUid);

	[BusinessObjectName("Project")]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Update existing projects and related entities. Explicitly DOES NOT include creation or deletion of entities.", "CustomPermissions")]
	void QueueUpdateProject(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly);

	[BusinessObjectName("UserDelegation", "ActivateDelegation")]
	[PSIWebMethod("ActivateDelegation", "CustomPermissions")]
	void UserDelegationActivateDelegation(Guid delegationUid);

	[BusinessObjectName("UserDelegation", "DeactivateDelegation")]
	[PSIWebMethod("DeactivateDelegation", "CustomPermissions")]
	void UserDelegationDeactivateDelegation(Guid resUid);

	[BusinessObjectName("Project")]
	[PSIWebMethod("Put a publish message in the queue", "CustomPermissions")]
	ProjectRelationsDataSet QueuePublish(Guid jobUid, Guid projectUid, bool fullPublish, string WssURL);

	[BusinessObjectName("Project")]
	[PSIWebMethod("Check in project.", "CustomPermissions")]
	void QueueCheckInProject(Guid jobUid, Guid projectUid, bool force, Guid sessionUid, string sessionDescription);

	[BusinessObjectName("Project")]
	[PSIWebMethod("Deletes the specified projects", "CustomPermissions")]
	void QueueDeleteProjects(Guid jobUid, bool deleteWSS, Guid[] projectUids, bool deleteBoth);

	[BusinessObjectName("EntityLinks")]
	[PSIWebMethod("ReadEntityLinksForEntities", "CustomPermissions", IsReadOnlySafeMethod = true)]
	EntityLinksDataSet ReadEntityLinksForEntities(Guid[] entityUids);

	[BusinessObjectName("EntityLinks")]
	[PSIWebMethod("AddDeleteEntityLinksForProjects", "CustomPermissions", IsReadOnlySafeMethod = false)]
	void AddDeleteEntityLinksForProjects(EntityLinksDataSet dataset);

	[BusinessObjectName("EntityLinks")]
	[PSIWebMethod("AddDeleteEntityLinksForChildEntitiesOfProject", "CustomPermissions", IsReadOnlySafeMethod = false)]
	void AddDeleteEntityLinksForChildEntitiesOfProject(Guid project, EntityLinksDataSet dataset);

	[BusinessObjectName("TaskPlanLinks")]
	[PWAWebMethod("ReadTaskPlanLinksByTaskUids", "CustomPermissions", IsReadOnlySafeMethod = true)]
	TaskPlanLinksDataSet ReadTaskPlanLinksByTaskUids(Guid[] taskUids);

	[BusinessObjectName("TaskPlanLinks")]
	[PWAWebMethod("ReadTaskPlanLinksByProjectUids", "CustomPermissions", IsReadOnlySafeMethod = true)]
	TaskPlanLinksDataSet ReadTaskPlanLinksByProjectUids(Guid[] projUids);

	[BusinessObjectName("TaskPlanLinks")]
	[PWAWebMethod("AddTaskPlanLink", "CustomPermissions", IsReadOnlySafeMethod = false)]
	void AddTaskPlanLink(TaskPlanLinksDataSet dataset);

	[BusinessObjectName("TaskPlanLinks")]
	[PWAWebMethod("DeleteTaskPlanLink", "CustomPermissions", IsReadOnlySafeMethod = false)]
	void DeleteTaskPlanLink(Guid projUid, Guid taskUid);
}
