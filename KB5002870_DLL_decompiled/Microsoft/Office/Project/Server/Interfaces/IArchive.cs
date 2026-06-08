using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Archive/", Name = "Archive")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface IArchive
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueArchiveProjects", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueArchiveProjectsResponse")]
	void QueueArchiveProjects();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueArchiveProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueArchiveProjectResponse")]
	Guid QueueArchiveProject(Guid jobUID, Guid projectUID, Guid archivedProjectUID, string versionDescription, int retentionPolicy, bool permanentArchive);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueRestoreProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueRestoreProjectResponse")]
	void QueueRestoreProject(Guid jobUID, Guid projectUID, Guid versionUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueDeleteArchivedProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueDeleteArchivedProjectResponse")]
	void QueueDeleteArchivedProject(Guid jobUID, Guid projectUID, Guid archiveUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/ReadArchivedProjectsList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/ReadArchivedProjectsListResponse")]
	ArchivedProjectsDataSet ReadArchivedProjectsList();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/ReadProjectArchiveRetentionSetting", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/ReadProjectArchiveRetentionSettingResponse")]
	ProjectArchiveRetentionDataSet ReadProjectArchiveRetentionSetting();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/ReadArchiveSchedule", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/ReadArchiveScheduleResponse")]
	ArchiveScheduleDataSet ReadArchiveSchedule();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/UpdateArchiveSchedule", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/UpdateArchiveScheduleResponse")]
	void UpdateArchiveSchedule(ArchiveScheduleDataSet scheduleDataSet);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueArchiveResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueArchiveResourcesResponse")]
	void QueueArchiveResources(Guid jobUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueRestoreResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueRestoreResourcesResponse")]
	void QueueRestoreResources(Guid jobUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueArchiveCustomFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueArchiveCustomFieldsResponse")]
	void QueueArchiveCustomFields(Guid jobUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueRestoreCustomFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueRestoreCustomFieldsResponse")]
	void QueueRestoreCustomFields(Guid jobUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueArchiveSystemSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueArchiveSystemSettingsResponse")]
	void QueueArchiveSystemSettings(Guid jobUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueRestoreSystemSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueRestoreSystemSettingsResponse")]
	void QueueRestoreSystemSettings(Guid jobUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueArchiveCategories", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueArchiveCategoriesResponse")]
	void QueueArchiveCategories(Guid jobUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueRestoreCategories", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueRestoreCategoriesResponse")]
	void QueueRestoreCategories(Guid jobUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueArchiveViews", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueArchiveViewsResponse")]
	void QueueArchiveViews(Guid jobUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueRestoreViews", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueRestoreViewsResponse")]
	void QueueRestoreViews(Guid jobUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueArchiveGlobalProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueArchiveGlobalProjectResponse")]
	void QueueArchiveGlobalProject(Guid jobUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueRestoreGlobalProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueRestoreGlobalProjectResponse")]
	void QueueRestoreGlobalProject(Guid jobUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueScheduleArchives", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Archive/QueueScheduleArchivesResponse")]
	void QueueScheduleArchives(Admin.ArchiveOpcode opCode);
}
