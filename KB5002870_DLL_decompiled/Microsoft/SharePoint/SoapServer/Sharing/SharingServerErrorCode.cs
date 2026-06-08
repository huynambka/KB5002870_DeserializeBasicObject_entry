namespace Microsoft.SharePoint.SoapServer.Sharing;

public static class SharingServerErrorCode
{
	public const int AccessDenied = 0;

	public const int BaseRequestNotFound = 1;

	public const int CustomMessageNotSupported = 2;

	public const int DocumentNotFound = 3;

	public const int EditLinkClearNotSupported = 4;

	public const int EditLinkResetNotSupported = 5;

	public const int FeedNotificationsNotSupported = 6;

	public const int InputDocumentNotSpecified = 7;

	public const int InternalServerError = 8;

	public const int InvalidDocumentId = 9;

	public const int InvalidDocumentIDType = 10;

	public const int InvalidEditLinkAction = 11;

	public const int InvalidMarketID = 12;

	public const int InvalidRecipientType = 13;

	public const int InvalidPrincipalDetailsView = 14;

	public const int InvalidRecipientList = 15;

	public const int InvalidViewLinkAction = 16;

	public const int MethodNotSupported = 17;

	public const int ServerManagedNotificationsNotSupported = 18;

	public const int ServiceDisabled = 19;

	public const int SendTokenizedLinkInNotificationsNotSupported = 20;

	public const int UserUnknown = 21;

	public const int ViewLinkClearNotSupported = 22;

	public const int ViewLinkResetNotSupported = 23;

	public const int UnshareableDocument = 24;

	public const int InvalidOperation = 25;

	public const int UnsupportedPermissionMode = 26;

	public const int UserAccountDisabled = 2000;

	public const int UserAccountMarketBlocked = 2001;

	public const int UserBannedFromActionByFamilySafety = 2002;

	public const int UserDisallowedFromAction = 2003;

	public const int UserNeedsToPassHIP = 2004;

	public const int UserNotSignedTermsOfUse = 2005;

	public const int UserTemporarilyDisallowedFromAction = 2006;
}
