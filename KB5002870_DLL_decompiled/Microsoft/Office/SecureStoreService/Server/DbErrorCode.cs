using System.Globalization;

namespace Microsoft.Office.SecureStoreService.Server;

internal class DbErrorCode
{
	public const int Accessdenied = -2140995579;

	public const int Exception = -2140994520;

	public const int CredsNotFound = -2140995583;

	public const int ApplicationNotFound = -2140994416;

	public const int ApplicationAlreadyExists = -2140995400;

	public const int ApplicationCannotOverwrite = -2140995577;

	public const int ApplicationQuotaExceeded = -2140995399;

	public const int TicketNotFound = -2140995576;

	public const int InsertAuditFailed = -2140995575;

	public const int InsertTicketFailed = -2140995574;

	public const int InsertApplicationTypeUpdate = -2140995573;

	public const int ConfigInfoNotSet = -2140995572;

	public const int KeyChecksumMismatch = -2140995571;

	public const int InvalidNumberOfFields = -2140995570;

	public const int InvalidNumberOfAdminClaims = -2140995569;

	public const int InvalidNumberOfGroupClaims = -2140995568;

	public const int InvalidNumberOfRedeemerClaims = -2140995567;

	public const int CredsNotFoundForUser = -2140995566;

	public const int UpdateFieldNumbersDontMatch = -2140995565;

	public const int UpdateFieldsDontMatch = -2140995564;

	public const int KeyNotGenerated = -2140991484;

	public const int KeyChangeInProgress = -2140991483;

	public const int KeyChangeStateReserved = -2140991487;

	public const int KeyChangePendingUnExpiredToken = -2140991482;

	public const int KeyChangeExpiredToken = -2140991481;

	public const int KeyChangeDuplicateToken = -2140991480;

	public const int ConnectionSettingsAlreadyExists = -2140987392;

	public const int ConnectionSettingsNotFound = -2140987391;

	public static string GetErrorMessage(int errorCode, string applicationId)
	{
		string text = "";
		switch (errorCode)
		{
		case -2140995579:
		case -2140995576:
			return Resources.ResourceManager.GetString("Sss_AccessDeniedToSecureStore");
		case -2140994520:
			return Resources.ResourceManager.GetString("Sss_GenericError");
		case -2140995583:
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Sss_CredentialsNotFound"), new object[1] { applicationId });
		case -2140995566:
			return Resources.ResourceManager.GetString("Sss_CredsNotFoundForUser");
		case -2140994416:
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Sss_ApplicationNotFound"), new object[1] { applicationId });
		case -2140995400:
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Sss_ApplicationAlreadyExists"), new object[1] { applicationId });
		case -2140995577:
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Sss_ApplicationCannotOverwrite"), new object[1] { applicationId });
		case -2140995575:
			return Resources.ResourceManager.GetString("Sss_InsertAuditFailed");
		case -2140995574:
			return Resources.ResourceManager.GetString("Sss_InsertTicketFailed");
		case -2140995573:
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Sss_InsertApplicationTypeUpdate"), new object[1] { applicationId });
		case -2140995572:
			return Resources.ResourceManager.GetString("Sss_ConfigInfoNotSet");
		case -2140995571:
			return Resources.ResourceManager.GetString("SecureStore_KM_StaleKeyInApplicationServer");
		case -2140995570:
			return Resources.ResourceManager.GetString("Sss_InvalidApplicationFieldsCount");
		case -2140995569:
			return Resources.ResourceManager.GetString("Sss_InvalidApplicationAdminClaimsCount");
		case -2140995568:
			return Resources.ResourceManager.GetString("Sss_InvalidApplicationGroupClaimsCount");
		case -2140995567:
			return Resources.ResourceManager.GetString("Sss_InvalidApplicationTicketRedeemerClaimsCount");
		case -2140995565:
			return Resources.ResourceManager.GetString("Sss_UpdateFieldNumbersDontMatch");
		case -2140995564:
			return Resources.ResourceManager.GetString("Sss_UpdateFieldsDontMatch");
		case -2140991484:
			return Resources.ResourceManager.GetString("SecureStore_KM_MasterSecretKeyNotPresent");
		case -2140991480:
			return Resources.ResourceManager.GetString("SecureStore_KM_TokenReservationFailed");
		case -2140987392:
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Sss_ConnectionSettingsAlreadyExists"), new object[1] { applicationId });
		case -2140987391:
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Sss_ConnectionSettingsNotFound"), new object[1] { applicationId });
		case -2140995399:
			return Resources.ResourceManager.GetString("Sss_ApplicationQuotaExceeded");
		default:
			return Resources.ResourceManager.GetString("Sss_GenericError");
		}
	}
}
