using System;
using System.Globalization;
using System.Security.Principal;
using System.Threading;
using System.Web;
using System.Web.Security;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Claims;

public static class SPClaimUserKeyUtility
{
	private static bool? s_IsOnlineDeployment;

	private static object s_IsOnlineDeploymentLock = new object();

	private static bool? s_AllowNonUserKeyScenarios;

	private static object s_AllowNonUserKeyScenariosLock = new object();

	private static bool IsOnlineDeployment
	{
		get
		{
			bool result = false;
			if (!s_IsOnlineDeployment.HasValue)
			{
				lock (s_IsOnlineDeploymentLock)
				{
					if (s_IsOnlineDeployment.HasValue)
					{
						result = s_IsOnlineDeployment.Value;
					}
					else
					{
						try
						{
							s_IsOnlineDeployment = string.Equals(SPSecurityTokenServiceManager.LocalOrThrow.NameIdentifier, "00000003-0000-0ff1-ce00-000000000000@90140122-8516-11e1-8eff-49304924019b", StringComparison.OrdinalIgnoreCase);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(6423456u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Exception getting the settings for the security token service manager. Exception: '{0}'.", ex);
							s_IsOnlineDeployment = false;
						}
						result = s_IsOnlineDeployment.Value;
					}
				}
			}
			else
			{
				result = s_IsOnlineDeployment.Value;
			}
			return result;
		}
	}

	private static bool AllowNonUserKeyScenarios
	{
		get
		{
			bool result = false;
			if (!s_AllowNonUserKeyScenarios.HasValue)
			{
				lock (s_AllowNonUserKeyScenariosLock)
				{
					if (s_AllowNonUserKeyScenarios.HasValue)
					{
						result = s_AllowNonUserKeyScenarios.Value;
					}
					else
					{
						try
						{
							SPFarm local = SPFarm.Local;
							if (null == local)
							{
								ULS.SendTraceTag(6423457u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The farm is null so setting AllowNonUserKeyScenarios to true.");
								s_AllowNonUserKeyScenarios = true;
							}
							else if (local.InitializationSettings == null)
							{
								ULS.SendTraceTag(6423458u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The farm InitializationSettings is null so setting AllowNonUserKeyScenarios to true.");
								s_AllowNonUserKeyScenarios = true;
							}
							else if (!SPGlobal.IsSPO)
							{
								s_AllowNonUserKeyScenarios = true;
							}
							else if (!local.InitializationSettings.ContainsKey("WebServiceMembershipUserKeyType"))
							{
								ULS.SendTraceTag(6423459u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The farm InitializationSettings does not contain configuration key for FBA user key setting so setting AllowNonUserKeyScenarios to false.");
								s_AllowNonUserKeyScenarios = false;
							}
							else if (SPMembershipUserKeyType.ProviderUserKey == local.InitializationSettings.GetValueOrDefault("WebServiceMembershipUserKeyType", SPMembershipUserKeyType.ProviderUserKey))
							{
								ULS.SendTraceTag(6423488u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Medium, "The farm InitializationSettings for the FBA user key setting is set to use provider user keys so setting AllowNonUserKeyScenarios to false.");
								s_AllowNonUserKeyScenarios = false;
							}
							else
							{
								ULS.SendTraceTag(6423489u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The farm InitializationSettings for the FBA user key setting is NOT set to use provider user keys so setting AllowNonUserKeyScenarios to false.");
								s_AllowNonUserKeyScenarios = false;
							}
						}
						catch (Exception ex)
						{
							if (!IsOnlineDeployment)
							{
								ULS.SendTraceTag(6423490u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Exception getting the settings for the FBA user key setting so setting AllowNonUserKeyScenarios to false. Exception: '{0}'.", ex);
								s_AllowNonUserKeyScenarios = false;
							}
							else
							{
								ULS.SendTraceTag(6423491u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Exception getting the settings for the FBA user key setting so setting AllowNonUserKeyScenarios to true. Exception: '{0}'.", ex);
								s_AllowNonUserKeyScenarios = true;
							}
						}
						result = s_AllowNonUserKeyScenarios.Value;
					}
				}
			}
			else
			{
				result = s_AllowNonUserKeyScenarios.Value;
			}
			return result;
		}
	}

	public static bool IsUserKeyString(string value)
	{
		if (value == null)
		{
			ULS.SendTraceTag(6366727u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is null.");
			throw new ArgumentNullException("value");
		}
		if (string.IsNullOrEmpty(value))
		{
			ULS.SendTraceTag(6366728u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is empty.");
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "value");
		}
		bool? flag = null;
		SPClaim sPClaim = null;
		try
		{
			sPClaim = SPClaimEncodingManager.DecodeClaim(value);
		}
		catch
		{
			sPClaim = null;
		}
		return ((flag.HasValue || sPClaim == null) ? new bool?(false) : new bool?(IsUserKeyClaim(sPClaim))).Value;
	}

	public static bool IsUserKeyClaim(SPClaim claim)
	{
		if (claim == null)
		{
			ULS.SendTraceTag(6366478u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claim is null.");
			throw new ArgumentNullException("claim");
		}
		return IsUserKeyClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
	}

	public static bool IsUserKeyClaim(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
	{
		if (claimType == null)
		{
			ULS.SendTraceTag(6366479u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claimType is null.");
			throw new ArgumentNullException("claimType");
		}
		if (claimValue == null)
		{
			ULS.SendTraceTag(6366480u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claimValue is null.");
			throw new ArgumentNullException("claimValue");
		}
		if (claimValueType == null)
		{
			ULS.SendTraceTag(6366481u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claimValueType is null.");
			throw new ArgumentNullException("claimValueType");
		}
		if (claimOriginalIssuer == null)
		{
			ULS.SendTraceTag(6366482u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claimOriginalIssuer is null.");
			throw new ArgumentNullException("claimOriginalIssuer");
		}
		bool flag = false;
		SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(claimOriginalIssuer);
		if (SPOriginalIssuerType.Windows == issuerType)
		{
			flag = SPClaimTypes.Equals(SPClaimTypes.PrimarySid, claimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, claimValueType);
		}
		else if (SPOriginalIssuerType.Forms == issuerType)
		{
			if (!SPGlobal.GetIsSPO(defaultValue: true) && SPMembershipUserKeyType.ProviderUserKey != GetFormsUserKeyConfigurationType())
			{
				flag = SPClaimTypes.Equals(SPClaimTypes.UserLogonName, claimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, claimValueType);
				ULS.SendTraceTag(8778441u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "ContentService is set not to use ProviderUserkey so using UserLogonName instead: result: '{0}'.", flag);
			}
			else
			{
				flag = SPClaimTypes.Equals(SPClaimTypes.ProviderUserKey, claimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, claimValueType);
				ULS.SendTraceTag(8778442u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "ContentService is set to use ProviderUserkey: result: '{0}'.", flag);
			}
		}
		else if (SPOriginalIssuerType.TrustedProvider == issuerType)
		{
			string text = null;
			SPTrustedLoginProvider sPTrustedLoginProvider = null;
			string text2 = null;
			if (SPApplicationOnlyIdentity.IsSharePointApplicationNameClaim(claimType, claimValue, claimValueType, claimOriginalIssuer))
			{
				flag = true;
			}
			else
			{
				if ((text = SPOriginalIssuers.GetIssuerIdentifier(claimOriginalIssuer)) == null || string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(6366483u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Missing the trusted provider name for user. ClaimOriginalIssuer: '{0}'.", claimOriginalIssuer);
					throw new InvalidOperationException();
				}
				if (null == (sPTrustedLoginProvider = SPClaimProviderManager.GetValidTrustedLoginProvider(text)))
				{
					throw new InvalidOperationException();
				}
				if (!sPTrustedLoginProvider.ClaimProvider.SupportsUserKey)
				{
					flag = SPClaimTypes.Equals(sPTrustedLoginProvider.IdentityClaimTypeInformation.MappedClaimType, claimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, claimValueType);
				}
				else
				{
					if ((text2 = sPTrustedLoginProvider.ClaimProvider.GetClaimTypeForUserKey()) == null || string.IsNullOrEmpty(text2))
					{
						ULS.SendTraceTag(6366484u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Claim provider is not reporting a claim type of user keys. Claim Provider: '{0}'", sPTrustedLoginProvider.ClaimProvider.Name);
						throw new InvalidOperationException();
					}
					flag = SPClaimTypes.Equals(text2, claimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, claimValueType);
				}
			}
		}
		else
		{
			ULS.SendTraceTag(6366485u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Unknown claim original issuer type. ClaimOriginalIssuer: '{0}', IssuerType: '{1}'.", claimOriginalIssuer, issuerType);
			flag = false;
		}
		return flag;
	}

	private static SPClaimsOperationContextScope CreateClaimOperationContextScopeOrDefault()
	{
		SPClaimsOperationContextScope result = null;
		try
		{
			SPSite sPSite = null;
			if (SPClaimsOperationContext.Current != null)
			{
				ULS.SendTraceTag(6169301u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Medium, "Not creating SPClaimsOperationContext since there is one on the thread already. Uri: '{0}'", SPClaimsOperationContext.Current.Uri);
			}
			else if (!SPContext.IsCurrentContextInitialized || SPContext.Current == null || (sPSite = SPContext.Current.Site) == null)
			{
				ULS.SendTraceTag(6169302u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Medium, "Not creating SPClaimsOperationContext since SPContext.Current.Site is null");
			}
			else
			{
				ULS.SendTraceTag(6169303u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Medium, "Creating SPClaimsOperationContext using Site '{0}' since SPContext.Current.Site is not null", sPSite.PrimaryUri);
				result = new SPClaimsOperationContextScope(SPClaimsOperationContext.Create(sPSite));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6169304u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Couldn't create claims operation from claims identity. Exception: {0}", ex);
		}
		return result;
	}

	private static SPClaim GetUserKeyClaimForWindows(IClaimsIdentity claimsIdentity, SPClaim userIdentityClaim)
	{
		if (userIdentityClaim == null)
		{
			ULS.SendTraceTag(6169305u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Incoming claim is null.");
			throw new ArgumentNullException("userIdentityClaim");
		}
		SPClaim sPClaim = null;
		Claim val = null;
		if (claimsIdentity != null && (val = claimsIdentity.Claims.GetSingleClaim(SPClaimTypes.PrimarySid)) != null && !string.IsNullOrEmpty(val.Value))
		{
			sPClaim = new SPClaim(SPClaimTypes.PrimarySid, val.Value, SPClaimValueTypes.String, userIdentityClaim.OriginalIssuer);
			ULS.SendTraceTag(6169306u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got SID for windows user from claims identity. User: '{0}'.", userIdentityClaim.Value);
		}
		else if (!SPClaimTypes.Equals(SPClaimTypes.UserLogonName, userIdentityClaim.ClaimType))
		{
			sPClaim = null;
			ULS.SendTraceTag(6169307u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "User identity claim is not logon name for windows user. User Claim: [{0}].", userIdentityClaim.ToString(full: true));
		}
		else
		{
			try
			{
				ULS.SendTraceTag(6169308u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Getting SID for windows user from AD. User: '{0}'.", userIdentityClaim.Value);
				string value = new NTAccount(userIdentityClaim.Value).Translate(typeof(SecurityIdentifier)).Value;
				sPClaim = new SPClaim(SPClaimTypes.PrimarySid, value, SPClaimValueTypes.String, userIdentityClaim.OriginalIssuer);
				ULS.SendTraceTag(6169309u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got SID from AD for windows user so built user key.. User: '{0}'.", userIdentityClaim.Value);
			}
			catch (IdentityNotMappedException ex)
			{
				ULS.SendTraceTag(6169310u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "IdentityNotMappedException getting SID from AD for windows user. User: '{0}', Exception: '{1}'.", userIdentityClaim.Value, ex);
				throw new SPException(SPResource.GetString("PolicyUserNotFound"), ex);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(6169311u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Exception getting SID from AD for windows user. User: '{0}', Exception: '{1}'.", userIdentityClaim.Value, ex2);
				throw;
			}
		}
		if (sPClaim != null)
		{
			ULS.SendTraceTag(6169312u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Found user key value for windows user. User: '{0}', Value: '{1}'.", userIdentityClaim.Value, sPClaim.Value);
			return sPClaim;
		}
		ULS.SendTraceTag(6169313u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Could not get user key for windows user so throwing exeption. User Claim: [{0}].", userIdentityClaim.ToString(full: true));
		throw new InvalidOperationException();
	}

	private static SPMembershipUserKeyType GetFormsUserKeyConfigurationType()
	{
		SPMembershipUserKeyType sPMembershipUserKeyType = SPWebService.ContentService.MembershipUserKeyType;
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseEnhancedUserKeyConfigurationPipeline))
		{
			ULS.SendTraceTag(23365846u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Old flighted code call that should not happen.");
		}
		else if (SPMembershipUserKeyType.ProviderUserKey == sPMembershipUserKeyType)
		{
			ULS.SendTraceTag(6423492u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "ContentService is set to use user key.");
		}
		else if (!AllowNonUserKeyScenarios)
		{
			ULS.SendTraceTag(6423493u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "ContentService is set to use user name but AllowNonUserKeyScenarios is false so using user keys.");
			sPMembershipUserKeyType = SPMembershipUserKeyType.ProviderUserKey;
		}
		else
		{
			ULS.SendTraceTag(6423494u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "ContentService is set to use user name.");
		}
		return sPMembershipUserKeyType;
	}

	private static SPClaim GetUserKeyClaimForForms(IClaimsIdentity claimsIdentity, SPClaim userIdentityClaim)
	{
		if (userIdentityClaim == null)
		{
			ULS.SendTraceTag(6169314u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Incoming claim is null.");
			throw new ArgumentNullException("userIdentityClaim");
		}
		SPClaim sPClaim = null;
		Claim val = null;
		string text = null;
		MembershipProvider membershipProvider = null;
		if (SPMembershipUserKeyType.ProviderUserKey != GetFormsUserKeyConfigurationType())
		{
			sPClaim = userIdentityClaim;
			ULS.SendTraceTag(6169315u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Medium, "ContentService is set to not use user key. User: '{0}'.", userIdentityClaim.Value);
		}
		else if (claimsIdentity != null && (val = claimsIdentity.Claims.GetSingleClaim(SPClaimTypes.ProviderUserKey, userIdentityClaim.OriginalIssuer)) != null)
		{
			ULS.SendTraceTag(6169344u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Getting user key for forms user from claims identity. User: '{0}'.", userIdentityClaim.Value);
			sPClaim = val.CreateSPClaim();
			ULS.SendTraceTag(6169345u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got user key for forms user from claims identity. User: '{0}'.", userIdentityClaim.Value);
		}
		else if ((text = SPOriginalIssuers.GetIssuerIdentifier(userIdentityClaim.OriginalIssuer)) == null || string.IsNullOrEmpty(text))
		{
			sPClaim = null;
			ULS.SendTraceTag(6169346u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Could not get membership provider name for forms user key lookup. User Claim: [{0}].", userIdentityClaim.ToString(full: true));
		}
		else if ((membershipProvider = SPMembership.GetMembershipProvider(text)) == null)
		{
			sPClaim = null;
			SPUserUtility.ReportMissingProvider(text, isRole: false);
			ULS.SendTraceTag(6296224u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Could not get membership provider using SPMembership for forms user key lookup. User: '{0}', MembershipProviderName: '{1}'.", userIdentityClaim.Value, text);
		}
		else
		{
			using (CreateClaimOperationContextScopeOrDefault())
			{
				MembershipUser user = membershipProvider.GetUser(userIdentityClaim.Value, userIsOnline: false);
				if (user == null)
				{
					sPClaim = null;
					ULS.SendTraceTag(6169348u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Could not get forms user from membership provider for user key lookup. User: '{0}', MembershipProviderName: '{1}'.", userIdentityClaim.Value, text);
				}
				else if (user.ProviderUserKey == null)
				{
					sPClaim = null;
					ULS.SendTraceTag(6169349u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Forms user has null ProviderUserKey property so could not get user key. User: '{0}', MembershipProviderName: '{1}'.", userIdentityClaim.Value, text);
				}
				else
				{
					try
					{
						sPClaim = new SPClaim(SPClaimTypes.ProviderUserKey, user.ProviderUserKey.ToString(), SPClaimValueTypes.String, userIdentityClaim.OriginalIssuer);
						ULS.SendTraceTag(6169350u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got user key from membership provider forms user. User: '{0}', MembershipProviderName: '{1}'.", userIdentityClaim.Value, text);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(6169351u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Exception getting user key from forms user's ProviderUserKey property. User: '{0}', MembershipProviderName: '{1}', Exception: '{2}'.", userIdentityClaim.Value, text, ex);
						throw;
					}
				}
			}
		}
		if (sPClaim != null)
		{
			ULS.SendTraceTag(6169352u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Found user key value for forms user. User: '{0}', Value: '{1}'.", userIdentityClaim.Value, sPClaim.Value);
			return sPClaim;
		}
		ULS.SendTraceTag(6169353u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Could not get user key for forms user so throwing exeption. User Claim: [{0}].", userIdentityClaim.ToString(full: true));
		throw new InvalidOperationException();
	}

	private static SPClaim GetUserKeyClaimForTrusted(IClaimsIdentity claimsIdentity, SPClaim userIdentityClaim)
	{
		if (userIdentityClaim == null)
		{
			ULS.SendTraceTag(6423495u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userIdentityClaim is null.");
			throw new ArgumentNullException("userIdentityClaim");
		}
		SPClaim sPClaim = null;
		string text = null;
		SPTrustedLoginProvider sPTrustedLoginProvider = null;
		Claim val = null;
		string text2 = null;
		string text3 = null;
		if (SPOriginalIssuerType.TrustedProvider != SPOriginalIssuers.GetIssuerType(userIdentityClaim.OriginalIssuer))
		{
			sPClaim = null;
			ULS.SendTraceTag(6169355u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "User is not a trusted user. User Claim: [{0}].", userIdentityClaim.ToString(full: true));
		}
		else if (SPApplicationOnlyIdentity.IsSharePointApplicationNameClaim(userIdentityClaim))
		{
			sPClaim = userIdentityClaim;
		}
		else if ((text = SPOriginalIssuers.GetIssuerIdentifier(userIdentityClaim.OriginalIssuer)) == null || string.IsNullOrEmpty(text))
		{
			sPClaim = null;
			ULS.SendTraceTag(6169356u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Missing the trusted provider name for user. User Claim: [{0}].", userIdentityClaim.ToString(full: true));
		}
		else if (null == (sPTrustedLoginProvider = SPClaimProviderManager.GetValidTrustedLoginProvider(text)))
		{
			sPClaim = null;
		}
		else if (sPTrustedLoginProvider.ClaimProvider == null)
		{
			sPClaim = null;
			ULS.SendTraceTag(6169357u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Trusted login provider is missing claim provider. Trusted Login Provider: '{0}'.", text);
		}
		else if (!sPTrustedLoginProvider.ClaimProvider.SupportsUserKey)
		{
			sPClaim = userIdentityClaim;
			ULS.SendTraceTag(6169358u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Claim provider does not support user keys so using default value. Claim Provider: '{0}'.", sPTrustedLoginProvider.ClaimProvider.Name);
		}
		else if ((text2 = sPTrustedLoginProvider.ClaimProvider.GetClaimTypeForUserKey()) == null || string.IsNullOrEmpty(text2))
		{
			sPClaim = null;
			ULS.SendTraceTag(6169359u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Claim provider is not reporting a claim type of user keys. Claim Provider: '{0}'.", sPTrustedLoginProvider.ClaimProvider.Name);
		}
		else if ((text3 = SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, sPTrustedLoginProvider.Name)) == null)
		{
			sPClaim = null;
			ULS.SendTraceTag(6169360u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Could not build original issue for claim provider. Claim Provider: '{0}'.", sPTrustedLoginProvider.ClaimProvider.Name);
		}
		else if (claimsIdentity != null && (val = claimsIdentity.Claims.GetSingleClaim(text2, text3)) != null && !string.IsNullOrEmpty(val.Value))
		{
			ULS.SendTraceTag(6169361u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Getting user key for trusted user from claims identity. User: '{0}'.", userIdentityClaim.Value);
			sPClaim = val.CreateSPClaim();
			ULS.SendTraceTag(6169362u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got user key for trusted user from claims identity. User: '{0}'.", userIdentityClaim.Value);
		}
		else if ((sPClaim = sPTrustedLoginProvider.ClaimProvider.UserKeyForEntity(userIdentityClaim)) == null)
		{
			sPClaim = null;
			ULS.SendTraceTag(6169363u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Error getting the user key for trusted user. User: '{0}'.", userIdentityClaim.Value);
		}
		else
		{
			ULS.SendTraceTag(6169364u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got user key for trusted user from claim provider. User: '{0}'.", userIdentityClaim.Value);
		}
		if (sPClaim != null)
		{
			ULS.SendTraceTag(6169365u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Found user key value for trusted user. User: '{0}', Value: '{1}'.", userIdentityClaim.Value, sPClaim.Value);
		}
		else
		{
			sPClaim = userIdentityClaim;
			ULS.SendTraceTag(6169366u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Could not get user key for trusted user so going with default value. User Claim: [{0}].", userIdentityClaim.ToString(full: true));
		}
		return sPClaim;
	}

	internal static SPClaim GetUserKeyClaim(IClaimsIdentity claimsIdentity, SPClaim userIdentityClaim)
	{
		if (userIdentityClaim == null)
		{
			ULS.SendTraceTag(6169367u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Incoming claim is null.");
			throw new ArgumentNullException("userIdentityClaim");
		}
		if (!SPClaimProviderManager.IsIdentityClaim(userIdentityClaim.ClaimType, userIdentityClaim.OriginalIssuer))
		{
			ULS.SendTraceTag(6169368u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Incoming claim is not identity claim. User Claim: [{0}].", userIdentityClaim.ToString(full: true));
			throw new ArgumentException(null, "userIdentityClaim");
		}
		SPClaim sPClaim = null;
		SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(userIdentityClaim.OriginalIssuer);
		if (SPOriginalIssuerType.Windows == issuerType)
		{
			return GetUserKeyClaimForWindows(claimsIdentity, userIdentityClaim);
		}
		if (SPOriginalIssuerType.Forms == issuerType)
		{
			return GetUserKeyClaimForForms(claimsIdentity, userIdentityClaim);
		}
		if (SPOriginalIssuerType.TrustedProvider == issuerType)
		{
			return GetUserKeyClaimForTrusted(claimsIdentity, userIdentityClaim);
		}
		ULS.SendTraceTag(6169369u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Unknown claim original issuer type. User Claim: [{0}], IssuerType: '{1}'.", userIdentityClaim.ToString(full: true), issuerType);
		throw new InvalidOperationException();
	}

	public static SPClaim GetUserKeyClaim(SPClaim userIdentityClaim)
	{
		if (userIdentityClaim == null)
		{
			ULS.SendTraceTag(6366486u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userIdentityClaim is null.");
			throw new ArgumentNullException("userIdentityClaim");
		}
		if (!SPClaimUserUtility.IsIdentityClaim(userIdentityClaim.ClaimType, userIdentityClaim.OriginalIssuer))
		{
			ULS.SendTraceTag(6366487u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userIdentityClaim is not identity claim. {0}.", userIdentityClaim.ToString());
			throw new ArgumentException(null, "userIdentityClaim");
		}
		IClaimsIdentity val = null;
		Claim val2 = null;
		if ((HttpContext.Current == null || HttpContext.Current.User == null || (val = (IClaimsIdentity)/*isinst with value type is only supported in some contexts*/) == null || (val2 = val.Claims.GetSingleClaim(userIdentityClaim.ClaimType, userIdentityClaim.OriginalIssuer)) == null || !string.Equals(val2.Value, userIdentityClaim.Value, StringComparison.OrdinalIgnoreCase)) && (Thread.CurrentPrincipal == null || (val = (IClaimsIdentity)/*isinst with value type is only supported in some contexts*/) == null || (val2 = val.Claims.GetSingleClaim(userIdentityClaim.ClaimType, userIdentityClaim.OriginalIssuer)) == null || !string.Equals(val2.Value, userIdentityClaim.Value, StringComparison.OrdinalIgnoreCase)))
		{
			val = null;
		}
		return GetUserKeyClaim(val, userIdentityClaim);
	}

	public static SPClaim GetUserKeyClaim(IClaimsIdentity identity)
	{
		if (identity == null)
		{
			ULS.SendTraceTag(6366488u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The identity is null.");
			throw new ArgumentNullException("identity");
		}
		if (!((IIdentity)identity).IsAuthenticated)
		{
			ULS.SendTraceTag(6366489u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The identity is not authenticated.");
			throw new ArgumentException(null, "identity");
		}
		if (!SPClaimUserUtility.IsClaimUserNameSuffix(((IIdentity)identity).Name))
		{
			ULS.SendTraceTag(6366490u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The identity is not in format we recognize. IdentityName: '{0}'.", ((IIdentity)identity).Name);
			throw new ArgumentException(null, "identity");
		}
		SPClaim userIdentityClaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(((IIdentity)identity).Name);
		return GetUserKeyClaim(identity, userIdentityClaim);
	}

	public static string GetUserKeyStringFromUserKeyClaim(SPClaim userKeyClaim)
	{
		if (userKeyClaim == null)
		{
			ULS.SendTraceTag(6366491u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userKeyClaim is null.");
			throw new ArgumentNullException("userKeyClaim");
		}
		if (!IsUserKeyClaim(userKeyClaim))
		{
			ULS.SendTraceTag(6366492u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userKeyClaim is not a user key claim.");
			throw new ArgumentException(null, "userKeyClaim");
		}
		return SPClaimEncodingManager.ConvertClaimToMembership(userKeyClaim.ClaimType, userKeyClaim.Value, userKeyClaim.ValueType, userKeyClaim.OriginalIssuer);
	}

	public static bool TryGetUserKeyString(IIdentity identity, out string userKey)
	{
		bool flag = false;
		userKey = null;
		try
		{
			if (identity == null)
			{
				ULS.SendTraceTag(19173580u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The identity is null.");
				return false;
			}
			IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
			if (val == null)
			{
				ULS.SendTraceTag(19173581u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Medium, "The identity is not a claims identity.");
				return false;
			}
			userKey = GetUserKeyString(val);
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19173582u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Exception getting user key string. Exception: '{0}'.", ex.ToString());
			return false;
		}
	}

	public static string GetUserKeyString(IClaimsIdentity identity)
	{
		if (identity == null)
		{
			ULS.SendTraceTag(6366493u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The identity is null.");
			throw new ArgumentNullException("identity");
		}
		if (!((IIdentity)identity).IsAuthenticated)
		{
			ULS.SendTraceTag(6366494u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The identity is not authenticated.");
			throw new ArgumentException(null, "identity");
		}
		if (!SPClaimUserUtility.IsClaimUserNameSuffix(((IIdentity)identity).Name))
		{
			ULS.SendTraceTag(6366495u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The identity is not in format we recognize. IdentityName: '{0}'.", ((IIdentity)identity).Name);
			throw new ArgumentException(null, "identity");
		}
		SPClaim userIdentityClaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(((IIdentity)identity).Name);
		SPClaim userKeyClaim = GetUserKeyClaim(identity, userIdentityClaim);
		return SPClaimEncodingManager.ConvertClaimToMembership(userKeyClaim.ClaimType, userKeyClaim.Value, userKeyClaim.ValueType, userKeyClaim.OriginalIssuer);
	}

	public static string GetUserKeyString(string value)
	{
		if (value == null)
		{
			ULS.SendTraceTag(6366496u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is null.");
			throw new ArgumentNullException("value");
		}
		if (string.IsNullOrEmpty(value))
		{
			ULS.SendTraceTag(6366497u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is empty.");
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "value");
		}
		string text = null;
		string providerName = SPUtility.GetProviderName(value);
		if (string.Equals(providerName, "i", StringComparison.OrdinalIgnoreCase) && SPClaimUserUtility.IsClaimUserName(value))
		{
			SPClaim userIdentityClaim = SPClaimEncodingManager.DecodeClaim(value);
			SPClaim userKeyClaim = GetUserKeyClaim(userIdentityClaim);
			return SPClaimEncodingManager.ConvertClaimToMembership(userKeyClaim.ClaimType, userKeyClaim.Value, userKeyClaim.ValueType, userKeyClaim.OriginalIssuer);
		}
		if (SPClaimUserUtility.IsClaimUserNameSuffix(value))
		{
			SPClaim userIdentityClaim2 = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(value);
			SPClaim userKeyClaim2 = GetUserKeyClaim(userIdentityClaim2);
			return SPClaimEncodingManager.ConvertClaimToMembership(userKeyClaim2.ClaimType, userKeyClaim2.Value, userKeyClaim2.ValueType, userKeyClaim2.OriginalIssuer);
		}
		ULS.SendTraceTag(6366498u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is neither a claim user name nor a claim user name suffix. Value: '{0}'.", value);
		throw new InvalidOperationException();
	}

	public static string GetUserKeyString(SPOriginalIssuerType originalIssuerType, string originalIssuerIdentifier, string userKeyValue)
	{
		if (SPOriginalIssuerType.Windows != originalIssuerType && string.IsNullOrWhiteSpace(originalIssuerIdentifier))
		{
			ULS.SendTraceTag(6366499u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The originalIssuerIdentifier is null or empty.");
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "originalIssuerIdentifier");
		}
		if (userKeyValue == null)
		{
			ULS.SendTraceTag(6366528u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userKeyValue is null.");
			throw new ArgumentNullException("userKeyValue");
		}
		if (string.IsNullOrEmpty(userKeyValue))
		{
			ULS.SendTraceTag(6366529u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userKeyValue is empty.");
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "userKeyValue");
		}
		string text = null;
		SPClaim sPClaim = null;
		switch (originalIssuerType)
		{
		case SPOriginalIssuerType.Windows:
			sPClaim = new SPClaim(SPClaimTypes.PrimarySid, userKeyValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(originalIssuerType));
			break;
		case SPOriginalIssuerType.Forms:
			sPClaim = new SPClaim(SPClaimTypes.ProviderUserKey, userKeyValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(originalIssuerType, originalIssuerIdentifier));
			break;
		case SPOriginalIssuerType.TrustedProvider:
		{
			SPTrustedLoginProvider sPTrustedLoginProvider = null;
			string text2 = null;
			if (null == (sPTrustedLoginProvider = SPClaimProviderManager.GetValidTrustedLoginProvider(originalIssuerIdentifier)))
			{
				throw new ArgumentException(null, "originalIssuerIdentifier");
			}
			if (sPTrustedLoginProvider.ClaimProvider == null)
			{
				ULS.SendTraceTag(6366530u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Trusted login provider is missing claim provider. Trusted Login Provider: '{0}'", originalIssuerIdentifier);
				throw new ArgumentException(null, "originalIssuerIdentifier");
			}
			if (!sPTrustedLoginProvider.ClaimProvider.SupportsUserKey)
			{
				sPClaim = new SPClaim(sPTrustedLoginProvider.IdentityClaimTypeInformation.MappedClaimType, userKeyValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(originalIssuerType, originalIssuerIdentifier));
				ULS.SendTraceTag(6366531u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Claim provider does not support user keys so using default value. Claim Provider: '{0}'", sPTrustedLoginProvider.ClaimProvider.Name);
				break;
			}
			if ((text2 = sPTrustedLoginProvider.ClaimProvider.GetClaimTypeForUserKey()) == null || string.IsNullOrEmpty(text2))
			{
				ULS.SendTraceTag(6366532u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Claim provider is not reporting a claim type of user keys. Claim Provider: '{0}'", sPTrustedLoginProvider.ClaimProvider.Name);
				throw new ArgumentException(null, "originalIssuerIdentifier");
			}
			sPClaim = new SPClaim(text2, userKeyValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(originalIssuerType, originalIssuerIdentifier));
			ULS.SendTraceTag(6366533u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got user key for trusted user.");
			break;
		}
		default:
			ULS.SendTraceTag(6366534u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Unknown claim original issuer type. OriginalIssuerIdentifier: '{0}'.", originalIssuerIdentifier);
			break;
		}
		if (sPClaim != null)
		{
			text = SPClaimEncodingManager.ConvertClaimToMembership(sPClaim.ClaimType, sPClaim.Value, sPClaim.ValueType, sPClaim.OriginalIssuer);
			ULS.SendTraceTag(6366535u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Build user key value for user. Value: '{0}'.", text);
			return text;
		}
		ULS.SendTraceTag(6366536u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Could not get user key string for user so throwing exeption. OriginalIssuerType:'{0}', OriginalIssuerIdentifier: '{1}', UserKeyValue: '{2}'.", originalIssuerType, originalIssuerIdentifier, userKeyValue);
		throw new InvalidOperationException();
	}

	private static SPClaim BuildUserKeyClaimFromClaimValueForWindows(SPIisSettings settings, string value)
	{
		if (settings == null)
		{
			ULS.SendTraceTag(8390402u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The settings is null.");
			throw new ArgumentNullException("settings");
		}
		if (!settings.UseWindowsClaimsAuthenticationProvider)
		{
			ULS.SendTraceTag(8390403u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The settings don't include windows based claims auth.");
			throw new InvalidOperationException();
		}
		if (value == null)
		{
			ULS.SendTraceTag(8390404u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is null.");
			throw new ArgumentNullException("value");
		}
		if (string.IsNullOrWhiteSpace(value))
		{
			ULS.SendTraceTag(8390405u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is empty.");
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "value");
		}
		return SPActiveDirectoryClaimProvider.CreateUserKeyClaim(value);
	}

	private static SPClaim BuildUserKeyClaimFromClaimValueForForms(SPIisSettings settings, string value)
	{
		if (settings == null)
		{
			ULS.SendTraceTag(8390406u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The settings is null.");
			throw new ArgumentNullException("settings");
		}
		if (!settings.UseFormsClaimsAuthenticationProvider)
		{
			ULS.SendTraceTag(8390407u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The settings don't include forms based claims auth.");
			throw new InvalidOperationException();
		}
		if (value == null)
		{
			ULS.SendTraceTag(8390408u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is null.");
			throw new ArgumentNullException("value");
		}
		if (string.IsNullOrWhiteSpace(value))
		{
			ULS.SendTraceTag(8390409u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is empty.");
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "value");
		}
		SPClaim sPClaim = null;
		if (SPMembershipUserKeyType.ProviderUserKey != GetFormsUserKeyConfigurationType())
		{
			return new SPClaim(SPFormsClaimProvider.FormsUserClaimType, value, SPFormsClaimProvider.FormsUserClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, settings.FormsClaimsAuthenticationProvider.MembershipProvider));
		}
		return new SPClaim(SPClaimTypes.ProviderUserKey, value, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, settings.FormsClaimsAuthenticationProvider.MembershipProvider));
	}

	public static SPClaim BuildUserKeyClaimFromFormsClaimValue(string formsClaimValue)
	{
		if (formsClaimValue == null)
		{
			ULS.SendTraceTag(9319316u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The formsClaimValue is null.");
			throw new ArgumentNullException("formsClaimValue");
		}
		if (string.IsNullOrWhiteSpace(formsClaimValue))
		{
			ULS.SendTraceTag(9319317u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The formsClaimValue is empty.");
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "formsClaimValue");
		}
		SPClaim sPClaim = null;
		Uri uri = null;
		SPIisSettings sPIisSettings = null;
		uri = GetCurrentContextUri();
		if (null != uri)
		{
			sPIisSettings = SPClaimProviderManager.GetSettingsForContext(uri, fallbackToHttpContext: false);
			if (sPIisSettings != null)
			{
				if (!sPIisSettings.UseFormsClaimsAuthenticationProvider)
				{
					ULS.SendTraceTag(9319318u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The settings don't include forms based claims auth.");
					throw new SPClaimProviderException(SPResource.GetString("ClaimProviderExceptionNoSuchClaimProvider"));
				}
				if (SPMembershipUserKeyType.ProviderUserKey != GetFormsUserKeyConfigurationType())
				{
					ULS.SendTraceTag(9319319u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Using SPFormsClaimProvider.FormsUserClaimType as claim type.");
					return new SPClaim(SPFormsClaimProvider.FormsUserClaimType, formsClaimValue, SPFormsClaimProvider.FormsUserClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, sPIisSettings.FormsClaimsAuthenticationProvider.MembershipProvider));
				}
				ULS.SendTraceTag(9319320u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Using SPClaimTypes.ProviderUserKey as claim type.");
				return new SPClaim(SPClaimTypes.ProviderUserKey, formsClaimValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, sPIisSettings.FormsClaimsAuthenticationProvider.MembershipProvider));
			}
			ULS.SendTraceTag(9319321u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The SPIisSettings is null.");
			throw new InvalidOperationException(SPResource.GetString("IISSettingsNotFound"));
		}
		ULS.SendTraceTag(9319322u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The current context is null.");
		throw new InvalidOperationException(SPResource.GetString("CurrentContextUriNotFound"));
	}

	private static SPClaim BuildUserKeyClaimFromClaimValueForTrusted(SPIisSettings settings, string value)
	{
		if (settings == null)
		{
			ULS.SendTraceTag(8390410u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The settings is null.");
			throw new ArgumentNullException("settings");
		}
		if (!settings.UseSingleTrustedClaimsAuthenticationProvider)
		{
			ULS.SendTraceTag(8390411u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The settings don't include a single login provider for trusted based claims auth .");
			throw new InvalidOperationException();
		}
		if (value == null)
		{
			ULS.SendTraceTag(8390412u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is null.");
			throw new ArgumentNullException("value");
		}
		if (string.IsNullOrWhiteSpace(value))
		{
			ULS.SendTraceTag(8390413u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is empty.");
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "value");
		}
		SPTrustedLoginProvider loginProvider = settings.SingleTrustedClaimsAuthenticationProvider.LoginProvider;
		if (null == loginProvider)
		{
			ULS.SendTraceTag(8390414u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The settings don't include trusted based claims auth.");
			throw new InvalidOperationException();
		}
		if (loginProvider.ClaimProvider == null)
		{
			ULS.SendTraceTag(8390415u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Trusted login provider is missing claim provider. Trusted Login Provider: '{0}'.", loginProvider.Name);
			throw new InvalidOperationException();
		}
		SPClaim result = null;
		string originalIssuer = SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, loginProvider.Name);
		string text = null;
		if (!loginProvider.ClaimProvider.SupportsUserKey)
		{
			ULS.SendTraceTag(8390416u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Claim provider does not support user keys so building user name claim. Claim Provider: '{0}'.", loginProvider.ClaimProvider.Name);
			result = new SPClaim(loginProvider.IdentityClaimTypeInformation.MappedClaimType, value, SPClaimValueTypes.String, originalIssuer);
		}
		else if ((text = loginProvider.ClaimProvider.GetClaimTypeForUserKey()) == null || string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(8390417u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Claim provider is not reporting a claim type of user keys. Claim Provider: '{0}'.", loginProvider.ClaimProvider.Name);
		}
		else
		{
			ULS.SendTraceTag(8390418u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Claim provider supports user key claims so building user key claim. Claim Provider: '{0}'.", loginProvider.ClaimProvider.Name);
			result = new SPClaim(text, value, SPClaimValueTypes.String, originalIssuer);
		}
		return result;
	}

	internal static SPClaim BuildUserKeyClaimFromClaimValue(Uri context, string value)
	{
		return BuildUserKeyClaimFromClaimValue(context, value, supportWindows: true, supportForms: true, supportTrusted: true);
	}

	public static SPClaim BuildUserKeyClaimFromClaimValue(Uri context, string value, bool supportWindows, bool supportForms, bool supportTrusted)
	{
		if (null == context)
		{
			ULS.SendTraceTag(8390419u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The context is null.");
			throw new ArgumentNullException("context");
		}
		if (value == null)
		{
			ULS.SendTraceTag(8390420u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is null.");
			throw new ArgumentNullException("value");
		}
		if (string.IsNullOrWhiteSpace(value))
		{
			ULS.SendTraceTag(8390421u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is empty.");
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString"), "value");
		}
		if (!supportWindows && !supportForms && !supportTrusted)
		{
			ULS.SendTraceTag(8390422u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "None authentication type is supported.");
			throw new InvalidOperationException("None authentication type is supported.");
		}
		SPClaim sPClaim = null;
		SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(context, fallbackToHttpContext: false);
		if (settingsForContext == null)
		{
			ULS.SendTraceTag(8390423u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Can't find a matching webapp and zone. Context: '{0}'.", context);
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Can't find a matching webapp and zone. Context: '{0}'.", new object[1] { context }));
		}
		if (supportWindows && settingsForContext.OnlyUseWindowsClaimsAuthenticationProvider)
		{
			return BuildUserKeyClaimFromClaimValueForWindows(settingsForContext, value);
		}
		if (supportForms && settingsForContext.OnlyUseFormsClaimsAuthenticationProvider)
		{
			return BuildUserKeyClaimFromClaimValueForForms(settingsForContext, value);
		}
		if (supportTrusted && settingsForContext.OnlyUseTrustedClaimsAuthenticationProvider && settingsForContext.UseSingleTrustedClaimsAuthenticationProvider)
		{
			return BuildUserKeyClaimFromClaimValueForTrusted(settingsForContext, value);
		}
		ULS.SendTraceTag(8390424u, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The webapp and zone are not a mode where we can infer claims authenticaiton mode. Context: '{0}'.", context);
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The webapp and zone are not a mode where we can infer claims authenticaiton mode. Context: '{0}'.", new object[1] { context }));
	}

	private static Uri GetCurrentContextUri()
	{
		Uri result = null;
		if (SPClaimsOperationContext.Current != null)
		{
			result = SPClaimsOperationContext.Current.Uri;
		}
		else if (HttpContext.Current != null)
		{
			result = SPAlternateUrl.ContextUri;
		}
		return result;
	}
}
