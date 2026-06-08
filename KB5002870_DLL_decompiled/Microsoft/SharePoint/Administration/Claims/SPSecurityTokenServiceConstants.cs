namespace Microsoft.SharePoint.Administration.Claims;

public static class SPSecurityTokenServiceConstants
{
	public static class Namespaces
	{
		public const string SignInFailure = "http://schemas.microsoft.com/sharepoint/2014/06/signin/failure";

		public const string TokenIssuanceInvalidRequestFaultException = "http://www.w3.org/2003/05/soap-envelope";

		public const string DataServicesMetadata = "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata";
	}

	internal static class Messages
	{
		public const string TokenIssuanceInvalidRequestFaultException = "ID3035: The request was not valid or is malformed.";
	}

	internal static class Names
	{
		public const string TokenIssuanceInvalidRequestFaultException = "Sender";
	}

	public static class Elements
	{
		public const string Code = "code";
	}

	public static class ErrorCodes
	{
		public static class AAD
		{
			public const string AuthorizationIdentityNotFound = "Authorization_IdentityNotFound";

			public const string InternalServerError = "Service_InternalServerError";

			public const string Throttled = "Request_ThrottledTemporarily";
		}

		public const string SessionRevokedByIdentityProvider = "SessionRevokedByIdentityProvider";
	}

	internal const string OnlineManagerNameIdentifier = "00000003-0000-0ff1-ce00-000000000000@90140122-8516-11e1-8eff-49304924019b";
}
