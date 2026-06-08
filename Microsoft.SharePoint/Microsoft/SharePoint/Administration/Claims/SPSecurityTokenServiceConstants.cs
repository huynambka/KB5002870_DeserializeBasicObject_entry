using System;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B51 RID: 6993
	public static class SPSecurityTokenServiceConstants
	{
		// Token: 0x0400B76C RID: 46956
		internal const string OnlineManagerNameIdentifier = "00000003-0000-0ff1-ce00-000000000000@90140122-8516-11e1-8eff-49304924019b";

		// Token: 0x02001B52 RID: 6994
		public static class Namespaces
		{
			// Token: 0x0400B76D RID: 46957
			public const string SignInFailure = "http://schemas.microsoft.com/sharepoint/2014/06/signin/failure";

			// Token: 0x0400B76E RID: 46958
			public const string TokenIssuanceInvalidRequestFaultException = "http://www.w3.org/2003/05/soap-envelope";

			// Token: 0x0400B76F RID: 46959
			public const string DataServicesMetadata = "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata";
		}

		// Token: 0x02001B53 RID: 6995
		internal static class Messages
		{
			// Token: 0x0400B770 RID: 46960
			public const string TokenIssuanceInvalidRequestFaultException = "ID3035: The request was not valid or is malformed.";
		}

		// Token: 0x02001B54 RID: 6996
		internal static class Names
		{
			// Token: 0x0400B771 RID: 46961
			public const string TokenIssuanceInvalidRequestFaultException = "Sender";
		}

		// Token: 0x02001B55 RID: 6997
		public static class Elements
		{
			// Token: 0x0400B772 RID: 46962
			public const string Code = "code";
		}

		// Token: 0x02001B56 RID: 6998
		public static class ErrorCodes
		{
			// Token: 0x0400B773 RID: 46963
			public const string SessionRevokedByIdentityProvider = "SessionRevokedByIdentityProvider";

			// Token: 0x02001B57 RID: 6999
			public static class AAD
			{
				// Token: 0x0400B774 RID: 46964
				public const string AuthorizationIdentityNotFound = "Authorization_IdentityNotFound";

				// Token: 0x0400B775 RID: 46965
				public const string InternalServerError = "Service_InternalServerError";

				// Token: 0x0400B776 RID: 46966
				public const string Throttled = "Request_ThrottledTemporarily";
			}
		}
	}
}
