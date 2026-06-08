namespace Microsoft.Office.Web.Common;

public static class CommonConstants
{
	public static readonly string NewFileDestinationHost_OneDriveWopi = "OneDriveWopi";

	public static readonly string NewFileDestinationHost_SkyDrive = "OneDrive";

	public static readonly string NewFileDestinationHost_SharePoint = "SharePoint";

	public static readonly string NewFileDestinationHost_Dropbox = "Dropbox";

	public static readonly string SkyDriveOriginalName = "SkyDrive";

	public static readonly string SharePointOnlineHostName = "SharePointOnline";

	public static readonly string WopiOmAccessTokenParamName = "access_token";

	public static readonly string WopiOmAccessTokenTtlParamName = "access_token_ttl";

	public static readonly string WshiOmAuthKeyParamName = "ak";

	public static readonly string WshiOmHostCanaryParamName = "cy";

	public static readonly string AuthTypeParamName = "auth";

	public static readonly string AuthTypeNoneParamValue = "0";

	public static readonly string AuthTypeMsaParamValue = "1";

	public static readonly string AuthTypeOrgIdParamValue = "2";

	public static readonly string LicensedUserParamName = "IsLicensedUser";

	public static readonly string LicensedUserIsTrueParamValue = "1";

	public static readonly string HostSessionIdParamValue = "hid";

	public static readonly string ClientMetadataBaseDocumentKey = "baseDoc";

	public static readonly string ClientMetadataSupportsAddActivitiesKey = "supportsAddActivities";

	public static readonly string WopiAllowEarlyFeaturesParamName = "wdFR";

	public static readonly string NewFileFromStream_Empty = "streamEmpty";

	public static readonly string NewFileFromStream_Base64 = "streamBase64";

	public static readonly string ClientMetadataActivityKeyPrefix = "activity";

	public static readonly string WopiSessionOrigin = "wdOrigin";

	public static readonly string PreviousSessionId = "wdPreviousSession";

	public static readonly string ClientMetadataCleanupKeyPrefix = "cleanup";

	public static readonly string LastChangeIdForUserKeyPrefix = "lastChange";

	public static readonly int DrainingDurationInSec = 20;
}
