using System;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B7E RID: 7038
	internal static class SPServerToServerProtocolConstants
	{
		// Token: 0x170055D8 RID: 21976
		// (get) Token: 0x060118A3 RID: 71843 RVA: 0x006CE9EB File Offset: 0x006CCBEB
		public static string InternalNameIdClaimType
		{
			get
			{
				return SPClaimTypes.NameId;
			}
		}

		// Token: 0x170055D9 RID: 21977
		// (get) Token: 0x060118A4 RID: 71844 RVA: 0x006CE9F2 File Offset: 0x006CCBF2
		public static string InternalNameIdentifierIssuerClaimType
		{
			get
			{
				return SPClaimTypes.NameIdIssuer;
			}
		}

		// Token: 0x170055DA RID: 21978
		// (get) Token: 0x060118A5 RID: 71845 RVA: 0x006CE9F9 File Offset: 0x006CCBF9
		public static string InternalUserPrincipalNameClaimType
		{
			get
			{
				return SPClaimTypes.UserPrincipalName;
			}
		}

		// Token: 0x170055DB RID: 21979
		// (get) Token: 0x060118A6 RID: 71846 RVA: 0x006CEA00 File Offset: 0x006CCC00
		public static string InternalSMTPClaimType
		{
			get
			{
				return SPClaimTypes.SMTP;
			}
		}

		// Token: 0x170055DC RID: 21980
		// (get) Token: 0x060118A7 RID: 71847 RVA: 0x006CEA07 File Offset: 0x006CCC07
		public static string InternalSIPClaimType
		{
			get
			{
				return SPClaimTypes.SIP;
			}
		}

		// Token: 0x0400B83C RID: 47164
		public const string NameIdentifierClaimType = "nameid";

		// Token: 0x0400B83D RID: 47165
		public const string IdentityProviderClaimType = "identityprovider";

		// Token: 0x0400B83E RID: 47166
		public const string TrustedForDelegationClaimType = "trustedfordelegation";

		// Token: 0x0400B83F RID: 47167
		public const string TrustedForDelegationValueTrue = "true";

		// Token: 0x0400B840 RID: 47168
		public const string TrustedForImpersonationClaimType = "trustedfordelegation";

		// Token: 0x0400B841 RID: 47169
		public const string NameIdentifierIssuerClaimType = "nii";

		// Token: 0x0400B842 RID: 47170
		public const string ApplicationContextClaimType = "appctx";

		// Token: 0x0400B843 RID: 47171
		public const string ActorClaimType = "actor";

		// Token: 0x0400B844 RID: 47172
		public const string IsLoopbackTokenClaimType = "isloopback";

		// Token: 0x0400B845 RID: 47173
		public const string IsGuestUserClaimType = "isguestuser";

		// Token: 0x0400B846 RID: 47174
		public const string GuestUserTokenClaimType = "guestusertoken";

		// Token: 0x0400B847 RID: 47175
		public const string IsUserIdentityClaimType = "isuser";

		// Token: 0x0400B848 RID: 47176
		public const string CacheKeyClaimType = "cachekey";

		// Token: 0x0400B849 RID: 47177
		public const string SmtpClaimType = "smtp";

		// Token: 0x0400B84A RID: 47178
		public const string SipClaimType = "sip";

		// Token: 0x0400B84B RID: 47179
		public const string UpnClaimType = "upn";

		// Token: 0x0400B84C RID: 47180
		public const string ScopeClaimType = "scope";

		// Token: 0x0400B84D RID: 47181
		public const string RoleClaimType = "roles";

		// Token: 0x0400B84E RID: 47182
		public const string ProofTokenClaimType = "prf";

		// Token: 0x0400B84F RID: 47183
		public const string PuidClaimType = "puid";

		// Token: 0x0400B850 RID: 47184
		public const string PersistentCookieOptionClaimType = "usePersistentCookie";

		// Token: 0x0400B851 RID: 47185
		public const string AppDisplayNameClaimType = "app_displayname";

		// Token: 0x0400B852 RID: 47186
		public const string AnonymousNameIdentifierValue = "@";

		// Token: 0x0400B853 RID: 47187
		public const string TrueClaimValue = "true";

		// Token: 0x0400B854 RID: 47188
		public const string InternalIdentityProviderName = "ms.sp.int";

		// Token: 0x0400B855 RID: 47189
		public const string ExternalIdentityProviderName = "ms.sp.ext";

		// Token: 0x0400B856 RID: 47190
		public const string NativeIdentityProviderName = "ms.sp.ntv";

		// Token: 0x0400B857 RID: 47191
		public const string ClientRequestIdHeaderName = "client-request-id";

		// Token: 0x0400B858 RID: 47192
		public const string RequestIdHeaderName = "request-id";

		// Token: 0x0400B859 RID: 47193
		public const string ReturnClientRequestIdHeaderName = "return-client-request-id";

		// Token: 0x0400B85A RID: 47194
		public const string MSDiagnosticsHeaderName = "x-ms-diagnostics";

		// Token: 0x0400B85B RID: 47195
		public const int NativeAppIdAccredationValue = 0;

		// Token: 0x0400B85C RID: 47196
		public const int CertBasedTokenAppIdAccredationValue = 2;

		// Token: 0x0400B85D RID: 47197
		public const string AppIdClaimType = "appid";

		// Token: 0x0400B85E RID: 47198
		public const string AppIdAcrClaimType = "appidacr";

		// Token: 0x0400B85F RID: 47199
		public const string AuthTimeClaimType = "auth_time";

		// Token: 0x0400B860 RID: 47200
		public const string SessionIdClaimType = "sessionid";

		// Token: 0x0400B861 RID: 47201
		public const string SharingSessionIdClaimType = "sharingid";

		// Token: 0x0400B862 RID: 47202
		public const string NativeFlowScopeClaimType = "scp";

		// Token: 0x0400B863 RID: 47203
		public const string AppOnlyPermissionsClaimType = "roles";

		// Token: 0x0400B864 RID: 47204
		public const string TenantIdClaimType = "tid";

		// Token: 0x0400B865 RID: 47205
		public const string IdpClaimType = "idp";

		// Token: 0x0400B866 RID: 47206
		public const string UserImpersonationScopeValue = "user_impersonation";

		// Token: 0x0400B867 RID: 47207
		public const string FilesReadSelectedScopeValue = "Files.Read.Selected";

		// Token: 0x0400B868 RID: 47208
		public const string FilesReadWriteSelectedScopeValue = "Files.ReadWrite.Selected";

		// Token: 0x0400B869 RID: 47209
		public const string VersionClaimType = "ver";

		// Token: 0x0400B86A RID: 47210
		public const string EvoStsVersionClaimValue = "1.0";

		// Token: 0x0400B86B RID: 47211
		public const string ServiceAssertedAppV1 = "service_asserted_app_v1";

		// Token: 0x0400B86C RID: 47212
		public const string AppAssertedUserV1 = "app_asserted_user_v1";

		// Token: 0x0400B86D RID: 47213
		public const string ClientAppIdClaimType = "clientappid";

		// Token: 0x0400B86E RID: 47214
		public const string EndpointUrlClaimType = "endpointurl";

		// Token: 0x0400B86F RID: 47215
		public const string EndpointUrlLengthClaimType = "endpointurlLength";

		// Token: 0x0400B870 RID: 47216
		public const string QueryStringParamerterForProofToken = "prooftoken";

		// Token: 0x0400B871 RID: 47217
		public const string QueryStringParameterForHashedProofToken = "tempauth";

		// Token: 0x0400B872 RID: 47218
		public const string AppOnlyProofToken = "apponlyprooftoken";

		// Token: 0x0400B873 RID: 47219
		public const string WopiAppPermClaimType = "wopi_ap";

		// Token: 0x0400B874 RID: 47220
		public const string ESTSTrustedIssuerName = "EvoSTS-Trust";

		// Token: 0x0400B875 RID: 47221
		public const string BadgerIssuerName = "Badger-Trust";

		// Token: 0x0400B876 RID: 47222
		public const string SubjectClaimType = "sub";

		// Token: 0x0400B877 RID: 47223
		public const string JwtIdClaimType = "jti";

		// Token: 0x0400B878 RID: 47224
		public const string ESTSIssueTimeResponseHeaderName = "Auth-Token-Time";

		// Token: 0x0400B879 RID: 47225
		public static string ActorClaimAppIdSeparator = "@";

		// Token: 0x0400B87A RID: 47226
		public static string RequiresAuthenticationTokenClaimType = "requiresAuthenticationToken";

		// Token: 0x0400B87B RID: 47227
		public static string ActorTokenClaimType = "actortoken";

		// Token: 0x0400B87C RID: 47228
		public static string PreAuthTokenClaimType = "preauth";

		// Token: 0x0400B87D RID: 47229
		public static string AppPlusUserWopiTokenClaimType = "appplususerwopi";

		// Token: 0x0400B87E RID: 47230
		public static string AppDomain = "appdomain";

		// Token: 0x0400B87F RID: 47231
		public static string WopiTokenTypeClaimType = "wopi_tt";

		// Token: 0x0400B880 RID: 47232
		public static string ObjectIdClaimType = "oid";

		// Token: 0x0400B881 RID: 47233
		public static string CorrelationIdClaimType = "cid";

		// Token: 0x0400B882 RID: 47234
		public static string ProofTokenTypeClaimType = "tt";

		// Token: 0x0400B883 RID: 47235
		public static string ControlsClaimType = "controls";

		// Token: 0x0400B884 RID: 47236
		public static string NoBrowserSignIn = "no_cookie";

		// Token: 0x0400B885 RID: 47237
		public static string IdentityTypeClaimType = "idtyp";

		// Token: 0x0400B886 RID: 47238
		public static string IdentityTypeClaimValueApp = "app";

		// Token: 0x0400B887 RID: 47239
		public static string AudienceClaimType = "aud";

		// Token: 0x0400B888 RID: 47240
		public static string ClientAppDisplayName = "clientapp_displayname";

		// Token: 0x0400B889 RID: 47241
		public static string HashedProofToken = "hashedprooftoken";

		// Token: 0x0400B88A RID: 47242
		public static string SiteIdClaimType = "siteid";

		// Token: 0x0400B88B RID: 47243
		public static string IPAddressClaimType = "ipaddr";

		// Token: 0x0400B88C RID: 47244
		public static string IsWorkflowClaimType = "isworkflow";

		// Token: 0x0400B88D RID: 47245
		public static string BadgerAuthenticationType = "Badger";

		// Token: 0x0400B88E RID: 47246
		public static string AuthenticationActorType = "Actor";

		// Token: 0x0400B88F RID: 47247
		public static string AuthorizationActorHeader = "Authorization_Actor";

		// Token: 0x0400B890 RID: 47248
		public static string SharepointReadOnlyApp = "A06473CB-A43B-405F-9FC4-0E772D55F3FD";

		// Token: 0x0400B891 RID: 47249
		public static string SharepointReadOnlyAppDisplayName = "Microsoft Office 365 SharePoint ReadOnly";

		// Token: 0x0400B892 RID: 47250
		public static string ReadonlyProofTokenScope = "sites.read.all";

		// Token: 0x0400B893 RID: 47251
		public static string TeamsAppId = "5e3ce6c0-2b1f-4285-8d4b-75ee78787346";

		// Token: 0x0400B894 RID: 47252
		public static string UserDisplayName = "display_name";

		// Token: 0x0400B895 RID: 47253
		public static string UserGivenName = "given_name";

		// Token: 0x0400B896 RID: 47254
		public static string UniqueName = "unique_name";

		// Token: 0x0400B897 RID: 47255
		public static string Email = "email";

		// Token: 0x0400B898 RID: 47256
		public static string AltsecId = "altsecid";

		// Token: 0x0400B899 RID: 47257
		public static Guid OAuthCrossTenantFeature = new Guid("2D465089-8F0A-4E37-B86A-49E349B988B7");

		// Token: 0x0400B89A RID: 47258
		public static Guid IPAddressClaimForOAuthOutgoing = new Guid("436560cd-6896-4295-a298-1533a907eead");

		// Token: 0x0400B89B RID: 47259
		public static readonly string[] WellKnwonAppsTrustedForDelegation = new string[] { "00000003-0000-0000-c000-000000000000", "9e4a5442-a5c9-4f6f-b03f-5b9fcaaf24b1", "fdcc4bb8-c7a1-469c-87a5-bce687a5fdf9", "fe217466-5583-431c-9531-14ff7268b7b3", "eaf8a961-f56e-47eb-9ffd-936e22a554ef", "5c34faf7-98ce-4786-a380-5600f1f8e80c", "166f1b03-5b19-416f-a94b-1d7aa2d247dc" };
	}
}
