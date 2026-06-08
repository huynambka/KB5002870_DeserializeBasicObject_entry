using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityServices;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

internal static class SPIncomingServerToServerProtocolIdentityHandler
{
	public static void ValidateAndEnsureIdentity(ref ClaimsIdentityCollection result)
	{
		ApplyClaimsMapping(ref result);
		ValidateActor(result);
		EnsureActorToken(ref result);
		ValidateSecureTokenIfAppOnly(result);
		if (!SPKillSwitch.IsActivated(SPServerToServerProtocolConstants.OAuthCrossTenantFeature, "09/07/2016", "OAuth Cross Tenant Call."))
		{
			ValidateCrossTenantToken(result);
		}
		EnsureSharePointApplicationIdentityIfNeeded(ref result);
	}

	private static void ValidateCrossTenantToken(ClaimsIdentityCollection result)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected O, but got Unknown
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (1 != result.Count)
		{
			ULS.SendTraceTag(20227211u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "ValidateCrossTenantToken: No identities in the token");
			return;
		}
		IClaimsIdentity val = result[0];
		if (val == null)
		{
			ULS.SendTraceTag(20227212u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "ValidateCrossTenantToken: Identity in the token is null");
		}
		else if (val.Claims == null)
		{
			ULS.SendTraceTag(20227213u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "ValidateCrossTenantToken: Identity claim is null");
		}
		else if (IsCrossTenantCall(val.Claims))
		{
			ULS.SendTraceTag(20227214u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "ValidateCrossTenantToken: This is cross tenant call. Validate issuer.");
			string issuer = val.Claims[0].Issuer;
			if (string.IsNullOrEmpty(issuer))
			{
				throw new SPException("Cross Tenant Token Issuer is empty.");
			}
			issuer = issuer.Split('@')[0];
			if (string.IsNullOrEmpty(issuer) || !issuer.Equals("00000003-0000-0ff1-ce00-000000000000", StringComparison.InvariantCultureIgnoreCase))
			{
				ULS.SendTraceTag(20227215u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "ValidateCrossTenantToken: Issuer is not SharePoint. Expected: '{0}', Actual: '{1}'", new object[2] { "00000003-0000-0ff1-ce00-000000000000", issuer });
				throw new SPException("Issuer of crosss tenant token is not SharePoint.");
			}
			SPCrossTenantContext val2 = new SPCrossTenantContext();
			Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(val.Claims, "tid");
			if (singleClaim != null)
			{
				val2.Tid = singleClaim.Value;
			}
			else
			{
				ULS.SendTraceTag(20227216u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "ValidateCrossTenantToken: This is cross tenant call. Tid Claim should be present.");
			}
			singleClaim = SPClaimCollectionExtensions.GetSingleClaim(val.Claims, "idp");
			if (singleClaim != null)
			{
				val2.Idp = singleClaim.Value;
			}
			else
			{
				ULS.SendTraceTag(20227217u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "ValidateCrossTenantToken: This is cross tenant call. Idp Claim should be present.");
			}
			singleClaim = SPClaimCollectionExtensions.GetSingleClaim(val.Claims, "appid");
			if (singleClaim != null)
			{
				val2.AppId = singleClaim.Value;
			}
			else
			{
				ULS.SendTraceTag(20227218u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "ValidateCrossTenantToken: This is cross tenant call. AppId Claim should be present.");
			}
			ULS.SendTraceTag(20227219u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "ValidateCrossTenantToken: Set cross tenant call conext on thread context.");
			SPThreadContext.Set<SPCrossTenantContext>(val2);
		}
	}

	private static void ValidateSecureTokenIfAppOnly(ClaimsIdentityCollection result)
	{
		if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.EvoStsAppOnlyTokens, (SPContext)null, (SPWeb)null))
		{
			ULS.SendTraceTag(7448151u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "ValidateSecureTokenIfAppOnly: EvoStsAppOnlyTokens feature is not enabled");
			return;
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (1 != result.Count)
		{
			ULS.SendTraceTag(7448152u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "ValidateSecureTokenIfAppOnly: No identities in the token");
			return;
		}
		IClaimsIdentity val = result[0];
		if (val == null)
		{
			ULS.SendTraceTag(7448153u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "ValidateSecureTokenIfAppOnly: Identity in the token is null");
			return;
		}
		if (!SPApplicationOnlyIdentity.IsApplicationOnlyIdentity(val))
		{
			ULS.SendTraceTag(7448154u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "ValidateSecureTokenIfAppOnly: This is not an app-only token, returning.");
			return;
		}
		Claim appIdAccredationClaim = GetAppIdAccredationClaim(val.Claims);
		if (appIdAccredationClaim != null)
		{
			int result2 = -1;
			if (!int.TryParse(appIdAccredationClaim.Value, out result2) || result2 != 2)
			{
				ULS.SendTraceTag(7448155u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "ValidateSecureTokenIfAppOnly: App only token was not retrieved using certificate, AppIdAcr = '{0}'", new object[1] { result2 });
				throw new SecurityTokenValidationException(SPResource.GetString(CultureInfo.InvariantCulture, "UnsupportedAppOnlyToken", new object[0]));
			}
			Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(val.Claims, "roles");
			if (singleClaim == null)
			{
				ULS.SendTraceTag(7448156u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "ValidateSecureTokenIfAppOnly: App only token does not have roles claim");
				throw new SecurityTokenValidationException(SPResource.GetString(CultureInfo.InvariantCulture, "UnsupportedAppOnlyToken", new object[0]));
			}
		}
	}

	internal static void SetRequestIncomingOAuthIdentityType(SPIncomingTokenContext context, HttpRequest request)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		SPApplicationRequestHelper.SetIncomingOAuthIdentityType(request, context.IdentityType);
	}

	internal static void SetRequestIncomingOAuthTokenType(SPIncomingTokenContext context, HttpRequest request)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18483329u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "SPIncomingTokenContext", context);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(18483330u), ULSCat.msoulscat_WSS_ApplicationAuthentication, "request", request);
		SPApplicationRequestHelper.SetIncomingOAuthTokenType(request, context.TokenType);
	}

	internal static IClaimsIdentity CreateLocalActorIdentity(Uri contextUri, IClaimsIdentity incomingActorIdentity)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		if (null == contextUri)
		{
			throw new ArgumentNullException("contextUri");
		}
		if (incomingActorIdentity == null)
		{
			throw new ArgumentNullException("incomingActorIdentity");
		}
		Claim val = SPIdentityClaimMapperOperations.ResolveApplicationIdentityClaim(contextUri, incomingActorIdentity.Claims);
		if (val == null)
		{
			ULS.SendTraceTag(2450432u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "CreateLocalActorIdentity: Couldn't get actor's identity claim.");
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "GenericOAuthErrorOccured", new object[0]));
		}
		val = SPSecurityTokenServiceManager.CreateSharePointIdentityClaim(val);
		if (val == null)
		{
			ULS.SendTraceTag(2450433u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)10, "CreateLocalActorIdentity: Couldn't create sharepoint identity caim for actor claim:[ClaimType:{0}, ClaimValue:{1}]", new object[2] { val.ClaimType, val.Value });
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentCulture, "GenericOAuthErrorOccured", new object[0]));
		}
		IClaimsIdentity val2 = (IClaimsIdentity)new ClaimsIdentity(((IIdentity)incomingActorIdentity).AuthenticationType);
		val2.Claims.Add(val);
		val2.NameClaimType = val.ClaimType;
		ULS.SendTraceTag(2450434u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "CreateLocalActorIdentity: Created actor identity with name:{0}", new object[1] { ((IIdentity)val2).Name });
		return val2;
	}

	private static void ApplyClaimsMapping(ref ClaimsIdentityCollection collection)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Expected O, but got Unknown
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Expected O, but got Unknown
		if (collection == null)
		{
			throw new ArgumentNullException("collection");
		}
		foreach (ClaimsIdentity item in collection)
		{
			ClaimsIdentity val = item;
			for (IClaimsIdentity val2 = (IClaimsIdentity)(object)val; val2 != null; val2 = val2.Actor)
			{
				Claim val3 = null;
				for (int i = 0; i < val2.Claims.Count; i++)
				{
					Claim val4 = val2.Claims[i];
					if (val4.ClaimType == "nameid" || val4.ClaimType == "puid")
					{
						if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SpoOnPremSidClaim))
						{
							ULS.SendTraceTag(16831490u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "ApplyClaimsMapping: Claim Type {0} Claim Value: {1}.", new object[2] { val4.ClaimType, val4.Value });
							if ((object)val == val2 && ShouldAddLiveDotComSuffice(val2) && (!(val4.ClaimType == "nameid") || !IsSidFormat(val4.Value)))
							{
								val2.Claims[i] = ApplyClaimTransform(val4, SPServerToServerProtocolConstants.InternalNameIdClaimType, (string value) => SPSecurityTokenServiceManager.AddLiveDotComSuffixToNameIdentifier(value));
							}
							else
							{
								val2.Claims[i] = ApplyClaimTransform(val4, SPServerToServerProtocolConstants.InternalNameIdClaimType);
							}
						}
						else if ((object)val == val2 && ShouldAddLiveDotComSuffice(val2))
						{
							val2.Claims[i] = ApplyClaimTransform(val4, SPServerToServerProtocolConstants.InternalNameIdClaimType, (string value) => SPSecurityTokenServiceManager.AddLiveDotComSuffixToNameIdentifier(value));
						}
						else
						{
							val2.Claims[i] = ApplyClaimTransform(val4, SPServerToServerProtocolConstants.InternalNameIdClaimType);
						}
						if (val4.ClaimType == "puid")
						{
							val3 = val4;
						}
					}
					else if (val4.ClaimType == "nii" || val4.ClaimType == "identityprovider")
					{
						val2.Claims[i] = ApplyClaimTransform(val4, SPServerToServerProtocolConstants.InternalNameIdentifierIssuerClaimType);
					}
					else if (val4.ClaimType == "upn")
					{
						val2.Claims[i] = ApplyClaimTransform(val4, SPServerToServerProtocolConstants.InternalUserPrincipalNameClaimType);
					}
					else if (val4.ClaimType == "smtp")
					{
						val2.Claims[i] = ApplyClaimTransform(val4, SPServerToServerProtocolConstants.InternalSMTPClaimType);
					}
					else if (val4.ClaimType == "sip")
					{
						val2.Claims[i] = ApplyClaimTransform(val4, SPServerToServerProtocolConstants.InternalSIPClaimType);
					}
				}
				if (val3 != null && SPClaimCollectionExtensions.GetSingleClaim(val2.Claims, SPServerToServerProtocolConstants.InternalNameIdentifierIssuerClaimType) == null)
				{
					SPAuthenticationPipelineClaimMapping formsMembershipIdentityProviderMapping = GetFormsMembershipIdentityProviderMapping();
					if ((SPPersistedObject)null != (SPPersistedObject)(object)formsMembershipIdentityProviderMapping)
					{
						val2.Claims.Add(new Claim(SPServerToServerProtocolConstants.InternalNameIdentifierIssuerClaimType, formsMembershipIdentityProviderMapping.ExternalClaimValue, SPClaimValueTypes.String, val3.Issuer, val3.OriginalIssuer));
					}
				}
				bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EvoStsToken);
				bool flag2 = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.EvoStsAppOnlyTokens, (SPContext)null, (SPWeb)null);
				if (flag || flag2)
				{
					if (flag)
					{
						ULS.SendTraceTag(7484305u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "ApplyClaimsMapping: Evo STS token feature is enabled.");
					}
					if (flag2)
					{
						ULS.SendTraceTag(7484306u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "ApplyClaimsMapping: Evo AppOnly token feature is enabled.");
					}
					Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(val2.Claims, SPServerToServerProtocolConstants.InternalNameIdClaimType);
					if (singleClaim == null)
					{
						Claim singleClaim2 = SPClaimCollectionExtensions.GetSingleClaim(val2.Claims, "tid");
						Claim val5 = null;
						if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ClientAppIdAsIdentity))
						{
							if (IsClientAppAsIdentityAllowed(val2))
							{
								val5 = SPClaimCollectionExtensions.GetSingleClaim(val2.Claims, "clientappid");
							}
							if (val5 == null)
							{
								ULS.SendTraceTag(17184974u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "ApplyClaimsMapping: ClientAppId claim not found, so try to find appid claim.");
								val5 = SPClaimCollectionExtensions.GetSingleClaim(val2.Claims, "appid");
							}
							else
							{
								ULS.SendTraceTag(17184975u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "ApplyClaimsMapping: ClientAppId claim found, so using it as appid.");
							}
						}
						else
						{
							val5 = SPClaimCollectionExtensions.GetSingleClaim(val2.Claims, "appid");
						}
						if (singleClaim2 != null && val5 != null)
						{
							string text = BuildActorClaim(val5.Value, singleClaim2.Value);
							ULS.SendTraceTag(7484307u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "ApplyClaimsMapping: AppId value '{0}'", new object[1] { text });
							singleClaim = new Claim(SPServerToServerProtocolConstants.InternalNameIdClaimType, text, val5.ValueType, val5.Issuer, val5.OriginalIssuer);
							ULS.SendTraceTag(7484308u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "ApplyClaimsMapping: Adding NameId claim with value '{0}'", new object[1] { singleClaim.Value });
							val2.Claims.Add(singleClaim);
						}
						else
						{
							if (singleClaim2 == null)
							{
								ULS.SendTraceTag(7484309u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "ApplyClaimsMapping: TenantId claim is null.");
							}
							if (val5 == null)
							{
								ULS.SendTraceTag(7484310u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "ApplyClaimsMapping: AppId claim is null.");
							}
						}
					}
					else
					{
						ULS.SendTraceTag(7484311u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "ApplyClaimsMapping: Current Identity already have NameId Claim type: {0}.", new object[1] { singleClaim.Value });
					}
				}
				SPAuthenticationPipelineClaimMappingManager.ApplyClaimsTransformationToInternal(val2.Claims);
			}
		}
	}

	internal static bool IsClientAppAsIdentityAllowed(IClaimsIdentity identity)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (identity == null || identity.Claims == null || identity.Actor == null || identity.Actor.Claims == null)
		{
			return false;
		}
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(identity.Actor.Claims, "appid");
		if (singleClaim == null || string.IsNullOrEmpty(singleClaim.Value))
		{
			return false;
		}
		Claim singleClaim2 = SPClaimCollectionExtensions.GetSingleClaim(identity.Claims, "clientappid");
		Claim singleClaim3 = SPClaimCollectionExtensions.GetSingleClaim(identity.Claims, SPServerToServerProtocolConstants.ClientAppDisplayName);
		if (singleClaim2 == null || string.IsNullOrEmpty(singleClaim2.Value))
		{
			return false;
		}
		if (singleClaim3 == null || string.IsNullOrEmpty(singleClaim3.Value))
		{
			return false;
		}
		if (!SPEvoStsAppsPermManager.IsClientAppAssertionAllowed(singleClaim.Value))
		{
			string text = $"Client App assertion is not allowed for app '{singleClaim2.Value}'";
			throw new SPOAuthException((SPOAuthErrorCode)3000001, text, 401);
		}
		return true;
	}

	private static SPAuthenticationPipelineClaimMapping GetFormsMembershipIdentityProviderMapping()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		SPAuthenticationPipelineClaimMapping result = null;
		SPAuthenticationPipelineClaimMapping[] identityProviderNameMappingRules = SPSecurityTokenServiceManager.Local.AuthenticationPipelineClaimMappingRules.GetIdentityProviderNameMappingRules();
		SPAuthenticationPipelineClaimMapping[] array = identityProviderNameMappingRules;
		foreach (SPAuthenticationPipelineClaimMapping val in array)
		{
			if ((int)SPOriginalIssuers.GetIssuerType(val.InternalClaimValue) == 102)
			{
				result = val;
				break;
			}
		}
		return result;
	}

	private static bool ShouldAddLiveDotComSuffice(IClaimsIdentity currentIdentity)
	{
		if (currentIdentity == null)
		{
			throw new ArgumentNullException("currentIdentity");
		}
		bool flag = !SPApplicationOnlyIdentity.IsApplicationOnlyIdentity(currentIdentity) || currentIdentity.Actor != null || null != GetActorClaim(currentIdentity.Claims);
		bool flag2 = IsAnonymousIdentity(currentIdentity);
		if (flag)
		{
			return !flag2;
		}
		return false;
	}

	private static bool IsSidFormat(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			throw new ArgumentNullException("value");
		}
		string pattern = "^S-\\d-\\d+-(\\d+-){1,14}\\d+$";
		return Regex.IsMatch(value, pattern, RegexOptions.IgnoreCase);
	}

	private static Claim ApplyClaimTransform(Claim claim, string newClaimType, Func<string, string> valueTransform = null)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		if (string.IsNullOrWhiteSpace(newClaimType))
		{
			throw new ArgumentException(null, "newClaimType");
		}
		string text = claim.Value;
		if (valueTransform != null)
		{
			text = valueTransform(text);
		}
		return new Claim(newClaimType, text, claim.ValueType, claim.Issuer, claim.OriginalIssuer);
	}

	private static void ValidateEvoStsAppPerms(ref ClaimsIdentityCollection result)
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (1 != result.Count)
		{
			ULS.SendTraceTag(17180181u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "SPIncomingIdentityHandler: This is not an Evo Sts Token.");
			return;
		}
		IClaimsIdentity val = result[0];
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(val.Claims, "scp");
		Claim singleClaim2 = SPClaimCollectionExtensions.GetSingleClaim(val.Claims, "roles");
		Claim singleClaim3 = SPClaimCollectionExtensions.GetSingleClaim(val.Claims, "appid");
		string text = "";
		if (IsAppAssertedUserV1(val))
		{
			ULS.SendTraceTag(17180182u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "SPIncomingIdentityHandler: Validate scopes for app_asserted_user_v1 token type.");
			if (singleClaim == null || string.IsNullOrEmpty(singleClaim.Value))
			{
				text = "Scope Claim does not exist for App Asserted User V1.";
				ULS.SendTraceTag(17180183u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "SPIncomingIdentityHandler: {0}", new object[1] { text });
				throw new SPOAuthException((SPOAuthErrorCode)3001003, text, 401);
			}
			if (singleClaim2 != null)
			{
				text = "Role Claim is not allowed for App Asserted User V1.";
				ULS.SendTraceTag(17180184u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPIncomingIdentityHandler: {0}", new object[1] { text });
				throw new SPOAuthException((SPOAuthErrorCode)3001004, text, 401);
			}
			if (singleClaim3 == null)
			{
				text = "App Id claim type is null for App Asserted User V1.";
				ULS.SendTraceTag(17180185u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPIncomingIdentityHandler: {0}", new object[1] { text });
				throw new SPOAuthException((SPOAuthErrorCode)3001000, text, 401);
			}
			string[] array = singleClaim.Value.Split(' ');
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				if (!SPEvoStsAppsPermManager.IsAllowedScope(singleClaim3.Value, text2.Trim()))
				{
					text = $"Scope {text2.Trim()} for AppId {singleClaim3.Value} is not allowed.";
					ULS.SendTraceTag(17180186u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPIncomingIdentityHandler: {0}", new object[1] { text });
					throw new SPOAuthException((SPOAuthErrorCode)3001003, text, 401);
				}
			}
		}
		else
		{
			if (!IsServiceAssertedAppV1(val))
			{
				return;
			}
			ULS.SendTraceTag(17180187u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "SPIncomingIdentityHandler: Validate roles for service_asserted_app_v1 token type.");
			if (singleClaim2 == null || string.IsNullOrEmpty(singleClaim2.Value))
			{
				text = "Role Claim does not exist for Service Asserted App V1.";
				ULS.SendTraceTag(17180188u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPIncomingIdentityHandler: {0}", new object[1] { text });
				throw new SPOAuthException((SPOAuthErrorCode)3001004, text, 401);
			}
			if (singleClaim != null)
			{
				text = "Scope Claim is not allowed for Service Asserted App V1.";
				ULS.SendTraceTag(17180189u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPIncomingIdentityHandler: {0}", new object[1] { text });
				throw new SPOAuthException((SPOAuthErrorCode)3001003, text, 401);
			}
			if (singleClaim3 == null)
			{
				text = "App Id claim type is null for Service Asserted App V1.";
				ULS.SendTraceTag(17180190u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPIncomingIdentityHandler: {0}", new object[1] { text });
				throw new SPOAuthException((SPOAuthErrorCode)3001000, text, 401);
			}
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			string[] array3 = javaScriptSerializer.Deserialize<string[]>(singleClaim2.Value);
			string[] array4 = array3;
			foreach (string text3 in array4)
			{
				if (!SPEvoStsAppsPermManager.IsAllowedRole(singleClaim3.Value, text3.Trim()))
				{
					text = $"Role {text3.Trim()} for AppId {singleClaim3.Value} is not allowed.";
					ULS.SendTraceTag(17180191u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPIncomingIdentityHandler: ");
					throw new SPOAuthException((SPOAuthErrorCode)3001004, text, 401);
				}
			}
		}
	}

	private static void EnsureSharePointApplicationIdentityIfNeeded(ref ClaimsIdentityCollection result)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (1 != result.Count)
		{
			ULS.SendTraceTag(1381248u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPIncomingIdentityHandler: No identities in the token, won't create sharepoint applciation identity.");
			return;
		}
		IClaimsIdentity val = result[0];
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ServiceAssertedAppV1) && IsServiceAssertedAppV1(val))
		{
			ULS.SendTraceTag(9302352u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "SPIncomingIdentityHandler: ServiceAssertedAppV1 Token type, so making Actor as Identity.");
			val = result[0].Actor;
		}
		if (!SPApplicationOnlyIdentity.IsApplicationOnlyIdentity(val))
		{
			ULS.SendTraceTag(1381249u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPIncomingIdentityHandler: This is not an app-only token, returning.");
			return;
		}
		IClaimsIdentity val2 = null;
		val2 = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenAppOnlyClientAppIdAsIdentity)) ? SPApplicationOnlyIdentity.Create(val) : SPApplicationOnlyIdentity.Create(val, result[0].Claims));
		if (val2 == null)
		{
			ULS.SendTraceTag(1381250u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPIncomingIdentityHandler: Couldn't create an application identity, please see logs above.");
			return;
		}
		result = new ClaimsIdentityCollection((IEnumerable<IClaimsIdentity>)(object)new IClaimsIdentity[1] { val2 });
		ULS.SendTraceTag(1381251u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPIncomingIdentityHandler: Successfully created an application identity and set it main identity with actor:{0}.", new object[1] { ((IIdentity)val).Name });
	}

	private static void EnsureActorToken(ref ClaimsIdentityCollection token)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		if (token.Count == 0)
		{
			ULS.SendTraceTag(1381252u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPIncomingIdentityHandler: No identities in the token, no actor validation required.");
			return;
		}
		IClaimsIdentity actor = token[0].Actor;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ServiceAssertedAppV1))
		{
			if (actor != null && !IsServiceAssertedAppV1(token[0]))
			{
				return;
			}
		}
		else if (actor != null)
		{
			return;
		}
		Claim actorClaim = GetActorClaim(token[0].Claims);
		if (actorClaim == null)
		{
			ULS.SendTraceTag(1381253u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPIncomingIdentityHandler: No actor claim in the token, no actor generation required.");
			return;
		}
		IClaimsIdentity val = SPApplicationOnlyIdentity.CreateIdentity(actorClaim, ((IIdentity)token[0]).AuthenticationType);
		if (val != null)
		{
			Claim appIdAccredationClaim = GetAppIdAccredationClaim(token[0].Claims);
			if (appIdAccredationClaim != null)
			{
				val.Claims.Add(new Claim(appIdAccredationClaim.ClaimType, appIdAccredationClaim.Value, SPClaimValueTypes.String, actorClaim.Issuer, actorClaim.OriginalIssuer));
			}
			token[0].Actor = val;
		}
	}

	private static Claim GetAppIdAccredationClaim(ClaimCollection claimCollection)
	{
		if (claimCollection == null)
		{
			throw new ArgumentNullException("claimCollection");
		}
		return SPClaimCollectionExtensions.GetSingleClaim(claimCollection, "appidacr");
	}

	private static Claim GetActorClaim(ClaimCollection claims)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		Claim val = SPClaimCollectionExtensions.GetSingleClaim(claims, SPClaimTypes.Actor);
		if (val == null)
		{
			val = SPClaimCollectionExtensions.GetSingleClaim(claims, "actor");
		}
		if (val == null)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.EvoStsAppOnlyTokens, (SPContext)null, (SPWeb)null))
			{
				flag = IsEvoStsAppOnlyIdentity(claims);
			}
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ServiceAssertedAppV1))
			{
				flag2 = IsServiceAssertedAppV1(claims);
			}
			if (!SPKillSwitch.IsActivated(SPWOPIHost.WopiAppOnlyTokenFeature, "05/31/2016", "WopiAppOnlyTokenFeature"))
			{
				flag3 = IsWopiAppOnlyIdentity(claims);
			}
			bool flag4 = false;
			if (!SPKillSwitch.IsActivated(SPServerToServerProtocolConstants.OAuthCrossTenantFeature, "09/07/2016", "OAuth Cross Tenant Call."))
			{
				flag4 = IsCrossTenantCall(claims);
				ULS.SendTraceTag(20227220u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "GetActorClaim: Cross Tenant Call: '{0}'.", new object[1] { flag4 });
			}
			if (!flag && !flag2 && !flag3 && !flag4)
			{
				val = SPClaimCollectionExtensions.GetSingleClaim(claims, "appid");
				Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claims, "tid");
				if (singleClaim != null && val != null)
				{
					string text = BuildActorClaim(val.Value, singleClaim.Value);
					val = new Claim(val.ClaimType, text, val.ValueType, val.Issuer, val.OriginalIssuer);
				}
				else
				{
					ULS.SendTraceTag(4478167u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "SPIncomingIdentityHandler: No TenantId claim. Is this ADFS Blue?");
				}
			}
			else
			{
				ULS.SendTraceTag(7448158u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "SPIncomingIdentityHandler: An evoSts app-only identity, so not building an actor claim to denote app-only.");
			}
		}
		return val;
	}

	private static bool IsEvoStsAppOnlyIdentity(ClaimCollection claims)
	{
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claims, "ver");
		bool flag = singleClaim == null || string.IsNullOrEmpty(singleClaim.Value);
		if (flag || !singleClaim.Value.Equals("1.0", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(7697954u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "IsEvoStsAppOnlyIdentity: Returning false because the version is '{0}', we were expecting the evoSts version '{1}'", new object[2]
			{
				flag ? "null" : singleClaim.Value,
				"1.0"
			});
			return false;
		}
		Claim singleClaim2 = SPClaimCollectionExtensions.GetSingleClaim(claims, "scp");
		if (singleClaim2 != null)
		{
			ULS.SendTraceTag(7697955u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "IsEvoStsAppOnlyIdentity: Returning false because {0} claim is present", new object[1] { "scp" });
			return false;
		}
		Claim singleClaim3 = SPClaimCollectionExtensions.GetSingleClaim(claims, "roles");
		if (singleClaim3 == null)
		{
			ULS.SendTraceTag(7697984u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "IsEvoStsAppOnlyIdentity: Returning false because {0} claim is not present", new object[1] { "roles" });
			return false;
		}
		ULS.SendTraceTag(7697985u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "IsEvoStsAppOnlyIdentity: Returning true");
		return true;
	}

	private static bool IsWopiAppOnlyIdentity(ClaimCollection claims)
	{
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claims, SPServerToServerProtocolConstants.WopiTokenTypeClaimType);
		if (singleClaim == null || string.IsNullOrEmpty(singleClaim.Value))
		{
			return false;
		}
		return string.Compare(singleClaim.Value, ((object)(WopiTokenType)3).ToString(), StringComparison.InvariantCultureIgnoreCase) == 0;
	}

	private static string BuildActorClaim(string appIdValue, string tenantIdValue)
	{
		if (string.IsNullOrWhiteSpace(appIdValue))
		{
			throw new ArgumentNullException("appIdValue");
		}
		if (string.IsNullOrWhiteSpace(tenantIdValue))
		{
			throw new ArgumentNullException("tenantIdValue");
		}
		return appIdValue + SPServerToServerProtocolConstants.ActorClaimAppIdSeparator + tenantIdValue;
	}

	private static void ValidateActor(ClaimsIdentityCollection token)
	{
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		if (token.Count == 0)
		{
			ULS.SendTraceTag(1381255u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPIncomingIdentityHandler: No identities in the token, no actor validation required.");
			return;
		}
		IClaimsIdentity actor = token[0].Actor;
		if (actor == null)
		{
			ULS.SendTraceTag(1381256u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPIncomingIdentityHandler: No actor present in the token, no actor validation required.");
			return;
		}
		string issuerName = token[0].GetIssuerName();
		if (string.IsNullOrWhiteSpace(issuerName))
		{
			ULS.SendTraceTag(1381257u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPIncomingIdentityHandler: Token claims have multiple issuers.");
			throw new SecurityTokenValidationException(SPResource.GetString(CultureInfo.InvariantCulture, "MultipleIssuersForSameToken", new object[0]));
		}
		SPIdentityClaimSet val = SPIdentityClaimSet.CreateFromClaimsIdentity(actor);
		string text = null;
		if (val.NameId != null)
		{
			text = val.NameId.Value;
		}
		else if (val.Upn != null)
		{
			text = val.Upn.Value;
		}
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(1381259u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPIncomingIdentityHandler: Actor doesn't have a name identifier.");
			throw new SecurityTokenValidationException(SPResource.GetString(CultureInfo.InvariantCulture, "ActorDoesNotHaveNameIdentifier", new object[0]));
		}
		if (!(issuerName != text))
		{
			return;
		}
		ULS.SendTraceTag(1381260u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)100, "SPIncomingIdentityHandler: Issuer identity:{0} doesn't not match actor:{1}.", new object[2] { issuerName, text });
		throw new SecurityTokenValidationException(SPResource.GetString(CultureInfo.InvariantCulture, "IssuerIdentityDoesNotMatchActor", new object[0]));
	}

	private static bool IsCrossTenantCall(ClaimCollection claims)
	{
		if (claims == null)
		{
			return false;
		}
		if (!IsSPIssuedToken(claims))
		{
			ULS.SendTraceTag(20718875u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Token is not issued by SP. Skipping cross-tenant check.");
			return false;
		}
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claims, "idp");
		if (singleClaim == null || string.IsNullOrEmpty(singleClaim.Value))
		{
			return false;
		}
		Claim singleClaim2 = SPClaimCollectionExtensions.GetSingleClaim(claims, "tid");
		if (singleClaim2 == null || string.IsNullOrEmpty(singleClaim2.Value))
		{
			return false;
		}
		string tenantIdFromIdpClaim = GetTenantIdFromIdpClaim(singleClaim.Value);
		if (string.IsNullOrEmpty(tenantIdFromIdpClaim))
		{
			return false;
		}
		if (tenantIdFromIdpClaim.Equals(singleClaim2.Value, StringComparison.InvariantCultureIgnoreCase))
		{
			return false;
		}
		return true;
	}

	internal static string GetTenantIdFromIdpClaim(string idp)
	{
		string[] array = idp.Split('/');
		string text = string.Empty;
		if (array == null)
		{
			text = string.Empty;
		}
		else if (array.Length >= 4)
		{
			text = array[3];
			Guid result = Guid.Empty;
			if (!Guid.TryParse(text, out result))
			{
				text = string.Empty;
			}
		}
		return text;
	}

	private static bool IsServiceAssertedAppV1(ClaimCollection claims)
	{
		if (claims == null)
		{
			return false;
		}
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claims, "ver");
		if (singleClaim == null)
		{
			return false;
		}
		return singleClaim.Value.Equals("service_asserted_app_v1", StringComparison.OrdinalIgnoreCase);
	}

	internal static bool IsServiceAssertedAppV1(IClaimsIdentity claimsIdentity)
	{
		if (claimsIdentity == null)
		{
			throw new ArgumentNullException("claimsIdentity");
		}
		return IsServiceAssertedAppV1(claimsIdentity.Claims);
	}

	private static bool IsAppAssertedUserV1(ClaimCollection claims)
	{
		if (claims == null)
		{
			return false;
		}
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claims, "ver");
		if (singleClaim == null)
		{
			return false;
		}
		return singleClaim.Value.Equals("app_asserted_user_v1", StringComparison.OrdinalIgnoreCase);
	}

	private static bool IsAppAssertedUserV1(IClaimsIdentity claimsIdentity)
	{
		if (claimsIdentity == null)
		{
			throw new ArgumentNullException("claimsIdentity");
		}
		return IsAppAssertedUserV1(claimsIdentity.Claims);
	}

	internal static bool IsAnonymousIdentity(IClaimsIdentity claimsIdentity)
	{
		if (claimsIdentity == null)
		{
			throw new ArgumentNullException("claimsIdentity");
		}
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claimsIdentity.Claims, SPServerToServerProtocolConstants.InternalNameIdClaimType);
		if (singleClaim == null)
		{
			return false;
		}
		return singleClaim.Value.Equals("@", StringComparison.OrdinalIgnoreCase);
	}

	internal static bool HasUserImpersonationScope(IClaimsIdentity claimsIdentity)
	{
		if (claimsIdentity == null)
		{
			throw new ArgumentNullException("claimsIdentity");
		}
		Claim singleClaim = SPClaimCollectionExtensions.GetSingleClaim(claimsIdentity.Claims, "scp");
		bool result = false;
		if (singleClaim == null)
		{
			ULS.SendTraceTag(6148442u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "SPIncomingServerToServerProtocolIdentityHandler identity doesn't have scope claim");
		}
		else
		{
			result = singleClaim.Value.Equals("user_impersonation", StringComparison.OrdinalIgnoreCase);
		}
		return result;
	}

	private static bool IsSPIssuedToken(ClaimCollection claimCollection)
	{
		bool result = false;
		string text = null;
		if (claimCollection == null)
		{
			ULS.SendTraceTag(20718876u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Claims collection is null");
		}
		else if (claimCollection.Count == 0)
		{
			ULS.SendTraceTag(20718877u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Claims collection is empty.");
		}
		else if (string.IsNullOrWhiteSpace(text = claimCollection[0].Issuer))
		{
			ULS.SendTraceTag(20718878u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)50, "Issuer is empty.");
		}
		else
		{
			string[] array = text.Split('@');
			string text2 = null;
			if (array.Length <= 0)
			{
				ULS.SendTraceTag(20718879u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "Issuer is empty.");
			}
			else if (string.IsNullOrEmpty(text2 = array[0]))
			{
				ULS.SendTraceTag(20718880u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "Issuer id is empty.");
			}
			else if (!text2.Equals("00000003-0000-0ff1-ce00-000000000000", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(20718881u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ApplicationAuthentication, (ULSTraceLevel)100, "Issuer id does not match SP id. Issuer id: '{0}'.", new object[1] { text2 });
			}
			else
			{
				result = true;
			}
		}
		return result;
	}
}
