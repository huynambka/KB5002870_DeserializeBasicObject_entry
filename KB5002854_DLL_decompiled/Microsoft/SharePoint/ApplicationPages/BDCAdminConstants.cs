namespace Microsoft.SharePoint.ApplicationPages;

internal static class BDCAdminConstants
{
	internal const string importBDCApplicationUrl = "AddBDCApplication.aspx?AppId=";

	internal const string bdcApplicationsUrl = "BDCApplications.aspx?AppId=";

	internal const string exportBDCApplicationUrl = "ExportBDCApplication.aspx?AppId={0}&ModelName=";

	internal const string viewBDCEntityUrlWithModelName = "ViewBDCEntity.aspx?AppId={0}&Name={1}&Namespace={2}&ModelName={3}";

	internal const string viewBDCEntityUrlWithLobName = "ViewBDCEntity.aspx?AppId={0}&Name={1}&Namespace={2}&LobName={3}";

	internal const string viewBDCEntityUrlWithoutModelName = "ViewBDCEntity.aspx?AppId={0}&Name={1}&Namespace={2}";

	internal const string viewBDCEntityUrl = "ViewBDCEntity.aspx";

	internal const string viewBDCModelUrl = "ViewBDCLobSystems.aspx?Id=";

	internal const string viewBDCApplicationUrl = "ViewBDCApplication.aspx?AppId={0}&ModelName={1}";

	internal const string viewAllLobSystemsUrl = "ViewBDCLobSystems.aspx?AppId=";

	internal const string viewAllEntitiesUrl = "ViewBDCApplication.aspx?AppId=";

	internal const string editBDCActionUrl = "EditBDCAction.aspx?Name=";

	internal const string viewBDCLobSystemInstancesUrl = "ViewBDCLobSystemInstances.aspx?AppId={0}&LobName={1}";

	internal const string bdcLobSettingUrl = "BDCLobSettings.aspx?AppId={0}&LobName={1}";

	internal const string viewLobSystemEntityUrl = "ViewBDCApplication.aspx?AppId={0}&LobName={1}";

	internal const string assignBDCAdminsUrl = "ManageBDCPermissions.aspx?ObjectType=Admin&AppId=";

	internal const string timestampPropertyName = "LastModifiedTimestamp";

	internal const string timestampSliceName = "_BCS_Config";

	internal const string pageModeKey = "mode";

	internal const string stateInfoKey = "state";

	internal const string columnName = "Name";

	internal const string columnDisplayName = "DisplayName";

	internal const string columnEntityName = "EntityName";

	internal const string columnEntityNameUrlKeyValue = "EntityNameUrlKey";

	internal const string columnEntityNamespace = "Namespace";

	internal const string columnEntityNamespaceUrlKeyValue = "NamespaceUrlKey";

	internal const string columnEntityVersion = "Version";

	internal const string columnApplication = "Application";

	internal const string columnServiceAppId = "AppId";

	internal const string columnType = "Type";

	internal const string columnLobSystem = "LobSystem";

	internal const string columnId = "Id";

	internal const string columnUrl = "Url";

	internal const string columnUrlValue = "UrlValue";

	internal const string columnLobSystemName = "LobSystemName";

	internal const string columnLobSystemInstanceName = "LobSystemInstanceName";

	internal const string columnModelName = "ModelName";

	internal const string columnInstanceName = "InstanceName";

	internal const string columnMaxConnection = "MaxConn";

	internal const string columnAuthenticationMode = "AuthenticationMode";

	internal const string columnDefaultAction = "DefaultAction";

	internal const string columnDefaultActionEncodedUrl = "DefaultActionEncodedUrl";

	internal const string columnEntityDisplayName = "DisplayName";

	internal const string columnDefault = "Default";

	internal const string columnImageUrl = "ImageUrl";

	internal const string columnActionUrl = "ActionUrl";

	internal const string columnTitle = "Title";

	internal const string columnDisplayByDefault = "DisplayByDefault";

	internal const string columnLobSettingUrl = "SettingUrl";

	internal const string columnEntityUrl = "EntityUrl";

	internal const string columnOnlyInactiveEntities = "LobStatus";

	internal const string queryStringModelId = "ModelId";

	internal const string queryStringId = "Id";

	internal const string queryStringModelName = "ModelName";

	internal const string queryStringEntityName = "Name";

	internal const string queryStringEntityNamespace = "Namespace";

	internal const string queryStringLobSystemName = "LobName";

	internal const string queryStringLobSystemInstanceName = "InstanceName";

	internal const string queryStringServiceApplicationId = "AppId";

	internal const string initTabId = "Ribbon.BDCAdmin";

	internal const string manageTabId = "Ribbon.BDCAdminManageTab";

	internal const string connectionsTabId = "Ribbon.BDCConnections";

	internal const string wildCardCharacter = "*";

	internal const string rootFinderPropertyName = "RootFinder";

	internal const string isTaskpaneAction = "IsTaskpaneAction";

	internal const string ConnectionTypeParameterName = "Type";

	internal const string ConnectionNameParameterName = "Name";

	internal const string ConnectionTypeOnline = "Online";

	internal const string DefaultSsoProviderImplementationId = "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider, Microsoft.Office.SecureStoreService, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	internal const string Credentials = "Credentials";

	internal const string WindowsCredentials = "WindowsCredentials";

	internal const string DigestCredentials = "DigestCredentials";

	internal const string ClientCertificate = "ClientCertificate";
}
