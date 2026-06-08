using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Web;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

public static class SPClaimsUtility
{
	public const string SessionAuthenticationHeaderName = "SPSessionAuthentication";

	public const string SessionAuthenticationExpiredHeaderValue = "cookie-expired";

	private const int EnableOldHashedProofTokenFormat = 53011;

	private static Guid FallBackToRootForSiteSubscription = new Guid("BFAFE7A0-98D6-4B31-A7AA-39519935E345");

	private static readonly IDictionary<string, Guid> SpecialSiteSubscriptionIds = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase) { 
	{
		"urn:schemas-microsoft-com:sharepoint:service",
		new Guid("d787b0f3-5b5a-43e5-a51f-64c6f464cf84")
	} };

	private static readonly Guid DeviceStateDefaultKillswitch = new Guid("aa688607-f84c-4564-82a1-a714e53dff0f");

	private static SPFormsAuthenticationProvider GetFormsAuthenticationProvider(Uri context)
	{
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		SPFormsAuthenticationProvider val = null;
		SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(context);
		if (settingsForContext == null)
		{
			ULS.SendTraceTag(2205129u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Could not get SPIisSettings for url '{0}'.", new object[1] { context });
			throw new InvalidOperationException(SPResource.GetString("IISSettingsNotFound", new object[0]));
		}
		if (!settingsForContext.UseClaimsAuthentication)
		{
			ULS.SendTraceTag(2205130u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Not in claims auth for url '{0}'.", new object[1] { context });
			throw new InvalidOperationException(SPResource.GetString("SiteNotConfiguredForClaimsAuthentication", new object[0]));
		}
		if (!settingsForContext.UseFormsClaimsAuthenticationProvider)
		{
			ULS.SendTraceTag(2205131u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Not in claims forms auth for url '{0}'.", new object[1] { context });
			throw new InvalidOperationException(SPResource.GetString("SiteNotConfiguredForClaimsFromAuthentication", new object[0]));
		}
		return settingsForContext.FormsClaimsAuthenticationProvider;
	}

	private static T NewItemFromDefaultConstructor<T>(Type typeToBuild)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18695572u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "typeToBuild", typeToBuild);
		T val = default(T);
		try
		{
			return (T)Activator.CreateInstance(typeToBuild, new object[0]);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18695573u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Failed to create instance of type. TypeToBuild: '{0}'. TypeToReturn: '{1}'. Exception: '{2}'.", new object[3]
			{
				typeToBuild.FullName,
				typeof(T).FullName,
				ex.ToString()
			});
			val = default(T);
		}
		return val;
	}

	private static SPSessionSecurityTokenCookieValue GetCookieValueHandlerForOnPrem()
	{
		SPSessionSecurityTokenCookieValue sPSessionSecurityTokenCookieValue = null;
		SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
		Type type = null;
		if (null == (type = local.CookieValueHandlerType))
		{
			ULS.SendTraceTag(914581u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Failed to load cookie value handler type.");
			throw new InvalidOperationException();
		}
		try
		{
			return (SPSessionSecurityTokenCookieValue)Activator.CreateInstance(type, new object[0]);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(914582u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Failed to create instance of cookie value handler type '{0}'.", new object[1] { type.FullName });
			return null;
		}
	}

	internal static WopiTokenType GetWopiTokenType(JsonWebSecurityToken token)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (token == null)
		{
			ULS.SendTraceTag(18691923u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "Token is null");
			throw new ArgumentNullException("token");
		}
		string claimValueFromToken = SPIncomingTokenContext.GetClaimValueFromToken(token, SPServerToServerProtocolConstants.WopiTokenTypeClaimType);
		if (string.IsNullOrWhiteSpace(claimValueFromToken) || !Enum.TryParse<WopiTokenType>(claimValueFromToken, out WopiTokenType result))
		{
			return (WopiTokenType)0;
		}
		return result;
	}

	public static SPSessionSecurityTokenCookieValue GetCookieValueHandler()
	{
		SPSessionSecurityTokenCookieValue sPSessionSecurityTokenCookieValue = null;
		sPSessionSecurityTokenCookieValue = GetCookieValueHandlerForOnPrem();
		if (sPSessionSecurityTokenCookieValue == null)
		{
			ULS.SendTraceTag(18695578u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "GetCookieValueHandler: Could not get a new instance.");
			throw new InvalidOperationException("Could not get a new cookie value handler instance.");
		}
		return sPSessionSecurityTokenCookieValue;
	}

	public static bool AuthenticateFormsUser(Uri context, string userName, string password)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		if (string.IsNullOrEmpty(userName))
		{
			throw new ArgumentNullException("userName");
		}
		if (string.IsNullOrEmpty(password))
		{
			throw new ArgumentNullException("password");
		}
		if (null == context)
		{
			throw new ArgumentNullException("context");
		}
		SecurityToken token = null;
		SPFormsAuthenticationProvider formsAuthenticationProvider = GetFormsAuthenticationProvider(context);
		SPFormsAuthenticationOption val = (SPFormsAuthenticationOption)0;
		SPSessionTokenWriteType tokenType = SPSessionTokenWriteType.WriteSessionCookie;
		if (!SPSecurityTokenServiceManager.Local.UseSessionCookies)
		{
			val = (SPFormsAuthenticationOption)1;
			tokenType = SPSessionTokenWriteType.WritePersistentCookie;
		}
		try
		{
			token = SPSecurityContext.SecurityTokenForFormsAuthentication(context, formsAuthenticationProvider.MembershipProvider, formsAuthenticationProvider.RoleProvider, userName, password, val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718695015u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Runtime, (ULSTraceLevel)20, ex.Message);
			throw;
		}
		if (token == null)
		{
			return false;
		}
		SPFederationAuthenticationModule fam = SPFederationAuthenticationModule.Current;
		if (fam == null)
		{
			throw new ArgumentException(null, "httpApplication");
		}
		SecurityContext.RunAsProcess((CodeToRunElevated)delegate
		{
			fam.SetPrincipalAndWriteSessionToken(token, tokenType);
		});
		return true;
	}

	public static bool IsCrossTenantCall()
	{
		SPCrossTenantContext withoutCreating = SPThreadContext.GetWithoutCreating<SPCrossTenantContext>();
		if (withoutCreating == null)
		{
			ULS.SendTraceTag(20227221u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Cross Tenant Context is null.");
			return false;
		}
		if (string.IsNullOrEmpty(withoutCreating.Idp))
		{
			ULS.SendTraceTag(20227222u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Idp claim is null on cross tenant context.");
			return false;
		}
		if (string.IsNullOrEmpty(withoutCreating.Tid))
		{
			ULS.SendTraceTag(20227223u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Tid claim is null on cross tenant context.");
			return false;
		}
		string tenantIdFromIdpClaim = SPIncomingServerToServerProtocolIdentityHandler.GetTenantIdFromIdpClaim(withoutCreating.Idp);
		if (string.IsNullOrEmpty(tenantIdFromIdpClaim))
		{
			ULS.SendTraceTag(20316960u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Idp claim does not have any tenant information");
			return false;
		}
		if (tenantIdFromIdpClaim.Equals(withoutCreating.Tid, StringComparison.InvariantCultureIgnoreCase))
		{
			ULS.SendTraceTag(20227224u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Idp claim is equal to Tid claim, it's not a cross tenant call. Idp: '{0}' Tid: '{1}'", new object[2] { withoutCreating.Idp, withoutCreating.Tid });
			return false;
		}
		ULS.SendTraceTag(20227225u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Idp claim is not equal to Tid claim, it is a cross tenant call. Idp: '{0}' Tid: '{1}'", new object[2] { withoutCreating.Idp, withoutCreating.Tid });
		return true;
	}

	internal static bool IsClaimsWindowsAuthenticationOnly(Uri context)
	{
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOnPremOAuthCookieExchange))
		{
			SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(context);
			if (settingsForContext != null && settingsForContext.UseWindowsClaimsAuthenticationProvider && settingsForContext.ClaimsAuthenticationProviders.Count() == 1)
			{
				return true;
			}
			return false;
		}
		return SPUtility.IsClaimsWindowsAuthenticationOnly(context);
	}

	internal static bool IsEnableOldHashedProofTokenFormat()
	{
		if ((SPPersistedObject)null != (SPPersistedObject)(object)SPFarm.Local && SPFarm.Local.ServerDebugFlags != null && SPFarm.Local.ServerDebugFlags.Contains(53011))
		{
			return true;
		}
		return false;
	}

	internal static SecurityTokenHandler GetIdentityProofTokenHandler()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		IEnumerable<SecurityTokenHandler> securityTokenHandlers = SPSecurityTokenServiceConfiguration.GetSecurityTokenHandlers();
		SecurityTokenHandlerCollection val = new SecurityTokenHandlerCollection();
		foreach (SecurityTokenHandler item in securityTokenHandlers)
		{
			val.AddOrReplace(item);
		}
		val.Configuration.AudienceRestriction = new AudienceRestriction(AudienceUriMode.Never);
		val.Configuration.IssuerNameRegistry = SPIssuerNameRegistry.LocalIssuerNameRegistry;
		val.Configuration.IssuerTokenResolver = new SPIssuerTokenResolver();
		foreach (SecurityTokenHandler item2 in (Collection<SecurityTokenHandler>)(object)val)
		{
			item2.Configuration = val.Configuration;
		}
		return ((IEnumerable<SecurityTokenHandler>)val).Where((SecurityTokenHandler h) => h.TokenType == typeof(SPIdentityProofToken)).First();
	}

	internal static void VerifyProofTokenEndPointUrl(SPIncomingTokenContext tokenContext)
	{
		if (tokenContext == null)
		{
			ULS.SendTraceTag(17667021u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPApplicationAuthenticationModule: tokenContext object is null");
			throw new ArgumentNullException("tokenContext");
		}
		SecurityToken securityToken = tokenContext.SecurityToken;
		JsonWebSecurityToken identityToken = (JsonWebSecurityToken)(object)((securityToken is JsonWebSecurityToken) ? securityToken : null);
		VerifyProofTokenEndPointUrl(identityToken);
	}

	internal static void VerifyProofTokenEndPointUrl(JsonWebSecurityToken identityToken)
	{
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		JsonWebTokenClaim singleClaim = GetSingleClaim(identityToken, "endpointurl");
		if (!IsEnableOldHashedProofTokenFormat())
		{
			try
			{
				JsonWebTokenClaim singleClaim2 = GetSingleClaim(identityToken, SPServerToServerProtocolConstants.SiteIdClaimType);
				if (singleClaim2 != null && !string.IsNullOrWhiteSpace(singleClaim2.Value))
				{
					Guid result;
					bool flag = Guid.TryParse(singleClaim2.Value, out result);
					if (!flag)
					{
						string input = SPHttpUtility.Base64UrlDecode(singleClaim2.Value);
						flag = Guid.TryParse(input, out result);
					}
					if (flag && result != Guid.Empty)
					{
						ISPSiteLookupInfo val = null;
						SPSiteSubscriptionIdentifier val2 = null;
						if ((SPServiceContext)null != SPServiceContext.Current)
						{
							val2 = SPServiceContext.Current.SiteSubscriptionId;
						}
						if ((SPSiteSubscriptionIdentifier)null != val2)
						{
							val = (ISPSiteLookupInfo)(object)SPSiteCache.LookupById(result, SPFarm.Local);
						}
						if (val2 != (SPSiteSubscriptionIdentifier)null && val != null && val.SiteSubscriptionId != val2.Id)
						{
							ULS.SendTraceTag(539087327u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "[SPClaimsUtility] Site id does not match current context. Siteid: '{0}', site subscription id: '{1}'.", new object[2] { result, val2 });
							throw new SPOAuthException("invalid_request", (SPOAuthErrorCode)3000001, SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidAccessTokenOnEndPoint", new object[0]), 401);
						}
					}
					else
					{
						ULS.SendTraceTag(539087328u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SecurityTokenHandler, (ULSTraceLevel)10, "[SPClaimsUtility] Failed to parse site id claim in the hashed proof token. Value: '{0}'.", new object[1] { singleClaim2.Value });
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(539087329u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, ex, "[SPClaimsUtility] Failed to validate site id.", new object[0]);
				throw;
			}
		}
		if (singleClaim != null)
		{
			string text = null;
			string text2 = null;
			if (HttpContext.Current != null && HttpContext.Current.Request != null && FileServiceHelper.IsCurrentRequestVroomCall(HttpContext.Current.Request) && FileServiceHelper.TryGetTokenFromVroomSharesId(HttpContext.Current.Request, ref text, ref text2))
			{
				ULS.SendTraceTag(24479492u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "VerifyProofTokenEndPointUrl: Its a vroom shares request. Will verify endpoint url against the shares id.");
			}
			else
			{
				string text3 = "";
				if (null != SPAlternateUrl.ContextUri)
				{
					text3 = SPAlternateUrl.ContextUri.AbsoluteUri;
				}
				if (!IsEnableOldHashedProofTokenFormat() && string.IsNullOrWhiteSpace(text3) && SPClaimsOperationContext.Current != null && null != SPClaimsOperationContext.Current.Uri)
				{
					text3 = SPClaimsOperationContext.Current.Uri.AbsoluteUri;
				}
				string endpointUrl = GetEndpointUrl(text3);
				if (string.IsNullOrEmpty(endpointUrl))
				{
					throw new ArgumentNullException("endPointurl");
				}
				text2 = HttpUtility.UrlDecode(endpointUrl);
				ULS.SendTraceTag(18116638u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "SPApplicationAuthenticationModule: Request URL: '{0}' Endpoint Url: '{1}' Decoded Url: '{2}'.", new object[3] { text3, endpointUrl, text2 });
			}
			Guid guid = new Guid("8ad6367e-5fd9-4423-b43b-8dac85f2f3b5");
			if (!SPKillSwitch.IsActivated(guid, "4/13/2016", "Allow partial URL validation for proof token."))
			{
				JsonWebTokenClaim singleClaim3 = GetSingleClaim(identityToken, "endpointurlLength");
				if (singleClaim3 == null)
				{
					ULS.SendTraceTag(18642846u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPApplicationAuthenticationModule: endpointUrlLengthClaim is null.");
				}
				else
				{
					int num = int.Parse(singleClaim3.Value);
					if (num <= 0)
					{
						ULS.SendTraceTag(18642847u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPApplicationAuthenticationModule: URL Length Claim value is {0}.", new object[1] { num });
					}
					else
					{
						text2 = text2.Substring(0, num);
					}
				}
			}
			string hashValue = SPIdentityProofTokenManager.GetHashValue(text2);
			if (!hashValue.Equals(singleClaim.Value, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(17667022u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPApplicationAuthenticationModule: Request URL '{0}' does not match with issued token url '{1}'.", new object[2] { hashValue, singleClaim.Value });
				throw new SPOAuthException("invalid_request", (SPOAuthErrorCode)3000001, SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidAccessTokenOnEndPoint", new object[0]), 401);
			}
		}
		else
		{
			ULS.SendTraceTag(17667023u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "SPApplicationAuthenticationModule: Endpoint URL claim is null in Identity Token.");
		}
	}

	private static string GetEndpointUrl(string url)
	{
		int num = url.Length + 1;
		int num2 = url.IndexOf("access_token");
		if (num2 != -1)
		{
			num = num2;
		}
		num2 = url.IndexOf("prooftoken");
		if (num2 != -1 && num2 < num)
		{
			num = num2;
		}
		return url.Substring(0, num - 1);
	}

	internal static JsonWebTokenClaim GetSingleClaim(JsonWebSecurityToken token, string claimType)
	{
		JsonWebTokenClaim val = null;
		foreach (JsonWebTokenClaim claim in token.Claims)
		{
			if (claim.ClaimType == claimType)
			{
				if (val != null)
				{
					val = null;
					break;
				}
				val = claim;
			}
		}
		return val;
	}

	internal static bool ValidateDeviceStateForPolicy(SPAuthenticationSessionAttributes sessionAttributes, bool unknownStateDefault = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I8
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if ((long)sessionAttributes == 0 || !((Enum)sessionAttributes).HasFlag((Enum)(object)(SPAuthenticationSessionAttributes)512))
		{
			ULS.SendTraceTag(20805720u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "ValidateDeviceStateForPolicy: True. SessionAttributes: '{0}'.", new object[1] { sessionAttributes });
			return SPKillSwitch.IsActivated(DeviceStateDefaultKillswitch, "9/9/2017", "AuthZen_DefaultDeviceState") || unknownStateDefault;
		}
		if (((Enum)sessionAttributes).HasFlag((Enum)(object)(SPAuthenticationSessionAttributes)32) || ((Enum)sessionAttributes).HasFlag((Enum)(object)(SPAuthenticationSessionAttributes)128))
		{
			ULS.SendTraceTag(20805721u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "ValidateDeviceStateForPolicy: True. SessionAttributes: '{0}'.", new object[1] { sessionAttributes });
			return true;
		}
		ULS.SendTraceTag(20805722u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "ValidateDeviceStateForPolicy: False. SessionAttributes: '{0}'.", new object[1] { sessionAttributes });
		return false;
	}

	internal static bool TryGetCurrentSiteSubscriptionSettings(out SPSiteSubscriptionSettings settings, out Guid siteSubscriptionId)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		settings = null;
		if (!TryGetCurrentSiteSubscriptionId(null, out siteSubscriptionId) || siteSubscriptionId == Guid.Empty)
		{
			ULS.SendTraceTag(19174342u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "TryGetCurrentSiteSubscriptionSettings: Could not get site subscription id.");
		}
		else
		{
			try
			{
				settings = SPSiteSubscriptionSettings.GetSettings(new SPSiteSubscriptionIdentifier(siteSubscriptionId), true);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19174343u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "TryGetCurrentSiteSubscriptionSettings: Failed to load site subscription settings for id: '{0}'. Ex: '{1}'.", new object[2]
				{
					siteSubscriptionId,
					ex.ToString()
				});
			}
		}
		return settings != null;
	}

	public static bool TryGetCurrentSiteSubscriptionId(Uri targetUri, out Guid siteSubscriptionId)
	{
		bool flag = false;
		siteSubscriptionId = Guid.Empty;
		flag = TryGetSiteSubscriptionIdFromSPContext(out siteSubscriptionId) || TryGetSiteSubscriptionIdFromSPClaimsOperationContext(out siteSubscriptionId) || TryGetSiteSubscriptionIdFromSPServiceContext(out siteSubscriptionId);
		if (!flag)
		{
			Uri targetUri2 = targetUri ?? SPAlternateUrl.ContextUri;
			flag = TryGetSiteSubscriptionIdFromContextUri(targetUri2, out siteSubscriptionId);
		}
		return flag;
	}

	private static bool TryGetSiteSubscriptionIdFromSPContext(out Guid siteSubscriptionId)
	{
		bool result = false;
		siteSubscriptionId = Guid.Empty;
		try
		{
			SPContext current;
			if (SPContext.IsCurrentContextInitialized && (current = SPContext.Current) != null && current.Site != null && current.SiteSubscription != null && current.SiteSubscription.Id.Id != Guid.Empty)
			{
				siteSubscriptionId = current.SiteSubscription.Id.Id;
				result = true;
				ULS.SendTraceTag(19207642u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Get site subscription id: Used SPContext to grab the current site subscription id: '{0}'.", new object[1] { siteSubscriptionId });
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19207643u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "Get site subscription id: Exception encountered while trying to get site subscription id from SPContext. Ex: '{0}'", new object[1] { ex.ToString() });
		}
		return result;
	}

	private static bool TryGetSiteSubscriptionIdFromSPClaimsOperationContext(out Guid siteSubscriptionId)
	{
		bool result = false;
		siteSubscriptionId = Guid.Empty;
		try
		{
			SPClaimsOperationContext current = SPClaimsOperationContext.Current;
			if (current != null && current.SourceIncludesSiteSubscriptionInformation && current.SiteSubscriptionId.HasValue && current.SiteSubscriptionId.Value != Guid.Empty)
			{
				siteSubscriptionId = current.SiteSubscriptionId.Value;
				result = true;
				ULS.SendTraceTag(18905283u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Get site subscription id: Used SPClaimsOperationContext to grab the current site subscription id: '{0}'.", new object[1] { siteSubscriptionId });
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18905284u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "Get site subscription id: Exception encountered while trying to get site subscription id from SPClaimsOperationContext. Ex: '{0}'", new object[1] { ex.ToString() });
		}
		return result;
	}

	private static bool TryGetSiteSubscriptionIdFromSPServiceContext(out Guid siteSubscriptionId)
	{
		bool result = false;
		siteSubscriptionId = Guid.Empty;
		try
		{
			SPServiceContext current = SPServiceContext.Current;
			if (current != (SPServiceContext)null && SPSiteSubscriptionIdentifier.op_Implicit(current.SiteSubscriptionId) != Guid.Empty)
			{
				siteSubscriptionId = SPSiteSubscriptionIdentifier.op_Implicit(current.SiteSubscriptionId);
				result = true;
				ULS.SendTraceTag(18905285u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Get site subscription id: Used SPServiceContext to grab the current site subscription id: '{0}'.", new object[1] { siteSubscriptionId });
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18905286u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "Get site subscription id: Exception encountered while trying to get site subscription id from SPServiceContext. Ex: '{0}'", new object[1] { ex.ToString() });
		}
		return result;
	}

	private static bool TryGetSiteSubscriptionIdFromContextUri(Uri targetUri, out Guid siteSubscriptionId)
	{
		siteSubscriptionId = Guid.Empty;
		if (targetUri == null)
		{
			ULS.SendTraceTag(18905287u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)50, "TryGetSiteSubscriptionIdFromContextUri. Uri argument is null, returning false.");
			return false;
		}
		bool flag = false;
		try
		{
			if (TryGetSpecialCaseSiteSubscriptionId(targetUri, out siteSubscriptionId))
			{
				flag = true;
				ULS.SendTraceTag(18905288u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Found the site subscription id in the special list. Uri: '{0}'. Id: '{1}'.", new object[2] { targetUri.OriginalString, siteSubscriptionId });
			}
			else
			{
				ULS.SendTraceTag(18905289u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)20, "Getting current site subscription id using context uri: '{0}'.", new object[1] { targetUri.OriginalString });
				try
				{
					string siteSubscriptionIdFromUri = SPTokenCache.Current.GetSiteSubscriptionIdFromUri(targetUri);
					if (!string.IsNullOrEmpty(siteSubscriptionIdFromUri) && Guid.TryParse(siteSubscriptionIdFromUri, out siteSubscriptionId))
					{
						flag = true;
						ULS.SendTraceTag(18905290u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)100, "Found site subscription id using context uri: '{0}'. Id: '{1}'.", new object[2] { targetUri.OriginalString, siteSubscriptionId });
					}
					else
					{
						siteSubscriptionId = Guid.Empty;
						flag = false;
						ULS.SendTraceTag(18905291u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)20, "Failed getting current site subscription id using context uri: '{0}'.", new object[1] { targetUri.OriginalString });
					}
				}
				catch (Exception ex)
				{
					flag = false;
					ULS.SendTraceTag(18905292u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AudienceValidation, (ULSTraceLevel)10, "Failed to grab current site subscription id using context uri: '{0}'. Exception: '{1}'.", new object[2]
					{
						targetUri.OriginalString,
						ex.ToString()
					});
				}
			}
		}
		catch (Exception ex2)
		{
			flag = false;
			ULS.SendTraceTag(18905293u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "Get site subscription id: Exception encountered while trying to get site subscription id using ContextUri. Ex: '{0}'", new object[1] { ex2.ToString() });
		}
		return flag;
	}

	private static bool TryGetSpecialCaseSiteSubscriptionId(Uri targetUri, out Guid siteSubscriptionId)
	{
		bool result = false;
		siteSubscriptionId = Guid.Empty;
		if (targetUri != null)
		{
			try
			{
				string key = targetUri.ToString();
				if (SpecialSiteSubscriptionIds.ContainsKey(key))
				{
					result = true;
					siteSubscriptionId = SpecialSiteSubscriptionIds[key];
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18905294u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "TryGetSpecialCaseSiteSubscriptionId: Unexpected exception encountered for uri: '{0}'. Ex: '{1}'.", new object[2]
				{
					targetUri.OriginalString,
					ex.ToString()
				});
			}
		}
		return result;
	}
}
