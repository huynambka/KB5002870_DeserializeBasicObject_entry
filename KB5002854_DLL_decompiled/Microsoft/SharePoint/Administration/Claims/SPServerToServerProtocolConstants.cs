using System;

namespace Microsoft.SharePoint.Administration.Claims;

internal static class SPServerToServerProtocolConstants
{
	public const string NameIdentifierClaimType = "nameid";

	public const string IdentityProviderClaimType = "identityprovider";

	public const string TrustedForDelegationClaimType = "trustedfordelegation";

	public const string TrustedForDelegationValueTrue = "true";

	public const string TrustedForImpersonationClaimType = "trustedfordelegation";

	public const string NameIdentifierIssuerClaimType = "nii";

	public const string ApplicationContextClaimType = "appctx";

	public const string ActorClaimType = "actor";

	public const string IsLoopbackTokenClaimType = "isloopback";

	public const string IsGuestUserClaimType = "isguestuser";

	public const string GuestUserTokenClaimType = "guestusertoken";

	public const string IsUserIdentityClaimType = "isuser";

	public const string CacheKeyClaimType = "cachekey";

	public const string SmtpClaimType = "smtp";

	public const string SipClaimType = "sip";

	public const string UpnClaimType = "upn";

	public const string ScopeClaimType = "scope";

	public const string RoleClaimType = "roles";

	public const string ProofTokenClaimType = "prf";

	public const string PuidClaimType = "puid";

	public const string PersistentCookieOptionClaimType = "usePersistentCookie";

	public const string AppDisplayNameClaimType = "app_displayname";

	public const string AnonymousNameIdentifierValue = "@";

	public const string TrueClaimValue = "true";

	public const string InternalIdentityProviderName = "ms.sp.int";

	public const string ExternalIdentityProviderName = "ms.sp.ext";

	public const string NativeIdentityProviderName = "ms.sp.ntv";

	public const string ClientRequestIdHeaderName = "client-request-id";

	public const string RequestIdHeaderName = "request-id";

	public const string ReturnClientRequestIdHeaderName = "return-client-request-id";

	public const string MSDiagnosticsHeaderName = "x-ms-diagnostics";

	public const int NativeAppIdAccredationValue = 0;

	public const int CertBasedTokenAppIdAccredationValue = 2;

	public const string AppIdClaimType = "appid";

	public const string AppIdAcrClaimType = "appidacr";

	public const string AuthTimeClaimType = "auth_time";

	public const string SessionIdClaimType = "sessionid";

	public const string SharingSessionIdClaimType = "sharingid";

	public const string NativeFlowScopeClaimType = "scp";

	public const string AppOnlyPermissionsClaimType = "roles";

	public const string TenantIdClaimType = "tid";

	public const string IdpClaimType = "idp";

	public const string UserImpersonationScopeValue = "user_impersonation";

	public const string FilesReadSelectedScopeValue = "Files.Read.Selected";

	public const string FilesReadWriteSelectedScopeValue = "Files.ReadWrite.Selected";

	public const string VersionClaimType = "ver";

	public const string EvoStsVersionClaimValue = "1.0";

	public const string ServiceAssertedAppV1 = "service_asserted_app_v1";

	public const string AppAssertedUserV1 = "app_asserted_user_v1";

	public const string ClientAppIdClaimType = "clientappid";

	public const string EndpointUrlClaimType = "endpointurl";

	public const string EndpointUrlLengthClaimType = "endpointurlLength";

	public const string QueryStringParamerterForProofToken = "prooftoken";

	public const string QueryStringParameterForHashedProofToken = "tempauth";

	public const string AppOnlyProofToken = "apponlyprooftoken";

	public const string WopiAppPermClaimType = "wopi_ap";

	public const string ESTSTrustedIssuerName = "EvoSTS-Trust";

	public const string BadgerIssuerName = "Badger-Trust";

	public const string SubjectClaimType = "sub";

	public const string JwtIdClaimType = "jti";

	public const string ESTSIssueTimeResponseHeaderName = "Auth-Token-Time";

	public static string ActorClaimAppIdSeparator = "@";

	public static string RequiresAuthenticationTokenClaimType = "requiresAuthenticationToken";

	public static string ActorTokenClaimType = "actortoken";

	public static string PreAuthTokenClaimType = "preauth";

	public static string AppPlusUserWopiTokenClaimType = "appplususerwopi";

	public static string AppDomain = "appdomain";

	public static string WopiTokenTypeClaimType = "wopi_tt";

	public static string ObjectIdClaimType = "oid";

	public static string CorrelationIdClaimType = "cid";

	public static string ProofTokenTypeClaimType = "tt";

	public static string ControlsClaimType = "controls";

	public static string NoBrowserSignIn = "no_cookie";

	public static string IdentityTypeClaimType = "idtyp";

	public static string IdentityTypeClaimValueApp = "app";

	public static string AudienceClaimType = "aud";

	public static string ClientAppDisplayName = "clientapp_displayname";

	public static string HashedProofToken = "hashedprooftoken";

	public static string SiteIdClaimType = "siteid";

	public static string IPAddressClaimType = "ipaddr";

	public static string IsWorkflowClaimType = "isworkflow";

	public static string BadgerAuthenticationType = "Badger";

	public static string AuthenticationActorType = "Actor";

	public static string AuthorizationActorHeader = "Authorization_Actor";

	public static string SharepointReadOnlyApp = "A06473CB-A43B-405F-9FC4-0E772D55F3FD";

	public static string SharepointReadOnlyAppDisplayName = "Microsoft Office 365 SharePoint ReadOnly";

	public static string ReadonlyProofTokenScope = "sites.read.all";

	public static string TeamsAppId = "5e3ce6c0-2b1f-4285-8d4b-75ee78787346";

	public static string UserDisplayName = "display_name";

	public static string UserGivenName = "given_name";

	public static string UniqueName = "unique_name";

	public static string Email = "email";

	public static string AltsecId = "altsecid";

	public static Guid OAuthCrossTenantFeature = new Guid("2D465089-8F0A-4E37-B86A-49E349B988B7");

	public static Guid IPAddressClaimForOAuthOutgoing = new Guid("436560cd-6896-4295-a298-1533a907eead");

	public static readonly string[] WellKnwonAppsTrustedForDelegation = new string[7] { "00000003-0000-0000-c000-000000000000", "9e4a5442-a5c9-4f6f-b03f-5b9fcaaf24b1", "fdcc4bb8-c7a1-469c-87a5-bce687a5fdf9", "fe217466-5583-431c-9531-14ff7268b7b3", "eaf8a961-f56e-47eb-9ffd-936e22a554ef", "5c34faf7-98ce-4786-a380-5600f1f8e80c", "166f1b03-5b19-416f-a94b-1d7aa2d247dc" };

	public static string InternalNameIdClaimType => SPClaimTypes.NameId;

	public static string InternalNameIdentifierIssuerClaimType => SPClaimTypes.NameIdIssuer;

	public static string InternalUserPrincipalNameClaimType => SPClaimTypes.UserPrincipalName;

	public static string InternalSMTPClaimType => SPClaimTypes.SMTP;

	public static string InternalSIPClaimType => SPClaimTypes.SIP;
}
