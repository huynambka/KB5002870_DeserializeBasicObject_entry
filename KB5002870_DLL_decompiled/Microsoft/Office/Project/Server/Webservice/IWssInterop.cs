using System;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("WssInterop")]
public interface IWssInterop
{
	[BusinessObjectName("Admin")]
	[PSIWebMethod("ReadWssServerInfo", true, new string[] { "LogOn", "ManageWindowsSharePointServices" }, IsReadOnlySafeMethod = true)]
	WssServersDataSet ReadWssServerInfo();

	[BusinessObjectName("Admin")]
	[PSIWebMethod("ReadWssSettings", "LogOn", IsReadOnlySafeMethod = true)]
	WssSettingsDataSet ReadWssSettings();

	[BusinessObjectName("Admin")]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("UpdateWssSettings")]
	[RequiresFarmAdmin]
	void UpdateWssSettings(WssSettingsDataSet wssSettingsDataSet);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("ReadWssData", "CustomPermissions", IsReadOnlySafeMethod = true)]
	ProjectWSSInfoDataSet ReadWssData(Guid projectUID);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Get list of WSS servers", "LogOn", IsReadOnlySafeMethod = true)]
	string[] GetWSSVServerURLs();

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Get URL of WSS server by its guid", "LogOn", IsReadOnlySafeMethod = true)]
	string GetWSSVServerURL(Guid wssServerUID);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("WSSWebExists", "LogOn", IsReadOnlySafeMethod = true)]
	bool WSSWebExists(string wssWebFullUrl);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("CreateWssSite", "CustomPermissions")]
	void CreateWssSite(Guid projectUID, Guid wssServerUID, string wssWebFullUrl, int webTemplateLcid, string webTemplateName);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("DeleteWSSSite", "ManageWindowsSharePointServices")]
	void DeleteWSSSite(Guid projectUID);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("QueueSynchronizeMembershipForWssSite", "CustomPermissions")]
	void QueueSynchronizeMembershipForWssSite(Guid projectUID, Guid jobUid);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("UpdateMembershipForWssSite", "CustomPermissions")]
	void UpdateMembershipForWssSite(Guid projectUID, int lastRevCounter);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("SynchronizeMembershipForPwaAppRootSite", "ManageWindowsSharePointServices")]
	void SynchronizeMembershipForPwaAppRootSite();

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Reads the web application UID and base site URLs used by project sites", IsReadOnlySafeMethod = true)]
	[RequiresFarmAdmin]
	WssServersDataSet ReadProjectSiteBaseUrls();

	[BusinessObjectName("Admin")]
	[PSIWebMethod("Updates the web application, site URLs, and content types for project sites", false, new string[] { })]
	[RequiresFarmAdmin]
	void UpdateProjectSitePaths(Guid oldWebAppUid, string oldSitePath, Guid newWebAppUid, string newSitePath, bool updateContentTypes, bool synchronizeSitePermissions);

	[BusinessObjectName("Admin")]
	[PSIWebMethod("CreateWssSite2", "CustomPermissions")]
	void CreateWssSite2(Guid projectUID, string wssWebName);

	[BusinessObjectName("Project", "UpdateProjectWorkspaceAddress")]
	[PSIWebMethod("UpdateProjectWorkspaceAddress", "ManageWindowsSharePointServices")]
	void UpdateProjectWorkspaceAddress(Guid projectUid, string newWebName, Guid newWSSServerUID);
}
