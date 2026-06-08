using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/", Name = "WssInterop")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface IWssInterop
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/ReadWssServerInfo", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/ReadWssServerInfoResponse")]
	WssServersDataSet ReadWssServerInfo();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/ReadWssSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/ReadWssSettingsResponse")]
	WssSettingsDataSet ReadWssSettings();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/UpdateWssSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/UpdateWssSettingsResponse")]
	void UpdateWssSettings(WssSettingsDataSet wssSettingsDataSet);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/ReadWssData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/ReadWssDataResponse")]
	ProjectWSSInfoDataSet ReadWssData(Guid projectUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/GetWSSVServerURLs", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/GetWSSVServerURLsResponse")]
	string[] GetWSSVServerURLs();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/GetWSSVServerURL", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/GetWSSVServerURLResponse")]
	string GetWSSVServerURL(Guid wssServerUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/WSSWebExists", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/WSSWebExistsResponse")]
	bool WSSWebExists(string wssWebFullUrl);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/CreateWssSite", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/CreateWssSiteResponse")]
	void CreateWssSite(Guid projectUID, Guid wssServerUID, string wssWebFullUrl, int webTemplateLcid, string webTemplateName);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/DeleteWSSSite", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/DeleteWSSSiteResponse")]
	void DeleteWSSSite(Guid projectUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/QueueSynchronizeMembershipForWssSite", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/QueueSynchronizeMembershipForWssSiteResponse")]
	void QueueSynchronizeMembershipForWssSite(Guid projectUID, Guid jobUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/UpdateMembershipForWssSite", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/UpdateMembershipForWssSiteResponse")]
	void UpdateMembershipForWssSite(Guid projectUID, int lastRevCounter);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/SynchronizeMembershipForPwaAppRootSite", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/SynchronizeMembershipForPwaAppRootSiteResponse")]
	void SynchronizeMembershipForPwaAppRootSite();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/ReadProjectSiteBaseUrls", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/ReadProjectSiteBaseUrlsResponse")]
	WssServersDataSet ReadProjectSiteBaseUrls();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/UpdateProjectSitePaths", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/UpdateProjectSitePathsResponse")]
	void UpdateProjectSitePaths(Guid oldWebAppUid, string oldSitePath, Guid newWebAppUid, string newSitePath, bool updateContentTypes, bool synchronizeSitePermissions);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/CreateWssSite2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/CreateWssSite2Response")]
	void CreateWssSite2(Guid projectUID, string wssWebName);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/UpdateProjectWorkspaceAddress", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/WssInterop/UpdateProjectWorkspaceAddressResponse")]
	void UpdateProjectWorkspaceAddress(Guid projectUid, string newWebName, Guid newWSSServerUID);
}
