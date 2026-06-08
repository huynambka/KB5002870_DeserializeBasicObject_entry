using System;
using System.Globalization;
using System.IdentityModel.Claims;
using System.IdentityModel.Tokens;
using System.Security.Principal;
using System.ServiceModel;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Protocols.WSTrust;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

public class SPSecurityTokenRequestContext
{
	private const double EvoStsAdjustmentInMinutes = 5.0;

	private static readonly Guid UpdateAttestationTimeKillSwitch = new Guid("df798af7-91c4-4747-8afb-948b1988fc4f");

	private static readonly Guid AddProviderLookupLoggingKillSwitch = new Guid("B88834ED-0B2F-454D-AAD2-DF70E68CA182");

	private static readonly Guid GetIdentityProviderKillSwitch = new Guid("33E65B6F-5F78-4153-B670-19CDAF1CFB43");

	private SPSecurityTokenRequestSource m_RequestSource;

	private IAccessProvider m_AccessProvider;

	private bool m_LogonRequest;

	private bool m_IsActAsRequest;

	private bool m_IsOnBehalfOfRequest;

	private IClaimsIdentity m_Identity;

	private SPSecurityTokenRequestContext m_ActorRequestInfo;

	private bool m_InitializedForActor;

	private SPRequestSecurityToken m_Request;

	private SPOriginalIssuerBuilder m_OriginalIssuerBuilder;

	private DateTime? m_authenticationValidFromUtc;

	private DateTime? m_authenticationInstantUtc;

	private DateTime? m_TokenIssuanceTimeUtc;

	private DateTime? m_TokenNotBeforeTimeUtc;

	private DateTime? m_TokenValidFromUtc;

	private SPSecurityTokenServiceOperationType? m_stsOperationType;

	private string m_OriginalCookie;

	private SPAuthenticationSessionAttributes m_SessionAttributes;

	private SPAuthenticationSessionAttributes m_SessionAttributesToUpdate;

	private string m_SessionId;

	private string m_SharingSessionId;

	private long? m_LastAttestationFileTimeUtc = null;

	private long? m_NextCAPolicyCheckFileTimeUtc = null;

	private long? m_ExtendedCAPolicyCheckFileTimeUtc = null;

	private string m_TokenBindingId;

	private JsonWebSecurityToken m_JsonToken;

	private bool? m_IsProofToken = false;

	private IAccessProvider AccessProvider
	{
		set
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19501571u), ULSCat.msoulscat_WSS_SecurityTokenService, "value", value);
			m_AccessProvider = value;
		}
	}

	private SPOriginalIssuerBuilder OriginalIssuerBuilder
	{
		get
		{
			return m_OriginalIssuerBuilder;
		}
		set
		{
			m_OriginalIssuerBuilder = value;
		}
	}

	private bool IsProofToken
	{
		get
		{
			if (m_IsProofToken.HasValue)
			{
				return m_IsProofToken.Value;
			}
			return false;
		}
	}

	internal SPRequestSecurityToken SPRequest => m_Request;

	internal SPSecurityTokenRequestSource Source => m_RequestSource;

	internal SPLoginProviderBase TrustedLoginProvider
	{
		get
		{
			IAccessProvider accessProvider = m_AccessProvider;
			return (SPLoginProviderBase)(object)((accessProvider is SPLoginProviderBase) ? accessProvider : null);
		}
	}

	internal IClaimsIdentity Identity => m_Identity;

	internal bool IsLogonRequest => m_LogonRequest;

	internal bool IsActAs => m_IsActAsRequest;

	internal bool IsOnBehalfOf => m_IsOnBehalfOfRequest;

	internal SPSecurityTokenRequestContext Actor => m_ActorRequestInfo;

	internal bool InitializedForActor => m_InitializedForActor;

	internal string LogonIdentityClaimType
	{
		get
		{
			string result = null;
			switch (Source)
			{
			case SPSecurityTokenRequestSource.Windows:
				result = ClaimTypes.Name;
				break;
			case SPSecurityTokenRequestSource.Forms:
				result = ClaimTypes.Name;
				break;
			case SPSecurityTokenRequestSource.Trusted:
				result = ((!((SPPersistedObject)(object)TrustedLoginProvider != (SPPersistedObject)null)) ? string.Empty : TrustedLoginProvider.IdentityClaimTypeInformation.InputClaimType);
				break;
			}
			return result;
		}
	}

	internal string OriginalCookie => m_OriginalCookie;

	internal DateTime? AuthenticationValidFromTimeUtc => m_authenticationValidFromUtc;

	internal DateTime? AuthenticationInstantUtc => m_authenticationInstantUtc;

	internal DateTime? SessionRevocationTokenValidFromTime
	{
		get
		{
			DateTime? result;
			if (m_TokenIssuanceTimeUtc.HasValue)
			{
				result = m_TokenIssuanceTimeUtc.Value;
				ULS.SendTraceTag(20992802u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "SessionRevocationTokenValidFromTime: Using token issued at time: '{0}.", new object[1] { SPUtility.GetDateTimeString(result.Value) });
			}
			else if (m_TokenNotBeforeTimeUtc.HasValue)
			{
				result = m_TokenNotBeforeTimeUtc.Value;
				ULS.SendTraceTag(20992803u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)20, "SessionRevocationTokenValidFromTime: Using token not valid before time: '{0}.", new object[1] { SPUtility.GetDateTimeString(result.Value) });
			}
			else if (m_TokenValidFromUtc.HasValue)
			{
				result = m_TokenValidFromUtc.Value;
				ULS.SendTraceTag(20992832u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)20, "SessionRevocationTokenValidFromTime: Using token valid from time: '{0}.", new object[1] { SPUtility.GetDateTimeString(result.Value) });
			}
			else if (m_authenticationInstantUtc.HasValue)
			{
				result = m_authenticationInstantUtc.Value;
				ULS.SendTraceTag(20992833u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)15, "SessionRevocationTokenValidFromTime: Using authentication instant time: '{0}.", new object[1] { SPUtility.GetDateTimeString(result.Value) });
			}
			else
			{
				result = null;
				ULS.SendTraceTag(20992834u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)15, "SessionRevocationTokenValidFromTime: Could not find any valid value.");
			}
			return result;
		}
	}

	internal DateTime? AuthenticationCookieAuthTime
	{
		get
		{
			DateTime? result;
			if (m_authenticationInstantUtc.HasValue)
			{
				result = m_authenticationInstantUtc.Value;
				ULS.SendTraceTag(20992835u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "AuthenticationCookieAuthTime: Using authentication instant time: '{0}.", new object[1] { SPUtility.GetDateTimeString(result.Value) });
			}
			else if (m_TokenIssuanceTimeUtc.HasValue)
			{
				result = m_TokenIssuanceTimeUtc.Value;
				ULS.SendTraceTag(20992836u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)20, "AuthenticationCookieAuthTime: Using token issued at time: '{0}.", new object[1] { SPUtility.GetDateTimeString(result.Value) });
			}
			else if (m_TokenNotBeforeTimeUtc.HasValue)
			{
				result = m_TokenNotBeforeTimeUtc.Value;
				ULS.SendTraceTag(20992837u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)20, "AuthenticationCookieAuthTime: Using token not valid before time: '{0}.", new object[1] { SPUtility.GetDateTimeString(result.Value) });
			}
			else if (m_TokenValidFromUtc.HasValue)
			{
				result = m_TokenValidFromUtc.Value;
				ULS.SendTraceTag(20992838u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)20, "AuthenticationCookieAuthTime: Using token valid from time: '{0}.", new object[1] { SPUtility.GetDateTimeString(result.Value) });
			}
			else
			{
				result = null;
				ULS.SendTraceTag(20992839u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)20, "AuthenticationCookieAuthTime: Could not find any valid value.");
			}
			return result;
		}
	}

	internal SPSecurityTokenServiceOperationType? OperationType => m_stsOperationType;

	public RequestSecurityToken Request => (RequestSecurityToken)(object)m_Request;

	internal SPAuthenticationSessionAttributes SessionAttributes => m_SessionAttributes;

	internal SPAuthenticationSessionAttributes SessionAttributesToUpdate => m_SessionAttributesToUpdate;

	internal string SessionId => m_SessionId;

	internal string SharingSessionId => m_SharingSessionId;

	internal long? LastAttestationFileTimeUtc => m_LastAttestationFileTimeUtc;

	internal long? NextCAPolicyCheckFileTimeUtc => m_NextCAPolicyCheckFileTimeUtc;

	internal long? ExtendedCAPolicyCheckFileTimeUtc => m_ExtendedCAPolicyCheckFileTimeUtc;

	internal string TokenBindingId => m_TokenBindingId;

	internal SPSecurityTokenRequestContext(IClaimsPrincipal principal, RequestSecurityToken request)
		: this(principal, request, initializeForActor: false)
	{
	}

	private SPSecurityTokenRequestContext(IClaimsPrincipal principal, RequestSecurityToken request, bool initializeForActor)
		: this(principal.Identities[0], request, initializeForActor)
	{
	}

	private SPSecurityTokenRequestContext(IClaimsIdentity identity, RequestSecurityToken request, bool initializeForActor, SPSecurityTokenRequestType overrideRequestType = SPSecurityTokenRequestType.None)
	{
		ULS.SendTraceTag(24786526u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, "Creating SPSecurityTokenRequestContext object. InitializeForActor: '{0}', OverrideRequestType: '{1}'.", new object[2] { initializeForActor, overrideRequestType });
		m_LogonRequest = false;
		m_InitializedForActor = initializeForActor;
		if (!initializeForActor && request.ActAs != null)
		{
			m_IsActAsRequest = true;
			if (!SPKillSwitch.IsActivated(AddProviderLookupLoggingKillSwitch, "08/28/2017", "AddProviderLookupLogging"))
			{
				ULS.SendTraceTag(24749252u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Setting up for identity that is being acted as.");
				SetIdentity(request.ActAs.GetSubject()[0]);
			}
			else
			{
				ULS.SendTraceTag(24786527u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Setting up for identity that is being acted as.");
				m_Identity = request.ActAs.GetSubject()[0];
			}
			ULS.SendTraceTag(24749253u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Creating SPSecurityTokenRequestContext object for identity that is making act as request.");
			m_ActorRequestInfo = new SPSecurityTokenRequestContext(identity, request, initializeForActor: true);
		}
		else if (!initializeForActor && request.OnBehalfOf != null)
		{
			m_IsOnBehalfOfRequest = true;
			if (!SPKillSwitch.IsActivated(AddProviderLookupLoggingKillSwitch, "08/28/2017", "AddProviderLookupLogging"))
			{
				ULS.SendTraceTag(24749254u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Setting up for identity that the request is being made on behalf of.");
				SetIdentity(request.OnBehalfOf.GetSubject()[0]);
			}
			else
			{
				ULS.SendTraceTag(24786528u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Setting up for identity that the request is being made on behalf of.");
				m_Identity = request.OnBehalfOf.GetSubject()[0];
			}
			if (m_Identity.Actor != null)
			{
				ULS.SendTraceTag(24749255u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Creating SPSecurityTokenRequestContext for actor identity on the on behalf of identity.");
				m_ActorRequestInfo = new SPSecurityTokenRequestContext(request.OnBehalfOf.GetSubject()[0].Actor, request, initializeForActor: true, SPSecurityTokenRequestType.OnBehalfOf);
				ULS.SendTraceTag(24749256u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Creating SPSecurityTokenRequestContext object for identity making on behalf of request.");
				m_ActorRequestInfo.m_ActorRequestInfo = new SPSecurityTokenRequestContext(identity, request, initializeForActor: true);
			}
			else
			{
				ULS.SendTraceTag(24749257u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Creating SPSecurityTokenRequestContext object for identity making the on behalf of request.");
				m_ActorRequestInfo = new SPSecurityTokenRequestContext(identity, request, initializeForActor: true);
			}
		}
		else if (!initializeForActor && request.DelegateTo != null)
		{
			m_IsActAsRequest = true;
			m_LogonRequest = true;
			if (!SPKillSwitch.IsActivated(AddProviderLookupLoggingKillSwitch, "08/28/2017", "AddProviderLookupLogging"))
			{
				ULS.SendTraceTag(24749258u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Setting up for identity that is making deletegate to request.");
				SetIdentity(identity);
			}
			else
			{
				ULS.SendTraceTag(24786529u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Setting up for identity that is making deletegate to request.");
				m_Identity = identity;
			}
			ULS.SendTraceTag(24749259u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Creating SPSecurityTokenRequestContext object for delegate to identity.");
			m_ActorRequestInfo = new SPSecurityTokenRequestContext(request.DelegateTo.GetSubject()[0], request, initializeForActor: true);
		}
		else if (!SPKillSwitch.IsActivated(AddProviderLookupLoggingKillSwitch, "08/28/2017", "AddProviderLookupLogging"))
		{
			ULS.SendTraceTag(24749260u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Setting up for identity.");
			SetIdentity(identity);
		}
		else
		{
			ULS.SendTraceTag(24786530u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Setting up for identity.");
			m_Identity = identity;
		}
		SetOverrideRequestInfoType(overrideRequestType);
		m_Request = (SPRequestSecurityToken)(object)((request is SPRequestSecurityToken) ? request : null);
		if (string.Equals("federation", ((IIdentity)Identity).AuthenticationType, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(24786531u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, "Initializing SPSecurityTokenRequestContext for federation authentication type.");
			InitializeForFederationAuthType(m_Request);
		}
		else if (!SPKillSwitch.IsActivated(AddProviderLookupLoggingKillSwitch, "08/28/2017", "AddProviderLookupLogging"))
		{
			string identityProviderValue = GetIdentityProviderValue(Identity);
			ULS.SendTraceTag(24786560u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, "Initializing SPSecurityTokenRequestContext.");
			Initialize(identityProviderValue, m_Request);
		}
		else
		{
			string identityProviderValue2 = SPSecurityTokenService.GetIdentityProviderValue(Identity);
			ULS.SendTraceTag(24786561u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, "Initializing SPSecurityTokenRequestContext.");
			Initialize(identityProviderValue2, m_Request);
		}
	}

	private void SetIdentity(IClaimsIdentity identity)
	{
		m_Identity = identity;
		if (m_Identity == null)
		{
			ULS.SendTraceTag(24749261u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Set the identity to null.");
			return;
		}
		ULS.SendTraceTag(24749262u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Set the identity. Name: <name>'{0}'</name>.", new object[1] { ((IIdentity)m_Identity).Name ?? string.Empty });
	}

	private void SetOverrideRequestInfoType(SPSecurityTokenRequestType overrideRequestType)
	{
		switch (overrideRequestType)
		{
		case SPSecurityTokenRequestType.OnBehalfOf:
			m_IsOnBehalfOfRequest = true;
			break;
		case SPSecurityTokenRequestType.ActAs:
			m_IsActAsRequest = true;
			break;
		}
	}

	private void InitializeForFederationAuthType(SPRequestSecurityToken request)
	{
		IAccessProvider val = null;
		SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
		string issuerName = Identity.GetIssuerName();
		InitializeSessionRevocationMembersForOAuthRequest(request);
		InitializeSessionAttributes();
		TryInitializeSessionAttributesToUpdateFromRequestProperties();
		TryInitializeSessionIdForOAuthRequest();
		TryInitializeSharingSessionId();
		if (issuerName.Equals("SharePoint", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(24155075u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Request is for local token. IssuerName: '{0}'.", new object[1] { issuerName });
			string text = null;
			text = (SPKillSwitch.IsActivated(AddProviderLookupLoggingKillSwitch, "08/28/2017", "AddProviderLookupLogging") ? SPSecurityTokenService.GetIdentityProviderValue(Identity) : GetIdentityProviderValue(Identity));
			if (!string.IsNullOrEmpty(text) && !string.Equals(SPIdentityProviders.GetIdentityProviderType(text), SPIdentityProviderTypes.Trusted, StringComparison.Ordinal))
			{
				ULS.SendTraceTag(24749263u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Request identity has identity provider indicating it is local. IdentityProvider: '{0}'.", new object[1] { text });
				Initialize(text, request);
				return;
			}
			if (TryGetProviderFromIdentityForSpoGuestUsers(Identity, ref text) && !string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(25290655u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Request identity has identity provider indicating it is local, i.e not an external trusted source. IdentityProvider: '{0}'.", new object[1] { text });
				Initialize(text, request);
				return;
			}
			if (!SPKillSwitch.IsActivated(AddProviderLookupLoggingKillSwitch, "08/28/2017", "AddProviderLookupLogging"))
			{
				ULS.SendTraceTag(24749264u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Request identity has identity provider indicating it is NOT local so looking up trusted provider. IdentityProvider: '{0}'.", new object[1] { text });
				val = GetTrustedLoginProviderForIdentity(Identity);
			}
			else
			{
				SPClaimProviderManager local2 = SPClaimProviderManager.Local;
				string userIdentifierEncodedClaim = local2.GetUserIdentifierEncodedClaim((IIdentity)Identity);
				SPClaim val2 = local2.DecodeClaim(userIdentifierEncodedClaim);
				string issuerIdentifier = SPOriginalIssuers.GetIssuerIdentifier(val2.OriginalIssuer);
				val = (IAccessProvider)(object)((SPTrustedProviderCollection<SPTrustedLoginProvider>)(object)local.TrustedLoginProviders).GetProviderByName(issuerIdentifier);
			}
		}
		else if (IsOnBehalfOf)
		{
			val = (IAccessProvider)(object)local.GetLoginProviderByName(issuerName);
			if (val == null && Actor != null)
			{
				issuerName = Actor.Identity.GetIssuerName();
				ULS.SendTraceTag(24155076u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Request is S2S on behalf of so getting provider. IssuerName: '{0}'.", new object[1] { issuerName });
				val = (IAccessProvider)(object)local.GetLoginProviderByName(issuerName);
			}
			else
			{
				ULS.SendTraceTag(24155077u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Request is on behalf of and got provider. IssuerName: '{0}'.", new object[1] { issuerName });
			}
			m_LogonRequest = true;
		}
		else
		{
			if (!IsActAs)
			{
				ULS.SendTraceTag(24155079u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Throwing exception because claims principal is invalid.");
				throw new InvalidOperationException();
			}
			ULS.SendTraceTag(24155078u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Request is act as request so getting provider. IssuerName: '{0}'.", new object[1] { issuerName });
			val = (IAccessProvider)(object)((SPTrustedProviderCollection<SPTrustedAccessProvider>)(object)local.TrustedAccessProviders).GetProviderByName(issuerName);
		}
		if (val == null)
		{
			ULS.SendTraceTag(24155080u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Could not find provider for request so throwing.");
			throw new InvalidOperationException();
		}
		m_RequestSource = SPSecurityTokenRequestSource.Trusted;
		AccessProvider = val;
		if (IsLogonRequest)
		{
			ValidateTrustedLoginRequest(request);
		}
	}

	private void InitializeSessionRevocationMembersForOAuthRequest(SPRequestSecurityToken request)
	{
		m_authenticationInstantUtc = null;
		m_authenticationValidFromUtc = null;
		m_stsOperationType = null;
		m_TokenIssuanceTimeUtc = null;
		m_TokenNotBeforeTimeUtc = null;
		m_TokenValidFromUtc = null;
		if (request == null)
		{
			ULS.SendTraceTag(18680019u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "request is null.");
		}
		else if (!SPSecurityTokenService.IsOAuthRequest((RequestSecurityToken)(object)request))
		{
			ULS.SendTraceTag(18680020u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Not an OAuth request, not initializing session revocation members.");
		}
		else if (IsS2SRequest(request))
		{
			m_stsOperationType = SPSecurityTokenServiceOperationType.OAuthS2SRequest;
			ULS.SendTraceTag(18680021u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "OAuth S2S request. Not setting an auth time.");
		}
		else
		{
			m_stsOperationType = SPSecurityTokenServiceOperationType.OAuthRequest;
			TryParseTimeClaimsForOAuthRequest(request);
		}
		ULS.SendTraceTag(18680023u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)20, "Initialized session revocation members. Auth instant: '{0}'. IAT: '{1}'. ValidFrom: '{2}'. Operation type: '{3}'.", new object[4]
		{
			SPUtility.GetDateTimeString(m_authenticationInstantUtc),
			SPUtility.GetDateTimeString(m_TokenIssuanceTimeUtc),
			SPUtility.GetDateTimeString(m_TokenValidFromUtc),
			m_stsOperationType
		});
	}

	private bool IsS2SRequest(SPRequestSecurityToken request)
	{
		bool flag = false;
		try
		{
			if (request == null)
			{
				ULS.SendTraceTag(18680024u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "request was null.");
			}
			else if (((RequestSecurityToken)request).OnBehalfOf == null)
			{
				ULS.SendTraceTag(18680025u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Expected OnBehalfOf token, but it was null.");
			}
			else
			{
				SecurityToken securityToken = ((RequestSecurityToken)request).OnBehalfOf.GetSecurityToken();
				JsonWebSecurityToken val = (JsonWebSecurityToken)(object)((securityToken is JsonWebSecurityToken) ? securityToken : null);
				if (val == null)
				{
					ULS.SendTraceTag(18680026u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)15, "Token is not a JWT.");
				}
				else if (val.ActorToken == null)
				{
					ULS.SendTraceTag(18680027u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "JWT inner actor token not present.");
				}
				else
				{
					flag = SPJsonWebSecurityBaseTokenHandler.IsTrustedForDelegation(val.ActorToken);
					ULS.SendTraceTag(18680029u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Checked if request was S2S. Result: '{0}'.", new object[1] { flag });
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18680030u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Exception determining if OAuth request is S2S. Exception: '{0}'.", new object[1] { ex.ToString() });
			flag = false;
		}
		return flag;
	}

	private void TryParseTimeClaimsForOAuthRequest(SPRequestSecurityToken request)
	{
		JsonWebSecurityToken jwtToken = null;
		if (request == null)
		{
			ULS.SendTraceTag(20992781u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "TryParseTimeClaimsForOAuthRequest: Request is null.");
			return;
		}
		if (!TryGetJwtIdentityToken(request, out jwtToken))
		{
			ULS.SendTraceTag(20992782u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)15, "TryParseTimeClaimsForOAuthRequest: Could not extract JWT token.");
			return;
		}
		TryParsePosixDateTimeFromJwtToken(jwtToken, "auth_time", ref m_authenticationInstantUtc);
		TryParsePosixDateTimeFromJwtToken(jwtToken, "iat", ref m_TokenIssuanceTimeUtc);
		TryParsePosixDateTimeFromJwtToken(jwtToken, "nbf", ref m_TokenNotBeforeTimeUtc);
		if (!(((SecurityToken)(object)jwtToken).ValidFrom != DateTime.MinValue))
		{
			return;
		}
		try
		{
			DateTime minValue = DateTime.MinValue;
			minValue = DateTime.SpecifyKind(((SecurityToken)(object)jwtToken).ValidFrom, DateTimeKind.Utc);
			if (minValue != DateTime.MinValue)
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenFixEvoStsIatAdjustment))
				{
					minValue = minValue.AddMinutes(5.0);
				}
				m_TokenValidFromUtc = minValue;
				ULS.SendTraceTag(20992783u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Got 'ValidFrom' time from JWT object. Value '{0}'.", new object[1] { m_TokenValidFromUtc });
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20992784u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Exception encoutered while extracting 'ValidFrom' time from JWT object. Exception: '{0}', DateTime: '{1}'.", new object[2]
			{
				ex.ToString(),
				SPUtility.GetDateTimeString(((SecurityToken)(object)jwtToken).ValidFrom)
			});
		}
	}

	public void TryParsePosixDateTimeFromJwtToken(JsonWebSecurityToken jwtToken, string claimType, ref DateTime? resultTime)
	{
		if (jwtToken == null)
		{
			ULS.SendTraceTag(20992785u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "TryParseDateTimeFromJwtToken: Given token is null. ClaimType: '{0}'", new object[1] { claimType });
			return;
		}
		DateTime dateTimeUtc = DateTime.MinValue;
		if (TryGetClaimFromJwtToken(jwtToken, claimType, out var claimValue) && claimValue != null && TryGetUtcDateTimeFromJwtClaim(claimValue, out dateTimeUtc) && dateTimeUtc != DateTime.MinValue)
		{
			resultTime = dateTimeUtc;
			ULS.SendTraceTag(20992786u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Successfully parsed DateTime value for claim. ClaimType: '{0}', Value: '{1}'.", new object[2]
			{
				claimType,
				SPUtility.GetDateTimeString(resultTime.Value)
			});
		}
	}

	private bool TryGetClaimFromJwtToken(JsonWebSecurityToken jwtToken, string claimType, out JsonWebTokenClaim claimValue)
	{
		bool result = false;
		claimValue = null;
		try
		{
			JsonWebTokenClaim singleClaim;
			if (jwtToken == null)
			{
				ULS.SendTraceTag(20992787u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "TryGetClaimFromJwtToken: Token is null.");
			}
			else if (jwtToken.Claims == null)
			{
				ULS.SendTraceTag(20992788u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "TryGetClaimFromJwtToken: No claims available on the token.");
			}
			else if ((singleClaim = jwtToken.Claims.GetSingleClaim(claimType)) == null)
			{
				ULS.SendTraceTag(20992789u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "TryGetClaimFromJwtToken: Did not find claim. ClaimType: '{0}'.", new object[1] { claimType });
			}
			else
			{
				result = true;
				claimValue = singleClaim;
				ULS.SendTraceTag(20992790u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "TryGetClaimFromJwtToken: Found claim. ClaimType: '{0}', Value: '{1}'.", new object[2] { claimType, singleClaim.Value });
			}
		}
		catch (Exception ex)
		{
			result = false;
			claimValue = null;
			ULS.SendTraceTag(20992791u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "TryGetClaimFromJwtToken: Unexpected exception. Exception: '{0}', ClaimType: '{1}'.", new object[2]
			{
				ex.ToString(),
				claimType
			});
		}
		return result;
	}

	private bool TryGetJwtIdentityToken(SPRequestSecurityToken request, out JsonWebSecurityToken jwtToken)
	{
		if (m_JsonToken != null)
		{
			jwtToken = m_JsonToken;
			return true;
		}
		bool result = false;
		jwtToken = null;
		SecurityToken securityToken = null;
		bool isProofToken = false;
		try
		{
			if (request == null)
			{
				ULS.SendTraceTag(20992792u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "TryGetJwtIdentityToken: Request is null.");
			}
			else if (((RequestSecurityToken)request).OnBehalfOf == null)
			{
				ULS.SendTraceTag(20992793u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "TryGetJwtIdentityToken: Expected OnBehalfOf token, but it was null.");
			}
			else if ((securityToken = ((RequestSecurityToken)request).OnBehalfOf.GetSecurityToken()) == null)
			{
				ULS.SendTraceTag(20992794u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "TryGetJwtIdentityToken: Failed to get security token from request.");
			}
			else if ((jwtToken = TryGetJwtIdentityToken(securityToken, out isProofToken)) == null)
			{
				ULS.SendTraceTag(20992795u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "TryGetJwtIdentityToken: Could not extract identity jwt token.");
			}
			else
			{
				ULS.SendTraceTag(20992796u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "TryGetJwtIdentityToken: Successfully got the identity jwt token. IsProofToken: '{0}'.", new object[1] { isProofToken });
				m_JsonToken = jwtToken;
				m_IsProofToken = isProofToken;
				result = true;
			}
		}
		catch (Exception ex)
		{
			result = false;
			jwtToken = null;
			ULS.SendTraceTag(20992797u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "TryGetJwtIdentityToken: Exception encountered. Exception: '{0}'.", new object[1] { ex.ToString() });
		}
		return result;
	}

	private JsonWebSecurityToken TryGetJwtIdentityToken(SecurityToken token, out bool isProofToken)
	{
		JsonWebSecurityToken val = null;
		SPIdentityProofToken val2 = null;
		isProofToken = false;
		try
		{
			if ((val = (JsonWebSecurityToken)(object)((token is JsonWebSecurityToken) ? token : null)) != null)
			{
				ULS.SendTraceTag(20820250u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Successfully extracted identity JWT token for OAuth request.");
			}
			else if ((val2 = (SPIdentityProofToken)(object)((token is SPIdentityProofToken) ? token : null)) != null && (val = (JsonWebSecurityToken)/*isinst with value type is only supported in some contexts*/) != null)
			{
				isProofToken = true;
				ULS.SendTraceTag(20820251u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Successfully extracted identity JWT token from proof token.");
			}
			else
			{
				ULS.SendTraceTag(20820252u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Could not find a JWT identity token for OAuth request.");
				val = null;
			}
		}
		catch (Exception ex)
		{
			val = null;
			ULS.SendTraceTag(20820253u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Exception encoutered while extracting JWT identity token. Exception: '{0}'.", new object[1] { ex.ToString() });
		}
		return val;
	}

	private bool TryGetUtcDateTimeFromJwtClaim(JsonWebTokenClaim claim, out DateTime dateTimeUtc)
	{
		bool flag = false;
		dateTimeUtc = DateTime.MinValue;
		try
		{
			if (claim == null)
			{
				ULS.SendTraceTag(18681860u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Supplied claim is null.");
			}
			else if (string.IsNullOrEmpty(claim.Value))
			{
				ULS.SendTraceTag(18681861u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Supplied claim value is null or empty. Value: '{0}'.", new object[1] { claim.Value ?? "Null" });
			}
			else
			{
				uint result = 0u;
				if (uint.TryParse(claim.Value, out result))
				{
					flag = SPSharedDateUtils.TryParseUtcDateTimeFromPosixTime(result, ref dateTimeUtc);
					ULS.SendTraceTag(18681862u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Parsed claim value to POSIX time into a DateTime. Result: '{0}' POSIX time: '{1}' DateTime: '{2}'.", new object[3] { flag, result, dateTimeUtc });
				}
				else if (DateTime.TryParse(claim.Value, out dateTimeUtc))
				{
					if (dateTimeUtc.Kind != DateTimeKind.Utc)
					{
						ULS.SendTraceTag(18681863u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)15, "Non-UTC auth time. Kind: '{0}'.", new object[1] { dateTimeUtc.Kind });
					}
					dateTimeUtc = DateTime.SpecifyKind(dateTimeUtc, DateTimeKind.Utc);
					flag = true;
					ULS.SendTraceTag(18681864u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Parsed claim value as DateTime. AuthTime: '{0}'.", new object[1] { dateTimeUtc });
				}
				else
				{
					ULS.SendTraceTag(18681865u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Failed to parse claim value. Value: '{0}'.", new object[1] { claim.Value });
				}
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenFixEvoStsIatAdjustment) && flag && (claim.ClaimType.Equals("iat", StringComparison.OrdinalIgnoreCase) || claim.ClaimType.Equals("nbf", StringComparison.OrdinalIgnoreCase)))
				{
					dateTimeUtc = dateTimeUtc.AddMinutes(5.0);
					ULS.SendTraceTag(18681866u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Correcting auth instant for known EvoSts clock adjustment to certain claim types. Claim: '{0}', Adjustment (min): '{1}', New value: '{2}'.", new object[3] { claim.ClaimType, 5.0, dateTimeUtc });
				}
			}
		}
		catch (Exception ex)
		{
			flag = false;
			ULS.SendTraceTag(18681867u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Failed to get claim value as DateTime with exception. Exception: '{0}'.", new object[1] { ex.ToString() });
		}
		return flag;
	}

	private bool IsWindowsRequest(string identityProviderClaimValue)
	{
		bool result = false;
		if (Identity is WindowsClaimsIdentity || string.Equals("Windows", ((IIdentity)Identity).AuthenticationType, StringComparison.OrdinalIgnoreCase) || string.Equals("NTLM", ((IIdentity)Identity).AuthenticationType, StringComparison.OrdinalIgnoreCase) || string.Equals(identityProviderClaimValue, SPIdentityProviderTypes.Windows, StringComparison.Ordinal))
		{
			result = true;
		}
		return result;
	}

	private void InitializeForWindows()
	{
		m_RequestSource = SPSecurityTokenRequestSource.Windows;
		if (Identity is WindowsClaimsIdentity && !IsActAs && !IsOnBehalfOf)
		{
			m_LogonRequest = true;
		}
	}

	private void InitializeForForms(SPRequestSecurityToken request)
	{
		UserNameSecurityToken userNameSecurityToken = null;
		m_RequestSource = SPSecurityTokenRequestSource.Forms;
		if (string.Equals("Forms", ((IIdentity)Identity).AuthenticationType, StringComparison.OrdinalIgnoreCase) && IsOnBehalfOf && (userNameSecurityToken = ((RequestSecurityToken)request).OnBehalfOf.GetSecurityToken() as UserNameSecurityToken) != null)
		{
			m_LogonRequest = true;
			OriginalIssuerBuilder = new SPFormsOriginalIssuerBuilder((RequestSecurityToken)(object)request);
		}
		InitializeSessionRevocationMembers();
		InitializeOperationType();
		TryInitializeTokenBindingId();
		if (userNameSecurityToken != null)
		{
			m_OriginalCookie = userNameSecurityToken.Password;
		}
		InitializeSessionAttributes();
		TryInitializeSessionAttributesToUpdateFromRequestProperties();
		TryInitializeSharingSessionId();
		TryInitializeSessionIdForForms();
		TryInitializeLastAttestationTime();
		TryInitializeNextCAPolicyCheckTime();
		TryInitializeExtendedCAPolicyCheckTime();
	}

	private void Initialize(string identityProviderClaimValue, SPRequestSecurityToken request)
	{
		SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
		AccessProvider = (IAccessProvider)(object)local.LocalLoginProvider;
		if (IsWindowsRequest(identityProviderClaimValue))
		{
			ULS.SendTraceTag(24786562u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, "Initializing for windows authentication.");
			InitializeForWindows();
			return;
		}
		if (SPFormsOriginalIssuerBuilder.IsFormsRequest(identityProviderClaimValue, ((IIdentity)Identity).AuthenticationType))
		{
			ULS.SendTraceTag(24786563u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, "Initializing for forms authentication.");
			InitializeForForms(request);
			return;
		}
		ULS.SendTraceTag(24155081u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Unknown authenticaiton type. Throwing argument exception.");
		throw new ArgumentException(SPResource.GetString("SecurityTokenServiceUnknownRequestCredentialSource", new object[0]));
	}

	private void ValidateTrustedLoginRequest(SPRequestSecurityToken request)
	{
		if (request != null && request.Properties.IsOAuthRequest.HasValue && request.Properties.IsOAuthRequest.Value)
		{
			ULS.SendTraceTag(18681868u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Trusted login provider is sending an oauth request. ProviderName: '{0}'.", new object[1] { ((SPPersistedObject)TrustedLoginProvider).Name });
			return;
		}
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(Identity.Claims, LogonIdentityClaimType);
		if (singleClaim == null)
		{
			ULS.SendTraceTag(18681869u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)15, "Trusted login provider is not sending configured input identity claim type. ProviderName: '{0}', InputClaimType: '{1}'.", new object[2]
			{
				((SPPersistedObject)TrustedLoginProvider).Name,
				TrustedLoginProvider.IdentityClaimTypeInformation.InputClaimType
			});
			ULS.SendTraceTag(24155082u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Throwing fault exception because there is no identity claim.");
			throw new FaultException(SPResource.GetString(CultureInfo.InvariantCulture, "TrustedSecurityTokenDoesNotContainIdentityClaim", new object[0]), new FaultCode("TrustedMissingIdentityClaim"));
		}
	}

	private void InitializeSessionRevocationMembers()
	{
		m_authenticationInstantUtc = null;
		m_authenticationValidFromUtc = null;
		if (m_Identity == null)
		{
			ULS.SendTraceTag(18681870u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)15, "Identity field was null.");
			return;
		}
		if (m_Identity.Claims == null)
		{
			ULS.SendTraceTag(18681871u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)15, "Identity claims were null.");
			return;
		}
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(m_Identity.Claims, SPClaimTypes.AuthenticationInstantUtc);
		if (singleClaim == null)
		{
			ULS.SendTraceTag(18681876u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, "Auth instant claim was null.");
		}
		else if (!SPClaimExtensions.TryGetValueAsFileTimeUtc(singleClaim, ref m_authenticationInstantUtc))
		{
			ULS.SendTraceTag(18681877u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Could not parse auth instant claim value as DateTime. Value: '{0}'.", new object[1] { singleClaim.Value });
		}
		Claim singleClaim2 = SPClaimCollectionExtensions.GetSingleClaim(m_Identity.Claims, SPClaimTypes.CookieAuthenticationValidFromUtc);
		if (singleClaim2 == null)
		{
			ULS.SendTraceTag(18681878u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, "AVF claim was null.");
		}
		else if (!SPClaimExtensions.TryGetValueAsFileTimeUtc(singleClaim2, ref m_authenticationValidFromUtc))
		{
			ULS.SendTraceTag(18681879u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Could not parse avf claim value as DateTime. Value: '{0}'.", new object[1] { singleClaim2.Value });
		}
		ULS.SendTraceTag(18681880u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Initialized session revocation members. Auth instant: '{0}' AVF: '{1}'. IssuedAt: '{2}'. NotBefore: '{3}'. Form operation type: '{4}'.", new object[5] { m_authenticationInstantUtc, m_authenticationValidFromUtc, m_TokenIssuanceTimeUtc, m_TokenNotBeforeTimeUtc, m_stsOperationType });
	}

	private void InitializeOperationType()
	{
		m_stsOperationType = null;
		if (m_Identity == null)
		{
			ULS.SendTraceTag(18905233u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)15, "Identity field was null.");
			return;
		}
		if (m_Identity.Claims == null)
		{
			ULS.SendTraceTag(18905234u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)15, "Identity claims were null.");
			return;
		}
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(m_Identity.Claims, SPClaimTypes.SPFormOperation);
		if (!TryParseSPFormOptions(singleClaim, out var operation) || !operation.HasValue)
		{
			ULS.SendTraceTag(18905235u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Couldn't extract SPFormOperation value from the claim.");
			return;
		}
		switch (operation.Value)
		{
		case SPFormOperation.Rebuild:
			m_stsOperationType = SPSecurityTokenServiceOperationType.FormsRebuild;
			break;
		case SPFormOperation.SignIn:
			m_stsOperationType = SPSecurityTokenServiceOperationType.FormsSignIn;
			break;
		default:
			ULS.SendTraceTag(18905236u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Unexpected forms operation type. Operation: '{0}'.", new object[1] { operation });
			break;
		}
	}

	private void InitializeSessionAttributes()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (TryInitializeSessionAttributesFromRequestProperties())
		{
			ULS.SendTraceTag(20017683u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Initialize session attributes: Success from request properties: '{0}'.", new object[1] { m_SessionAttributes });
		}
		else
		{
			ULS.SendTraceTag(20017685u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Initialize session attributes: Did not find any. Current value: '{0}'.", new object[1] { m_SessionAttributes });
		}
	}

	private bool TryInitializeSessionAttributesFromRequestProperties()
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		try
		{
			if (m_Request == null)
			{
				ULS.SendTraceTag(20017686u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Initialize session attributes: Request object is null.");
			}
			else if (m_Request.Properties == null)
			{
				ULS.SendTraceTag(20017687u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Initialize session attributes: Request object properties are null.");
			}
			else if (!m_Request.Properties.SessionAttributes.HasValue)
			{
				ULS.SendTraceTag(20017688u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Initialize session attributes: Request property has no value.");
			}
			else
			{
				ULS.SendTraceTag(20017689u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Initialize session attributes: Attempting to parse value: '{0}'.", new object[1] { m_Request.Properties.SessionAttributes.Value });
				m_SessionAttributes = (SPAuthenticationSessionAttributes)m_Request.Properties.SessionAttributes.Value;
				result = true;
			}
		}
		catch (Exception ex)
		{
			result = false;
			ULS.SendTraceTag(20017690u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Failed to parse session attributes from request properties. Ex: '{0}'.", new object[1] { ex.ToString() });
		}
		return result;
	}

	private bool TryInitializeSessionAttributesToUpdateFromRequestProperties()
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		try
		{
			if (m_Request == null)
			{
				ULS.SendTraceTag(20558537u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Initialize session attributes to update: Request object is null.");
			}
			else if (m_Request.Properties == null)
			{
				ULS.SendTraceTag(20558538u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Initialize session attributes to update: Request object properties are null.");
			}
			else if (!m_Request.Properties.SessionAttributesToUpdate.HasValue)
			{
				ULS.SendTraceTag(20558539u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Initialize session attributes to update: Request property has no value.");
			}
			else
			{
				ULS.SendTraceTag(20558540u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "Initialize session attributes to update: Attempting to parse value: '{0}'.", new object[1] { m_Request.Properties.SessionAttributesToUpdate.Value });
				m_SessionAttributesToUpdate = (SPAuthenticationSessionAttributes)m_Request.Properties.SessionAttributesToUpdate.Value;
				result = true;
			}
		}
		catch (Exception ex)
		{
			result = false;
			ULS.SendTraceTag(20558541u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Failed to parse session attributes to update from request properties. Exception: '{0}'.", new object[1] { ex.ToString() });
		}
		return result;
	}

	private void TryInitializeSharingSessionId()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (InitializedForActor)
		{
			return;
		}
		SPSecurityTokenServiceOperationType? stsOperationType = m_stsOperationType;
		if ((stsOperationType.GetValueOrDefault() != SPSecurityTokenServiceOperationType.FormsSignIn || !stsOperationType.HasValue) && m_stsOperationType != SPSecurityTokenServiceOperationType.OAuthRequest)
		{
			return;
		}
		try
		{
			if (m_Request == null)
			{
				ULS.SendTraceTag(22095699u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Initialize sharing session id: Request object is null.");
				return;
			}
			if (m_Request.Properties == null)
			{
				ULS.SendTraceTag(22095700u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Initialize sharing session id: Request object properties are null.");
				return;
			}
			m_SharingSessionId = m_Request.Properties.SharingSessionId;
			ULSTraceLevel val = (ULSTraceLevel)((m_SharingSessionId != null) ? 50 : 100);
			ULS.SendTraceTag(22095701u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, val, "Initialize sharing session id. Value: '{0}'.", new object[1] { m_SharingSessionId });
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22095702u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Failed to initialize sharing session id from request properties. Exception: '{0}'.", new object[1] { ex.ToString() });
		}
	}

	private void TryInitializeSessionIdForForms()
	{
		SPSecurityTokenServiceOperationType? stsOperationType = m_stsOperationType;
		if (stsOperationType.GetValueOrDefault() != SPSecurityTokenServiceOperationType.FormsSignIn)
		{
			_ = 1;
		}
		else
			_ = !stsOperationType.HasValue;
	}

	private void TryInitializeLastAttestationTime()
	{
	}

	private void TryInitializeSessionIdForOAuthRequest()
	{
		if (InitializedForActor || m_stsOperationType != SPSecurityTokenServiceOperationType.OAuthRequest)
		{
			return;
		}
		try
		{
			string userKey = null;
			DateTime? authenticationCookieAuthTime = AuthenticationCookieAuthTime;
			string sessionId = null;
			if (TryGetSessionIdFromOAuthToken(out sessionId))
			{
				m_SessionId = sessionId;
				ULS.SendTraceTag(22365273u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "TryInitializeSessionIdForOAuthRequest: Got session id from OAuth token. Value: '{0}'.", new object[1] { m_SessionId });
			}
			else if (!authenticationCookieAuthTime.HasValue || authenticationCookieAuthTime.Value == DateTime.MinValue)
			{
				ULS.SendTraceTag(22095709u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "TryInitializeSessionIdForOAuthRequest: Could not get auth time.");
			}
			else if (!TryGetUserKeyFromIdentityToken(out userKey) || string.IsNullOrEmpty(userKey))
			{
				ULS.SendTraceTag(22095710u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "TryInitializeSessionIdForOAuthRequest: Could not get user key.");
			}
			else if (sessionId == null)
			{
				ULS.SendTraceTag(22095711u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "TryInitializeSessionIdForOAuthRequest: Failed. UserKey: '{0}'. AuthTime: '{1}'.", new object[2]
				{
					userKey,
					SPUtility.GetDateTimeString(authenticationCookieAuthTime)
				});
			}
			else
			{
				m_SessionId = sessionId;
				ULS.SendTraceTag(22095712u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "TryInitializeSessionIdForOAuthRequest. Success. Value: '{0}'.", new object[1] { m_SessionId });
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22095713u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "TryInitializeSessionIdForOAuthRequest: Exception encountered. Exception: '{0}'.", new object[1] { ex.ToString() });
		}
	}

	private bool TryInitializeTokenBindingId()
	{
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenSessionCookieV5TokenBinding))
		{
			return true;
		}
		bool result = false;
		try
		{
			if (m_Request == null)
			{
				ULS.SendTraceTag(36763335u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "TryInitializeTokenBindingId: Request object is null.");
			}
			else if (m_Request.Properties == null)
			{
				ULS.SendTraceTag(36763336u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "TryInitializeTokenBindingId: Request property bag is null.");
			}
			else if (m_Request.Properties.TokenBindingId == null)
			{
				ULS.SendTraceTag(36763337u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "TryInitializeTokenBindingId: Request property bag doesn't have value for TokenBindindId.");
				result = true;
			}
			else
			{
				ULS.SendTraceTag(36763338u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "TryInitializeTokenBindingId: Initializing TokenBindingId from request data: '<name>{0}</name>'.", new object[1] { m_Request.Properties.TokenBindingId });
				m_TokenBindingId = m_Request.Properties.TokenBindingId;
				result = true;
			}
		}
		catch (Exception ex)
		{
			result = false;
			ULS.SendTraceTag(36763339u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Failed to parse token binding Id from request properties. Exception: '{0}'.", new object[1] { ex.ToString() });
		}
		return result;
	}

	private bool TryGetSessionIdFromOAuthToken(out string sessionId)
	{
		bool flag = false;
		sessionId = null;
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenPassSessionIdForProofTokens))
		{
			return flag;
		}
		try
		{
			JsonWebSecurityToken jwtToken = null;
			if (TryGetJwtIdentityToken(m_Request, out jwtToken) && jwtToken != null)
			{
				JsonWebTokenClaim claimValue = null;
				if (TryGetClaimFromJwtToken(jwtToken, "sessionid", out claimValue) && claimValue != null && !string.IsNullOrEmpty(claimValue.Value))
				{
					sessionId = claimValue.Value;
					flag = true;
				}
			}
			if (!flag && IsProofToken)
			{
				ULS.SendTraceTag(22365274u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "TryInitializeSessionIdForOAuthRequest: No session id found for proof token.");
				sessionId = string.Empty;
				flag = true;
			}
		}
		catch (Exception ex)
		{
			flag = false;
			ULS.SendTraceTag(22365275u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "TryGetSessionIdFromOAuthToken: Exception encountered. Exception: '{0}'.", new object[1] { ex.ToString() });
		}
		return flag;
	}

	private bool TryGetUserKeyFromIdentityToken(out string userKey)
	{
		bool result = false;
		userKey = null;
		try
		{
			JsonWebSecurityToken jwtToken = null;
			if (TryGetJwtIdentityToken(m_Request, out jwtToken))
			{
				JsonWebTokenClaim claimValue = null;
				if (TryGetClaimFromJwtToken(jwtToken, "puid", out claimValue) && claimValue != null && !string.IsNullOrEmpty(claimValue.Value))
				{
					result = true;
					userKey = claimValue.Value;
					ULS.SendTraceTag(22095714u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "TryGetUserKeyFromIdentityToken: Got user key from puid claim. Result: '{0}'.", new object[1] { userKey });
				}
				else if (TryGetClaimFromJwtToken(jwtToken, "cachekey", out claimValue) && claimValue != null && !string.IsNullOrEmpty(claimValue.Value))
				{
					if (TryDecodeUserKey(claimValue.Value, out userKey))
					{
						result = true;
						ULS.SendTraceTag(22095715u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "TryGetUserKeyFromIdentityToken: Got user key from cachekey claim. Result: '{0}'.", new object[1] { userKey });
					}
					else
					{
						result = false;
						ULS.SendTraceTag(22095744u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "TryGetUserKeyFromIdentityToken: Could not decode userKey. Encoded value: '{0}'.", new object[1] { claimValue.Value });
					}
				}
			}
		}
		catch (Exception ex)
		{
			result = false;
			ULS.SendTraceTag(22095745u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "TryGetCacheKeyClaimFromIdentityToken. Exception encountered. Exception: '{0}'.", new object[1] { ex.ToString() });
		}
		return result;
	}

	private bool TryDecodeUserKey(string encodedUserKey, out string decodedUserKey)
	{
		bool result = false;
		decodedUserKey = null;
		if (!string.IsNullOrEmpty(encodedUserKey))
		{
			try
			{
				SPClaim val = SPClaimProviderManager.Local.DecodeClaimFromFormsSuffix(encodedUserKey);
				decodedUserKey = SPSecurityTokenServiceManager.RemoveLiveDotComSuffixFromNameIdentifier(val.Value);
				result = true;
			}
			catch (Exception ex)
			{
				result = false;
				ULS.SendTraceTag(22095746u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "TryDecodeUserKey: Failed to decode userkey. Value: '{0}'. Exception: '{1}'.", new object[2]
				{
					encodedUserKey,
					ex.ToString()
				});
			}
		}
		return result;
	}

	private void TryInitializeNextCAPolicyCheckTime()
	{
	}

	private void TryInitializeExtendedCAPolicyCheckTime()
	{
	}

	internal string OriginalIssuerForPrincipalClaims(string claimType)
	{
		string result = null;
		switch (Source)
		{
		case SPSecurityTokenRequestSource.Windows:
			result = SPOriginalIssuers.Format((SPOriginalIssuerType)119);
			break;
		case SPSecurityTokenRequestSource.Forms:
			result = OriginalIssuerBuilder.GetOriginalIssuer(claimType);
			break;
		case SPSecurityTokenRequestSource.Trusted:
			result = SPOriginalIssuers.Format((SPOriginalIssuerType)116, ((SPPersistedObject)TrustedLoginProvider).Name);
			break;
		}
		return result;
	}

	internal string GetLogMessagePrefix()
	{
		string result = "STS Call: ";
		if (IsActAs)
		{
			result = "STS Service request: ";
		}
		else if (IsLogonRequest)
		{
			switch (Source)
			{
			case SPSecurityTokenRequestSource.Windows:
				result = "STS Call Claims Windows: ";
				break;
			case SPSecurityTokenRequestSource.Forms:
				result = "STS Call Claims Forms: ";
				break;
			case SPSecurityTokenRequestSource.Trusted:
				result = "STS Call Claims Saml: ";
				break;
			}
		}
		return result;
	}

	internal static bool TryParseSPFormOptions(Claim claim, out SPFormOperation? operation)
	{
		bool result = false;
		operation = null;
		SPFormOperation result2;
		if (claim == null)
		{
			ULS.SendTraceTag(18905237u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)200, "Form operation claim was null.");
		}
		else if (string.IsNullOrEmpty(claim.Value))
		{
			ULS.SendTraceTag(18905238u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Form operation claim was present but has null or enpty value.");
		}
		else if (!Enum.TryParse<SPFormOperation>(claim.Value, ignoreCase: true, out result2))
		{
			ULS.SendTraceTag(18905239u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Could not parse form operation claim value as enum. Value: '{0}'.", new object[1] { claim.Value });
		}
		else
		{
			result = true;
			operation = result2;
		}
		return result;
	}

	private static string GetIdentityProviderValue(IClaimsIdentity identity)
	{
		string result = null;
		if (identity == null)
		{
			ULS.SendTraceTag(24786564u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "The identity is null.");
		}
		else
		{
			Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(identity.Claims, SPClaimTypes.IdentityProvider);
			if (singleClaim == null)
			{
				ULS.SendTraceTag(24749265u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)50, "No identity provider claim on the identity. ClaimType: '{0}', IdentityName: <name>'{1}'</name>.", new object[2]
				{
					SPClaimTypes.IdentityProvider,
					((IIdentity)identity).Name ?? string.Empty
				});
			}
			else
			{
				ULS.SendTraceTag(24749266u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "Got the identity provider claim on the identity. ClaimValue: '{0}', IdentityName: <name>'{1}'</name>.", new object[2]
				{
					singleClaim.Value,
					((IIdentity)identity).Name ?? string.Empty
				});
				result = singleClaim.Value;
			}
		}
		return result;
	}

	private static IAccessProvider GetTrustedLoginProviderForIdentity(IClaimsIdentity identity)
	{
		IAccessProvider val = null;
		SPClaimProviderManager local = SPClaimProviderManager.Local;
		SPSecurityTokenServiceManager local2 = SPSecurityTokenServiceManager.Local;
		string text = null;
		SPClaim val2 = null;
		string text2 = null;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			ULS.SendTraceTag(24749267u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Could not get the claim provider manager.");
		}
		if (identity == null)
		{
			ULS.SendTraceTag(24786565u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "The idenity is null.");
		}
		text = local.GetUserIdentifierEncodedClaim((IIdentity)identity);
		if (string.IsNullOrWhiteSpace(text))
		{
			ULS.SendTraceTag(24749268u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "The identity encoded claim is null or empty. IdentityName: <name>'{1}'</name>.", new object[1] { ((IIdentity)identity).Name ?? string.Empty });
		}
		else
		{
			ULS.SendTraceTag(24786566u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)100, "The identity encoded claim was found. IdentityName: <name>'{1}'</name>.", new object[1] { ((IIdentity)identity).Name ?? string.Empty });
		}
		val2 = local.DecodeClaim(text);
		if (val2 == null)
		{
			ULS.SendTraceTag(24749269u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "The identity encoded claim is null or empty.");
		}
		text2 = SPOriginalIssuers.GetIssuerIdentifier(val2.OriginalIssuer);
		if (string.IsNullOrWhiteSpace(text2))
		{
			ULS.SendTraceTag(24749270u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "The provider name is null or empty.");
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local2)
		{
			ULS.SendTraceTag(24749271u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "Could not get the security token service manager.");
		}
		val = (IAccessProvider)(object)((SPTrustedProviderCollection<SPTrustedLoginProvider>)(object)local2.TrustedLoginProviders).GetProviderByName(text2);
		if (val == null)
		{
			ULS.SendTraceTag(24749272u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenService, (ULSTraceLevel)10, "No provider matching name found. ProviderName: '{0}'.", new object[1] { text2 ?? string.Empty });
		}
		return val;
	}

	private static bool TryGetProviderFromIdentityForSpoGuestUsers(IClaimsIdentity identity, ref string identityProvider)
	{
		return false;
	}
}
