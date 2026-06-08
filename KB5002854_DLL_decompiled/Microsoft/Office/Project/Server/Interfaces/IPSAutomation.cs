using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/", Name = "PSAutomation")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface IPSAutomation
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/IsWorkerAlive", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/IsWorkerAliveResponse")]
	bool IsWorkerAlive(Guid serverUid, Guid workerGuid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/GetWorkerInfo", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/GetWorkerInfoResponse")]
	PcsWorkerData GetWorkerInfo(Guid workerGuid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/GetAllActiveWorkers", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/GetAllActiveWorkersResponse")]
	PcsWorkerData[] GetAllActiveWorkers();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/SetWorkerInRecoveryMode", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/SetWorkerInRecoveryModeResponse")]
	void SetWorkerInRecoveryMode(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/DeleteWorkerCache", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/DeleteWorkerCacheResponse")]
	void DeleteWorkerCache(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/DeleteSharePointUser", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/DeleteSharePointUserResponse")]
	void DeleteSharePointUser(string accountName);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/QueueCreateProjectAndCheckOut", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/QueueCreateProjectAndCheckOutResponse")]
	void QueueCreateProjectAndCheckOut(Guid jobUid, Guid sessionUid, string sessionDescription, ProjectDataSet dataset, bool validateOnly);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/QueueAddToProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/QueueAddToProjectResponse")]
	void QueueAddToProject(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/QueueDeleteFromProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/QueueDeleteFromProjectResponse")]
	void QueueDeleteFromProject(Guid jobUid, Guid sessionUid, Guid projectUid, Guid[] projectEntityUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/QueueUpdateProjectTeam", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/QueueUpdateProjectTeamResponse")]
	void QueueUpdateProjectTeam(Guid JobUid, Guid sessionUid, Guid projectUid, ProjectTeamDataSet dataset);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/QueueSynchronizeProjectWorkspace", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/QueueSynchronizeProjectWorkspaceResponse")]
	void QueueSynchronizeProjectWorkspace(Guid jobUid, Guid projectUid, bool forceFullSync);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/QueueCreateProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/QueueCreateProjectResponse")]
	void QueueCreateProject(Guid jobUid, ProjectDataSet dataset, bool validateOnly);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/ReadProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/ReadProjectResponse")]
	ProjectDataSet ReadProject(Guid projectUid, DataStoreEnum dataStore);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/ReadProjectTeam", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/ReadProjectTeamResponse")]
	ProjectTeamDataSet ReadProjectTeam(Guid projectUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/QueueUpdateProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/QueueUpdateProjectResponse")]
	void QueueUpdateProject(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/UserDelegationActivateDelegation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/UserDelegationActivateDelegationResponse")]
	void UserDelegationActivateDelegation(Guid delegationUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/UserDelegationDeactivateDelegation", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/UserDelegationDeactivateDelegationResponse")]
	void UserDelegationDeactivateDelegation(Guid resUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/QueuePublish", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/QueuePublishResponse")]
	ProjectRelationsDataSet QueuePublish(Guid jobUid, Guid projectUid, bool fullPublish, string WssURL);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/QueueCheckInProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/QueueCheckInProjectResponse")]
	void QueueCheckInProject(Guid jobUid, Guid projectUid, bool force, Guid sessionUid, string sessionDescription);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/QueueDeleteProjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/QueueDeleteProjectsResponse")]
	void QueueDeleteProjects(Guid jobUid, bool deleteWSS, Guid[] projectUids, bool deleteBoth);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/ReadEntityLinksForEntities", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/ReadEntityLinksForEntitiesResponse")]
	EntityLinksDataSet ReadEntityLinksForEntities(Guid[] entityUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/AddDeleteEntityLinksForProjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/AddDeleteEntityLinksForProjectsResponse")]
	void AddDeleteEntityLinksForProjects(EntityLinksDataSet dataset);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/AddDeleteEntityLinksForChildEntitiesOfProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/AddDeleteEntityLinksForChildEntitiesOfProjectResponse")]
	void AddDeleteEntityLinksForChildEntitiesOfProject(Guid project, EntityLinksDataSet dataset);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/ReadTaskPlanLinksByTaskUids", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/ReadTaskPlanLinksByTaskUidsResponse")]
	TaskPlanLinksDataSet ReadTaskPlanLinksByTaskUids(Guid[] taskUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/ReadTaskPlanLinksByProjectUids", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/ReadTaskPlanLinksByProjectUidsResponse")]
	TaskPlanLinksDataSet ReadTaskPlanLinksByProjectUids(Guid[] projUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/AddTaskPlanLink", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/AddTaskPlanLinkResponse")]
	void AddTaskPlanLink(TaskPlanLinksDataSet dataset);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/DeleteTaskPlanLink", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/PSAutomation/DeleteTaskPlanLinkResponse")]
	void DeleteTaskPlanLink(Guid projUid, Guid taskUid);
}
