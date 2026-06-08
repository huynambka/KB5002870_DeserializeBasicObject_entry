namespace Microsoft.Office.SecureStoreService.Server;

internal class AuditAction
{
	public enum AuditActionType
	{
		CreateApplication = 101,
		UpdateApplication = 103,
		DeleteApplication = 105,
		GetApplicationClaims = 107,
		GetApplicationGroupClaims = 109,
		GetApplicationAdministratorClaims = 111,
		GetApplicationTicketRedeemerClaims = 113,
		GetApplication = 115,
		GetApplicationFields = 117,
		GetApplications = 119,
		SetUserCredentials = 121,
		SetGroupCredentials = 123,
		DeleteUserCredentials = 125,
		DeleteAllUserCredentials = 127,
		IssueTicket = 128,
		RedeemTicket = 130,
		GetCredentials = 132,
		GetRestrictedCredentials = 134,
		SetCredentials = 136,
		GetcredentialsAttemptInDb = 137,
		RedeemticketAttemptInDb = 138,
		IssueticketAttemptInDb = 139,
		GetrestrictedcredentialsAttemptInDb = 140,
		DeleteCredentials = 141,
		GenerateMasterSecretKey = 142,
		RefreshMasterSecretKey = 143
	}

	public enum AuditResult
	{
		AuditFailed,
		AuditSuccess
	}
}
