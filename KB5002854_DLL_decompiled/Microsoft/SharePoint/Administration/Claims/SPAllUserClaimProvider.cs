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

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAllUserClaimProvider : SPClaimProvider
{
	internal const string EveryoneClaimVisibility = "EveryoneClaimEnabled";

	internal const string AllUserClaimVisibility = "AllUserClaimEnabled";

	private const string AllAuthenticatedUsersClaimValueTrue = "True";

	private const string AllAuthenticatedUsersClaimValueFalse = "False";

	public override string Name => SPClaimProviderNames.AllUsers;

	public override bool SupportsEntityInformation => false;

	public override bool SupportsHierarchy => true;

	public override bool SupportsResolve => true;

	public override bool SupportsSearch => true;

	public SPAllUserClaimProvider(string displayName)
		: base(displayName)
	{
	}

	private static bool GetClaimVisibilitySetting(string siteSubscriptionKey, SPSiteSubscription siteSubscription, bool defaultValue)
	{
		bool result = defaultValue;
		try
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			if (settings != null)
			{
				ULS.SendTraceTag(5571745u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Getting property from site subscription. Key: '{0}'.", siteSubscriptionKey);
				if (!settings.TryGetProperty(siteSubscriptionKey, out string value))
				{
					result = defaultValue;
					ULS.SendTraceTag(5571746u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Try get property failed. Using default value. Key: '{0}'.", siteSubscriptionKey);
				}
				else if (!bool.TryParse(value, out result))
				{
					ULS.SendTraceTag(5571747u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Parsing property to boolean failed. Using default value. Key: '{0}', StringValue: '{1}'.", siteSubscriptionKey, value);
					result = defaultValue;
				}
				ULS.SendTraceTag(5571776u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Returing property from site subscription. Key: '{0}', Value: '{1}'.", siteSubscriptionKey, result);
			}
			else
			{
				result = defaultValue;
				ULS.SendTraceTag(5571777u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Settings from site settings manager is null. Using default value. Key: '{0}' Default: '{1}'.", siteSubscriptionKey, defaultValue);
			}
		}
		catch (Exception ex)
		{
			result = defaultValue;
			ULS.SendTraceTag(5571778u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Exception from site settings manager. Using default value. Key: '{0}', Default: '{1}', Exception '{2}'.", siteSubscriptionKey, defaultValue, ex);
		}
		return result;
	}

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
			SPSiteSubscriptionIdentifier siteSubscriptionId2 = new SPSiteSubscriptionIdentifier(siteSubscriptionId);
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscriptionId2, useCachedValues: true);
			if (settings != null)
			{
				ULS.SendTraceTag(22878031u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "GetClaimVisibilitySettings processing settings.");
				bEveryoneClaimDisabled = !GetSetting(settings, siteSubscriptionId, "EveryoneClaimEnabled", SPCollaborationTypesHelper.GetEveryoneClaimEnabledDefaultValue(siteSubscriptionId));
				bAllUserClaimDisabled = !GetSetting(settings, siteSubscriptionId, "AllUserClaimEnabled", SPCollaborationTypesHelper.GetAllUserClaimEnabledDefaultValue(siteSubscriptionId));
				ULS.SendTraceTag(22878032u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "GetClaimVisibilitySettings Tenant: '{0}', EveryoneClaimDisabled: '{1}' AllUserClaimDisabled: '{2}'.", siteSubscriptionId, bEveryoneClaimDisabled, bAllUserClaimDisabled);
			}
			else
			{
				ULS.SendTraceTag(22878033u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Settings from site settings manager is null.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22878034u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Exception from site settings manager. Exception '{0}'.", ex);
		}
	}

	private static bool GetSetting(SPSiteSubscriptionSettings settings, Guid siteSubscriptionId, string siteSubscriptionKey, bool defaultValue)
	{
		bool result = defaultValue;
		if (!settings.TryGetProperty(siteSubscriptionKey, out string value))
		{
			result = defaultValue;
			ULS.SendTraceTag(22878035u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Try get property failed for siteSubscriptionId {0}, {1} defaulting to {2}", siteSubscriptionId, siteSubscriptionKey, result);
		}
		else if (!bool.TryParse(value, out result))
		{
			ULS.SendTraceTag(22878036u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Parse site settings failed, {0}, {1}  is {2} in site settings manager", siteSubscriptionId, siteSubscriptionKey, value);
			result = defaultValue;
		}
		return result;
	}

	internal static bool IsEveryoneClaimEnabledInTenantSetting(Uri context)
	{
		bool result = true;
		try
		{
			using SPSite sPSite = new SPSite(context.OriginalString, SPUserToken.SystemAccount);
			result = GetClaimVisibilitySetting("EveryoneClaimEnabled", sPSite.SiteSubscription, SPCollaborationTypesHelper.GetEveryoneClaimEnabledDefaultValue(sPSite.SiteSubscription));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5571779u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't get settings from site settings manager. Exception: {0}", ex);
		}
		return result;
	}

	internal static bool IsClaimEveryone(SPClaim claim)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(19800099u), ULSCat.msoulscat_WSS_ClaimsAuthentication, "claim", claim);
		bool flag = false;
		if (SPClaimTypes.Equals(SPClaimTypes.IsAuthenticated, claim.ClaimType) && SPClaimValueTypes.Equals(SPClaimValueTypes.String, claim.ValueType) && SPClaim.EqualClaimValues("True", claim.Value) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, claim.OriginalIssuer))
		{
			flag = true;
		}
		ULS.SendTraceTag(19800128u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "Checking if claim is Everyone claim. claim: '{0}', result: '{1}'.", claim.ToString(full: true), flag);
		return flag;
	}

	internal static SPUser EveryoneExceptExternalUsersClaim(SPWeb web)
	{
		if (web == null || web.Site.SiteSubscription == null)
		{
			return null;
		}
		return null;
	}

	internal static bool IsConvertToEveryoneExceptExternalUsers(SPWeb web, string loginName)
	{
		if (web == null || string.IsNullOrEmpty(loginName) || web.Site.SiteSubscription == null)
		{
			return false;
		}
		return false;
	}

	internal static bool IsConvertToEveryoneExceptExternalUsers(string loginName, bool bEveryoneClaimDisabled, bool bAllUserClaimDisabled)
	{
		return false;
	}

	private static bool IsAllUserClaimEnabledInTenantSetting(Uri context)
	{
		bool result = true;
		if (context == null)
		{
			ULS.SendTraceTag(6874003u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Context URI was null");
		}
		try
		{
			using SPSite sPSite = new SPSite(context.OriginalString, SPUserToken.SystemAccount);
			result = GetClaimVisibilitySetting("AllUserClaimEnabled", sPSite.SiteSubscription, SPCollaborationTypesHelper.GetAllUserClaimEnabledDefaultValue(sPSite.SiteSubscription));
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(6874004u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't get the SPSite for uri. Uri:'{0}', Exception: '{1}'", context.OriginalString, ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(6874005u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't get AllUserClaimEnabled value from site settings manager. Exception: '{0}'", ex2);
		}
		return result;
	}

	internal static bool IsAllUserClaimEnabledInTenantSetting(SPWeb web)
	{
		bool result = true;
		try
		{
			result = GetClaimVisibilitySetting("AllUserClaimEnabled", web.Site.SiteSubscription, SPCollaborationTypesHelper.GetAllUserClaimEnabledDefaultValue(web.Site.SiteSubscription));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22929929u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't get AllUserClaimEnabled value from site settings manager. Exception: '{0}'.", ex);
		}
		return result;
	}

	internal static bool IsAllUserClaimEnabledInTenantSetting(SPSite site)
	{
		bool result = true;
		try
		{
			result = GetClaimVisibilitySetting("AllUserClaimEnabled", site.SiteSubscription, SPCollaborationTypesHelper.GetAllUserClaimEnabledDefaultValue(site.SiteSubscription));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22947460u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't get AllUserClaimEnabled value from site settings manager. Exception: '{0}'.", ex);
		}
		return result;
	}

	private void GetAllPossiblePickerEntitiesForIisSettings(SPIisSettings iisSettings, ref Dictionary<string, PickerEntity> results)
	{
		if (iisSettings == null || iisSettings.ClaimsAuthenticationProviders == null || results == null)
		{
			return;
		}
		foreach (SPAuthenticationProvider claimsAuthenticationProvider in iisSettings.ClaimsAuthenticationProviders)
		{
			if (claimsAuthenticationProvider is SPWindowsAuthenticationProvider)
			{
				SPClaim sPClaim = CreateIdentityProviderClaim(SPIdentityProviderTypes.Windows, null);
				string key = sPClaim.ToEncodedString();
				if (!results.ContainsKey(key))
				{
					string displayName = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("AllUserClaimValue"), new object[1] { sPClaim.Value });
					results.Add(key, CreatePickerEntity(sPClaim, displayName));
					continue;
				}
			}
			if (claimsAuthenticationProvider is SPFormsAuthenticationProvider sPFormsAuthenticationProvider)
			{
				SPClaim sPClaim2 = CreateIdentityProviderClaim(SPIdentityProviderTypes.Forms, sPFormsAuthenticationProvider.MembershipProvider);
				string key2 = sPClaim2.ToEncodedString();
				if (!results.ContainsKey(key2))
				{
					string displayName2 = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("AllUserClaimValue"), new object[1] { sPFormsAuthenticationProvider.MembershipProvider });
					results.Add(key2, CreatePickerEntity(sPClaim2, displayName2));
					continue;
				}
			}
			if (claimsAuthenticationProvider is SPTrustedAuthenticationProvider sPTrustedAuthenticationProvider)
			{
				SPClaim sPClaim3 = CreateIdentityProviderClaim(SPIdentityProviderTypes.Trusted, sPTrustedAuthenticationProvider.LoginProviderName);
				string key3 = sPClaim3.ToEncodedString();
				if (!results.ContainsKey(key3))
				{
					string displayName3 = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("AllUserClaimValue"), new object[1] { sPTrustedAuthenticationProvider.LoginProvider.DisplayName });
					results.Add(key3, CreatePickerEntity(sPClaim3, displayName3));
				}
			}
		}
	}

	private List<PickerEntity> GetAllPossiblePickerEntities(Uri context, string[] entityTypes, bool allZones, bool unrestricted, bool excludeEveryone, bool excludeAllUser)
	{
		List<PickerEntity> list = new List<PickerEntity>();
		if (SPClaimProvider.EntityTypesContain(entityTypes, SPClaimEntityTypes.SecurityGroup))
		{
			SPWebApplication webApplication = null;
			SPUrlZone zone = SPUrlZone.Default;
			SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(context, fallbackToHttpContext: false, out webApplication, out zone);
			if (!excludeEveryone)
			{
				SPClaim claim = CreateAuthenticatedUserClaim(authenticated: true);
				list.Add(CreatePickerEntity(claim, SPResource.GetVersionedString15("AllUsersAuthenticatedClaimValue")));
			}
			if (webApplication.UseClaimsAuthentication)
			{
				if (!excludeAllUser)
				{
					Dictionary<string, PickerEntity> results = new Dictionary<string, PickerEntity>();
					if (allZones)
					{
						foreach (SPIisSettings value in webApplication.IisSettings.Values)
						{
							GetAllPossiblePickerEntitiesForIisSettings(value, ref results);
						}
					}
					else
					{
						GetAllPossiblePickerEntitiesForIisSettings(settingsForContext, ref results);
					}
					if (results.Count > 1 || unrestricted)
					{
						list.AddRange(results.Values);
					}
				}
			}
			else
			{
				if (!excludeEveryone && !excludeAllUser)
				{
					SPClaim sPClaim = CreateIdentityProviderClaim(SPIdentityProviderTypes.Windows, null);
					string displayName = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("AllUserClaimValue"), new object[1] { sPClaim.Value });
					list.Add(CreatePickerEntity(sPClaim, displayName));
				}
				SPAdministrationWebApplication sPAdministrationWebApplication = SPWebApplication.Lookup(context) as SPAdministrationWebApplication;
				if (sPAdministrationWebApplication != null)
				{
					foreach (MembershipProvider provider in Membership.Providers)
					{
						SPClaim sPClaim = CreateIdentityProviderClaim(SPIdentityProviderTypes.Forms, provider.Name);
						string displayName = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("AllUserClaimValue"), new object[1] { provider.Name });
						list.Add(CreatePickerEntity(sPClaim, displayName));
					}
					foreach (SPTrustedLoginProvider trustedLoginProvider in SPSecurityTokenServiceManager.Local.TrustedLoginProviders)
					{
						SPClaim sPClaim = CreateIdentityProviderClaim(SPIdentityProviderTypes.Trusted, trustedLoginProvider.Name);
						string displayName = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("AllUserClaimValue"), new object[1] { trustedLoginProvider.DisplayName });
						list.Add(CreatePickerEntity(sPClaim, displayName));
					}
				}
			}
		}
		return list;
	}

	private PickerEntity CreatePickerEntity(SPClaim claim, string displayName)
	{
		PickerEntity pickerEntity = CreatePickerEntity();
		pickerEntity.Claim = claim;
		pickerEntity.EntityType = SPClaimEntityTypes.SecurityGroup;
		pickerEntity.EntityGroupName = SPResource.GetString("ClaimProvider_EntityGroupDisplayName_SecurityGroup");
		pickerEntity.DisplayText = displayName;
		pickerEntity.IsResolved = true;
		return pickerEntity;
	}

	internal static bool IsClaimResolvable(SPClaim claim)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		bool result = false;
		if (SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, claim.ClaimType) && SPClaimValueTypes.Equals(SPClaimValueTypes.String, claim.ValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, claim.OriginalIssuer))
		{
			result = true;
		}
		if (SPClaimTypes.Equals(SPClaimTypes.IsAuthenticated, claim.ClaimType) && SPClaimValueTypes.Equals(SPClaimValueTypes.String, claim.ValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, claim.OriginalIssuer))
		{
			result = true;
		}
		return result;
	}

	private void FillResolve(Uri context, string[] entityTypes, bool allZones, string resolveInput, List<PickerEntity> resolved)
	{
		bool excludeEveryone = !IsEveryoneClaimEnabledInTenantSetting(context);
		bool excludeAllUser = !IsAllUserClaimEnabledInTenantSetting(context);
		List<PickerEntity> allPossiblePickerEntities = GetAllPossiblePickerEntities(context, entityTypes, allZones, unrestricted: true, excludeEveryone, excludeAllUser);
		if (allPossiblePickerEntities == null)
		{
			return;
		}
		foreach (PickerEntity item in allPossiblePickerEntities)
		{
			if (item.DisplayText.IndexOf(resolveInput, StringComparison.CurrentCultureIgnoreCase) >= 0)
			{
				resolved.Add(item);
			}
		}
	}

	private void FillResolve(Uri context, string[] entityTypes, bool allZones, SPClaim resolveInput, List<PickerEntity> resolved)
	{
		if (!IsClaimResolvable(resolveInput))
		{
			return;
		}
		List<PickerEntity> allPossiblePickerEntities = GetAllPossiblePickerEntities(context, entityTypes, allZones, unrestricted: true, excludeEveryone: false, excludeAllUser: false);
		if (allPossiblePickerEntities == null)
		{
			return;
		}
		foreach (PickerEntity item in allPossiblePickerEntities)
		{
			if (item.Claim.Equals(resolveInput))
			{
				resolved.Add(item);
			}
		}
	}

	private void FillSearch(Uri context, string[] entityTypes, bool allZones, string searchPattern, SPProviderHierarchyTree searchTree)
	{
		bool excludeEveryone = !IsEveryoneClaimEnabledInTenantSetting(context);
		bool excludeAllUser = !IsAllUserClaimEnabledInTenantSetting(context);
		List<PickerEntity> allPossiblePickerEntities = GetAllPossiblePickerEntities(context, entityTypes, allZones, unrestricted: false, excludeEveryone, excludeAllUser);
		if (allPossiblePickerEntities == null)
		{
			return;
		}
		foreach (PickerEntity item in allPossiblePickerEntities)
		{
			if (item.DisplayText.IndexOf(searchPattern, StringComparison.CurrentCultureIgnoreCase) >= 0)
			{
				searchTree.AddEntity(item);
			}
		}
	}

	internal PickerEntity[] ResolveMultiZone(Uri context, string[] entityTypes, SPClaim resolveInput)
	{
		if (!SupportsResolve)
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
				FillResolve(context, entityTypes, allZones: true, resolveInput, list);
			}
			catch (Exception ex)
			{
				ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(Name, "SPClaimProvider.FillResolveClaim()", ex.Message);
				throw;
			}
		}
		return list.ToArray();
	}

	internal PickerEntity[] ResolveMultiZone(Uri context, string[] entityTypes, string resolveInput)
	{
		if (!SupportsResolve)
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
				FillResolve(context, entityTypes, allZones: true, resolveInput, list);
			}
			catch (Exception ex)
			{
				ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(Name, "SPClaimProvider.FillResolve()", ex.Message);
				throw;
			}
		}
		return list.ToArray();
	}

	internal SPProviderHierarchyTree SearchMultiZone(Uri context, string[] entityTypes, string searchPattern, string hierarchyNodeID, int maxCount)
	{
		if (!SupportsSearch)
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
		SPProviderHierarchyTree sPProviderHierarchyTree = CreateSPProviderHierarchyTree(hierarchyNodeID);
		using (new SPMonitoredScope("SPClaimProvider.FillSearch()"))
		{
			if (maxCount != 0)
			{
				try
				{
					FillSearch(context, entityTypes, allZones: false, searchPattern, sPProviderHierarchyTree);
				}
				catch (Exception ex)
				{
					ULSEvent.eventSharedServices_Claim_ClaimProviderError.Send(Name, "SPClaimProvider.FillSearch()", ex.Message);
					throw;
				}
			}
		}
		TestSPProviderHierarchyTreeValidity(sPProviderHierarchyTree, hierarchyNodeID);
		return sPProviderHierarchyTree;
	}

	protected override SPClaim CreateClaimForArguments(SPClaimArguments arguments)
	{
		if (arguments == null)
		{
			throw new ArgumentNullException("arguments");
		}
		SPAllUsersClaimArguments sPAllUsersClaimArguments = null;
		if (!(arguments is SPAllUsersClaimArguments sPAllUsersClaimArguments2))
		{
			return null;
		}
		SPClaim result = null;
		if (sPAllUsersClaimArguments2.IdentityProviderType != null)
		{
			result = CreateIdentityProviderClaim(sPAllUsersClaimArguments2.IdentityProviderType, sPAllUsersClaimArguments2.IdentityProviderName);
		}
		else if (sPAllUsersClaimArguments2.IncludeShareByEmailGuestUsers || !sPAllUsersClaimArguments2.AuthenticatedUsers)
		{
			result = CreateAuthenticatedUserClaim(sPAllUsersClaimArguments2.AuthenticatedUsers);
		}
		return result;
	}

	protected override void FillDefaultLocalizedDisplayName(CultureInfo culture, out string localizedName)
	{
		if (culture == null)
		{
			throw new ArgumentNullException("culture");
		}
		localizedName = SPResource.GetString(culture, "AllUserClaimProviderName");
	}

	protected override void FillClaimTypes(List<string> claimTypes)
	{
		claimTypes.Add(SPClaimTypes.IdentityProvider);
	}

	protected override void FillClaimValueTypes(List<string> claimValueTypes)
	{
		claimValueTypes.Add(SPClaimValueTypes.String);
	}

	protected override void FillEntityTypes(List<string> entityTypes)
	{
		entityTypes.Add(SPClaimEntityTypes.SecurityGroup);
	}

	protected override void FillClaimsForEntity(Uri context, SPClaim entity, List<SPClaim> claims)
	{
		throw new NotImplementedException();
	}

	protected override void FillSchema(SPProviderSchema schema)
	{
	}

	protected override void FillHierarchy(Uri context, string[] entityTypes, string hierarchyNodeID, int numberOfLevels, SPProviderHierarchyTree hierarchy)
	{
		List<PickerEntity> allPossiblePickerEntities = GetAllPossiblePickerEntities(context, entityTypes, allZones: false, unrestricted: false, excludeEveryone: false, excludeAllUser: false);
		hierarchy.AddEntities(allPossiblePickerEntities);
	}

	protected override void FillResolve(Uri context, string[] entityTypes, string resolveInput, List<PickerEntity> resolved)
	{
		FillResolve(context, entityTypes, allZones: false, resolveInput, resolved);
	}

	protected override void FillResolve(Uri context, string[] entityTypes, SPClaim resolveInput, List<PickerEntity> resolved)
	{
		FillResolve(context, entityTypes, allZones: false, resolveInput, resolved);
	}

	protected override void FillSearch(Uri context, string[] entityTypes, string searchPattern, string hierarchyNodeID, int maxCount, SPProviderHierarchyTree searchTree)
	{
		FillSearch(context, entityTypes, allZones: false, searchPattern, searchTree);
	}

	public static bool IsAuthenticatedUserClaim(SPClaim claim)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		return IsAuthenticatedUserClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer, null);
	}

	public static bool IsAuthenticatedUserClaim(SPClaim claim, bool authenticated)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		return IsAuthenticatedUserClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer, authenticated);
	}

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
		bool result = false;
		if (SPClaimTypes.Equals(SPClaimTypes.IsAuthenticated, claimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, claimValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, claimOriginalIssuer))
		{
			result = !authenticated.HasValue || SPClaim.EqualClaimValues(authenticated.Value ? "True" : "False", claimValue);
		}
		return result;
	}

	public static SPClaim CreateAuthenticatedUserClaim(bool authenticated)
	{
		return new SPClaim(SPClaimTypes.IsAuthenticated, authenticated ? "True" : "False", SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.SecurityTokenService));
	}

	public static bool IsIdentityProviderClaim(SPClaim claim)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		return IsIdentityProviderClaim(claim.ClaimType, claim.Value, claim.ValueType, claim.OriginalIssuer);
	}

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
		bool result = false;
		if (SPClaimTypes.Equals(SPClaimTypes.IdentityProvider, claimType) && SPClaimTypes.Equals(SPClaimValueTypes.String, claimValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, claimOriginalIssuer))
		{
			result = true;
		}
		return result;
	}

	public static SPClaim CreateIdentityProviderClaim(string identityProvider, string identifier)
	{
		if (identityProvider == null)
		{
			throw new ArgumentNullException("identityProvider");
		}
		return new SPClaim(SPClaimTypes.IdentityProvider, SPIdentityProviders.Format(identityProvider, identifier), SPClaimValueTypes.String, SPOriginalIssuers.Format(SPOriginalIssuerType.SecurityTokenService));
	}
}
