using System;
using System.Collections.Generic;
using System.Configuration.Provider;
using System.Globalization;
using System.IdentityModel.Claims;
using System.Security.Permissions;
using System.ServiceModel;
using System.Web;
using System.Web.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFormsClaimProvider : SPClaimProvider
{
	internal static string FormsUserClaimType => SPClaimTypes.UserLogonName;

	internal static string FormsUserClaimValueType => SPClaimValueTypes.String;

	private static string FormsUserEntityType => SPClaimEntityTypes.User;

	internal static string FormsRoleClaimType => SPClaimTypes.Role;

	internal static string FormsRoleClaimValueType => SPClaimValueTypes.String;

	private static string FormsRoleEntityType => SPClaimEntityTypes.FormsRole;

	public override string Name => SPClaimProviderNames.Forms;

	public override bool SupportsEntityInformation => false;

	public override bool SupportsHierarchy => false;

	public override bool SupportsResolve => true;

	public override bool SupportsSearch => true;

	public SPFormsClaimProvider(string displayName)
		: base(displayName)
	{
	}

	private void FillResolve(Uri context, bool allZones, string[] entityTypes, string resolveInput, List<PickerEntity> resolved)
	{
		bool flag = SPClaimProvider.EntityTypesContain(entityTypes, FormsUserEntityType);
		bool flag2 = SPClaimProvider.EntityTypesContain(entityTypes, FormsRoleEntityType);
		if (flag)
		{
			IEnumerable<SPMembershipProviderPrincipalResolver> resolversForContext = GetResolversForContext<SPMembershipProviderPrincipalResolver>(context, allZones);
			if (resolversForContext != null)
			{
				foreach (SPMembershipProviderPrincipalResolver item in resolversForContext)
				{
					try
					{
						Resolve(item, inputIsEmailOnly: false, SPPrincipalSource.MembershipProvider, SPPrincipalType.User, resolveInput, resolved);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1714975076u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error resolving {0} from membership provider {1}: {2}", resolveInput, item.ProviderName, ex);
					}
				}
			}
		}
		if (!flag2)
		{
			return;
		}
		IEnumerable<SPRoleProviderPrincipalResolver> resolversForContext2 = GetResolversForContext<SPRoleProviderPrincipalResolver>(context, allZones);
		if (resolversForContext2 == null)
		{
			return;
		}
		foreach (SPRoleProviderPrincipalResolver item2 in resolversForContext2)
		{
			try
			{
				Resolve(item2, inputIsEmailOnly: false, SPPrincipalSource.RoleProvider, SPPrincipalType.SecurityGroup, resolveInput, resolved);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1714975077u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error resolving {0} from role provider {1}: {2}", resolveInput, item2.ProviderName, ex2);
			}
		}
	}

	private void FillResolve(Uri context, bool allZones, string[] entityTypes, SPClaim resolveInput, List<PickerEntity> resolved)
	{
		if (!IsClaimResolvable(resolveInput))
		{
			return;
		}
		bool flag = SPClaimProvider.EntityTypesContain(entityTypes, FormsUserEntityType);
		bool flag2 = SPClaimProvider.EntityTypesContain(entityTypes, FormsRoleEntityType);
		bool flag3 = SPClaimTypes.Equals(FormsUserClaimType, resolveInput.ClaimType);
		bool flag4 = SPClaimTypes.Equals(System.IdentityModel.Claims.ClaimTypes.Email, resolveInput.ClaimType);
		if (flag && (flag3 || flag4))
		{
			IEnumerable<SPMembershipProviderPrincipalResolver> resolversForContext = GetResolversForContext<SPMembershipProviderPrincipalResolver>(context, allZones);
			if (resolversForContext != null)
			{
				foreach (SPMembershipProviderPrincipalResolver item in resolversForContext)
				{
					try
					{
						bool flag5 = SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Forms, resolveInput.OriginalIssuer) && SPOriginalIssuers.Equals(SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, item.ProviderName), resolveInput.OriginalIssuer);
						if ((flag3 && flag5) || (flag4 && (flag5 || SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, resolveInput.OriginalIssuer))))
						{
							Resolve(item, flag4, SPPrincipalSource.MembershipProvider, SPPrincipalType.User, resolveInput.Value, resolved);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1714975078u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error resolving {0} from membership provider {1}: {2}", resolveInput, item.ProviderName, ex);
					}
				}
			}
			if (!flag4 && resolved.Count == 0 && HttpContext.Current == null && OperationContext.Current == null)
			{
				PickerEntity pickerEntity = new PickerEntity();
				pickerEntity.Claim = resolveInput;
				pickerEntity.EntityType = SPClaimEntityTypes.User;
				pickerEntity.DisplayText = resolveInput.Value;
				pickerEntity.IsResolved = true;
				resolved.Add(pickerEntity);
			}
		}
		if (!flag2 || !SPClaimTypes.Equals(FormsRoleClaimType, resolveInput.ClaimType))
		{
			return;
		}
		IEnumerable<SPRoleProviderPrincipalResolver> resolversForContext2 = GetResolversForContext<SPRoleProviderPrincipalResolver>(context, allZones);
		if (resolversForContext2 == null)
		{
			return;
		}
		foreach (SPRoleProviderPrincipalResolver item2 in resolversForContext2)
		{
			try
			{
				if (SPOriginalIssuers.Equals(SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, item2.ProviderName), resolveInput.OriginalIssuer))
				{
					Resolve(item2, inputIsEmailOnly: false, SPPrincipalSource.RoleProvider, SPPrincipalType.SecurityGroup, resolveInput.Value, resolved);
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1714975079u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error resolving {0} from role provider {1}: {2}", resolveInput, item2.ProviderName, ex2);
			}
		}
	}

	private void FillSearch(Uri context, bool allZones, string[] entityTypes, string searchPattern, int maxCount, SPProviderHierarchyTree searchTree)
	{
		List<PickerEntity> list = null;
		bool flag = SPClaimProvider.EntityTypesContain(entityTypes, FormsUserEntityType);
		bool flag2 = SPClaimProvider.EntityTypesContain(entityTypes, FormsRoleEntityType);
		if (flag)
		{
			IEnumerable<SPMembershipProviderPrincipalResolver> resolversForContext = GetResolversForContext<SPMembershipProviderPrincipalResolver>(context, allZones);
			if (resolversForContext != null)
			{
				list = new List<PickerEntity>();
				foreach (SPMembershipProviderPrincipalResolver item in resolversForContext)
				{
					try
					{
						Search(item, SPPrincipalSource.MembershipProvider, SPPrincipalType.User, searchPattern, maxCount, list);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1714975080u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error searching for {0} from membership provider {1}: {2}", searchPattern, item.ProviderName, ex);
					}
				}
				searchTree.AddEntities(list);
				maxCount -= list.Count;
			}
		}
		if (!flag2)
		{
			return;
		}
		IEnumerable<SPRoleProviderPrincipalResolver> resolversForContext2 = GetResolversForContext<SPRoleProviderPrincipalResolver>(context, allZones);
		if (resolversForContext2 == null)
		{
			return;
		}
		list = new List<PickerEntity>();
		foreach (SPRoleProviderPrincipalResolver item2 in resolversForContext2)
		{
			try
			{
				Search(item2, SPPrincipalSource.RoleProvider, SPPrincipalType.SecurityGroup, searchPattern, maxCount, list);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1714975081u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Error searching for {0} from role provider {1}: {2}", searchPattern, item2.ProviderName, ex2);
			}
		}
		searchTree.AddEntities(list);
	}

	private PickerEntity CreateFormsUserPickerEntity(SPPrincipalInfo principal)
	{
		if (principal == null)
		{
			throw new ArgumentNullException("principal");
		}
		PickerEntity pickerEntity = PeopleEditor.ConvertPrincipalInfoToPickerEntity(principal);
		pickerEntity.Claim = CreateMembershipClaim(principal.LoginName);
		pickerEntity.EntityType = FormsUserEntityType;
		pickerEntity.EntityGroupName = SPResource.GetString("ClaimProvider_EntityGroupDisplayName_User");
		pickerEntity.IsResolved = true;
		return pickerEntity;
	}

	private PickerEntity CreateFormsRolePickerEntity(SPPrincipalInfo principal)
	{
		if (principal == null)
		{
			throw new ArgumentNullException("principal");
		}
		PickerEntity pickerEntity = PeopleEditor.ConvertPrincipalInfoToPickerEntity(principal);
		pickerEntity.Claim = CreateRoleClaim(principal.LoginName);
		pickerEntity.EntityType = FormsRoleEntityType;
		pickerEntity.EntityGroupName = SPResource.GetString("ClaimProvider_EntityGroupDisplayName_FormsRole");
		pickerEntity.IsResolved = true;
		return pickerEntity;
	}

	private PickerEntity CreatePickerEntity(SPPrincipalInfo principal)
	{
		if (principal == null)
		{
			throw new ArgumentNullException("principal");
		}
		PickerEntity pickerEntity = null;
		if (principal.PrincipalType == SPPrincipalType.User)
		{
			pickerEntity = CreateFormsUserPickerEntity(principal);
		}
		else if (principal.PrincipalType == SPPrincipalType.SecurityGroup)
		{
			pickerEntity = CreateFormsRolePickerEntity(principal);
		}
		else
		{
			ULS.SendTraceTag(1651139633u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Unknown principal type '{0}'.", new object[1] { Enum.GetName(typeof(SPPrincipalType), principal.PrincipalType) }));
		}
		if (pickerEntity != null)
		{
			pickerEntity.ProviderName = Name;
			pickerEntity.ProviderDisplayName = GetLocalizedDisplayName();
		}
		return pickerEntity;
	}

	private static void AddZoneResolver<T>(SPIisSettings iisSettings, Dictionary<string, T> resolvers) where T : SPPrincipalResolver
	{
		SPFormsAuthenticationProvider formsClaimsAuthenticationProvider = iisSettings.FormsClaimsAuthenticationProvider;
		if (formsClaimsAuthenticationProvider == null)
		{
			return;
		}
		string text = null;
		if (typeof(T) == typeof(SPMembershipProviderPrincipalResolver))
		{
			text = formsClaimsAuthenticationProvider.MembershipProvider;
		}
		else if (typeof(T) == typeof(SPRoleProviderPrincipalResolver))
		{
			text = formsClaimsAuthenticationProvider.RoleProvider;
		}
		if (resolvers.ContainsKey(text))
		{
			return;
		}
		bool flag = false;
		string key = null;
		T val = null;
		bool isRole = false;
		if (typeof(T) == typeof(SPMembershipProviderPrincipalResolver))
		{
			SPMembershipProviderPrincipalResolver sPMembershipProviderPrincipalResolver = new SPMembershipProviderPrincipalResolver(text);
			flag = sPMembershipProviderPrincipalResolver != null && null != sPMembershipProviderPrincipalResolver.Provider;
			key = sPMembershipProviderPrincipalResolver.ProviderName;
			val = sPMembershipProviderPrincipalResolver as T;
		}
		else if (typeof(T) == typeof(SPRoleProviderPrincipalResolver))
		{
			SPRoleProviderPrincipalResolver sPRoleProviderPrincipalResolver = new SPRoleProviderPrincipalResolver(text);
			flag = Roles.Enabled && sPRoleProviderPrincipalResolver != null && null != sPRoleProviderPrincipalResolver.Provider;
			key = sPRoleProviderPrincipalResolver.ProviderName;
			val = sPRoleProviderPrincipalResolver as T;
			isRole = true;
		}
		if (val != null)
		{
			if (!flag)
			{
				SPUserUtility.ReportMissingProvider(text, isRole);
			}
			else
			{
				resolvers.Add(key, val);
			}
		}
	}

	private static void AddAllZonesResolvers<T>(SPWebApplication webApplication, Dictionary<string, T> resolvers) where T : SPPrincipalResolver
	{
		foreach (SPIisSettings value in webApplication.IisSettings.Values)
		{
			AddZoneResolver(value, resolvers);
		}
	}

	private static void AddAllFarmResolvers<T>(SPWebApplication webApplication, Dictionary<string, T> resolvers) where T : SPPrincipalResolver
	{
		List<string> list = null;
		ProviderCollection providerCollection = null;
		if (typeof(T) == typeof(SPMembershipProviderPrincipalResolver))
		{
			list = SPClaimProviderManager.Local.FarmMembershipProviderNames;
			providerCollection = Membership.Providers;
		}
		else
		{
			list = SPClaimProviderManager.Local.FarmRoleManagerNames;
			if (Roles.Enabled)
			{
				providerCollection = Roles.Providers;
			}
		}
		if (list == null || providerCollection == null || list.Count <= 0 || !(null != webApplication) || !webApplication.IsAdministrationWebApplication)
		{
			return;
		}
		T val = null;
		foreach (ProviderBase item in providerCollection)
		{
			if (list.Contains(item.Name) && !resolvers.ContainsKey(item.Name))
			{
				val = ((!(typeof(T) == typeof(SPMembershipProviderPrincipalResolver))) ? (new SPRoleProviderPrincipalResolver(item.Name) as T) : (new SPMembershipProviderPrincipalResolver(item.Name) as T));
				if (val != null)
				{
					resolvers.Add(item.Name, val);
				}
			}
		}
	}

	private static IEnumerable<T> GetResolversForContext<T>(Uri context, bool allZones) where T : SPPrincipalResolver
	{
		Dictionary<string, T> result = new Dictionary<string, T>();
		SPWebApplication webApplication = null;
		SPUrlZone zone = SPUrlZone.Default;
		SPIisSettings iisSettings = SPClaimProviderManager.GetSettingsForContext(context, fallbackToHttpContext: false, out webApplication, out zone);
		if (allZones)
		{
			AddAllZonesResolvers(webApplication, result);
		}
		else
		{
			AddZoneResolver(iisSettings, result);
		}
		AddAllFarmResolvers(webApplication, result);
		foreach (T value in result.Values)
		{
			yield return value;
		}
	}

	public static IEnumerable<string> GetMembershipResolversNamesForContext(Uri context)
	{
		List<string> list = new List<string>();
		IEnumerable<SPMembershipProviderPrincipalResolver> resolversForContext = GetResolversForContext<SPMembershipProviderPrincipalResolver>(context, allZones: false);
		if (resolversForContext != null)
		{
			foreach (SPMembershipProviderPrincipalResolver item in resolversForContext)
			{
				list.Add(item.ProviderName);
			}
		}
		return list;
	}

	internal static bool IsClaimResolvable(SPClaim claim)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		bool flag = false;
		if (SPClaimTypes.Equals(FormsUserClaimType, claim.ClaimType) && SPClaimValueTypes.Equals(FormsUserClaimValueType, claim.ValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Forms, claim.OriginalIssuer))
		{
			flag = true;
		}
		if (!flag && SPClaimTypes.Equals(FormsRoleClaimType, claim.ClaimType) && SPClaimValueTypes.Equals(FormsRoleClaimValueType, claim.ValueType) && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Forms, claim.OriginalIssuer))
		{
			flag = true;
		}
		if (!flag && SPClaimTypes.Equals(System.IdentityModel.Claims.ClaimTypes.Email, claim.ClaimType) && SPClaimValueTypes.Equals(SPClaimValueTypes.String, claim.ValueType) && (SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Forms, claim.OriginalIssuer) || SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.SecurityTokenService, claim.OriginalIssuer)))
		{
			flag = true;
		}
		return flag;
	}

	private void Search(SPPrincipalResolver resolver, SPPrincipalSource pricipalSource, SPPrincipalType pricipalType, string searchPattern, int maxCount, List<PickerEntity> resolved)
	{
		PickerEntity pickerEntity = null;
		bool reachMaxCount = false;
		List<SPPrincipalInfo> list = resolver.SearchPrincipals(searchPattern, pricipalType, pricipalSource, null, maxCount, out reachMaxCount);
		foreach (SPPrincipalInfo item in list)
		{
			if ((pickerEntity = CreatePickerEntity(item)) != null)
			{
				resolved.Add(pickerEntity);
			}
		}
	}

	private void Resolve(SPPrincipalResolver resolver, bool inputIsEmailOnly, SPPrincipalSource pricipalSource, SPPrincipalType pricipalType, string resolveInput, List<PickerEntity> resolved)
	{
		PickerEntity pickerEntity = null;
		SPPrincipalInfo sPPrincipalInfo = resolver.ResolvePrincipal(resolveInput, inputIsEmailOnly, pricipalType, pricipalSource, null);
		if (sPPrincipalInfo == null)
		{
			bool reachMaxCount = false;
			List<SPPrincipalInfo> list = resolver.SearchPrincipals(resolveInput, pricipalType, pricipalSource, null, 10, out reachMaxCount);
			{
				foreach (SPPrincipalInfo item in list)
				{
					if ((pickerEntity = CreatePickerEntity(item)) != null)
					{
						resolved.Add(pickerEntity);
					}
				}
				return;
			}
		}
		if ((pickerEntity = CreatePickerEntity(sPPrincipalInfo)) != null)
		{
			resolved.Add(pickerEntity);
		}
	}

	protected override void FillDefaultLocalizedDisplayName(CultureInfo culture, out string localizedName)
	{
		if (culture == null)
		{
			throw new ArgumentNullException("culture");
		}
		localizedName = SPResource.GetString(culture, "ClaimProvider_FormsAuth_DisplayName");
	}

	protected override void FillSchema(SPProviderSchema schema)
	{
	}

	protected override void FillClaimTypes(List<string> claimTypes)
	{
		claimTypes.Add(FormsUserClaimType);
		claimTypes.Add(FormsRoleClaimType);
	}

	protected override void FillClaimValueTypes(List<string> claimValueTypes)
	{
		claimValueTypes.Add(FormsUserClaimValueType);
		claimValueTypes.Add(FormsRoleClaimValueType);
	}

	protected override void FillEntityTypes(List<string> entityTypes)
	{
		entityTypes.Add(FormsUserEntityType);
		entityTypes.Add(FormsRoleEntityType);
	}

	protected override void FillClaimsForEntity(Uri context, SPClaim entity, List<SPClaim> claims)
	{
		throw new NotSupportedException();
	}

	protected override void FillHierarchy(Uri context, string[] entityTypes, string hierarchyNodeID, int numberOfLevels, SPProviderHierarchyTree hierarchy)
	{
		throw new NotImplementedException();
	}

	protected override void FillResolve(Uri context, string[] entityTypes, string resolveInput, List<PickerEntity> resolved)
	{
		FillResolve(context, allZones: false, entityTypes, resolveInput, resolved);
	}

	protected override void FillResolve(Uri context, string[] entityTypes, SPClaim resolveInput, List<PickerEntity> resolved)
	{
		FillResolve(context, allZones: false, entityTypes, resolveInput, resolved);
	}

	protected override void FillSearch(Uri context, string[] entityTypes, string searchPattern, string hierarchyNodeID, int maxCount, SPProviderHierarchyTree searchTree)
	{
		FillSearch(context, allZones: false, entityTypes, searchPattern, maxCount, searchTree);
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
				FillResolve(context, allZones: true, entityTypes, resolveInput, list);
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
				FillResolve(context, allZones: true, entityTypes, resolveInput, list);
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
					FillSearch(context, allZones: true, entityTypes, searchPattern, maxCount, sPProviderHierarchyTree);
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

	public static bool IsMembershipClaim(SPClaim claim, string membershipProviderName)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		if (string.IsNullOrEmpty(membershipProviderName))
		{
			throw new ArgumentNullException("membershipProviderName");
		}
		bool result = false;
		if (SPClaimTypes.Equals(FormsUserClaimType, claim.ClaimType) && SPClaimTypes.Equals(FormsUserClaimValueType, claim.ValueType) && SPOriginalIssuers.Equals(SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, membershipProviderName), claim.OriginalIssuer))
		{
			result = true;
		}
		return result;
	}

	public static SPClaim CreateMembershipClaim(string membership)
	{
		if (membership == null)
		{
			throw new ArgumentNullException("membership");
		}
		string providerName = SPUtility.GetProviderName(membership);
		string accountName = SPUtility.GetAccountName(membership);
		if (string.IsNullOrEmpty(providerName))
		{
			throw new ArgumentException(null, "membership");
		}
		if (string.IsNullOrEmpty(accountName))
		{
			throw new ArgumentException(null, "membership");
		}
		return new SPClaim(FormsUserClaimType, accountName, FormsUserClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, providerName));
	}

	public static bool IsRoleClaim(SPClaim claim, string roleProviderName)
	{
		if (claim == null)
		{
			throw new ArgumentNullException("claim");
		}
		if (string.IsNullOrEmpty(roleProviderName))
		{
			throw new ArgumentNullException("roleProviderName");
		}
		bool result = false;
		if (SPClaimTypes.Equals(FormsRoleClaimType, claim.ClaimType) && SPClaimTypes.Equals(FormsRoleClaimValueType, claim.ValueType) && SPOriginalIssuers.Equals(SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, roleProviderName), claim.OriginalIssuer))
		{
			result = true;
		}
		return result;
	}

	public static SPClaim CreateRoleClaim(string role)
	{
		if (role == null)
		{
			throw new ArgumentNullException("role");
		}
		string providerName = SPUtility.GetProviderName(role);
		string accountName = SPUtility.GetAccountName(role);
		if (string.IsNullOrEmpty(providerName))
		{
			throw new ArgumentException(null, "role");
		}
		if (string.IsNullOrEmpty(accountName))
		{
			throw new ArgumentException(null, "role");
		}
		return new SPClaim(FormsRoleClaimType, accountName, FormsRoleClaimValueType, SPOriginalIssuers.Format(SPOriginalIssuerType.Forms, providerName));
	}
}
