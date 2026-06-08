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

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B40 RID: 6976
	public static class SPClaimUserKeyUtility
	{
		// Token: 0x170054D3 RID: 21715
		// (get) Token: 0x060115C4 RID: 71108 RVA: 0x006C14A8 File Offset: 0x006BF6A8
		private static bool IsOnlineDeployment
		{
			get
			{
				bool flag = false;
				if (SPClaimUserKeyUtility.s_IsOnlineDeployment != null)
				{
					flag = SPClaimUserKeyUtility.s_IsOnlineDeployment.Value;
				}
				else
				{
					lock (SPClaimUserKeyUtility.s_IsOnlineDeploymentLock)
					{
						if (SPClaimUserKeyUtility.s_IsOnlineDeployment != null)
						{
							flag = SPClaimUserKeyUtility.s_IsOnlineDeployment.Value;
						}
						else
						{
							try
							{
								SPClaimUserKeyUtility.s_IsOnlineDeployment = new bool?(string.Equals(SPSecurityTokenServiceManager.LocalOrThrow.NameIdentifier, "00000003-0000-0ff1-ce00-000000000000@90140122-8516-11e1-8eff-49304924019b", StringComparison.OrdinalIgnoreCase));
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(6423456U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Exception getting the settings for the security token service manager. Exception: '{0}'.", new object[] { ex });
								SPClaimUserKeyUtility.s_IsOnlineDeployment = new bool?(false);
							}
							flag = SPClaimUserKeyUtility.s_IsOnlineDeployment.Value;
						}
					}
				}
				return flag;
			}
		}

		// Token: 0x170054D4 RID: 21716
		// (get) Token: 0x060115C5 RID: 71109 RVA: 0x006C1584 File Offset: 0x006BF784
		private static bool AllowNonUserKeyScenarios
		{
			get
			{
				bool flag = false;
				if (SPClaimUserKeyUtility.s_AllowNonUserKeyScenarios != null)
				{
					flag = SPClaimUserKeyUtility.s_AllowNonUserKeyScenarios.Value;
				}
				else
				{
					lock (SPClaimUserKeyUtility.s_AllowNonUserKeyScenariosLock)
					{
						if (SPClaimUserKeyUtility.s_AllowNonUserKeyScenarios != null)
						{
							flag = SPClaimUserKeyUtility.s_AllowNonUserKeyScenarios.Value;
						}
						else
						{
							try
							{
								SPFarm local = SPFarm.Local;
								if (null == local)
								{
									ULS.SendTraceTag(6423457U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The farm is null so setting AllowNonUserKeyScenarios to true.");
									SPClaimUserKeyUtility.s_AllowNonUserKeyScenarios = new bool?(true);
								}
								else if (local.InitializationSettings == null)
								{
									ULS.SendTraceTag(6423458U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The farm InitializationSettings is null so setting AllowNonUserKeyScenarios to true.");
									SPClaimUserKeyUtility.s_AllowNonUserKeyScenarios = new bool?(true);
								}
								else if (!SPGlobal.IsSPO)
								{
									SPClaimUserKeyUtility.s_AllowNonUserKeyScenarios = new bool?(true);
								}
								else if (!local.InitializationSettings.ContainsKey("WebServiceMembershipUserKeyType"))
								{
									ULS.SendTraceTag(6423459U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The farm InitializationSettings does not contain configuration key for FBA user key setting so setting AllowNonUserKeyScenarios to false.");
									SPClaimUserKeyUtility.s_AllowNonUserKeyScenarios = new bool?(false);
								}
								else if (SPMembershipUserKeyType.ProviderUserKey == local.InitializationSettings.GetValueOrDefault<SPMembershipUserKeyType>("WebServiceMembershipUserKeyType", SPMembershipUserKeyType.ProviderUserKey))
								{
									ULS.SendTraceTag(6423488U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Medium, "The farm InitializationSettings for the FBA user key setting is set to use provider user keys so setting AllowNonUserKeyScenarios to false.");
									SPClaimUserKeyUtility.s_AllowNonUserKeyScenarios = new bool?(false);
								}
								else
								{
									ULS.SendTraceTag(6423489U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The farm InitializationSettings for the FBA user key setting is NOT set to use provider user keys so setting AllowNonUserKeyScenarios to false.");
									SPClaimUserKeyUtility.s_AllowNonUserKeyScenarios = new bool?(false);
								}
							}
							catch (Exception ex)
							{
								if (!SPClaimUserKeyUtility.IsOnlineDeployment)
								{
									ULS.SendTraceTag(6423490U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Exception getting the settings for the FBA user key setting so setting AllowNonUserKeyScenarios to false. Exception: '{0}'.", new object[] { ex });
									SPClaimUserKeyUtility.s_AllowNonUserKeyScenarios = new bool?(false);
								}
								else
								{
									ULS.SendTraceTag(6423491U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Exception getting the settings for the FBA user key setting so setting AllowNonUserKeyScenarios to true. Exception: '{0}'.", new object[] { ex });
									SPClaimUserKeyUtility.s_AllowNonUserKeyScenarios = new bool?(true);
								}
							}
							flag = SPClaimUserKeyUtility.s_AllowNonUserKeyScenarios.Value;
						}
					}
				}
				return flag;
			}
		}

		// Token: 0x060115C6 RID: 71110 RVA: 0x006C17A0 File Offset: 0x006BF9A0
		public static bool IsUserKeyString(string value)
		{
			if (value == null)
			{
				ULS.SendTraceTag(6366727U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is null.");
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(6366728U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is empty.");
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "value");
			}
			bool? flag = null;
			SPClaim spclaim = null;
			try
			{
				spclaim = SPClaimEncodingManager.DecodeClaim(value);
			}
			catch
			{
				spclaim = null;
			}
			if (flag == null && spclaim != null)
			{
				flag = new bool?(SPClaimUserKeyUtility.IsUserKeyClaim(spclaim));
			}
			else
			{
				flag = new bool?(false);
			}
			return flag.Value;
		}

		// Token: 0x060115C7 RID: 71111 RVA: 0x006C185C File Offset: 0x006BFA5C
		public static bool IsUserKeyClaim(SPClaim claim)
		{
			if (claim == null)
			{
				ULS.SendTraceTag(6366478U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claim is null.");
				throw new ArgumentNullException("claim");
			}
			return SPClaimUserKeyUtility.IsUserKeyClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
		}

		// Token: 0x060115C8 RID: 71112 RVA: 0x006C18AC File Offset: 0x006BFAAC
		public static bool IsUserKeyClaim(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
		{
			if (claimType == null)
			{
				ULS.SendTraceTag(6366479U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claimType is null.");
				throw new ArgumentNullException("claimType");
			}
			if (claimValue == null)
			{
				ULS.SendTraceTag(6366480U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claimValue is null.");
				throw new ArgumentNullException("claimValue");
			}
			if (claimValueType == null)
			{
				ULS.SendTraceTag(6366481U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claimValueType is null.");
				throw new ArgumentNullException("claimValueType");
			}
			if (claimOriginalIssuer == null)
			{
				ULS.SendTraceTag(6366482U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The claimOriginalIssuer is null.");
				throw new ArgumentNullException("claimOriginalIssuer");
			}
			SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(claimOriginalIssuer);
			bool flag;
			if (SPOriginalIssuerType.Windows == issuerType)
			{
				flag = SPClaimTypes.Equals(SPClaimTypes.PrimarySid, claimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, claimValueType);
			}
			else if (SPOriginalIssuerType.Forms == issuerType)
			{
				if (!SPGlobal.GetIsSPO(true) && SPMembershipUserKeyType.ProviderUserKey != SPClaimUserKeyUtility.GetFormsUserKeyConfigurationType())
				{
					flag = SPClaimTypes.Equals(SPClaimTypes.UserLogonName, claimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, claimValueType);
					ULS.SendTraceTag(8778441U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "ContentService is set not to use ProviderUserkey so using UserLogonName instead: result: '{0}'.", new object[] { flag });
				}
				else
				{
					flag = SPClaimTypes.Equals(SPClaimTypes.ProviderUserKey, claimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, claimValueType);
					ULS.SendTraceTag(8778442U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "ContentService is set to use ProviderUserkey: result: '{0}'.", new object[] { flag });
				}
			}
			else if (SPOriginalIssuerType.TrustedProvider == issuerType)
			{
				if (SPApplicationOnlyIdentity.IsSharePointApplicationNameClaim(claimType, claimValue, claimValueType, claimOriginalIssuer))
				{
					flag = true;
				}
				else
				{
					string issuerIdentifier;
					if ((issuerIdentifier = SPOriginalIssuers.GetIssuerIdentifier(claimOriginalIssuer)) == null || string.IsNullOrEmpty(issuerIdentifier))
					{
						ULS.SendTraceTag(6366483U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Missing the trusted provider name for user. ClaimOriginalIssuer: '{0}'.", new object[] { claimOriginalIssuer });
						throw new InvalidOperationException();
					}
					SPTrustedLoginProvider validTrustedLoginProvider;
					if (null == (validTrustedLoginProvider = SPClaimProviderManager.GetValidTrustedLoginProvider(issuerIdentifier)))
					{
						throw new InvalidOperationException();
					}
					if (!validTrustedLoginProvider.ClaimProvider.SupportsUserKey)
					{
						flag = SPClaimTypes.Equals(validTrustedLoginProvider.IdentityClaimTypeInformation.MappedClaimType, claimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, claimValueType);
					}
					else
					{
						string claimTypeForUserKey;
						if ((claimTypeForUserKey = validTrustedLoginProvider.ClaimProvider.GetClaimTypeForUserKey()) == null || string.IsNullOrEmpty(claimTypeForUserKey))
						{
							ULS.SendTraceTag(6366484U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Claim provider is not reporting a claim type of user keys. Claim Provider: '{0}'", new object[] { validTrustedLoginProvider.ClaimProvider.Name });
							throw new InvalidOperationException();
						}
						flag = SPClaimTypes.Equals(claimTypeForUserKey, claimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, claimValueType);
					}
				}
			}
			else
			{
				ULS.SendTraceTag(6366485U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Unknown claim original issuer type. ClaimOriginalIssuer: '{0}', IssuerType: '{1}'.", new object[] { claimOriginalIssuer, issuerType });
				flag = false;
			}
			return flag;
		}

		// Token: 0x060115C9 RID: 71113 RVA: 0x006C1B6C File Offset: 0x006BFD6C
		private static SPClaimsOperationContextScope CreateClaimOperationContextScopeOrDefault()
		{
			SPClaimsOperationContextScope spclaimsOperationContextScope = null;
			try
			{
				SPSite site;
				if (SPClaimsOperationContext.Current != null)
				{
					ULS.SendTraceTag(6169301U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Medium, "Not creating SPClaimsOperationContext since there is one on the thread already. Uri: '{0}'", new object[] { SPClaimsOperationContext.Current.Uri });
				}
				else if (!SPContext.IsCurrentContextInitialized || SPContext.Current == null || (site = SPContext.Current.Site) == null)
				{
					ULS.SendTraceTag(6169302U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Medium, "Not creating SPClaimsOperationContext since SPContext.Current.Site is null");
				}
				else
				{
					ULS.SendTraceTag(6169303U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Medium, "Creating SPClaimsOperationContext using Site '{0}' since SPContext.Current.Site is not null", new object[] { site.PrimaryUri });
					spclaimsOperationContextScope = new SPClaimsOperationContextScope(SPClaimsOperationContext.Create(site));
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6169304U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Couldn't create claims operation from claims identity. Exception: {0}", new object[] { ex });
			}
			return spclaimsOperationContextScope;
		}

		// Token: 0x060115CA RID: 71114 RVA: 0x006C1C58 File Offset: 0x006BFE58
		private static SPClaim GetUserKeyClaimForWindows(IClaimsIdentity claimsIdentity, SPClaim userIdentityClaim)
		{
			if (userIdentityClaim == null)
			{
				ULS.SendTraceTag(6169305U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Incoming claim is null.");
				throw new ArgumentNullException("userIdentityClaim");
			}
			SPClaim spclaim = null;
			Claim singleClaim;
			if (claimsIdentity != null && (singleClaim = claimsIdentity.Claims.GetSingleClaim(SPClaimTypes.PrimarySid)) != null && !string.IsNullOrEmpty(singleClaim.Value))
			{
				spclaim = new SPClaim(SPClaimTypes.PrimarySid, singleClaim.Value, SPClaimValueTypes.String, userIdentityClaim.OriginalIssuer);
				ULS.SendTraceTag(6169306U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got SID for windows user from claims identity. User: '{0}'.", new object[] { userIdentityClaim.Value });
			}
			else if (!SPClaimTypes.Equals(SPClaimTypes.UserLogonName, userIdentityClaim.ClaimType))
			{
				spclaim = null;
				ULS.SendTraceTag(6169307U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "User identity claim is not logon name for windows user. User Claim: [{0}].", new object[] { userIdentityClaim.ToString(true) });
			}
			else
			{
				try
				{
					ULS.SendTraceTag(6169308U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Getting SID for windows user from AD. User: '{0}'.", new object[] { userIdentityClaim.Value });
					string value = new NTAccount(userIdentityClaim.Value).Translate(typeof(SecurityIdentifier)).Value;
					spclaim = new SPClaim(SPClaimTypes.PrimarySid, value, SPClaimValueTypes.String, userIdentityClaim.OriginalIssuer);
					ULS.SendTraceTag(6169309U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got SID from AD for windows user so built user key.. User: '{0}'.", new object[] { userIdentityClaim.Value });
				}
				catch (IdentityNotMappedException ex)
				{
					ULS.SendTraceTag(6169310U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "IdentityNotMappedException getting SID from AD for windows user. User: '{0}', Exception: '{1}'.", new object[] { userIdentityClaim.Value, ex });
					throw new SPException(SPResource.GetString("PolicyUserNotFound", new object[0]), ex);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(6169311U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Exception getting SID from AD for windows user. User: '{0}', Exception: '{1}'.", new object[] { userIdentityClaim.Value, ex2 });
					throw;
				}
			}
			if (spclaim != null)
			{
				ULS.SendTraceTag(6169312U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Found user key value for windows user. User: '{0}', Value: '{1}'.", new object[] { userIdentityClaim.Value, spclaim.Value });
				return spclaim;
			}
			ULS.SendTraceTag(6169313U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Could not get user key for windows user so throwing exeption. User Claim: [{0}].", new object[] { userIdentityClaim.ToString(true) });
			throw new InvalidOperationException();
		}

		// Token: 0x060115CB RID: 71115 RVA: 0x006C1ED0 File Offset: 0x006C00D0
		private static SPMembershipUserKeyType GetFormsUserKeyConfigurationType()
		{
			SPMembershipUserKeyType spmembershipUserKeyType = SPWebService.ContentService.MembershipUserKeyType;
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseEnhancedUserKeyConfigurationPipeline))
			{
				ULS.SendTraceTag(23365846U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Old flighted code call that should not happen.");
			}
			else if (SPMembershipUserKeyType.ProviderUserKey == spmembershipUserKeyType)
			{
				ULS.SendTraceTag(6423492U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "ContentService is set to use user key.");
			}
			else if (!SPClaimUserKeyUtility.AllowNonUserKeyScenarios)
			{
				ULS.SendTraceTag(6423493U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "ContentService is set to use user name but AllowNonUserKeyScenarios is false so using user keys.");
				spmembershipUserKeyType = SPMembershipUserKeyType.ProviderUserKey;
			}
			else
			{
				ULS.SendTraceTag(6423494U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "ContentService is set to use user name.");
			}
			return spmembershipUserKeyType;
		}

		// Token: 0x060115CC RID: 71116 RVA: 0x006C1F64 File Offset: 0x006C0164
		private static SPClaim GetUserKeyClaimForForms(IClaimsIdentity claimsIdentity, SPClaim userIdentityClaim)
		{
			if (userIdentityClaim == null)
			{
				ULS.SendTraceTag(6169314U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Incoming claim is null.");
				throw new ArgumentNullException("userIdentityClaim");
			}
			SPClaim spclaim = null;
			string text = null;
			Claim singleClaim;
			MembershipProvider membershipProvider;
			if (SPMembershipUserKeyType.ProviderUserKey != SPClaimUserKeyUtility.GetFormsUserKeyConfigurationType())
			{
				spclaim = userIdentityClaim;
				ULS.SendTraceTag(6169315U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Medium, "ContentService is set to not use user key. User: '{0}'.", new object[] { userIdentityClaim.Value });
			}
			else if (claimsIdentity != null && (singleClaim = claimsIdentity.Claims.GetSingleClaim(SPClaimTypes.ProviderUserKey, userIdentityClaim.OriginalIssuer)) != null)
			{
				ULS.SendTraceTag(6169344U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Getting user key for forms user from claims identity. User: '{0}'.", new object[] { userIdentityClaim.Value });
				spclaim = singleClaim.CreateSPClaim();
				ULS.SendTraceTag(6169345U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got user key for forms user from claims identity. User: '{0}'.", new object[] { userIdentityClaim.Value });
			}
			else if ((text = SPOriginalIssuers.GetIssuerIdentifier(userIdentityClaim.OriginalIssuer)) == null || string.IsNullOrEmpty(text))
			{
				spclaim = null;
				ULS.SendTraceTag(6169346U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Could not get membership provider name for forms user key lookup. User Claim: [{0}].", new object[] { userIdentityClaim.ToString(true) });
			}
			else if ((membershipProvider = SPMembership.GetMembershipProvider(text)) == null)
			{
				spclaim = null;
				SPUserUtility.ReportMissingProvider(text, false);
				ULS.SendTraceTag(6296224U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Could not get membership provider using SPMembership for forms user key lookup. User: '{0}', MembershipProviderName: '{1}'.", new object[] { userIdentityClaim.Value, text });
			}
			else
			{
				using (SPClaimUserKeyUtility.CreateClaimOperationContextScopeOrDefault())
				{
					MembershipUser user = membershipProvider.GetUser(userIdentityClaim.Value, false);
					if (user == null)
					{
						spclaim = null;
						ULS.SendTraceTag(6169348U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Could not get forms user from membership provider for user key lookup. User: '{0}', MembershipProviderName: '{1}'.", new object[] { userIdentityClaim.Value, text });
					}
					else if (user.ProviderUserKey == null)
					{
						spclaim = null;
						ULS.SendTraceTag(6169349U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Forms user has null ProviderUserKey property so could not get user key. User: '{0}', MembershipProviderName: '{1}'.", new object[] { userIdentityClaim.Value, text });
					}
					else
					{
						try
						{
							spclaim = new SPClaim(SPClaimTypes.ProviderUserKey, user.ProviderUserKey.ToString(), SPClaimValueTypes.String, userIdentityClaim.OriginalIssuer);
							ULS.SendTraceTag(6169350U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got user key from membership provider forms user. User: '{0}', MembershipProviderName: '{1}'.", new object[] { userIdentityClaim.Value, text });
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(6169351U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Exception getting user key from forms user's ProviderUserKey property. User: '{0}', MembershipProviderName: '{1}', Exception: '{2}'.", new object[] { userIdentityClaim.Value, text, ex });
							throw;
						}
					}
				}
			}
			if (spclaim != null)
			{
				ULS.SendTraceTag(6169352U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Found user key value for forms user. User: '{0}', Value: '{1}'.", new object[] { userIdentityClaim.Value, spclaim.Value });
				return spclaim;
			}
			ULS.SendTraceTag(6169353U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Could not get user key for forms user so throwing exeption. User Claim: [{0}].", new object[] { userIdentityClaim.ToString(true) });
			throw new InvalidOperationException();
		}

		// Token: 0x060115CD RID: 71117 RVA: 0x006C22AC File Offset: 0x006C04AC
		private static SPClaim GetUserKeyClaimForTrusted(IClaimsIdentity claimsIdentity, SPClaim userIdentityClaim)
		{
			if (userIdentityClaim == null)
			{
				ULS.SendTraceTag(6423495U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userIdentityClaim is null.");
				throw new ArgumentNullException("userIdentityClaim");
			}
			SPClaim spclaim;
			string issuerIdentifier;
			SPTrustedLoginProvider validTrustedLoginProvider;
			string claimTypeForUserKey;
			string text;
			Claim singleClaim;
			if (SPOriginalIssuerType.TrustedProvider != SPOriginalIssuers.GetIssuerType(userIdentityClaim.OriginalIssuer))
			{
				spclaim = null;
				ULS.SendTraceTag(6169355U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "User is not a trusted user. User Claim: [{0}].", new object[] { userIdentityClaim.ToString(true) });
			}
			else if (SPApplicationOnlyIdentity.IsSharePointApplicationNameClaim(userIdentityClaim))
			{
				spclaim = userIdentityClaim;
			}
			else if ((issuerIdentifier = SPOriginalIssuers.GetIssuerIdentifier(userIdentityClaim.OriginalIssuer)) == null || string.IsNullOrEmpty(issuerIdentifier))
			{
				spclaim = null;
				ULS.SendTraceTag(6169356U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Missing the trusted provider name for user. User Claim: [{0}].", new object[] { userIdentityClaim.ToString(true) });
			}
			else if (null == (validTrustedLoginProvider = SPClaimProviderManager.GetValidTrustedLoginProvider(issuerIdentifier)))
			{
				spclaim = null;
			}
			else if (validTrustedLoginProvider.ClaimProvider == null)
			{
				spclaim = null;
				ULS.SendTraceTag(6169357U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Trusted login provider is missing claim provider. Trusted Login Provider: '{0}'.", new object[] { issuerIdentifier });
			}
			else if (!validTrustedLoginProvider.ClaimProvider.SupportsUserKey)
			{
				spclaim = userIdentityClaim;
				ULS.SendTraceTag(6169358U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Claim provider does not support user keys so using default value. Claim Provider: '{0}'.", new object[] { validTrustedLoginProvider.ClaimProvider.Name });
			}
			else if ((claimTypeForUserKey = validTrustedLoginProvider.ClaimProvider.GetClaimTypeForUserKey()) == null || string.IsNullOrEmpty(claimTypeForUserKey))
			{
				spclaim = null;
				ULS.SendTraceTag(6169359U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Claim provider is not reporting a claim type of user keys. Claim Provider: '{0}'.", new object[] { validTrustedLoginProvider.ClaimProvider.Name });
			}
			else if ((text = SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, validTrustedLoginProvider.Name)) == null)
			{
				spclaim = null;
				ULS.SendTraceTag(6169360U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Could not build original issue for claim provider. Claim Provider: '{0}'.", new object[] { validTrustedLoginProvider.ClaimProvider.Name });
			}
			else if (claimsIdentity != null && (singleClaim = claimsIdentity.Claims.GetSingleClaim(claimTypeForUserKey, text)) != null && !string.IsNullOrEmpty(singleClaim.Value))
			{
				ULS.SendTraceTag(6169361U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Getting user key for trusted user from claims identity. User: '{0}'.", new object[] { userIdentityClaim.Value });
				spclaim = singleClaim.CreateSPClaim();
				ULS.SendTraceTag(6169362U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got user key for trusted user from claims identity. User: '{0}'.", new object[] { userIdentityClaim.Value });
			}
			else if ((spclaim = validTrustedLoginProvider.ClaimProvider.UserKeyForEntity(userIdentityClaim)) == null)
			{
				spclaim = null;
				ULS.SendTraceTag(6169363U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Error getting the user key for trusted user. User: '{0}'.", new object[] { userIdentityClaim.Value });
			}
			else
			{
				ULS.SendTraceTag(6169364U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got user key for trusted user from claim provider. User: '{0}'.", new object[] { userIdentityClaim.Value });
			}
			if (spclaim != null)
			{
				ULS.SendTraceTag(6169365U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Found user key value for trusted user. User: '{0}', Value: '{1}'.", new object[] { userIdentityClaim.Value, spclaim.Value });
			}
			else
			{
				spclaim = userIdentityClaim;
				ULS.SendTraceTag(6169366U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Could not get user key for trusted user so going with default value. User Claim: [{0}].", new object[] { userIdentityClaim.ToString(true) });
			}
			return spclaim;
		}

		// Token: 0x060115CE RID: 71118 RVA: 0x006C25F8 File Offset: 0x006C07F8
		internal static SPClaim GetUserKeyClaim(IClaimsIdentity claimsIdentity, SPClaim userIdentityClaim)
		{
			if (userIdentityClaim == null)
			{
				ULS.SendTraceTag(6169367U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Incoming claim is null.");
				throw new ArgumentNullException("userIdentityClaim");
			}
			if (!SPClaimProviderManager.IsIdentityClaim(userIdentityClaim.ClaimType, userIdentityClaim.OriginalIssuer))
			{
				ULS.SendTraceTag(6169368U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Incoming claim is not identity claim. User Claim: [{0}].", new object[] { userIdentityClaim.ToString(true) });
				throw new ArgumentException(null, "userIdentityClaim");
			}
			SPOriginalIssuerType issuerType = SPOriginalIssuers.GetIssuerType(userIdentityClaim.OriginalIssuer);
			SPClaim spclaim;
			if (SPOriginalIssuerType.Windows == issuerType)
			{
				spclaim = SPClaimUserKeyUtility.GetUserKeyClaimForWindows(claimsIdentity, userIdentityClaim);
			}
			else if (SPOriginalIssuerType.Forms == issuerType)
			{
				spclaim = SPClaimUserKeyUtility.GetUserKeyClaimForForms(claimsIdentity, userIdentityClaim);
			}
			else
			{
				if (SPOriginalIssuerType.TrustedProvider != issuerType)
				{
					ULS.SendTraceTag(6169369U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Unknown claim original issuer type. User Claim: [{0}], IssuerType: '{1}'.", new object[]
					{
						userIdentityClaim.ToString(true),
						issuerType
					});
					throw new InvalidOperationException();
				}
				spclaim = SPClaimUserKeyUtility.GetUserKeyClaimForTrusted(claimsIdentity, userIdentityClaim);
			}
			return spclaim;
		}

		// Token: 0x060115CF RID: 71119 RVA: 0x006C26E4 File Offset: 0x006C08E4
		public static SPClaim GetUserKeyClaim(SPClaim userIdentityClaim)
		{
			if (userIdentityClaim == null)
			{
				ULS.SendTraceTag(6366486U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userIdentityClaim is null.");
				throw new ArgumentNullException("userIdentityClaim");
			}
			if (!SPClaimUserUtility.IsIdentityClaim(userIdentityClaim.ClaimType, userIdentityClaim.OriginalIssuer))
			{
				ULS.SendTraceTag(6366487U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userIdentityClaim is not identity claim. {0}.", new object[] { userIdentityClaim.ToString() });
				throw new ArgumentException(null, "userIdentityClaim");
			}
			IClaimsIdentity claimsIdentity;
			Claim claim;
			if ((HttpContext.Current == null || HttpContext.Current.User == null || (claimsIdentity = HttpContext.Current.User.Identity as IClaimsIdentity) == null || (claim = claimsIdentity.Claims.GetSingleClaim(userIdentityClaim.ClaimType, userIdentityClaim.OriginalIssuer)) == null || !string.Equals(claim.Value, userIdentityClaim.Value, StringComparison.OrdinalIgnoreCase)) && (Thread.CurrentPrincipal == null || (claimsIdentity = Thread.CurrentPrincipal.Identity as IClaimsIdentity) == null || (claim = claimsIdentity.Claims.GetSingleClaim(userIdentityClaim.ClaimType, userIdentityClaim.OriginalIssuer)) == null || !string.Equals(claim.Value, userIdentityClaim.Value, StringComparison.OrdinalIgnoreCase)))
			{
				claimsIdentity = null;
			}
			return SPClaimUserKeyUtility.GetUserKeyClaim(claimsIdentity, userIdentityClaim);
		}

		// Token: 0x060115D0 RID: 71120 RVA: 0x006C2810 File Offset: 0x006C0A10
		public static SPClaim GetUserKeyClaim(IClaimsIdentity identity)
		{
			if (identity == null)
			{
				ULS.SendTraceTag(6366488U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The identity is null.");
				throw new ArgumentNullException("identity");
			}
			if (!identity.IsAuthenticated)
			{
				ULS.SendTraceTag(6366489U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The identity is not authenticated.");
				throw new ArgumentException(null, "identity");
			}
			if (!SPClaimUserUtility.IsClaimUserNameSuffix(identity.Name))
			{
				ULS.SendTraceTag(6366490U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The identity is not in format we recognize. IdentityName: '{0}'.", new object[] { identity.Name });
				throw new ArgumentException(null, "identity");
			}
			SPClaim spclaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(identity.Name);
			return SPClaimUserKeyUtility.GetUserKeyClaim(identity, spclaim);
		}

		// Token: 0x060115D1 RID: 71121 RVA: 0x006C28C0 File Offset: 0x006C0AC0
		public static string GetUserKeyStringFromUserKeyClaim(SPClaim userKeyClaim)
		{
			if (userKeyClaim == null)
			{
				ULS.SendTraceTag(6366491U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userKeyClaim is null.");
				throw new ArgumentNullException("userKeyClaim");
			}
			if (!SPClaimUserKeyUtility.IsUserKeyClaim(userKeyClaim))
			{
				ULS.SendTraceTag(6366492U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userKeyClaim is not a user key claim.");
				throw new ArgumentException(null, "userKeyClaim");
			}
			return SPClaimEncodingManager.ConvertClaimToMembership(userKeyClaim.ClaimType, userKeyClaim.Value, userKeyClaim.ValueType, userKeyClaim.OriginalIssuer);
		}

		// Token: 0x060115D2 RID: 71122 RVA: 0x006C293C File Offset: 0x006C0B3C
		public static bool TryGetUserKeyString(IIdentity identity, out string userKey)
		{
			bool flag = false;
			userKey = null;
			try
			{
				if (identity == null)
				{
					ULS.SendTraceTag(19173580U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The identity is null.");
					flag = false;
				}
				else
				{
					IClaimsIdentity claimsIdentity = identity as IClaimsIdentity;
					if (claimsIdentity == null)
					{
						ULS.SendTraceTag(19173581U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Medium, "The identity is not a claims identity.");
						flag = false;
					}
					else
					{
						userKey = SPClaimUserKeyUtility.GetUserKeyString(claimsIdentity);
						flag = true;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19173582U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Exception getting user key string. Exception: '{0}'.", new object[] { ex.ToString() });
				flag = false;
			}
			return flag;
		}

		// Token: 0x060115D3 RID: 71123 RVA: 0x006C29D8 File Offset: 0x006C0BD8
		public static string GetUserKeyString(IClaimsIdentity identity)
		{
			if (identity == null)
			{
				ULS.SendTraceTag(6366493U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The identity is null.");
				throw new ArgumentNullException("identity");
			}
			if (!identity.IsAuthenticated)
			{
				ULS.SendTraceTag(6366494U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The identity is not authenticated.");
				throw new ArgumentException(null, "identity");
			}
			if (!SPClaimUserUtility.IsClaimUserNameSuffix(identity.Name))
			{
				ULS.SendTraceTag(6366495U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The identity is not in format we recognize. IdentityName: '{0}'.", new object[] { identity.Name });
				throw new ArgumentException(null, "identity");
			}
			SPClaim spclaim = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(identity.Name);
			SPClaim userKeyClaim = SPClaimUserKeyUtility.GetUserKeyClaim(identity, spclaim);
			return SPClaimEncodingManager.ConvertClaimToMembership(userKeyClaim.ClaimType, userKeyClaim.Value, userKeyClaim.ValueType, userKeyClaim.OriginalIssuer);
		}

		// Token: 0x060115D4 RID: 71124 RVA: 0x006C2AA8 File Offset: 0x006C0CA8
		public static string GetUserKeyString(string value)
		{
			if (value == null)
			{
				ULS.SendTraceTag(6366496U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is null.");
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(6366497U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is empty.");
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "value");
			}
			string providerName = SPUtility.GetProviderName(value);
			string text;
			if (string.Equals(providerName, "i", StringComparison.OrdinalIgnoreCase) && SPClaimUserUtility.IsClaimUserName(value))
			{
				SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(value);
				SPClaim userKeyClaim = SPClaimUserKeyUtility.GetUserKeyClaim(spclaim);
				text = SPClaimEncodingManager.ConvertClaimToMembership(userKeyClaim.ClaimType, userKeyClaim.Value, userKeyClaim.ValueType, userKeyClaim.OriginalIssuer);
			}
			else
			{
				if (!SPClaimUserUtility.IsClaimUserNameSuffix(value))
				{
					ULS.SendTraceTag(6366498U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is neither a claim user name nor a claim user name suffix. Value: '{0}'.", new object[] { value });
					throw new InvalidOperationException();
				}
				SPClaim spclaim2 = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(value);
				SPClaim userKeyClaim2 = SPClaimUserKeyUtility.GetUserKeyClaim(spclaim2);
				text = SPClaimEncodingManager.ConvertClaimToMembership(userKeyClaim2.ClaimType, userKeyClaim2.Value, userKeyClaim2.ValueType, userKeyClaim2.OriginalIssuer);
			}
			return text;
		}

		// Token: 0x060115D5 RID: 71125 RVA: 0x006C2BC8 File Offset: 0x006C0DC8
		public static string GetUserKeyString(SPOriginalIssuerType originalIssuerType, string originalIssuerIdentifier, string userKeyValue)
		{
			if (SPOriginalIssuerType.Windows != originalIssuerType && string.IsNullOrWhiteSpace(originalIssuerIdentifier))
			{
				ULS.SendTraceTag(6366499U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The originalIssuerIdentifier is null or empty.");
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "originalIssuerIdentifier");
			}
			if (userKeyValue == null)
			{
				ULS.SendTraceTag(6366528U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userKeyValue is null.");
				throw new ArgumentNullException("userKeyValue");
			}
			if (string.IsNullOrEmpty(userKeyValue))
			{
				ULS.SendTraceTag(6366529U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The userKeyValue is empty.");
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "userKeyValue");
			}
			SPClaim spclaim = null;
			if (originalIssuerType != SPOriginalIssuerType.Forms)
			{
				if (originalIssuerType != SPOriginalIssuerType.TrustedProvider)
				{
					if (originalIssuerType == SPOriginalIssuerType.Windows)
					{
						spclaim = new SPClaim(SPClaimTypes.PrimarySid, userKeyValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(originalIssuerType));
					}
					else
					{
						ULS.SendTraceTag(6366534U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Unknown claim original issuer type. OriginalIssuerIdentifier: '{0}'.", new object[] { originalIssuerIdentifier });
					}
				}
				else
				{
					SPTrustedLoginProvider validTrustedLoginProvider;
					if (null == (validTrustedLoginProvider = SPClaimProviderManager.GetValidTrustedLoginProvider(originalIssuerIdentifier)))
					{
						throw new ArgumentException(null, "originalIssuerIdentifier");
					}
					if (validTrustedLoginProvider.ClaimProvider == null)
					{
						ULS.SendTraceTag(6366530U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Trusted login provider is missing claim provider. Trusted Login Provider: '{0}'", new object[] { originalIssuerIdentifier });
						throw new ArgumentException(null, "originalIssuerIdentifier");
					}
					if (!validTrustedLoginProvider.ClaimProvider.SupportsUserKey)
					{
						spclaim = new SPClaim(validTrustedLoginProvider.IdentityClaimTypeInformation.MappedClaimType, userKeyValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(originalIssuerType, originalIssuerIdentifier));
						ULS.SendTraceTag(6366531U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Claim provider does not support user keys so using default value. Claim Provider: '{0}'", new object[] { validTrustedLoginProvider.ClaimProvider.Name });
					}
					else
					{
						string claimTypeForUserKey;
						if ((claimTypeForUserKey = validTrustedLoginProvider.ClaimProvider.GetClaimTypeForUserKey()) == null || string.IsNullOrEmpty(claimTypeForUserKey))
						{
							ULS.SendTraceTag(6366532U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Claim provider is not reporting a claim type of user keys. Claim Provider: '{0}'", new object[] { validTrustedLoginProvider.ClaimProvider.Name });
							throw new ArgumentException(null, "originalIssuerIdentifier");
						}
						spclaim = new SPClaim(claimTypeForUserKey, userKeyValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(originalIssuerType, originalIssuerIdentifier));
						ULS.SendTraceTag(6366533U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Got user key for trusted user.");
					}
				}
			}
			else
			{
				spclaim = new SPClaim(SPClaimTypes.ProviderUserKey, userKeyValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(originalIssuerType, originalIssuerIdentifier));
			}
			if (spclaim != null)
			{
				string text = SPClaimEncodingManager.ConvertClaimToMembership(spclaim.ClaimType, spclaim.Value, spclaim.ValueType, spclaim.OriginalIssuer);
				ULS.SendTraceTag(6366535U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Build user key value for user. Value: '{0}'.", new object[] { text });
				return text;
			}
			ULS.SendTraceTag(6366536U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Could not get user key string for user so throwing exeption. OriginalIssuerType:'{0}', OriginalIssuerIdentifier: '{1}', UserKeyValue: '{2}'.", new object[] { originalIssuerType, originalIssuerIdentifier, userKeyValue });
			throw new InvalidOperationException();
		}

		// Token: 0x060115D6 RID: 71126 RVA: 0x006C2EA4 File Offset: 0x006C10A4
		private static SPClaim BuildUserKeyClaimFromClaimValueForWindows(SPIisSettings settings, string value)
		{
			if (settings == null)
			{
				ULS.SendTraceTag(8390402U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The settings is null.");
				throw new ArgumentNullException("settings");
			}
			if (!settings.UseWindowsClaimsAuthenticationProvider)
			{
				ULS.SendTraceTag(8390403U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The settings don't include windows based claims auth.");
				throw new InvalidOperationException();
			}
			if (value == null)
			{
				ULS.SendTraceTag(8390404U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is null.");
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrWhiteSpace(value))
			{
				ULS.SendTraceTag(8390405U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is empty.");
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "value");
			}
			return SPActiveDirectoryClaimProvider.CreateUserKeyClaim(value);
		}

		// Token: 0x060115D7 RID: 71127 RVA: 0x006C2F60 File Offset: 0x006C1160
		private static SPClaim BuildUserKeyClaimFromClaimValueForForms(SPIisSettings settings, string value)
		{
			if (settings == null)
			{
				ULS.SendTraceTag(8390406U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The settings is null.");
				throw new ArgumentNullException("settings");
			}
			if (!settings.UseFormsClaimsAuthenticationProvider)
			{
				ULS.SendTraceTag(8390407U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The settings don't include forms based claims auth.");
				throw new InvalidOperationException();
			}
			if (value == null)
			{
				ULS.SendTraceTag(8390408U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is null.");
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrWhiteSpace(value))
			{
				ULS.SendTraceTag(8390409U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is empty.");
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "value");
			}
			SPClaim spclaim;
			if (SPMembershipUserKeyType.ProviderUserKey != SPClaimUserKeyUtility.GetFormsUserKeyConfigurationType())
			{
				spclaim = new SPClaim(SPFormsClaimProvider.FormsUserClaimType, value, SPFormsClaimProvider.FormsUserClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, settings.FormsClaimsAuthenticationProvider.MembershipProvider));
			}
			else
			{
				spclaim = new SPClaim(SPClaimTypes.ProviderUserKey, value, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, settings.FormsClaimsAuthenticationProvider.MembershipProvider));
			}
			return spclaim;
		}

		// Token: 0x060115D8 RID: 71128 RVA: 0x006C3068 File Offset: 0x006C1268
		public static SPClaim BuildUserKeyClaimFromFormsClaimValue(string formsClaimValue)
		{
			if (formsClaimValue == null)
			{
				ULS.SendTraceTag(9319316U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The formsClaimValue is null.");
				throw new ArgumentNullException("formsClaimValue");
			}
			if (string.IsNullOrWhiteSpace(formsClaimValue))
			{
				ULS.SendTraceTag(9319317U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The formsClaimValue is empty.");
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "formsClaimValue");
			}
			Uri currentContextUri = SPClaimUserKeyUtility.GetCurrentContextUri();
			if (!(null != currentContextUri))
			{
				ULS.SendTraceTag(9319322U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The current context is null.");
				throw new InvalidOperationException(SPResource.GetString("CurrentContextUriNotFound", new object[0]));
			}
			SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(currentContextUri, false);
			if (settingsForContext == null)
			{
				ULS.SendTraceTag(9319321U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The SPIisSettings is null.");
				throw new InvalidOperationException(SPResource.GetString("IISSettingsNotFound", new object[0]));
			}
			if (!settingsForContext.UseFormsClaimsAuthenticationProvider)
			{
				ULS.SendTraceTag(9319318U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The settings don't include forms based claims auth.");
				throw new SPClaimProviderException(SPResource.GetString("ClaimProviderExceptionNoSuchClaimProvider", new object[0]));
			}
			SPClaim spclaim;
			if (SPMembershipUserKeyType.ProviderUserKey != SPClaimUserKeyUtility.GetFormsUserKeyConfigurationType())
			{
				ULS.SendTraceTag(9319319U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Using SPFormsClaimProvider.FormsUserClaimType as claim type.");
				spclaim = new SPClaim(SPFormsClaimProvider.FormsUserClaimType, formsClaimValue, SPFormsClaimProvider.FormsUserClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, settingsForContext.FormsClaimsAuthenticationProvider.MembershipProvider));
			}
			else
			{
				ULS.SendTraceTag(9319320U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Using SPClaimTypes.ProviderUserKey as claim type.");
				spclaim = new SPClaim(SPClaimTypes.ProviderUserKey, formsClaimValue, SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, settingsForContext.FormsClaimsAuthenticationProvider.MembershipProvider));
			}
			return spclaim;
		}

		// Token: 0x060115D9 RID: 71129 RVA: 0x006C3208 File Offset: 0x006C1408
		private static SPClaim BuildUserKeyClaimFromClaimValueForTrusted(SPIisSettings settings, string value)
		{
			if (settings == null)
			{
				ULS.SendTraceTag(8390410U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The settings is null.");
				throw new ArgumentNullException("settings");
			}
			if (!settings.UseSingleTrustedClaimsAuthenticationProvider)
			{
				ULS.SendTraceTag(8390411U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The settings don't include a single login provider for trusted based claims auth .");
				throw new InvalidOperationException();
			}
			if (value == null)
			{
				ULS.SendTraceTag(8390412U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is null.");
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrWhiteSpace(value))
			{
				ULS.SendTraceTag(8390413U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is empty.");
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "value");
			}
			SPTrustedLoginProvider loginProvider = settings.SingleTrustedClaimsAuthenticationProvider.LoginProvider;
			if (null == loginProvider)
			{
				ULS.SendTraceTag(8390414U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The settings don't include trusted based claims auth.");
				throw new InvalidOperationException();
			}
			if (loginProvider.ClaimProvider == null)
			{
				ULS.SendTraceTag(8390415U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Trusted login provider is missing claim provider. Trusted Login Provider: '{0}'.", new object[] { loginProvider.Name });
				throw new InvalidOperationException();
			}
			SPClaim spclaim = null;
			string text = SPOriginalIssuers.Format(SPOriginalIssuerType.TrustedProvider, loginProvider.Name);
			string claimTypeForUserKey;
			if (!loginProvider.ClaimProvider.SupportsUserKey)
			{
				ULS.SendTraceTag(8390416U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Claim provider does not support user keys so building user name claim. Claim Provider: '{0}'.", new object[] { loginProvider.ClaimProvider.Name });
				spclaim = new SPClaim(loginProvider.IdentityClaimTypeInformation.MappedClaimType, value, SPClaimValueTypes.String, text);
			}
			else if ((claimTypeForUserKey = loginProvider.ClaimProvider.GetClaimTypeForUserKey()) == null || string.IsNullOrEmpty(claimTypeForUserKey))
			{
				ULS.SendTraceTag(8390417U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Claim provider is not reporting a claim type of user keys. Claim Provider: '{0}'.", new object[] { loginProvider.ClaimProvider.Name });
			}
			else
			{
				ULS.SendTraceTag(8390418U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Verbose, "Claim provider supports user key claims so building user key claim. Claim Provider: '{0}'.", new object[] { loginProvider.ClaimProvider.Name });
				spclaim = new SPClaim(claimTypeForUserKey, value, SPClaimValueTypes.String, text);
			}
			return spclaim;
		}

		// Token: 0x060115DA RID: 71130 RVA: 0x006C3414 File Offset: 0x006C1614
		internal static SPClaim BuildUserKeyClaimFromClaimValue(Uri context, string value)
		{
			return SPClaimUserKeyUtility.BuildUserKeyClaimFromClaimValue(context, value, true, true, true);
		}

		// Token: 0x060115DB RID: 71131 RVA: 0x006C3420 File Offset: 0x006C1620
		public static SPClaim BuildUserKeyClaimFromClaimValue(Uri context, string value, bool supportWindows, bool supportForms, bool supportTrusted)
		{
			if (null == context)
			{
				ULS.SendTraceTag(8390419U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The context is null.");
				throw new ArgumentNullException("context");
			}
			if (value == null)
			{
				ULS.SendTraceTag(8390420U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is null.");
				throw new ArgumentNullException("value");
			}
			if (string.IsNullOrWhiteSpace(value))
			{
				ULS.SendTraceTag(8390421U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The value is empty.");
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "value");
			}
			if (!supportWindows && !supportForms && !supportTrusted)
			{
				ULS.SendTraceTag(8390422U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "None authentication type is supported.");
				throw new InvalidOperationException("None authentication type is supported.");
			}
			SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(context, false);
			if (settingsForContext == null)
			{
				ULS.SendTraceTag(8390423U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "Can't find a matching webapp and zone. Context: '{0}'.", new object[] { context });
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Can't find a matching webapp and zone. Context: '{0}'.", new object[] { context }));
			}
			SPClaim spclaim;
			if (supportWindows && settingsForContext.OnlyUseWindowsClaimsAuthenticationProvider)
			{
				spclaim = SPClaimUserKeyUtility.BuildUserKeyClaimFromClaimValueForWindows(settingsForContext, value);
			}
			else if (supportForms && settingsForContext.OnlyUseFormsClaimsAuthenticationProvider)
			{
				spclaim = SPClaimUserKeyUtility.BuildUserKeyClaimFromClaimValueForForms(settingsForContext, value);
			}
			else
			{
				if (!supportTrusted || !settingsForContext.OnlyUseTrustedClaimsAuthenticationProvider || !settingsForContext.UseSingleTrustedClaimsAuthenticationProvider)
				{
					ULS.SendTraceTag(8390424U, ULSCat.msoulscat_WSS_UserKey, ULSTraceLevel.Unexpected, "The webapp and zone are not a mode where we can infer claims authenticaiton mode. Context: '{0}'.", new object[] { context });
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The webapp and zone are not a mode where we can infer claims authenticaiton mode. Context: '{0}'.", new object[] { context }));
				}
				spclaim = SPClaimUserKeyUtility.BuildUserKeyClaimFromClaimValueForTrusted(settingsForContext, value);
			}
			return spclaim;
		}

		// Token: 0x060115DC RID: 71132 RVA: 0x006C35C4 File Offset: 0x006C17C4
		private static Uri GetCurrentContextUri()
		{
			Uri uri = null;
			if (SPClaimsOperationContext.Current != null)
			{
				uri = SPClaimsOperationContext.Current.Uri;
			}
			else if (HttpContext.Current != null)
			{
				uri = SPAlternateUrl.ContextUri;
			}
			return uri;
		}

		// Token: 0x0400B74A RID: 46922
		private static bool? s_IsOnlineDeployment;

		// Token: 0x0400B74B RID: 46923
		private static object s_IsOnlineDeploymentLock = new object();

		// Token: 0x0400B74C RID: 46924
		private static bool? s_AllowNonUserKeyScenarios;

		// Token: 0x0400B74D RID: 46925
		private static object s_AllowNonUserKeyScenariosLock = new object();
	}
}
