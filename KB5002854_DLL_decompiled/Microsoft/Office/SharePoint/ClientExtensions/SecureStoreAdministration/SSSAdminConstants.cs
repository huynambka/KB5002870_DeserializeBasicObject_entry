using Microsoft.BusinessData.Infrastructure.SecureStore;

namespace Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;

internal sealed class SSSAdminConstants
{
	internal const int minTimeoutValue = 0;

	internal const int maxTimeoutValue = 525600;

	internal const int minAuditLogDays = 1;

	internal const int maxAuditLogDays = 365;

	internal const int defaultAuditLogDays = 30;

	internal const int minFieldNumber = 1;

	internal const int maxFieldNumber = 10;

	internal const int dialogResultCancel = 0;

	internal const int dialogResultOK = 1;

	internal const int createMode = 0;

	internal const int editMode = 1;

	internal const string InitTabId = "Ribbon.SSSvcAdmin";

	internal const string claimIssuer = "localhost";

	internal const string applicationTypeKey = "ApplicationType";

	internal const string targetApplicationKey = "TargetApplication";

	internal const string enableTicketingKey = "EnableTicketing";

	internal const string fieldDataTableKey = "FieldDataTable";

	internal const string stateInfoKey = "StateInfo";

	internal const string targetApplicationClaimsKey = "TargetApplicationClaims";

	internal const string targetAppIdKey = "TargetAppId";

	internal const string serviceAppIdKey = "AppId";

	internal const string applicatonFieldNumberKey = "FieldNumber";

	internal const string serviceAppKey = "ServiceApp";

	internal const string fieldNumberKey = "FieldNumber";

	internal const string pageModeKey = "Mode";

	internal const string targetApplicationFieldKey = "TargetApplicationFields";

	internal const string claimKey = "Claims";

	internal const string isIndividualTypeKey = "IsIndividual";

	internal const string isPopUIKey = "IsPopUI";

	internal const string secureStoreServiceKey = "SecureStoreService";

	internal const string fieldListKey = "FieldList";

	internal const string proxyKey = "Proxy";

	internal const string typesKey = "Types";

	internal const string namesKey = "Names";

	internal const string maskedFieldIndexesKey = "MaskedFields";

	internal const string certificateFieldIndexesKey = "CertificateFields";

	internal const string certificatePasswordFieldIndexesKey = "CertificatePasswordFields";

	internal const string targetApplicationIdsKey = "TargetApplicationIds";

	internal const string redirect = "Redirect";

	internal const string IdentityClaimType = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name";

	internal const string GroupClaimType = "http://schemas.microsoft.com/ws/2008/06/identity/claims/groupsid";

	internal const string targetApplicationListPageUrl = "ManageSSSvcApplication.aspx?AppId=";

	internal const string createSSSvcAppPageUrl = "createsssvcapplication.aspx?scenarioid=createsssapp";

	internal const string defaultCredentialPageUrl = "/_layouts/SecureStoreSetCredentials.aspx?TargetAppId={0}";

	internal const string manageAppCredentialPageUrl = "ManageSSSvcApplicationCredentials.aspx";

	internal const string changeDBKeyPageUrl = "ChangeDBKey.aspx?AppId=";

	internal const string manageTargetApplicationUrl = "ManageTargetApplicationInstance.aspx?scenarioid=managetargetapp&AppId=";

	internal const string manageTargetApplicationStateInfoUrl = "ManageTargetApplicationStateInfo.aspx?result=";

	internal const string editTargetApplicationUrl = "ManageTargetApplicationInstance.aspx?scenarioid=managetargetapp&Mode=1&AppId={0}&TargetAppId={1}";

	internal const string defaultPageToRedirectOnCancel = "/Applications.aspx";

	internal const string serviceAppIdParameter = "&appid=";

	internal const string setPermissionUrl = "ManageTargetApplicationClaims.aspx?AppId={0}&TargetAppId={1}";

	internal const string SortUpImageUrl = "/_layouts/images/sortup.gif";

	internal const string SortDownImageUrl = "/_layouts/images/sortdown.gif";

	internal const string fieldNamePrefix = "FieldName";

	internal const string isMaskedPrefix = "IsMasked";

	internal const string fieldValuePrefix = "FieldValue";

	internal const string selectControlPrefix = "SelectControl";

	internal const string warningPrefix = "Warning";

	internal const string networkServiceAccount = "NetworkService";

	internal const string nameColumn = "Name";

	internal const string isMaskedColumn = "IsMasked";

	internal const string typeColumn = "Type";

	internal const string serviceAppIdColumn = "SAId";

	internal const string valueColumn = "Value";

	internal const string textBoxIDColumn = "textBoxID";

	internal const string checkBoxIDColumn = "checkBoxID";

	internal const string selectControlIDColumn = "selectControlID";

	internal const string IdColumn = "ID";

	internal const string IdEncodedColumn = "IDEncoded";

	internal const string UrlColumn = "Url";

	internal const string permissionUrlColumn = "PermissionUrl";

	internal const string indexColumn = "Index";

	internal const string warningIDColumn = "warningID";

	internal const string titleColumn = "title";

	internal const string credentialTypeColumn = "credentialType";

	internal const string IsMaskedName = "IsMasked";

	internal const string CredentialTypeDdlName = "DdlCredentialType";

	internal const TargetApplicationType initialApplicationType = (TargetApplicationType)0;

	internal const TargetApplicationType spoInitialApplicationType = (TargetApplicationType)5;

	internal const string passwordType = "Password";

	internal const string textType = "Text";

	internal const string asc = "asc";

	internal const string desc = "desc";

	internal const string sortField = "SortField";

	internal const string sortDirection = "SortDirection";

	internal const string defaultSortExpression = "ID";
}
