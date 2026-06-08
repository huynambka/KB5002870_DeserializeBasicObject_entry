using System;
using System.IdentityModel.Tokens;
using System.Linq;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPIncomingTokenContext : IIdentityContext
{
	private static Guid FixMisleadingLogKillSwitch = new Guid("F42B33B9-6307-49D8-ABB8-74B5354ED34B");

	private static readonly Guid ShareByLinkWithProofToken = new Guid("ceb20b8e-257b-4a86-9c26-ab109e704be3");

	private static readonly Guid CheckIsWorkflowClaim = new Guid("dab1cecc-467c-486e-aa7f-7a6cb38671af");

	private SPWellKnownAppPrincipal m_WellKnownPrincipal;

	private bool? m_IsWellKnownPrincipal = null;

	private bool? m_DoesTokenMandatePersistentSession = null;

	private bool? m_IsCompliantDevice = null;

	private bool? m_IsDomainJoinedDevice = null;

	private bool? m_IsDeviceStateEvaluated = null;

	private bool? m_IsMultiFactorAuth = null;

	private WopiTokenContext m_WopiContext;

	private bool m_WopiContextInitialized;

	public SecurityToken SecurityToken { get; private set; }

	public ClaimsIdentityCollection Identity { get; private set; }

	public SPIncomingOAuthIdentityType IdentityType { get; private set; }

	public bool IsTrustedForDelegation { get; set; }

	public SPIncomingTokenType TokenType { get; private set; }

	public bool IsProofTokenScenario { get; set; }

	public bool IsHashedProofTokenScenario { get; set; }

	public bool? DoesTokenMandatePersistentSession => m_DoesTokenMandatePersistentSession;

	public bool? IsCompliantDevice => m_IsCompliantDevice;

	public bool? IsDeviceStateEvaluated => m_IsDeviceStateEvaluated;

	public bool? IsDomainJoinedDevice => m_IsDomainJoinedDevice;

	public bool? IsMultiFactorAuth => m_IsMultiFactorAuth;

	public SPAuthenticationSessionAttributes SessionAttributes
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			SPAuthenticationSessionAttributes val = (SPAuthenticationSessionAttributes)0;
			if (IsDomainJoinedDevice == true)
			{
				val = (SPAuthenticationSessionAttributes)(val | 0x20);
			}
			if (IsMultiFactorAuth == true)
			{
				val = (SPAuthenticationSessionAttributes)(val | 0x40);
			}
			if (DoesTokenMandatePersistentSession == true)
			{
				val = (SPAuthenticationSessionAttributes)(val | 1);
			}
			if (IsCompliantDevice == true)
			{
				val = (SPAuthenticationSessionAttributes)(val | 0x80);
			}
			if (IsDeviceStateEvaluated == true)
			{
				val = (SPAuthenticationSessionAttributes)(val | 0x200);
			}
			return val;
		}
	}

	public string InternalNameIdentifierIssuer { get; private set; }

	public string ClientAppId { get; private set; }

	public string AppId { get; private set; }

	public string IPAddress { get; private set; }

	public string ApplicationContext { get; private set; }

	public string AuthenticationActorAppId { get; private set; }

	public bool HasApplicationContext => !string.IsNullOrEmpty(ApplicationContext);

	public WopiTokenContext WopiContext
	{
		get
		{
			if (!m_WopiContextInitialized && !string.IsNullOrEmpty(ApplicationContext))
			{
				try
				{
					m_WopiContext = SPWOPIHost.ParseApplicationContext(ApplicationContext);
					if (m_WopiContext == null)
					{
						ULS.SendTraceTag(21033951u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Failed to parse application context. Context: '{0}'.", new object[1] { ApplicationContext });
					}
				}
				catch (Exception ex)
				{
					m_WopiContext = null;
					ULS.SendTraceTag(21033953u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Failed to parse application context. Ex: '{0}'.", new object[1] { ex.ToString() });
				}
				finally
				{
					m_WopiContextInitialized = true;
				}
			}
			return m_WopiContext;
		}
	}

	public bool IsWorkflow { get; private set; }

	public string Version { get; private set; }

	public bool IsAppAssertedV1 => string.Equals(Version, "app_asserted_user_v1", StringComparison.OrdinalIgnoreCase);

	public bool IsAppOnly => (int)IdentityType == 2;

	public SPWellKnownAppPrincipal WellKnownPrincipal
	{
		get
		{
			if (!m_IsWellKnownPrincipal.HasValue && !string.IsNullOrEmpty(AppId))
			{
				SPWellKnownAppPrincipal val = null;
				if (SPWellKnownAppPrincipal.TryGetWellKnownAppPrincipal(AppId, ref val) && (SPPersistedObject)(object)val != (SPPersistedObject)null)
				{
					m_IsWellKnownPrincipal = true;
					m_WellKnownPrincipal = val;
				}
				else
				{
					m_IsWellKnownPrincipal = false;
				}
			}
			return m_WellKnownPrincipal;
		}
	}

	public bool IsWellKnownPrincipal
	{
		get
		{
			if (!m_IsWellKnownPrincipal.HasValue)
			{
				return (SPPersistedObject)(object)WellKnownPrincipal != (SPPersistedObject)null;
			}
			return m_IsWellKnownPrincipal.Value;
		}
	}

	public string SharingSessionId { get; set; }

	internal SPIncomingTokenContext(SecurityToken securityToken, ClaimsIdentityCollection identity)
	{
		if (securityToken == null)
		{
			throw new ArgumentNullException("securityToken");
		}
		if (identity == null)
		{
			throw new ArgumentNullException("identity");
		}
		SecurityToken = securityToken;
		Identity = identity;
		SetProperties();
	}

	internal void SetOnThread()
	{
		SPThreadContext.Set<IIdentityContext>((IIdentityContext)(object)this);
		SetSharedRequestContextOnThread();
		Guid guid = new Guid("ad8eafc4-9c6d-45f4-89a2-eb28c5f59c85");
		if (!SPKillSwitch.IsActivated(guid, "5/04/2016", "Set Evo outgoing token context on thread."))
		{
			SetOutgoingRequestContextOnThread();
		}
	}

	private void SetOutgoingRequestContextOnThread()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(19224071u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Set Evo outgoing token context on thread");
		SPOutgoingContext val = new SPOutgoingContext();
		val.ScpClaim = GetClaimValueFromSecurityToken("scope");
		if (string.IsNullOrEmpty(val.ScpClaim))
		{
			val.ScpClaim = GetClaimValueFromSecurityToken("scp");
		}
		if (!string.IsNullOrEmpty(val.ScpClaim) && val.ScpClaim.Equals("user_impersonation", StringComparison.InvariantCultureIgnoreCase))
		{
			ULS.SendTraceTag(19224072u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Incoming token scope is User_impersonation, so clear scope for outgoing calls.");
			val.ScpClaim = string.Empty;
			val.ClientAppId = string.Empty;
		}
		else
		{
			val.ClientAppId = GetClaimValueFromSecurityToken("clientappid");
			if (val.ClientAppId == null)
			{
				ULS.SendTraceTag(19224073u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "ClientAppId claim does not exist. Trying forAppId claim.");
				val.ClientAppId = GetClaimValueFromSecurityToken("appid");
			}
		}
		val.RoleClaim = GetClaimValueFromSecurityToken("roles");
		val.IdentityType = IdentityType;
		if (!SPKillSwitch.IsActivated(SPServerToServerProtocolConstants.IPAddressClaimForOAuthOutgoing, "02/04/2018", "SPPOP_IPAddressClaimForOAuthOutgoingKillSwitch"))
		{
			val.IPAddress = IPAddress;
		}
		SPThreadContext.Set<SPOutgoingContext>(val);
	}

	private void SetSharedRequestContextOnThread()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Invalid comparison between Unknown and I4
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Invalid comparison between Unknown and I4
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Invalid comparison between Unknown and I4
		SPSharedRequestContext val = new SPSharedRequestContext();
		if (SPWOPIHost.IsPreAuthWopiFeatureEnabled)
		{
			val.TidClaim = GetClaimValueFromSecurityToken("tid");
			val.AppCtxClaim = GetClaimValueFromSecurityToken("appctx");
			if (!SPKillSwitch.IsActivated(ShareByLinkWithProofToken, "03/29/2017", "ShareByLinkWithProofToken"))
			{
				val.IsProofTokenScenario = IsProofTokenScenario;
			}
			string value = null;
			if (!SPKillSwitch.IsActivated(SPWOPIHost.WopiTokenConsolidationFeature, "04/19/2016", "ConsolidateWopiTokens"))
			{
				ULS.SendTraceTag(18691917u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Reading wopi token claim type");
				value = GetClaimValueFromSecurityToken(SPServerToServerProtocolConstants.WopiTokenTypeClaimType);
			}
			if (string.IsNullOrWhiteSpace(value))
			{
				val.PermClaim = GetClaimValueFromSecurityToken("scp");
				if (!SPKillSwitch.IsActivated(SPWOPIHost.WopiAppOnlyTokenFeature, "05/31/2016", "WopiAppOnlyTokenFeature") && string.IsNullOrWhiteSpace(val.PermClaim))
				{
					val.PermClaim = GetClaimValueFromSecurityToken("roles");
				}
				string claimValueFromSecurityToken = GetClaimValueFromSecurityToken(SPServerToServerProtocolConstants.PreAuthTokenClaimType);
				string claimValueFromSecurityToken2 = GetClaimValueFromSecurityToken(SPServerToServerProtocolConstants.AppPlusUserWopiTokenClaimType);
				if (string.IsNullOrWhiteSpace(claimValueFromSecurityToken))
				{
					val.IsPreAuthWopiRequest = false;
				}
				else
				{
					val.IsPreAuthWopiRequest = claimValueFromSecurityToken.Equals("true", StringComparison.OrdinalIgnoreCase);
				}
				if (string.IsNullOrWhiteSpace(claimValueFromSecurityToken2))
				{
					val.IsAppPlusUserWopiRequest = false;
				}
				else
				{
					val.IsAppPlusUserWopiRequest = claimValueFromSecurityToken2.Equals("true", StringComparison.OrdinalIgnoreCase);
				}
			}
			else
			{
				val.PermClaim = GetClaimValueFromSecurityToken("wopi_ap");
				if (Enum.TryParse<WopiTokenType>(value, out WopiTokenType result))
				{
					if ((int)result == 1)
					{
						val.IsAppPlusUserWopiRequest = true;
					}
					else if ((int)result == 2)
					{
						val.IsPreAuthWopiRequest = true;
					}
					else if ((int)result == 3)
					{
						val.IsAppOnlyWopiRequest = true;
					}
				}
				ULS.SendTraceTag(18691918u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Wopi token claim type is {0}", new object[1] { ((object)result).ToString() });
			}
			ULS.SendTraceTag(16783427u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Setting SPSharedRequestContext on thread with:  tid: {0} scp: {1} appctx: {2} ispreauth: {3} isappplususerwopi: {4} isapponlywopi: {5}", new object[6]
			{
				val.TidClaim,
				val.PermClaim,
				val.AppCtxClaim,
				val.IsPreAuthWopiRequest.ToString(),
				val.IsAppPlusUserWopiRequest.ToString(),
				val.IsAppOnlyWopiRequest.ToString()
			});
			if (val.IsPreAuthWopiRequest && val.IsAppPlusUserWopiRequest)
			{
				throw new InvalidOperationException("Token should not have both 'preauth' and 'appplususerwopi' claims set to true.");
			}
		}
		val.AppDisplayNameClaim = GetClaimValueFromActorOrSecurityToken("app_displayname");
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ClientAppIdAsIdentity))
		{
			val.ClientAppDisplayNameClaim = GetClaimValueFromSecurityToken(SPServerToServerProtocolConstants.ClientAppDisplayName);
			val.ClientAppTokenVersionClaim = GetClaimValueFromSecurityToken("ver");
		}
		ULS.SendTraceTag(17950016u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Setting SPSharedRequestContext on thread with:  tid: {0} scp: {1} appctx: {2} app_displayname: {3} isnoauth: {4}", new object[5]
		{
			val.TidClaim,
			val.PermClaim,
			val.AppCtxClaim,
			val.AppDisplayNameClaim,
			val.IsPreAuthWopiRequest.ToString()
		});
		SPThreadContext.Set<SPSharedRequestContext>(val);
	}

	internal void TryToSetAssertingAppSetOnSharedRequestContext(string assertingAppName)
	{
		if (assertingAppName == null)
		{
			throw new ArgumentNullException("assertingAppName");
		}
		SPSharedRequestContext withoutCreating = SPThreadContext.GetWithoutCreating<SPSharedRequestContext>();
		if (withoutCreating == null)
		{
			ULS.SendTraceTag(17881029u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Did not find a shared request context therefore not setting assertingApp: {0}", new object[1] { (assertingAppName == null) ? "null" : assertingAppName });
		}
		else
		{
			ULS.SendTraceTag(17881030u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Setting SPSharedRequestContext on thread with:  assertingApp: {0}", new object[1] { (assertingAppName == null) ? "null" : assertingAppName });
			withoutCreating.AssertingAppId = assertingAppName;
		}
	}

	internal SPIncomingTokenPerformanceScope CreatePerformanceScope()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return new SPIncomingTokenPerformanceScope(TokenType);
	}

	private void SetProperties()
	{
		SetIdentityType();
		SetIsTrustedForDelegation();
		SetTokenType();
		SetPolicyRelatedClaims();
		IsProofTokenScenario = false;
	}

	private void SetTokenType()
	{
		SecurityToken securityToken = SecurityToken;
		JsonWebSecurityToken val = (JsonWebSecurityToken)(object)((securityToken is JsonWebSecurityToken) ? securityToken : null);
		if (IsTrustedForDelegation)
		{
			TokenType = (SPIncomingTokenType)2;
		}
		else if (val != null && IsLoopbackToken(val))
		{
			TokenType = (SPIncomingTokenType)3;
		}
		else if (IsNativeFlowToken(Identity))
		{
			TokenType = (SPIncomingTokenType)4;
		}
		else
		{
			TokenType = (SPIncomingTokenType)1;
		}
	}

	private void SetIsTrustedForDelegation()
	{
		if (Identity.Count == 0 || Identity.Count > 1 || Identity[0] == null)
		{
			IsTrustedForDelegation = false;
		}
		else
		{
			IClaimsIdentity val = Identity[0];
			Claim val2 = null;
			Claim singleClaim;
			if (val.Actor != null)
			{
				singleClaim = SPClaimCollectionExtensions.GetSingleClaim(val.Actor.Claims, "trustedfordelegation");
				val2 = SPClaimCollectionExtensions.GetSingleClaim(val.Actor.Claims, "appid");
			}
			else
			{
				singleClaim = SPClaimCollectionExtensions.GetSingleClaim(val.Claims, "trustedfordelegation");
				val2 = SPClaimCollectionExtensions.GetSingleClaim(val.Claims, "appid");
			}
			bool result = false;
			if (singleClaim == null || !bool.TryParse(singleClaim.Value, out result))
			{
				IsTrustedForDelegation = false;
			}
			else
			{
				IsTrustedForDelegation = result;
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EvoStsToken))
			{
				if (!IsTrustedForDelegation && val2 != null)
				{
					if (SPServerToServerProtocolConstants.WellKnwonAppsTrustedForDelegation.Contains(val2.Value))
					{
						ULS.SendTraceTag(7484312u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "SetIsTrustedForDelegation: Well Known app {0} trusted for delegation with Evo Token.", new object[1] { val2.Value });
						IsTrustedForDelegation = true;
					}
					else
					{
						ULS.SendTraceTag(7484313u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SetIsTrustedForDelegation: It's not Well Known app {0} trusted for delegation with Evo Token.", new object[1] { val2.Value });
					}
				}
				else if (val2 == null)
				{
					ULS.SendTraceTag(7484314u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SetIsTrustedForDelegation: App Claim value is null.");
				}
			}
		}
		ULS.SendTraceTag(7484315u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SetIsTrustedForDelegation: Trusted for delegation {0}.", new object[1] { IsTrustedForDelegation });
	}

	private void SetIdentityType()
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Invalid comparison between Unknown and I4
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Invalid comparison between Unknown and I4
		if (Identity.Count == 0 || Identity.Count > 1 || Identity[0] == null)
		{
			IdentityType = (SPIncomingOAuthIdentityType)0;
			return;
		}
		IClaimsIdentity val = Identity[0];
		bool flag = false;
		if (val != null)
		{
			flag = SPApplicationOnlyIdentity.IsSharePointApplicationIdentity(val);
		}
		if (val != null && val.Actor != null && SPIncomingServerToServerProtocolIdentityHandler.IsAnonymousIdentity(val))
		{
			IdentityType = (SPIncomingOAuthIdentityType)5;
			return;
		}
		if (val != null && SPIncomingServerToServerProtocolIdentityHandler.IsAnonymousIdentity(val))
		{
			IdentityType = (SPIncomingOAuthIdentityType)4;
			return;
		}
		if (val != null && val.Actor != null && !flag && (!SPConfigUtility.IsCodeEnabled(ExpFeatureId.AuthZenAcceptUserImpersonationScope, (FlightEnvironment)3) || !SPIncomingServerToServerProtocolIdentityHandler.HasUserImpersonationScope(val)))
		{
			IdentityType = (SPIncomingOAuthIdentityType)3;
			return;
		}
		if (val != null && val.Actor != null && SPApplicationOnlyIdentity.IsApplicationOnlyIdentity(val.Actor) && flag)
		{
			IdentityType = (SPIncomingOAuthIdentityType)2;
			return;
		}
		bool flag2 = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAppPlusUserProofToken);
		if (SPWOPIHost.IsPreAuthWopiFeatureEnabled && SPWOPIHost.IsPreAuthWopiRequest)
		{
			ULS.SendTraceTag(16783428u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Setting the identity type to UserAndApplication because this is a noauth/preauth request and token.");
			IdentityType = (SPIncomingOAuthIdentityType)3;
		}
		else if (flag2 && IsProofToken(val))
		{
			ULS.SendTraceTag(23393175u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "This is proof token scenario, so setting up identity type based on proof token type.");
			SPOAuthProofTokenTypes proofTokenType = GetProofTokenType(val);
			if ((int)proofTokenType == 1)
			{
				ULS.SendTraceTag(23393176u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "This is AppOnly proof token scenario, so setting up identioty typoe as AppOnly.");
				IdentityType = (SPIncomingOAuthIdentityType)2;
			}
			else if ((int)proofTokenType == 2)
			{
				ULS.SendTraceTag(23393177u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "This is AppPlusUser proof token scenrio, so setting up identioty typoe as UserAndApplication.");
				IdentityType = (SPIncomingOAuthIdentityType)3;
			}
			else
			{
				ULS.SendTraceTag(23393178u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "This is UserOnly proof token scenrio, so setting up identioty typoe as UserOnly.");
				IdentityType = (SPIncomingOAuthIdentityType)1;
			}
		}
		else
		{
			IdentityType = (SPIncomingOAuthIdentityType)1;
		}
	}

	private void SetPolicyRelatedClaims()
	{
		ClaimCollection val = null;
		if (Identity.Count != 1 || Identity[0] == null || (val = Identity[0].Claims) == null)
		{
			ULS.SendTraceTag(19174340u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)20, "Cannot parse OAuth token policy-related claims, since there's no identity available on the incoming token.");
			return;
		}
		ParseSignInStateClaim(val);
		ParseAccessControlClaim(val);
		SetInternalNameIdentifierIssuer(val);
		SetClientAppId(val);
		AppId = GetAppIdFromIdentity(Identity[0]);
		SetApplicationContext(val);
		SetVersion(val);
		ParseAuthenticationMethodReferenceClaim(val);
		SetSharingSessionId(val);
		SetIPAddress(val);
		if (!SPKillSwitch.IsActivated(CheckIsWorkflowClaim, "03/08/2018", "CheckIsWorkflowClaim"))
		{
			SetIsWorkflow(val);
		}
	}

	private void SetIPAddress(ClaimCollection claimCollection)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(24970505u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "claimCollection", claimCollection);
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claimCollection, SPServerToServerProtocolConstants.IPAddressClaimType);
		if (singleClaim != null && !string.IsNullOrEmpty(singleClaim.Value))
		{
			IPAddress = singleClaim.Value;
			ULS.SendTraceTag(24970506u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)50, "SPIncomingTokenContext: Found Claim ipAddr. Value: '{0}'.", new object[1] { IPAddress });
		}
		else
		{
			ULS.SendTraceTag(24970507u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)50, "SPIncomingTokenContext: Did not find Claim ipAddr.");
			IPAddress = null;
		}
	}

	private void SetIsWorkflow(ClaimCollection claimCollection)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(36549601u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "claimCollection", claimCollection);
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claimCollection, SPServerToServerProtocolConstants.IsWorkflowClaimType);
		if (singleClaim != null && !string.IsNullOrEmpty(singleClaim.Value))
		{
			IsWorkflow = singleClaim.Value.Contains("true");
			ULS.SendTraceTag(36549602u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)50, "SPIncomingTokenContext: Found Claim 'isworkflow' Value: '{0}'. Converted value '{1}'", new object[2] { singleClaim.Value, IsWorkflow });
		}
		else
		{
			ULS.SendTraceTag(36549603u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)100, "SPIncomingTokenContext: Did not find Claim isworkflow.");
			IsWorkflow = false;
		}
	}

	private void SetSharingSessionId(ClaimCollection claimCollection)
	{
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenPassSharingSessionIdForAccessTokens))
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(23409556u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "claimCollection", claimCollection);
			Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claimCollection, "sharingid");
			if (singleClaim != null && !string.IsNullOrEmpty(singleClaim.Value))
			{
				SharingSessionId = singleClaim.Value;
				ULS.SendTraceTag(23409557u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)50, "SPIncomingTokenContext: Found SharingSessionId. Value: '{0}'.", new object[1] { SharingSessionId });
			}
			else
			{
				ULS.SendTraceTag(23409558u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)50, "SPIncomingTokenContext: Did not find sharing session claim.");
			}
		}
	}

	private void ParseSignInStateClaim(ClaimCollection claimCollection)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19174341u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "claimCollection", claimCollection);
	}

	private void ParseAccessControlClaim(ClaimCollection claimCollection)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20805716u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "claimCollection", claimCollection);
	}

	private void ParseAuthenticationMethodReferenceClaim(ClaimCollection claimCollection)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20017680u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "claimCollection", claimCollection);
	}

	private void SetInternalNameIdentifierIssuer(ClaimCollection claimCollection)
	{
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claimCollection, SPServerToServerProtocolConstants.InternalNameIdentifierIssuerClaimType);
		if (singleClaim != null && !string.IsNullOrEmpty(singleClaim.Value))
		{
			InternalNameIdentifierIssuer = singleClaim.Value;
			ULS.SendTraceTag(19224768u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)100, "SPIncomingTokenContext initialization: InternalNameIdentifierIssuer: '{0}'.", new object[1] { InternalNameIdentifierIssuer });
		}
		else
		{
			ULS.SendTraceTag(19224769u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)50, "SPIncomingTokenContext initialization: Did not find InternalNameIdentifierIssuer claim.");
		}
	}

	private void SetClientAppId(ClaimCollection claimCollection)
	{
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claimCollection, "clientappid");
		if (singleClaim != null && !string.IsNullOrEmpty(singleClaim.Value))
		{
			ClientAppId = singleClaim.Value;
			ULS.SendTraceTag(19224770u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)100, "SPIncomingTokenContext initialization: ClientAppId: '{0}'.", new object[1] { ClientAppId });
		}
		else
		{
			ULS.SendTraceTag(19224771u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)50, "SPIncomingTokenContext initialization: Did not find ClientAppId claim.");
		}
	}

	internal static string GetAppIdFromIdentity(IClaimsIdentity identity)
	{
		Claim val = null;
		string text = null;
		if (identity == null)
		{
			ULS.SendTraceTag(19953426u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)10, "GetAppIdFromIdentity: Identity is null", new object[1] { identity });
			return text;
		}
		if (identity.Actor != null)
		{
			val = SPClaimCollectionExtensions.GetSingleClaim(identity.Actor.Claims, "appid");
			if (val == null || string.IsNullOrEmpty(val.Value))
			{
				ULS.SendTraceTag(19953427u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)100, "GetAppIdFromIdentity: Actor: Didn't find AppId claim. Looking now for NameId claim");
				val = SPClaimCollectionExtensions.GetSingleClaim(identity.Actor.Claims, SPServerToServerProtocolConstants.InternalNameIdClaimType);
				if (val != null && !string.IsNullOrEmpty(val.Value))
				{
					ULS.SendTraceTag(19953428u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)100, "GetAppIdFromIdentity: Actor: Found NameId claim:'{0}'", new object[1] { val.Value });
				}
				else
				{
					ULS.SendTraceTag(19953429u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)50, "GetAppIdFromIdentity: Actor: Didn't find NameId claim either.");
				}
			}
		}
		else
		{
			val = SPClaimCollectionExtensions.GetSingleClaim(identity.Claims, "appid");
			if (val != null && !string.IsNullOrEmpty(val.Value))
			{
				ULS.SendTraceTag(19953430u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)100, "GetAppIdFromIdentity: Found AppId claim:'{0}'", new object[1] { val.Value });
			}
			else
			{
				ULS.SendTraceTag(19953431u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)50, "GetAppIdFromIdentity: Didn't find AppId claim.");
			}
		}
		if (val != null && !string.IsNullOrEmpty(val.Value))
		{
			string[] array = val.Value.Split('@');
			if (array != null && array.Length > 0)
			{
				text = array[0];
			}
		}
		ULS.SendTraceTag(19953432u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)50, "GetAppIdFromIdentity: Returning Appid:'{0}'", new object[1] { text });
		return text;
	}

	internal bool SetAuthenticationActorAppId(string appId)
	{
		bool result = false;
		if (!string.IsNullOrEmpty(appId))
		{
			AuthenticationActorAppId = appId;
			ULS.SendTraceTag(36788109u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)100, "SPIncomingTokenContext: AuthenticationActorAppId: '{0}'.", new object[1] { AuthenticationActorAppId });
			result = true;
		}
		else
		{
			ULS.SendTraceTag(36788110u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)50, "SPIncomingTokenContext: Did not find AuthenticationActorAppId.");
		}
		return result;
	}

	private void SetApplicationContext(ClaimCollection claimCollection)
	{
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claimCollection, "appctx");
		if (singleClaim != null && !string.IsNullOrEmpty(singleClaim.Value))
		{
			ApplicationContext = singleClaim.Value;
			ULS.SendTraceTag(19224774u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)100, "SPIncomingTokenContext initialization: ApplicationContext: '{0}'.", new object[1] { ApplicationContext });
		}
		else
		{
			ULS.SendTraceTag(19224775u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)50, "SPIncomingTokenContext initialization: Did not find ApplicationContext claim.");
		}
	}

	private void SetVersion(ClaimCollection claimCollection)
	{
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claimCollection, "ver");
		if (singleClaim != null && !string.IsNullOrEmpty(singleClaim.Value))
		{
			Version = singleClaim.Value;
			ULS.SendTraceTag(19224776u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)100, "SPIncomingTokenContext initialization: Version: '{0}'.", new object[1] { Version });
		}
		else
		{
			ULS.SendTraceTag(19224777u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)50, "SPIncomingTokenContext initialization: Did not find Version claim.");
		}
	}

	internal static bool IsAppOnlyWopiRequest(JsonWebSecurityToken token)
	{
		//IL_0084: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		bool result = false;
		try
		{
			if (!SPKillSwitch.IsActivated(SPWOPIHost.WopiAppOnlyTokenFeature, "05/31/2016", "WopiAppOnlyTokenFeature"))
			{
				WopiTokenType wopiTokenType = SPClaimsUtility.GetWopiTokenType(token);
				ULS.SendTraceTag(19171288u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "IsAppOnlyWopiRequest: wopitokentype: {0}", new object[1] { ((object)wopiTokenType).ToString() });
				if ((int)wopiTokenType == 1)
				{
					result = true;
				}
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(19171289u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "IsAppOnlyWopiRequest: Failure: {0}", new object[1] { ex.ToString() });
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(19171290u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "IsAppOnlyWopiRequest: Failure: {0}", new object[1] { ((object)ex3).ToString() });
		}
		return result;
	}

	internal static string GetClaimValueFromSecurityToken(string claimType)
	{
		if (claimType == null)
		{
			ULS.SendTraceTag(16783431u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "claimType is null.");
			throw new ArgumentException("claimType");
		}
		JsonWebSecurityToken jsonWebSecurityTokenFromThreadContext = GetJsonWebSecurityTokenFromThreadContext();
		return GetClaimValueFromToken(jsonWebSecurityTokenFromThreadContext, claimType);
	}

	private static JsonWebSecurityToken GetJsonWebSecurityTokenFromThreadContext()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		IIdentityContext withoutCreating = SPThreadContext.GetWithoutCreating<IIdentityContext>();
		if (!(withoutCreating is SPIncomingTokenContext sPIncomingTokenContext))
		{
			ULS.SendTraceTag(16783432u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "There is no SPIncomingTokenContext in the thread context.");
			throw new SPException("SPIncomingApplicationContext not set.");
		}
		ULS.SendTraceTag(16783433u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Found SPIncomingTokenContext in the thread context.");
		SecurityToken securityToken = sPIncomingTokenContext.SecurityToken;
		JsonWebSecurityToken val = (JsonWebSecurityToken)(object)((securityToken is JsonWebSecurityToken) ? securityToken : null);
		if (val == null)
		{
			ULS.SendTraceTag(16783434u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "token is null.");
		}
		return val;
	}

	private static string GetClaimValueFromActorOrSecurityToken(string claimType)
	{
		if (claimType == null)
		{
			ULS.SendTraceTag(18917384u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "claimType is null.");
			throw new ArgumentNullException("claimType");
		}
		string text = null;
		JsonWebSecurityToken jsonWebSecurityTokenFromThreadContext = GetJsonWebSecurityTokenFromThreadContext();
		if (jsonWebSecurityTokenFromThreadContext != null)
		{
			if (jsonWebSecurityTokenFromThreadContext.ActorToken != null)
			{
				text = GetClaimValueFromToken(jsonWebSecurityTokenFromThreadContext.ActorToken, claimType);
				ULS.SendTraceTag(18917385u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Value from Actor token: '{0}'.", new object[1] { text });
			}
			if (text == null)
			{
				text = GetClaimValueFromToken(jsonWebSecurityTokenFromThreadContext, claimType);
				ULS.SendTraceTag(18917386u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Value from token: '{0}'.", new object[1] { text });
			}
		}
		return text;
	}

	internal static string GetClaimValueFromToken(JsonWebSecurityToken token, string claimType)
	{
		if (token == null)
		{
			ULS.SendTraceTag(16783435u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "token is null.");
			return null;
		}
		JsonWebTokenClaim val = null;
		foreach (JsonWebTokenClaim claim in token.Claims)
		{
			if (claim.ClaimType.Equals(claimType, StringComparison.Ordinal))
			{
				val = claim;
				break;
			}
		}
		if (val == null)
		{
			ULS.SendTraceTag(16783436u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "Did not find token claim in token. ClaimType: '{0}'.", new object[1] { claimType });
			return null;
		}
		ULS.SendTraceTag(16783437u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Found claim with value in token. ClaimType: '{0}' Value: '{1}'", new object[2] { claimType, val.Value });
		return val.Value;
	}

	internal static bool IsPreAuthRequest(JsonWebSecurityToken token)
	{
		//IL_00af: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		bool result = false;
		try
		{
			if (!SPKillSwitch.IsActivated(SPWOPIHost.WopiTokenConsolidationFeature, "04/19/2016", "ConsolidateWopiTokens"))
			{
				WopiTokenType wopiTokenType = SPClaimsUtility.GetWopiTokenType(token);
				ULS.SendTraceTag(18691919u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "IsPreAuthRequest: wopitokentype: {0}", new object[1] { ((object)wopiTokenType).ToString() });
				if ((int)wopiTokenType == 2)
				{
					return true;
				}
			}
			string claimValueFromToken = GetClaimValueFromToken(token, SPServerToServerProtocolConstants.PreAuthTokenClaimType);
			result = !string.IsNullOrWhiteSpace(claimValueFromToken) && claimValueFromToken.Equals("true", StringComparison.OrdinalIgnoreCase);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(16783429u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "IsPreAuthRequest: Failure: {0}", new object[1] { ex.ToString() });
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(16783430u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "IsPreAuthRequest: Failure: {0}", new object[1] { ((object)ex3).ToString() });
		}
		return result;
	}

	internal static bool IsAppPlusUserWopiRequest(JsonWebSecurityToken token)
	{
		//IL_00af: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		bool result = false;
		try
		{
			if (!SPKillSwitch.IsActivated(SPWOPIHost.WopiTokenConsolidationFeature, "04/19/2016", "ConsolidateWopiTokens"))
			{
				WopiTokenType wopiTokenType = SPClaimsUtility.GetWopiTokenType(token);
				ULS.SendTraceTag(18691920u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "IsAppPlusUserWopiRequest: wopitokentype: {0}", new object[1] { ((object)wopiTokenType).ToString() });
				if ((int)wopiTokenType == 1)
				{
					return true;
				}
			}
			string claimValueFromToken = GetClaimValueFromToken(token, SPServerToServerProtocolConstants.AppPlusUserWopiTokenClaimType);
			result = !string.IsNullOrWhiteSpace(claimValueFromToken) && claimValueFromToken.Equals("true", StringComparison.InvariantCultureIgnoreCase);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(17950017u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "IsAppAndUserWopiRequest: Failure: {0}", new object[1] { ex.ToString() });
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(17950018u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "IsAppAndUserWopiRequest: Failure: {0}", new object[1] { ((object)ex3).ToString() });
		}
		return result;
	}

	internal static bool IsProofToken(IClaimsIdentity claimsIdentity)
	{
		if (claimsIdentity == null)
		{
			throw new ArgumentNullException("claimsIdentity");
		}
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claimsIdentity.Claims, SPServerToServerProtocolConstants.ProofTokenTypeClaimType);
		bool result = false;
		if (singleClaim == null)
		{
			ULS.SendTraceTag(23393179u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIncomingServerToServerProtocolIdentityHandler identity doesn't have ProofTokenType claim");
		}
		else
		{
			result = true;
		}
		return result;
	}

	internal static SPOAuthProofTokenTypes GetProofTokenType(IClaimsIdentity claimsIdentity)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		if (claimsIdentity == null)
		{
			throw new ArgumentNullException("claimsIdentity");
		}
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claimsIdentity.Claims, SPServerToServerProtocolConstants.ProofTokenTypeClaimType);
		SPOAuthProofTokenTypes val = (SPOAuthProofTokenTypes)0;
		if (singleClaim == null)
		{
			ULS.SendTraceTag(23393180u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPIncomingServerToServerProtocolIdentityHandler identity doesn't have ProofTokenType claim");
		}
		else
		{
			int result = 0;
			if (SPKillSwitch.IsActivated(FixMisleadingLogKillSwitch, "10/11/2017", "Fix misleading log message."))
			{
				int.TryParse(singleClaim.Value, out result);
				ULS.SendTraceTag(23393181u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPIncomingServerToServerProtocolIdentityHandler Token type found. {0}", new object[1] { result });
				val = (SPOAuthProofTokenTypes)result;
			}
			else if (!int.TryParse(singleClaim.Value, out result))
			{
				ULS.SendTraceTag(25048593u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPIncomingServerToServerProtocolIdentityHandler Token type not an integer. Value: '{0}'.", new object[1] { singleClaim.Value });
			}
			else
			{
				try
				{
					val = (SPOAuthProofTokenTypes)result;
					ULS.SendTraceTag(25048594u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPIncomingServerToServerProtocolIdentityHandler: Token type found. Value: '{0}'.", new object[1] { val });
				}
				catch (Exception)
				{
					ULS.SendTraceTag(25048595u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPIncomingServerToServerProtocolIdentityHandler: Token type unknwon. Value: '{0}'.", new object[1] { result });
				}
			}
		}
		return val;
	}

	internal static bool IsLoopbackToken(JsonWebSecurityToken token)
	{
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		if (SPApplicationAuthenticationModule.TryReadBooleanValueClaim(token, "isloopback", out var booleanClaimValue))
		{
			return booleanClaimValue;
		}
		return false;
	}

	internal static bool RequiresAuthenticationToken(JsonWebSecurityToken token)
	{
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		if (SPApplicationAuthenticationModule.TryReadBooleanValueClaim(token, SPServerToServerProtocolConstants.RequiresAuthenticationTokenClaimType, out var booleanClaimValue))
		{
			return booleanClaimValue;
		}
		return false;
	}

	internal static bool IsPreAuthWopiToken(JsonWebSecurityToken token)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Invalid comparison between Unknown and I4
		if (token == null)
		{
			ULS.SendTraceTag(16783438u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "token is null.");
			throw new ArgumentNullException("token");
		}
		if (!SPKillSwitch.IsActivated(SPWOPIHost.WopiTokenConsolidationFeature, "04/19/2016", "ConsolidateWopiTokens"))
		{
			WopiTokenType wopiTokenType = SPClaimsUtility.GetWopiTokenType(token);
			ULS.SendTraceTag(18691921u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "IsPreAuthWopiToken: wopitokentype: {0}", new object[1] { ((object)wopiTokenType).ToString() });
			if ((int)wopiTokenType == 2)
			{
				return true;
			}
		}
		bool booleanClaimValue = false;
		SPApplicationAuthenticationModule.TryReadBooleanValueClaim(token, SPServerToServerProtocolConstants.PreAuthTokenClaimType, out booleanClaimValue);
		return booleanClaimValue;
	}

	internal static bool IsAppPlusUserWopiToken(JsonWebSecurityToken token)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Invalid comparison between Unknown and I4
		if (token == null)
		{
			ULS.SendTraceTag(17950019u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "token is null.");
			throw new ArgumentNullException("token");
		}
		if (!SPKillSwitch.IsActivated(SPWOPIHost.WopiTokenConsolidationFeature, "04/19/2016", "ConsolidateWopiTokens"))
		{
			WopiTokenType wopiTokenType = SPClaimsUtility.GetWopiTokenType(token);
			ULS.SendTraceTag(18691922u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "IsAppPlusUserWopiToken: wopitokentype: {0}", new object[1] { ((object)wopiTokenType).ToString() });
			if ((int)wopiTokenType == 1)
			{
				return true;
			}
		}
		bool booleanClaimValue = false;
		SPApplicationAuthenticationModule.TryReadBooleanValueClaim(token, SPServerToServerProtocolConstants.AppPlusUserWopiTokenClaimType, out booleanClaimValue);
		return booleanClaimValue;
	}

	internal static bool IsAppOnlyWopiToken(JsonWebSecurityToken token)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Invalid comparison between Unknown and I4
		if (token == null)
		{
			ULS.SendTraceTag(19171291u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "token is null.");
			throw new ArgumentNullException("token");
		}
		bool result = false;
		if (!SPKillSwitch.IsActivated(SPWOPIHost.WopiAppOnlyTokenFeature, "05/10/2016", "WopiAppOnlyTokenFeature"))
		{
			WopiTokenType wopiTokenType = SPClaimsUtility.GetWopiTokenType(token);
			ULS.SendTraceTag(19171292u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "IsAppOnlyWopiToken: wopitokentype: {0}", new object[1] { ((object)wopiTokenType).ToString() });
			if ((int)wopiTokenType == 3)
			{
				result = true;
			}
		}
		return result;
	}

	private bool IsNativeFlowToken(ClaimsIdentityCollection identity)
	{
		if (identity == null)
		{
			throw new ArgumentNullException("identity");
		}
		if (identity.Count == 0)
		{
			return false;
		}
		if (identity[0].Actor == null)
		{
			return false;
		}
		bool result = false;
		IClaimsIdentity actor = identity[0].Actor;
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(actor.Claims, "appidacr");
		int result2;
		if (singleClaim == null)
		{
			ULS.SendTraceTag(4478168u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "Token has no appidacr claim.");
		}
		else if (!int.TryParse(singleClaim.Value, out result2))
		{
			ULS.SendTraceTag(4478169u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)20, "AppIdAcr claim doesn't contain an int value.");
		}
		else if (result2 != 0)
		{
			ULS.SendTraceTag(4478170u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "AppIdAcr doesn't indicate a native flow app.");
		}
		else
		{
			result = true;
		}
		return result;
	}
}
