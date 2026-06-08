using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001032 RID: 4146
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAllUserClaimProvider : SPClaimProvider
	{
		// Token: 0x0600A7CA RID: 42954 RVA: 0x0043E8F3 File Offset: 0x0043CAF3
		public SPAllUserClaimProvider(string displayName)
			: base(displayName)
		{
		}

		// Token: 0x0600A7CB RID: 42955 RVA: 0x0043E8FC File Offset: 0x0043CAFC
		private static bool GetClaimVisibilitySetting(string siteSubscriptionKey, SPSiteSubscription siteSubscription, bool defaultValue)
		{
			bool flag = defaultValue;
			try
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
				if (settings != null)
				{
					ULS.SendTraceTag(5571745U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Getting property from site subscription. Key: '{0}'.", new object[] { siteSubscriptionKey });
					string text;
					if (!settings.TryGetProperty(siteSubscriptionKey, out text))
					{
						flag = defaultValue;
						ULS.SendTraceTag(5571746U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Try get property failed. Using default value. Key: '{0}'.", new object[] { siteSubscriptionKey });
					}
					else if (!bool.TryParse(text, out flag))
					{
						ULS.SendTraceTag(5571747U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Parsing property to boolean failed. Using default value. Key: '{0}', StringValue: '{1}'.", new object[] { siteSubscriptionKey, text });
						flag = defaultValue;
					}
					ULS.SendTraceTag(5571776U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Returing property from site subscription. Key: '{0}', Value: '{1}'.", new object[] { siteSubscriptionKey, flag });
				}
				else
				{
					flag = defaultValue;
					ULS.SendTraceTag(5571777U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Settings from site settings manager is null. Using default value. Key: '{0}' Default: '{1}'.", new object[] { siteSubscriptionKey, defaultValue });
				}
			}
			catch (Exception ex)
			{
				flag = defaultValue;
				ULS.SendTraceTag(5571778U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception from site settings manager. Using default value. Key: '{0}', Default: '{1}', Exception '{2}'.", new object[] { siteSubscriptionKey, defaultValue, ex });
			}
			return flag;
		}

		// Token: 0x0600A7CC RID: 42956 RVA: 0x0043EA64 File Offset: 0x0043CC64
		internal static void GetClaimVisibilitySettings(Guid siteSubscriptionId, out bool bEveryoneClaimDisabled, out bool bAllUserClaimDisabled)
		{
			bEveryoneClaimDisabled = false;
			bAllUserClaimDisabled = false;
			if (siteSubscriptionId == Guid.Empty)
			{
				return;
			}
			try
			{
				SPSiteSubscriptionIdentifier spsiteSubscriptionIdentifier = new SPSiteSubscriptionIdentifier(siteSubscriptionId);
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(spsiteSubscriptionIdentifier, true);
				if (settings != null)
				{
					ULS.SendTraceTag(22878031U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "GetClaimVisibilitySettings processing settings.");
					bEveryoneClaimDisabled = !SPAllUserClaimProvider.GetSetting(settings, siteSubscriptionId, "EveryoneClaimEnabled", SPCollaborationTypesHelper.GetEveryoneClaimEnabledDefaultValue(siteSubscriptionId));
					bAllUserClaimDisabled = !SPAllUserClaimProvider.GetSetting(settings, siteSubscriptionId, "AllUserClaimEnabled", SPCollaborationTypesHelper.GetAllUserClaimEnabledDefaultValue(siteSubscriptionId));
					ULS.SendTraceTag(22878032U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "GetClaimVisibilitySettings Tenant: '{0}', EveryoneClaimDisabled: '{1}' AllUserClaimDisabled: '{2}'.", new object[] { siteSubscriptionId, bEveryoneClaimDisabled, bAllUserClaimDisabled });
				}
				else
				{
					ULS.SendTraceTag(22878033U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Settings from site settings manager is null.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22878034U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Exception from site settings manager. Exception '{0}'.", new object[] { ex });
			}
		}

		// Token: 0x0600A7CD RID: 42957 RVA: 0x0043EB6C File Offset: 0x0043CD6C
		private static bool GetSetting(SPSiteSubscriptionSettings settings, Guid siteSubscriptionId, string siteSubscriptionKey, bool defaultValue)
		{
			bool flag = defaultValue;
			string text;
			if (!settings.TryGetProperty(siteSubscriptionKey, out text))
			{
				flag = defaultValue;
				ULS.SendTraceTag(22878035U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Try get property failed for siteSubscriptionId {0}, {1} defaulting to {2}", new object[] { siteSubscriptionId, siteSubscriptionKey, flag });
			}
			else if (!bool.TryParse(text, out flag))
			{
				ULS.SendTraceTag(22878036U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Parse site settings failed, {0}, {1}  is {2} in site settings manager", new object[] { siteSubscriptionId, siteSubscriptionKey, text });
				flag = defaultValue;
			}
			return flag;
		}

		// Token: 0x0600A7CE RID: 42958 RVA: 0x0043EBFC File Offset: 0x0043CDFC
		internal static bool IsEveryoneClaimEnabledInTenantSetting(Uri context)
		{
			bool flag = true;
			try
			{
				using (SPSite spsite = new SPSite(context.OriginalString, SPUserToken.SystemAccount))
				{
					flag = SPAllUserClaimProvider.GetClaimVisibilitySetting("EveryoneClaimEnabled", spsite.SiteSubscription, SPCollaborationTypesHelper.GetEveryoneClaimEnabledDefaultValue(spsite.SiteSubscription));
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5571779U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't get settings from site settings manager. Exception: {0}", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x0600A7CF RID: 42959 RVA: 0x0043EC88 File Offset: 0x0043CE88
		internal static bool IsClaimEveryone(SPClaim claim)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19800099U), ULSCat.msoulscat_WSS_ClaimsAuthentication, "claim", claim);
			bool flag = false;
			if (SPClaimTypes.Equals(SPClaimTypes.IsAuthenticated, claim.ClaimType) && SPClaimValueTypes.Equals(SPClaimValueTypes.String, claim.ValueType) && SPClaim.EqualClaimValues("True", claim.Value) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, claim.OriginalIssuer))
			{
				flag = true;
			}
			ULS.SendTraceTag(19800128U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Checking if claim is Everyone claim. claim: '{0}', result: '{1}'.", new object[]
			{
				claim.ToString(true),
				flag
			});
			return flag;
		}

		// Token: 0x0600A7D0 RID: 42960 RVA: 0x0043ED2A File Offset: 0x0043CF2A
		internal static SPUser EveryoneExceptExternalUsersClaim(SPWeb web)
		{
			if (web == null || web.Site.SiteSubscription == null)
			{
				return null;
			}
			return null;
		}

		// Token: 0x0600A7D1 RID: 42961 RVA: 0x0043ED3F File Offset: 0x0043CF3F
		internal static bool IsConvertToEveryoneExceptExternalUsers(SPWeb web, string loginName)
		{
			return (web == null || string.IsNullOrEmpty(loginName) || web.Site.SiteSubscription == null) && false;
		}

		// Token: 0x0600A7D2 RID: 42962 RVA: 0x0043ED5C File Offset: 0x0043CF5C
		internal static bool IsConvertToEveryoneExceptExternalUsers(string loginName, bool bEveryoneClaimDisabled, bool bAllUserClaimDisabled)
		{
			return false;
		}

		// Token: 0x0600A7D3 RID: 42963 RVA: 0x0043ED60 File Offset: 0x0043CF60
		private static bool IsAllUserClaimEnabledInTenantSetting(Uri context)
		{
			bool flag = true;
			if (context == null)
			{
				ULS.SendTraceTag(6874003U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Context URI was null");
			}
			try
			{
				using (SPSite spsite = new SPSite(context.OriginalString, SPUserToken.SystemAccount))
				{
					flag = SPAllUserClaimProvider.GetClaimVisibilitySetting("AllUserClaimEnabled", spsite.SiteSubscription, SPCollaborationTypesHelper.GetAllUserClaimEnabledDefaultValue(spsite.SiteSubscription));
				}
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(6874004U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't get the SPSite for uri. Uri:'{0}', Exception: '{1}'", new object[] { context.OriginalString, ex });
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(6874005U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't get AllUserClaimEnabled value from site settings manager. Exception: '{0}'", new object[] { ex2 });
			}
			return flag;
		}

		// Token: 0x0600A7D4 RID: 42964 RVA: 0x0043EE4C File Offset: 0x0043D04C
		internal static bool IsAllUserClaimEnabledInTenantSetting(SPWeb web)
		{
			bool flag = true;
			try
			{
				flag = SPAllUserClaimProvider.GetClaimVisibilitySetting("AllUserClaimEnabled", web.Site.SiteSubscription, SPCollaborationTypesHelper.GetAllUserClaimEnabledDefaultValue(web.Site.SiteSubscription));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22929929U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't get AllUserClaimEnabled value from site settings manager. Exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x0600A7D5 RID: 42965 RVA: 0x0043EEBC File Offset: 0x0043D0BC
		internal static bool IsAllUserClaimEnabledInTenantSetting(SPSite site)
		{
			bool flag = true;
			try
			{
				flag = SPAllUserClaimProvider.GetClaimVisibilitySetting("AllUserClaimEnabled", site.SiteSubscription, SPCollaborationTypesHelper.GetAllUserClaimEnabledDefaultValue(site.SiteSubscription));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22947460U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't get AllUserClaimEnabled value from site settings manager. Exception: '{0}'.", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x0600A7D6 RID: 42966 RVA: 0x0043EF20 File Offset: 0x0043D120
		private void GetAllPossiblePickerEntitiesForIisSettings(SPIisSettings iisSettings, ref Dictionary<string, PickerEntity> results)
		{
			if (iisSettings != null && iisSettings.ClaimsAuthenticationProviders != null && results != null)
			{
				foreach (SPAuthenticationProvider spauthenticationProvider in iisSettings.ClaimsAuthenticationProviders)
				{
					if (spauthenticationProvider is SPWindowsAuthenticationProvider)
					{
						SPClaim spclaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Windows, null);
						string text = spclaim.ToEncodedString();
						if (!results.ContainsKey(text))
						{
							string text2 = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("AllUserClaimValue", new object[0]), new object[] { spclaim.Value });
							results.Add(text, this.CreatePickerEntity(spclaim, text2));
							continue;
						}
					}
					SPFormsAuthenticationProvider spformsAuthenticationProvider = spauthenticationProvider as SPFormsAuthenticationProvider;
					if (spformsAuthenticationProvider != null)
					{
						SPClaim spclaim2 = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Forms, spformsAuthenticationProvider.MembershipProvider);
						string text3 = spclaim2.ToEncodedString();
						if (!results.ContainsKey(text3))
						{
							string text4 = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("AllUserClaimValue", new object[0]), new object[] { spformsAuthenticationProvider.MembershipProvider });
							results.Add(text3, this.CreatePickerEntity(spclaim2, text4));
							continue;
						}
					}
					SPTrustedAuthenticationProvider sptrustedAuthenticationProvider = spauthenticationProvider as SPTrustedAuthenticationProvider;
					if (sptrustedAuthenticationProvider != null)
					{
						SPClaim spclaim3 = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Trusted, sptrustedAuthenticationProvider.LoginProviderName);
						string text5 = spclaim3.ToEncodedString();
						if (!results.ContainsKey(text5))
						{
							string text6 = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("AllUserClaimValue", new object[0]), new object[] { sptrustedAuthenticationProvider.LoginProvider.DisplayName });
							results.Add(text5, this.CreatePickerEntity(spclaim3, text6));
						}
					}
				}
			}
		}

		// Token: 0x0600A7D7 RID: 42967 RVA: 0x0043F0F4 File Offset: 0x0043D2F4
		private List<PickerEntity> GetAllPossiblePickerEntities(Uri context, string[] entityTypes, bool allZones, bool unrestricted, bool excludeEveryone, bool excludeAllUser)
		{
			List<PickerEntity> list = new List<PickerEntity>();
			if (SPClaimProvider.EntityTypesContain(entityTypes, SPClaimEntityTypes.SecurityGroup))
			{
				SPWebApplication spwebApplication = null;
				SPUrlZone spurlZone = SPUrlZone.Default;
				SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(context, false, out spwebApplication, out spurlZone);
				if (!excludeEveryone)
				{
					SPClaim spclaim = SPAllUserClaimProvider.CreateAuthenticatedUserClaim(true);
					list.Add(this.CreatePickerEntity(spclaim, SPResource.GetVersionedString15("AllUsersAuthenticatedClaimValue", new object[0])));
				}
				if (spwebApplication.UseClaimsAuthentication)
				{
					if (!excludeAllUser)
					{
						Dictionary<string, PickerEntity> dictionary = new Dictionary<string, PickerEntity>();
						if (allZones)
						{
							using (Dictionary<SPUrlZone, SPIisSettings>.ValueCollection.Enumerator enumerator = spwebApplication.IisSettings.Values.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									SPIisSettings spiisSettings = enumerator.Current;
									this.GetAllPossiblePickerEntitiesForIisSettings(spiisSettings, ref dictionary);
								}
								goto IL_00B2;
							}
						}
						this.GetAllPossiblePickerEntitiesForIisSettings(settingsForContext, ref dictionary);
						IL_00B2:
						if (dictionary.Count > 1 || unrestricted)
						{
							list.AddRange(dictionary.Values);
						}
					}
				}
				else
				{
					if (!excludeEveryone && !excludeAllUser)
					{
						SPClaim spclaim2 = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Windows, null);
						string text = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("AllUserClaimValue", new object[0]), new object[] { spclaim2.Value });
						list.Add(this.CreatePickerEntity(spclaim2, text));
					}
					SPAdministrationWebApplication spadministrationWebApplication = SPWebApplication.Lookup(context) as SPAdministrationWebApplication;
					if (spadministrationWebApplication != null)
					{
						foreach (object obj in Membership.Providers)
						{
							MembershipProvider membershipProvider = (MembershipProvider)obj;
							SPClaim spclaim2 = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Forms, membershipProvider.Name);
							string text = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("AllUserClaimValue", new object[0]), new object[] { membershipProvider.Name });
							list.Add(this.CreatePickerEntity(spclaim2, text));
						}
						foreach (SPTrustedLoginProvider sptrustedLoginProvider in SPSecurityTokenServiceManager.Local.TrustedLoginProviders)
						{
							SPClaim spclaim2 = SPAllUserClaimProvider.CreateIdentityProviderClaim(SPIdentityProviderTypes.Trusted, sptrustedLoginProvider.Name);
							string text = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("AllUserClaimValue", new object[0]), new object[] { sptrustedLoginProvider.DisplayName });
							list.Add(this.CreatePickerEntity(spclaim2, text));
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0600A7D8 RID: 42968 RVA: 0x0043F388 File Offset: 0x0043D588
		private PickerEntity CreatePickerEntity(SPClaim claim, string displayName)
		{
			PickerEntity pickerEntity = base.CreatePickerEntity();
			pickerEntity.Claim = claim;
			pickerEntity.EntityType = SPClaimEntityTypes.SecurityGroup;
			pickerEntity.EntityGroupName = SPResource.GetString("ClaimProvider_EntityGroupDisplayName_SecurityGroup", new object[0]);
			pickerEntity.DisplayText = displayName;
			pickerEntity.IsResolved = true;
			return pickerEntity;
		}

		// Token: 0x0600A7D9 RID: 42969 RVA: 0x0043F3D4 File Offset: 0x0043D5D4
		internal static bool IsClaimResolvable(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			bool flag = false;
			if (SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, claim.ClaimType) && SPClaimValueTypes.Equals(SPClaimValueTypes.String, claim.ValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, claim.OriginalIssuer))
			{
				flag = true;
			}
			if (SPClaimTypes.Equals(SPClaimTypes.IsAuthenticated, claim.ClaimType) && SPClaimValueTypes.Equals(SPClaimValueTypes.String, claim.ValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, claim.OriginalIssuer))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600A7DA RID: 42970 RVA: 0x0043F45C File Offset: 0x0043D65C
		private void FillResolve(Uri context, string[] entityTypes, bool allZones, string resolveInput, List<PickerEntity> resolved)
		{
			bool flag = !SPAllUserClaimProvider.IsEveryoneClaimEnabledInTenantSetting(context);
			bool flag2 = !SPAllUserClaimProvider.IsAllUserClaimEnabledInTenantSetting(context);
			List<PickerEntity> allPossiblePickerEntities = this.GetAllPossiblePickerEntities(context, entityTypes, allZones, true, flag, flag2);
			if (allPossiblePickerEntities != null)
			{
				foreach (PickerEntity pickerEntity in allPossiblePickerEntities)
				{
					if (pickerEntity.DisplayText.IndexOf(resolveInput, StringComparison.CurrentCultureIgnoreCase) >= 0)
					{
						resolved.Add(pickerEntity);
					}
				}
			}
		}

		// Token: 0x0600A7DB RID: 42971 RVA: 0x0043F4E4 File Offset: 0x0043D6E4
		private void FillResolve(Uri context, string[] entityTypes, bool allZones, SPClaim resolveInput, List<PickerEntity> resolved)
		{
			if (SPAllUserClaimProvider.IsClaimResolvable(resolveInput))
			{
				List<PickerEntity> allPossiblePickerEntities = this.GetAllPossiblePickerEntities(context, entityTypes, allZones, true, false, false);
				if (allPossiblePickerEntities != null)
				{
					foreach (PickerEntity pickerEntity in allPossiblePickerEntities)
					{
						if (pickerEntity.Claim.Equals(resolveInput))
						{
							resolved.Add(pickerEntity);
						}
					}
				}
			}
		}

		// Token: 0x0600A7DC RID: 42972 RVA: 0x0043F55C File Offset: 0x0043D75C
		private void FillSearch(Uri context, string[] entityTypes, bool allZones, string searchPattern, SPProviderHierarchyTree searchTree)
		{
			bool flag = !SPAllUserClaimProvider.IsEveryoneClaimEnabledInTenantSetting(context);
			bool flag2 = !SPAllUserClaimProvider.IsAllUserClaimEnabledInTenantSetting(context);
			List<PickerEntity> allPossiblePickerEntities = this.GetAllPossiblePickerEntities(context, entityTypes, allZones, false, flag, flag2);
			if (allPossiblePickerEntities != null)
			{
				foreach (PickerEntity pickerEntity in allPossiblePickerEntities)
				{
					if (pickerEntity.DisplayText.IndexOf(searchPattern, StringComparison.CurrentCultureIgnoreCase) >= 0)
					{
						searchTree.AddEntity(pickerEntity);
					}
				}
			}
		}

		// Token: 0x170032F6 RID: 13046
		// (get) Token: 0x0600A7DD RID: 42973 RVA: 0x0043F5E4 File Offset: 0x0043D7E4
		public override string Name
		{
			get
			{
				return SPClaimProviderNames.AllUsers;
			}
		}

		// Token: 0x170032F7 RID: 13047
		// (get) Token: 0x0600A7DE RID: 42974 RVA: 0x0043F5EB File Offset: 0x0043D7EB
		public override bool SupportsEntityInformation
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170032F8 RID: 13048
		// (get) Token: 0x0600A7DF RID: 42975 RVA: 0x0043F5EE File Offset: 0x0043D7EE
		public override bool SupportsHierarchy
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170032F9 RID: 13049
		// (get) Token: 0x0600A7E0 RID: 42976 RVA: 0x0043F5F1 File Offset: 0x0043D7F1
		public override bool SupportsResolve
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170032FA RID: 13050
		// (get) Token: 0x0600A7E1 RID: 42977 RVA: 0x0043F5F4 File Offset: 0x0043D7F4
		public override bool SupportsSearch
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600A7E2 RID: 42978 RVA: 0x0043F5F8 File Offset: 0x0043D7F8
		internal PickerEntity[] ResolveMultiZone(Uri context, string[] entityTypes, SPClaim resolveInput)
		{
			if (!this.SupportsResolve)
			{
				throw new NotImplementedException();
			}
			if (null == context)
			{
				throw new ArgumentNullException("context");
			}
			if (resolveInput == null)
			{
				throw new ArgumentNullException("resolveInput");
			}
			List<PickerEntity> list = new List<PickerEntity>();
			using (new SPMonitoredScope("SPClaimProvider.FillResolveClaim()"))
			{
				try
				{
					this.FillResolve(context, entityTypes, true, resolveInput, list);
				}
				catch (Exception ex)
				{
					ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(this.Name, "SPClaimProvider.FillResolveClaim()", ex.Message);
					throw;
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600A7E3 RID: 42979 RVA: 0x0043F6A0 File Offset: 0x0043D8A0
		internal PickerEntity[] ResolveMultiZone(Uri context, string[] entityTypes, string resolveInput)
		{
			if (!this.SupportsResolve)
			{
				throw new NotImplementedException();
			}
			if (null == context)
			{
				throw new ArgumentNullException("context");
			}
			if (resolveInput == null)
			{
				throw new ArgumentNullException("resolveInput");
			}
			List<PickerEntity> list = new List<PickerEntity>();
			using (new SPMonitoredScope("SPClaimProvider.FillResolve()"))
			{
				try
				{
					this.FillResolve(context, entityTypes, true, resolveInput, list);
				}
				catch (Exception ex)
				{
					ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(this.Name, "SPClaimProvider.FillResolve()", ex.Message);
					throw;
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600A7E4 RID: 42980 RVA: 0x0043F748 File Offset: 0x0043D948
		internal SPProviderHierarchyTree SearchMultiZone(Uri context, string[] entityTypes, string searchPattern, string hierarchyNodeID, int maxCount)
		{
			if (!this.SupportsSearch)
			{
				throw new NotImplementedException();
			}
			if (null == context)
			{
				throw new ArgumentNullException("context");
			}
			if (searchPattern == null)
			{
				throw new ArgumentNullException("searchPattern");
			}
			if (maxCount < 0)
			{
				throw new ArgumentOutOfRangeException("maxCount");
			}
			SPProviderHierarchyTree spproviderHierarchyTree = base.CreateSPProviderHierarchyTree(hierarchyNodeID);
			using (new SPMonitoredScope("SPClaimProvider.FillSearch()"))
			{
				if (maxCount != 0)
				{
					try
					{
						this.FillSearch(context, entityTypes, false, searchPattern, spproviderHierarchyTree);
					}
					catch (Exception ex)
					{
						ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(this.Name, "SPClaimProvider.FillSearch()", ex.Message);
						throw;
					}
				}
			}
			base.TestSPProviderHierarchyTreeValidity(spproviderHierarchyTree, hierarchyNodeID);
			return spproviderHierarchyTree;
		}

		// Token: 0x0600A7E5 RID: 42981 RVA: 0x0043F80C File Offset: 0x0043DA0C
		protected override SPClaim CreateClaimForArguments(SPClaimArguments arguments)
		{
			if (arguments == null)
			{
				throw new ArgumentNullException("arguments");
			}
			SPAllUsersClaimArguments spallUsersClaimArguments;
			if ((spallUsersClaimArguments = arguments as SPAllUsersClaimArguments) == null)
			{
				return null;
			}
			SPClaim spclaim = null;
			if (spallUsersClaimArguments.IdentityProviderType != null)
			{
				spclaim = SPAllUserClaimProvider.CreateIdentityProviderClaim(spallUsersClaimArguments.IdentityProviderType, spallUsersClaimArguments.IdentityProviderName);
			}
			else if (spallUsersClaimArguments.IncludeShareByEmailGuestUsers || !spallUsersClaimArguments.AuthenticatedUsers)
			{
				spclaim = SPAllUserClaimProvider.CreateAuthenticatedUserClaim(spallUsersClaimArguments.AuthenticatedUsers);
			}
			return spclaim;
		}

		// Token: 0x0600A7E6 RID: 42982 RVA: 0x0043F870 File Offset: 0x0043DA70
		protected override void FillDefaultLocalizedDisplayName(CultureInfo culture, out string localizedName)
		{
			if (culture == null)
			{
				throw new ArgumentNullException("culture");
			}
			localizedName = SPResource.GetString(culture, "AllUserClaimProviderName", new object[0]);
		}

		// Token: 0x0600A7E7 RID: 42983 RVA: 0x0043F893 File Offset: 0x0043DA93
		protected override void FillClaimTypes(List<string> claimTypes)
		{
			claimTypes.Add(SPClaimTypes.IdentityProvider);
		}

		// Token: 0x0600A7E8 RID: 42984 RVA: 0x0043F8A0 File Offset: 0x0043DAA0
		protected override void FillClaimValueTypes(List<string> claimValueTypes)
		{
			claimValueTypes.Add(SPClaimValueTypes.String);
		}

		// Token: 0x0600A7E9 RID: 42985 RVA: 0x0043F8AD File Offset: 0x0043DAAD
		protected override void FillEntityTypes(List<string> entityTypes)
		{
			entityTypes.Add(SPClaimEntityTypes.SecurityGroup);
		}

		// Token: 0x0600A7EA RID: 42986 RVA: 0x0043F8BA File Offset: 0x0043DABA
		protected override void FillClaimsForEntity(Uri context, SPClaim entity, List<SPClaim> claims)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600A7EB RID: 42987 RVA: 0x0043F8C1 File Offset: 0x0043DAC1
		protected override void FillSchema(SPProviderSchema schema)
		{
		}

		// Token: 0x0600A7EC RID: 42988 RVA: 0x0043F8C4 File Offset: 0x0043DAC4
		protected override void FillHierarchy(Uri context, string[] entityTypes, string hierarchyNodeID, int numberOfLevels, SPProviderHierarchyTree hierarchy)
		{
			List<PickerEntity> allPossiblePickerEntities = this.GetAllPossiblePickerEntities(context, entityTypes, false, false, false, false);
			hierarchy.AddEntities(allPossiblePickerEntities);
		}

		// Token: 0x0600A7ED RID: 42989 RVA: 0x0043F8E6 File Offset: 0x0043DAE6
		protected override void FillResolve(Uri context, string[] entityTypes, string resolveInput, List<PickerEntity> resolved)
		{
			this.FillResolve(context, entityTypes, false, resolveInput, resolved);
		}

		// Token: 0x0600A7EE RID: 42990 RVA: 0x0043F8F4 File Offset: 0x0043DAF4
		protected override void FillResolve(Uri context, string[] entityTypes, SPClaim resolveInput, List<PickerEntity> resolved)
		{
			this.FillResolve(context, entityTypes, false, resolveInput, resolved);
		}

		// Token: 0x0600A7EF RID: 42991 RVA: 0x0043F902 File Offset: 0x0043DB02
		protected override void FillSearch(Uri context, string[] entityTypes, string searchPattern, string hierarchyNodeID, int maxCount, SPProviderHierarchyTree searchTree)
		{
			this.FillSearch(context, entityTypes, false, searchPattern, searchTree);
		}

		// Token: 0x0600A7F0 RID: 42992 RVA: 0x0043F910 File Offset: 0x0043DB10
		public static bool IsAuthenticatedUserClaim(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			return SPAllUserClaimProvider.IsAuthenticatedUserClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer, null);
		}

		// Token: 0x0600A7F1 RID: 42993 RVA: 0x0043F951 File Offset: 0x0043DB51
		public static bool IsAuthenticatedUserClaim(SPClaim claim, bool authenticated)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			return SPAllUserClaimProvider.IsAuthenticatedUserClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer, new bool?(authenticated));
		}

		// Token: 0x0600A7F2 RID: 42994 RVA: 0x0043F984 File Offset: 0x0043DB84
		internal static bool IsAuthenticatedUserClaim(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer, bool? authenticated)
		{
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			if (claimValue == null)
			{
				throw new ArgumentNullException("claimValue");
			}
			if (claimValueType == null)
			{
				throw new ArgumentNullException("claimValueType");
			}
			if (claimOriginalIssuer == null)
			{
				throw new ArgumentNullException("claimOriginalIssuer");
			}
			bool flag = false;
			if (SPClaimTypes.Equals(SPClaimTypes.IsAuthenticated, claimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, claimValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, claimOriginalIssuer))
			{
				flag = authenticated == null || SPClaim.EqualClaimValues(authenticated.Value ? "True" : "False", claimValue);
			}
			return flag;
		}

		// Token: 0x0600A7F3 RID: 42995 RVA: 0x0043FA1C File Offset: 0x0043DC1C
		public static SPClaim CreateAuthenticatedUserClaim(bool authenticated)
		{
			return new SPClaim(SPClaimTypes.IsAuthenticated, authenticated ? "True" : "False", SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.SecurityTokenService));
		}

		// Token: 0x0600A7F4 RID: 42996 RVA: 0x0043FA50 File Offset: 0x0043DC50
		public static bool IsIdentityProviderClaim(SPClaim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			return SPAllUserClaimProvider.IsIdentityProviderClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
		}

		// Token: 0x0600A7F5 RID: 42997 RVA: 0x0043FA80 File Offset: 0x0043DC80
		public static bool IsIdentityProviderClaim(string claimType, string claimValue, string claimValueType, string claimOriginalIssuer)
		{
			if (claimType == null)
			{
				throw new ArgumentNullException("claimType");
			}
			if (claimValue == null)
			{
				throw new ArgumentNullException("claimValue");
			}
			if (claimValueType == null)
			{
				throw new ArgumentNullException("claimValueType");
			}
			if (claimOriginalIssuer == null)
			{
				throw new ArgumentNullException("claimOriginalIssuer");
			}
			bool flag = false;
			if (SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, claimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, claimValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, claimOriginalIssuer))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600A7F6 RID: 42998 RVA: 0x0043FAEE File Offset: 0x0043DCEE
		public static SPClaim CreateIdentityProviderClaim(string identityProvider, string identifier)
		{
			if (identityProvider == null)
			{
				throw new ArgumentNullException("identityProvider");
			}
			return new SPClaim(SPClaimTypes.IdentityProvider, SPIdentityProviders.Format(identityProvider, identifier), SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.SecurityTokenService));
		}

		// Token: 0x040060BD RID: 24765
		internal const string EveryoneClaimVisibility = "EveryoneClaimEnabled";

		// Token: 0x040060BE RID: 24766
		internal const string AllUserClaimVisibility = "AllUserClaimEnabled";

		// Token: 0x040060BF RID: 24767
		private const string AllAuthenticatedUsersClaimValueTrue = "True";

		// Token: 0x040060C0 RID: 24768
		private const string AllAuthenticatedUsersClaimValueFalse = "False";
	}
}
