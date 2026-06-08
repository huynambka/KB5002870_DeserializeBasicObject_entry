using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.DirectoryServices;
using System.DirectoryServices.ActiveDirectory;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web.Configuration;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Utilities;

internal static class SPUserUtility
{
	private class WellknownAccountNames
	{
		public string Builtin;

		public string NtAuthority;
	}

	private const string LimitedAccessGroupName = "Limited Access System Group";

	private const string IIS_APPPOOL_DOMAINNAME = "IIS AppPool";

	private const string NT_SERVICE_DOMAINNAME = "NT Service";

	internal static readonly int DefaultActiveDirectorySearchTimeout = 30;

	private static readonly Guid PerfImproveToAvoidElevatedObjectToRunDbQueryKillswitchId = new Guid("24867074-C59E-4444-9EB0-76E34A0F04BB");

	private static object s_DisableNetbiosDomainControllerResolveLockOject = new object();

	private static bool s_DisableNetbiosDomainControllerResolveEnableEmailResolveSet = false;

	private static bool s_DisableNetbiosDomainControllerResolveEnableEmailResolve = false;

	private static List<SPActiveDirectoryDomain> s_trustedDomains;

	private static WellKnownSidType[] s_WellKnownSidShouldBeTreatedAsUser = new WellKnownSidType[3]
	{
		WellKnownSidType.NetworkServiceSid,
		WellKnownSidType.LocalServiceSid,
		WellKnownSidType.LocalSystemSid
	};

	private static WellknownAccountNames s_AccountNames;

	private static SPVolatileCache<string, string> s_ReportedMissingProviders = new SPVolatileCache<string, string>();

	internal static string DomainGroupContentType = "DomainGroup";

	internal static string PersonContentType = "Person";

	internal static string SharePointGroupContentType = "SharePointGroup";

	internal static string SearchUserInfoQuery = "<Where>{0}</Where><OrderBy><FieldRef Name=\"Name\"/></OrderBy>";

	internal static string SearchUserInfoViewFieldsWithOtherMail = "<FieldRef Name=\"ContentTypeId\"/><FieldRef Name=\"ContentType\"/><FieldRef Name=\"Title\"/><FieldRef Name=\"Name\"/><FieldRef Name=\"EMail\"/><FieldRef Name=\"JobTitle\"/><FieldRef Name=\"Department\"/><FieldRef Name=\"SipAddress\"/><FieldRef Name=\"MobilePhone\"/><FieldRef Name=\"OtherMail\"/>";

	internal static string SearchUserInfoViewFields = "<FieldRef Name=\"ContentTypeId\"/><FieldRef Name=\"ContentType\"/><FieldRef Name=\"Title\"/><FieldRef Name=\"Name\"/><FieldRef Name=\"EMail\"/><FieldRef Name=\"JobTitle\"/><FieldRef Name=\"Department\"/><FieldRef Name=\"SipAddress\"/><FieldRef Name=\"MobilePhone\"/>";

	internal static string SearchUserInfoFieldFilter = "<Or><Or><Contains><FieldRef Name=\"Name\"/><Value Type=\"Text\">{0}</Value></Contains><BeginsWith><FieldRef Name=\"Title\"/><Value Type=\"Text\">{0}</Value></BeginsWith></Or><Or><BeginsWith><FieldRef Name=\"EMail\"/><Value Type=\"Text\">{0}</Value></BeginsWith><Contains><FieldRef Name=\"MobilePhone\"/><Value Type=\"Text\">{0}</Value></Contains></Or></Or>";

	internal static string SearchUserHiddenInUIFilter = "<And>{0}<Neq><FieldRef Name=\"UserInfoHidden\"/><Value Type=\"Boolean\">1</Value></Neq></And>";

	internal static string ContentTypeFilter = "<Eq><FieldRef Name=\"ContentType\"/><Value Type=\"Text\">{0}</Value></Eq>";

	internal static string GroupMembershipFilter = "<Membership Type=\"SPGroup\" ID=\"{0}\"><FieldRef Name=\"ID\"/></Membership>";

	internal static string IDFilter = "<Eq><FieldRef Name=\"ID\"/><Value Type=\"Integer\">{0}</Value></Eq>";

	internal static string IDNotFilter = "<Neq><FieldRef Name=\"ID\"/><Value Type=\"Integer\">{0}</Value></Neq>";

	internal static bool DisableNetbiosSupport
	{
		get
		{
			bool result = false;
			if (!s_DisableNetbiosDomainControllerResolveEnableEmailResolveSet)
			{
				lock (s_DisableNetbiosDomainControllerResolveLockOject)
				{
					if (s_DisableNetbiosDomainControllerResolveEnableEmailResolveSet)
					{
						result = s_DisableNetbiosDomainControllerResolveEnableEmailResolve;
					}
					else
					{
						SPFarm local = SPFarm.Local;
						string text = null;
						if (null != local && local.Properties != null && local.Properties["disable-netbios-dc-resolve"] is string a && string.Equals(a, "true", StringComparison.OrdinalIgnoreCase))
						{
							s_DisableNetbiosDomainControllerResolveEnableEmailResolveSet = true;
							s_DisableNetbiosDomainControllerResolveEnableEmailResolve = true;
						}
						else
						{
							s_DisableNetbiosDomainControllerResolveEnableEmailResolveSet = true;
							s_DisableNetbiosDomainControllerResolveEnableEmailResolve = false;
						}
						result = s_DisableNetbiosDomainControllerResolveEnableEmailResolve;
					}
				}
			}
			else
			{
				result = s_DisableNetbiosDomainControllerResolveEnableEmailResolve;
			}
			return result;
		}
	}

	private static List<SPActiveDirectoryDomain> TrustedDomains
	{
		get
		{
			if (s_trustedDomains == null)
			{
				List<string> trustedForestNames = new List<string>();
				List<string> trustedDomainNames = new List<string>();
				SecurityContext.RunAsProcess(delegate
				{
					GetTrustedDomains(trustedForestNames, trustedDomainNames);
				});
				List<SPActiveDirectoryDomain> list = new List<SPActiveDirectoryDomain>();
				foreach (string item in trustedForestNames)
				{
					list.Add(new SPActiveDirectoryDomain(item, isForest: true, null, null));
				}
				foreach (string item2 in trustedDomainNames)
				{
					list.Add(new SPActiveDirectoryDomain(item2, isForest: false, null, null));
				}
				List<SPActiveDirectoryDomain> list2 = Interlocked.CompareExchange(ref s_trustedDomains, list, null);
				if (list2 == null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (string item3 in trustedForestNames)
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(" ,");
						}
						stringBuilder.Append(item3);
					}
					ULS.SendTraceTag(926049402u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Found {0} trusted forests {1}.", trustedForestNames.Count, stringBuilder.ToString());
					stringBuilder.Length = 0;
					foreach (string item4 in trustedDomainNames)
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(",");
						}
						stringBuilder.Append(item4);
					}
					ULS.SendTraceTag(926049584u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Found {0} trusted domains {1}", trustedDomainNames.Count, stringBuilder.ToString());
				}
			}
			return s_trustedDomains;
		}
	}

	private static WellknownAccountNames AccountNames
	{
		get
		{
			WellknownAccountNames wellknownAccountNames = s_AccountNames;
			if (wellknownAccountNames == null)
			{
				wellknownAccountNames = new WellknownAccountNames();
				SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null);
				byte[] array = new byte[securityIdentifier.BinaryLength];
				securityIdentifier.GetBinaryForm(array, 0);
				PeopleEditor.GetAccountFromSid(array, out var domainName, out var userName, out var sidUse);
				wellknownAccountNames.NtAuthority = domainName;
				securityIdentifier = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);
				array = new byte[securityIdentifier.BinaryLength];
				securityIdentifier.GetBinaryForm(array, 0);
				PeopleEditor.GetAccountFromSid(array, out domainName, out userName, out sidUse);
				wellknownAccountNames.Builtin = domainName;
				s_AccountNames = wellknownAccountNames;
			}
			return wellknownAccountNames;
		}
	}

	internal static bool VirtualAccountEnabled => false;

	[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	private static void GetTrustedDomains(List<string> trustedForestNames, List<string> trustedDomainNames)
	{
		Domain domain = null;
		try
		{
			try
			{
				domain = Domain.GetCurrentDomain();
				string item = domain.Forest.Name.ToLowerInvariant();
				trustedForestNames.Add(item);
			}
			catch (ActiveDirectoryObjectNotFoundException ex)
			{
				ULS.SendTraceTag(926049400u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to get computer domain or forest name. Exception message {0}, callstack {1}", ex.Message, ex.StackTrace);
			}
			if (!SPWebService.ContentService.PeoplePickerSearchInMultipleForests || domain == null)
			{
				return;
			}
			TrustRelationshipInformationCollection allTrustRelationships = domain.Forest.GetAllTrustRelationships();
			foreach (TrustRelationshipInformation item4 in allTrustRelationships)
			{
				if (item4.TrustType == TrustType.Forest && item4.TrustDirection == TrustDirection.Bidirectional)
				{
					string item2 = item4.TargetName.ToLowerInvariant();
					if (!trustedForestNames.Contains(item2))
					{
						trustedForestNames.Add(item2);
					}
				}
			}
			allTrustRelationships = domain.GetAllTrustRelationships();
			foreach (TrustRelationshipInformation item5 in allTrustRelationships)
			{
				if (item5.TrustType != TrustType.External || item5.TrustDirection != TrustDirection.Bidirectional)
				{
					continue;
				}
				string text = item5.TargetName.ToLowerInvariant();
				SPNetApi32.DomainControllerInfo dcInfo = default(SPNetApi32.DomainControllerInfo);
				if (SPNetApi32.DsGetDcName(text, SPNetApi32.GET_DC_NAME_FLAGS.DS_RETURN_DNS_NAME, out dcInfo) == 0)
				{
					string item3 = dcInfo.DnsForestName.ToLowerInvariant();
					if (!trustedForestNames.Contains(item3) && !trustedDomainNames.Contains(text))
					{
						trustedDomainNames.Add(text);
					}
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(946614838u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error when trying to get trusted forests and domains. Exception message: {0}, callstack: {1}", ex2.Message, ex2.StackTrace);
		}
		finally
		{
			domain?.Dispose();
			domain = null;
		}
	}

	internal static List<SPPrincipalResolver> GetWindowsPrincipalResolvers(SPWebApplication webApp, bool includeUpnInOperations, string userAccountDirectoryPathRestriction, SPPrincipalResolver bySidResolver)
	{
		List<SPPrincipalResolver> list = new List<SPPrincipalResolver>();
		if (string.IsNullOrEmpty(userAccountDirectoryPathRestriction))
		{
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>(StringComparer.InvariantCultureIgnoreCase);
			foreach (string distributionListSearchDomain in webApp.PeoplePickerSettings.DistributionListSearchDomains)
			{
				if (!dictionary.ContainsKey(distributionListSearchDomain))
				{
					dictionary.Add(distributionListSearchDomain, value: true);
				}
			}
			foreach (SPPeoplePickerSearchActiveDirectoryDomain searchActiveDirectoryDomain in webApp.PeoplePickerSettings.SearchActiveDirectoryDomains)
			{
				SPActiveDirectoryDomain sPActiveDirectoryDomain = new SPActiveDirectoryDomain(searchActiveDirectoryDomain);
				bool bSearchDistributionList = dictionary.Count == 0 || dictionary.ContainsKey(sPActiveDirectoryDomain.Name);
				string text = searchActiveDirectoryDomain.CustomFilter;
				if (string.IsNullOrEmpty(text))
				{
					text = webApp.PeoplePickerSettings.ActiveDirectoryCustomFilter;
				}
				list.Add(new SPActiveDirectoryPrincipalResolver(sPActiveDirectoryDomain, webApp.PeoplePickerSettings.ActiveDirectoryCustomQuery, text, webApp.PeoplePickerSettings.ActiveDirectorySearchTimeout, bSearchDistributionList, includeUpnInOperations));
			}
			if (list.Count == 0)
			{
				foreach (SPActiveDirectoryDomain trustedDomain in TrustedDomains)
				{
					bool bSearchDistributionList2 = dictionary.Count == 0 || dictionary.ContainsKey(trustedDomain.Name);
					list.Add(new SPActiveDirectoryPrincipalResolver(trustedDomain, webApp.PeoplePickerSettings.ActiveDirectoryCustomQuery, webApp.PeoplePickerSettings.ActiveDirectoryCustomFilter, webApp.PeoplePickerSettings.ActiveDirectorySearchTimeout, bSearchDistributionList2, includeUpnInOperations));
				}
			}
			if (list.Count == 0)
			{
				SPActiveDirectoryDomain globalCatalog = new SPActiveDirectoryDomain();
				list.Add(new SPActiveDirectoryPrincipalResolver(globalCatalog, webApp.PeoplePickerSettings.ActiveDirectoryCustomQuery, webApp.PeoplePickerSettings.ActiveDirectoryCustomFilter, webApp.PeoplePickerSettings.ActiveDirectorySearchTimeout, bSearchDistributionList: true, includeUpnInOperations));
			}
		}
		else
		{
			list.Add(new SPActiveDirectoryPrincipalResolver(new SPActiveDirectoryDomainWithPath(userAccountDirectoryPathRestriction, webApp.PeoplePickerSettings.ReferralChasingOption), webApp.PeoplePickerSettings.ActiveDirectoryCustomQuery, webApp.PeoplePickerSettings.ActiveDirectoryCustomFilter, webApp.PeoplePickerSettings.ActiveDirectorySearchTimeout, bSearchDistributionList: true, includeUpnInOperations));
		}
		if (bySidResolver != null)
		{
			list.Insert(0, bySidResolver);
		}
		return list;
	}

	internal static List<SPPrincipalResolver> CreatePrincipalResolvers(SPWebApplication webApp, ICollection<SPUrlZone> urlZones, SPUrlZone? currentZone, SPPrincipalResolver bySidResolver, string userAccountDirectoryPathRestriction, bool alwaysAddWindowsResolver, bool includeUpnInOperations)
	{
		List<SPPrincipalResolver> list = new List<SPPrincipalResolver>();
		if (webApp == null)
		{
			SPActiveDirectoryDomain globalCatalog = new SPActiveDirectoryDomain();
			list.Add(new SPActiveDirectoryPrincipalResolver(globalCatalog, null, null, new TimeSpan(0, 0, DefaultActiveDirectorySearchTimeout), bSearchDistributionList: true, includeUpnInOperations));
			if (bySidResolver != null)
			{
				list.Insert(0, bySidResolver);
			}
		}
		else
		{
			bool flag = false;
			foreach (SPUrlZone urlZone in urlZones)
			{
				SPIisSettings sPIisSettings = webApp.IisSettings[urlZone];
				if (!flag && (sPIisSettings.AuthenticationMode == AuthenticationMode.Windows || sPIisSettings.UseClaimsAuthentication))
				{
					List<SPPrincipalResolver> windowsPrincipalResolvers = GetWindowsPrincipalResolvers(webApp, includeUpnInOperations, userAccountDirectoryPathRestriction, bySidResolver);
					if (currentZone == urlZone)
					{
						list.InsertRange(0, windowsPrincipalResolvers);
					}
					else
					{
						list.AddRange(windowsPrincipalResolvers);
					}
					flag = true;
				}
				if ((sPIisSettings.UseClaimsAuthentication || sPIisSettings.AuthenticationMode != AuthenticationMode.Forms) && (!sPIisSettings.UseClaimsAuthentication || !sPIisSettings.UseFormsClaimsAuthenticationProvider))
				{
					continue;
				}
				SPPrincipalResolver sPPrincipalResolver = null;
				SPPrincipalResolver sPPrincipalResolver2 = null;
				if (!string.IsNullOrEmpty(sPIisSettings.MembershipProviderName))
				{
					sPPrincipalResolver = new SPMembershipProviderPrincipalResolver(sPIisSettings.MembershipProviderName);
				}
				if (!string.IsNullOrEmpty(sPIisSettings.RoleManagerName))
				{
					sPPrincipalResolver2 = new SPRoleProviderPrincipalResolver(sPIisSettings.RoleManagerName);
				}
				if (currentZone == urlZone)
				{
					if (sPPrincipalResolver != null)
					{
						list.Insert(0, sPPrincipalResolver);
					}
					if (sPPrincipalResolver2 != null)
					{
						list.Insert(0, sPPrincipalResolver2);
					}
				}
				else
				{
					if (sPPrincipalResolver2 != null)
					{
						list.Add(sPPrincipalResolver2);
					}
					if (sPPrincipalResolver != null)
					{
						list.Add(sPPrincipalResolver);
					}
				}
			}
			if (alwaysAddWindowsResolver && !flag)
			{
				List<SPPrincipalResolver> windowsPrincipalResolvers2 = GetWindowsPrincipalResolvers(webApp, includeUpnInOperations, userAccountDirectoryPathRestriction, bySidResolver);
				flag = true;
				list.AddRange(windowsPrincipalResolvers2);
			}
		}
		return list;
	}

	internal static SPPrincipalInfo ResolveAgainstUserInfoList(SPWeb web, string input, bool inputIsEmailOnly, string accountName, SPPrincipalType scopes)
	{
		SPSite site = web.Site;
		new List<SPPrincipalInfo>();
		SPPrincipalInfo sPPrincipalInfo = null;
		SPIncomingEmailService value = SPFarm.Local.Services.GetValue<SPIncomingEmailService>("");
		string serverDisplayAddress = value.ServerDisplayAddress;
		int num = input.IndexOf('@');
		string dLAlias;
		string dLAliasServerAddress;
		if (num > 0 && num < input.Length && !string.IsNullOrEmpty(serverDisplayAddress) && SPUtility.StsCompareStrings(input.Substring(num + 1), serverDisplayAddress))
		{
			dLAlias = input.Substring(0, num);
			dLAliasServerAddress = serverDisplayAddress;
		}
		else
		{
			dLAlias = null;
			dLAliasServerAddress = null;
		}
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, web))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecResolvePrincipal(site.ID, input, inputIsEmailOnly, accountName, dLAlias, dLAliasServerAddress, (int)scopes);
			using SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sPSqlCommand);
			if (sqlDataReader.Read())
			{
				int num2 = 0;
				int @int = sqlDataReader.GetInt32(num2++);
				SPPrincipalType int2 = (SPPrincipalType)sqlDataReader.GetInt32(num2++);
				int int3 = sqlDataReader.GetInt32(num2++);
				string text = sqlDataReader.GetString(num2++);
				string email = null;
				if (!sqlDataReader.IsDBNull(num2))
				{
					email = sqlDataReader.GetString(num2);
				}
				num2++;
				string displayName = null;
				if (!sqlDataReader.IsDBNull(num2))
				{
					displayName = sqlDataReader.GetString(num2);
				}
				num2++;
				sPPrincipalInfo = new SPPrincipalInfo((MatchType)@int, int2, text, int3, email, string.Empty, string.Empty, displayName, string.Empty, string.Empty);
				if (!SPGlobal.GetIsSPO(defaultValue: true) && sPPrincipalInfo != null && SPActiveDirectoryClaimProvider.IsEmailResolveDisabled(web.Site.WebApplication) && MatchType.EmailAddress == sPPrincipalInfo.MatchType && SPPrincipalType.User == int2 && SPClaimEncodingManager.IsEncodedClaim(text))
				{
					SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(text);
					if (sPClaim != null && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Windows, sPClaim.OriginalIssuer))
					{
						ULS.SendTraceTag(9244899u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Discarding matching resolve principal '{0}'.", text);
						sPPrincipalInfo = null;
					}
				}
			}
		}
		if (sPPrincipalInfo != null && web.UserInfoListId != Guid.Empty)
		{
			List<int> list = new List<int>();
			list.Add(sPPrincipalInfo.PrincipalId);
			IDictionary<int, SPPrincipalInfo> principalInfoByIds = GetPrincipalInfoByIds(web, list, includeDeleted: false);
			SPPrincipalInfo value2 = null;
			if (principalInfoByIds.TryGetValue(sPPrincipalInfo.PrincipalId, out value2) && value2 != null)
			{
				value2.MatchType = sPPrincipalInfo.MatchType;
				sPPrincipalInfo = value2;
			}
		}
		return sPPrincipalInfo;
	}

	internal static SPPrincipalInfo ResolveAgainstAD(string input, bool inputIsEmailOnly, bool useUpnInResolve, SPActiveDirectoryDomain globalCatalog, SPPrincipalType scopes, SPUserCollection usersContainer, TimeSpan searchTimeout, string customFilter)
	{
		PeopleEditor.SearchParameter[] searchParametersToUse = PeopleEditor.SearchParametersToUse;
		if (input != null)
		{
			input = input.Trim();
		}
		if (string.IsNullOrEmpty(input))
		{
			return null;
		}
		if (!SPKernel32.IsNLSDefinedString(input))
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 1;
		for (int i = 0; i < searchParametersToUse.Length; i++)
		{
			if (((uint)num & (uint)scopes) != 0)
			{
				string text = (inputIsEmailOnly ? searchParametersToUse[i].EmailOnlyExactMatchFilter : (useUpnInResolve ? searchParametersToUse[i].ExactMatchFilterWithUpn : searchParametersToUse[i].ExactMatchFilter));
				if (text != null)
				{
					stringBuilder.Append(text);
				}
			}
			num <<= 1;
		}
		if (stringBuilder.Length == 0)
		{
			return null;
		}
		string format = "(|" + stringBuilder.ToString() + ")";
		format = string.Format(CultureInfo.InvariantCulture, format, new object[1] { SPLDAP.EncodeLDAPFilterString(input) });
		if (!string.IsNullOrEmpty(customFilter))
		{
			customFilter = customFilter.Trim();
			if (customFilter.Length != 0)
			{
				format = "(&" + format + customFilter + ")";
			}
		}
		ArrayList rgResults = null;
		int num2;
		try
		{
			num2 = PeopleEditor.SearchFromGC(globalCatalog, format, useUpnInResolve ? SPUtility.ResolveUserAdPropertiesWithUpn : SPUtility.ResolveUserAdProperties, (int)searchTimeout.TotalSeconds, 20, usersContainer, out rgResults);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(929456743u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Exception when resolve principal \"{0}\" from domain \"{1}\". Exception: \"{2}\", StackTrace: \"{3}\".", input, globalCatalog.Name, ex.Message, ex.StackTrace);
			throw;
		}
		if (num2 == 0 && rgResults != null)
		{
			return GetExactMatchFromCandidates(input, scopes, ref rgResults);
		}
		return null;
	}

	private static SPPrincipalInfo GetExactMatchFromCandidates(string input, SPPrincipalType scopes, ref ArrayList rgResults)
	{
		List<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
		List<SPPrincipalInfo> list2 = new List<SPPrincipalInfo>();
		List<SPPrincipalInfo> list3 = new List<SPPrincipalInfo>();
		List<SPPrincipalInfo> list4 = new List<SPPrincipalInfo>();
		List<SPPrincipalInfo> list5 = new List<SPPrincipalInfo>();
		List<SPPrincipalInfo> list6 = new List<SPPrincipalInfo>();
		foreach (PeopleEditor.SearchedADResult rgResult in rgResults)
		{
			SPPrincipalType principalType = GetPrincipalType(rgResult.SidNameUse, rgResult.ADResult);
			if ((principalType & scopes) == 0)
			{
				continue;
			}
			SPPrincipalInfo userInfoFromResultProperties = GetUserInfoFromResultProperties(input, principalType, rgResult);
			if (userInfoFromResultProperties != null)
			{
				switch (userInfoFromResultProperties.MatchType)
				{
				case MatchType.AccountName:
					list.Add(userInfoFromResultProperties);
					break;
				case MatchType.EmailAddress:
					list2.Add(userInfoFromResultProperties);
					break;
				case MatchType.SIPAddress:
					list3.Add(userInfoFromResultProperties);
					break;
				case MatchType.DisplayName:
					list4.Add(userInfoFromResultProperties);
					break;
				case MatchType.SID:
					list5.Add(userInfoFromResultProperties);
					break;
				case MatchType.UPN:
					list6.Add(userInfoFromResultProperties);
					break;
				}
			}
		}
		if (list.Count == 1)
		{
			return list[0];
		}
		if (list2.Count == 1)
		{
			return list2[0];
		}
		if (list3.Count == 1)
		{
			return list3[0];
		}
		if (list4.Count == 1)
		{
			return list4[0];
		}
		if (list5.Count == 1)
		{
			return list5[0];
		}
		if (list6.Count == 1)
		{
			return list6[0];
		}
		return null;
	}

	private static SPPrincipalInfo GetUserInfoFromResultProperties(string input, SPPrincipalType principalType, PeopleEditor.SearchedADResult adResult)
	{
		ResultPropertyCollection aDResult = adResult.ADResult;
		string stringProp = SPLDAP.GetStringProp(aDResult, "samAccountName");
		string stringProp2 = SPLDAP.GetStringProp(aDResult, "userPrincipalName");
		List<string> list = new List<string>();
		string stringProp3 = SPLDAP.GetStringProp(aDResult, "mail");
		if (!string.IsNullOrEmpty(stringProp3))
		{
			list.Add(stringProp3);
		}
		List<string> list2 = new List<string>();
		stringProp3 = SPLDAP.GetStringProp(aDResult, "displayName");
		if (!string.IsNullOrEmpty(stringProp3))
		{
			list2.Add(stringProp3);
		}
		stringProp3 = SPLDAP.GetStringProp(aDResult, "cn");
		if (!string.IsNullOrEmpty(stringProp3))
		{
			list2.Add(stringProp3);
		}
		string str = ((!(SPLDAP.GetObjectProp(aDResult, "objectSID") is byte[] byteSid)) ? "" : SPGlobal.ConvertSidToStringSid(byteSid));
		List<string> list3 = new List<string>();
		ResultPropertyValueCollection resultPropertyValueCollection = aDResult["proxyAddresses"];
		if (resultPropertyValueCollection != null)
		{
			foreach (object item in resultPropertyValueCollection)
			{
				stringProp3 = item as string;
				if (string.IsNullOrEmpty(stringProp3))
				{
					continue;
				}
				if (SPUtility.StsStartsWith(stringProp3, "sip:"))
				{
					string text = stringProp3.Substring("sip:".Length);
					if (text.Length > 0)
					{
						list3.Add(text);
					}
				}
				else if (SPUtility.StsStartsWith(stringProp3, "smtp:"))
				{
					string text2 = stringProp3.Substring("smtp:".Length);
					if (text2.Length > 0)
					{
						list.Add(text2);
					}
				}
			}
		}
		MatchType matchType = MatchType.Invalid;
		if (SPUtility.StsCompareStrings(stringProp, input))
		{
			matchType = MatchType.AccountName;
		}
		if (matchType == MatchType.Invalid)
		{
			foreach (string item2 in list)
			{
				if (SPUtility.StsCompareStrings(item2, input))
				{
					matchType = MatchType.EmailAddress;
					break;
				}
			}
		}
		if (matchType == MatchType.Invalid)
		{
			foreach (string item3 in list3)
			{
				if (SPUtility.StsCompareStrings(item3, input))
				{
					matchType = MatchType.SIPAddress;
					break;
				}
			}
		}
		if (SPUtility.StsCompareStrings(stringProp2, input))
		{
			matchType = MatchType.UPN;
		}
		if (matchType == MatchType.Invalid)
		{
			foreach (string item4 in list2)
			{
				if (SPUtility.StsCompareStrings(item4, input))
				{
					matchType = MatchType.DisplayName;
					break;
				}
			}
		}
		if (matchType == MatchType.Invalid && SPUtility.StsCompareStrings(str, input))
		{
			matchType = MatchType.SID;
		}
		if (matchType == MatchType.Invalid)
		{
			return null;
		}
		return SPPrincipalInfo.CreateFromADResult(matchType, principalType, adResult);
	}

	internal static List<SPPrincipalInfo> SearchAgainstAD(string input, bool useUpnInResolve, SPActiveDirectoryDomain domainController, SPPrincipalType scopes, SPUserCollection usersContainer, int maxCount, string customQuery, string customFilter, TimeSpan searchTimeout, out bool reachMaxCount)
	{
		List<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
		reachMaxCount = false;
		PeopleEditor.SearchParameter[] searchParametersToUse = PeopleEditor.SearchParametersToUse;
		if (input != null)
		{
			input = input.Trim();
		}
		if (string.IsNullOrEmpty(input))
		{
			return list;
		}
		if (!SPKernel32.IsNLSDefinedString(input))
		{
			return list;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 1;
		for (int i = 0; i < searchParametersToUse.Length; i++)
		{
			if (((uint)num & (uint)scopes) != 0)
			{
				string text = (useUpnInResolve ? searchParametersToUse[i].NameSearchFilterWithUpn : searchParametersToUse[i].NameSearchFilter);
				if (text != null)
				{
					stringBuilder.Append(text);
				}
			}
			num <<= 1;
		}
		if (stringBuilder.Length == 0)
		{
			return list;
		}
		string format = "(|" + stringBuilder.ToString() + ")";
		string text2 = null;
		int num2 = input.IndexOf('\\');
		if (num2 > 0 && num2 != input.Length - 1)
		{
			text2 = input.Substring(num2 + 1);
		}
		else
		{
			num2 = input.IndexOf('@');
			if (num2 > 0)
			{
				text2 = input.Substring(0, num2);
			}
		}
		if (string.IsNullOrEmpty(text2))
		{
			text2 = input;
		}
		if (!string.IsNullOrEmpty(customQuery))
		{
			customQuery = string.Format(CultureInfo.InvariantCulture, customQuery, new object[1] { SPLDAP.EncodeLDAPFilterString(input) });
		}
		format = string.Format(CultureInfo.InvariantCulture, format, new object[3]
		{
			SPLDAP.EncodeLDAPFilterString(input),
			SPLDAP.EncodeLDAPFilterString(text2),
			customQuery
		});
		if (customFilter != null)
		{
			customFilter = customFilter.Trim();
			if (customFilter.Length != 0)
			{
				format = "(&" + format + customFilter + ")";
			}
		}
		ArrayList rgResults = null;
		int num3;
		try
		{
			num3 = PeopleEditor.SearchFromGC(domainController, format, useUpnInResolve ? SPUtility.ResolveUserAdPropertiesWithUpn : SPUtility.ResolveUserAdProperties, (int)searchTimeout.TotalSeconds, maxCount, usersContainer, out rgResults);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(929456744u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Exception when search \"{0}\" from domain \"{1}\". Exception: \"{2}\", StackTrace: \"{3}\".", input, domainController.Name, ex.Message, ex.StackTrace);
			throw;
		}
		reachMaxCount = num3 == 1;
		if (rgResults != null)
		{
			foreach (PeopleEditor.SearchedADResult item2 in rgResults)
			{
				SPPrincipalType principalType = GetPrincipalType(item2.SidNameUse, item2.ADResult);
				if ((principalType & scopes) != SPPrincipalType.None)
				{
					SPPrincipalInfo item = SPPrincipalInfo.CreateFromADResult(MatchType.Invalid, principalType, item2);
					list.Add(item);
				}
			}
		}
		return list;
	}

	internal static SPPrincipalType GetPrincipalType(SPAdvApi32.SID_NAME_USE sidNameUse, ResultPropertyCollection props)
	{
		SPPrincipalType result = SPPrincipalType.None;
		if (sidNameUse == SPAdvApi32.SID_NAME_USE.SidTypeUser)
		{
			result = SPPrincipalType.User;
		}
		if (sidNameUse == SPAdvApi32.SID_NAME_USE.SidTypeGroup || sidNameUse == SPAdvApi32.SID_NAME_USE.SidTypeWellKnownGroup || sidNameUse == SPAdvApi32.SID_NAME_USE.SidTypeAlias)
		{
			result = SPPrincipalType.SecurityGroup;
			if (props != null && SPLDAP.GetObjectProp(props, "groupType") is int num)
			{
				if ((num & 0x80000000u) == 0)
				{
					result = SPPrincipalType.DistributionList;
				}
				else if ((num & 4) != 0 && !IsAccountInCurrentDomain(props))
				{
					result = SPPrincipalType.None;
				}
			}
		}
		return result;
	}

	private static bool IsAccountInCurrentDomain(ResultPropertyCollection props)
	{
		SPAdvApi32.SID_NAME_USE sidUse = SPAdvApi32.SID_NAME_USE.SidTypeInvalid;
		string domainName = null;
		string userName = null;
		byte[] sID = PeopleEditor.GetSID(props);
		PeopleEditor.GetAccountFromSid(sID, out domainName, out userName, out sidUse);
		return SPUtility.StsCompareStrings(SPServer.Domain, domainName);
	}

	internal static bool ShouldWellknownGroupBeTreatedAsUser(SecurityIdentifier sid)
	{
		for (int i = 0; i < s_WellKnownSidShouldBeTreatedAsUser.Length; i++)
		{
			if (sid.IsWellKnown(s_WellKnownSidShouldBeTreatedAsUser[i]))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool SidIsUser(byte[] bSid)
	{
		PeopleEditor.GetAccountFromSid(bSid, out var _, out var _, out var sidUse);
		if (SPAdvApi32.SID_NAME_USE.SidTypeUser == sidUse)
		{
			return true;
		}
		if (SPAdvApi32.SID_NAME_USE.SidTypeWellKnownGroup == sidUse)
		{
			SecurityIdentifier sid = new SecurityIdentifier(bSid, 0);
			if (ShouldWellknownGroupBeTreatedAsUser(sid))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool IsAllowedAccount(string domainName, SPWeb web, SPWebApplication webApp)
	{
		if (web != null)
		{
			webApp = web.Site.WebApplication;
		}
		if (webApp == null)
		{
			return true;
		}
		if (SPUtility.StsCompareStrings(domainName, Environment.MachineName) && !webApp.PeoplePickerSettings.AllowLocalAccount)
		{
			return false;
		}
		return true;
	}

	internal static bool IsLocalAccount(string loginName)
	{
		SecurityIdentifier sid = AccountNameToSid(loginName);
		return IsLocalAccount(sid);
	}

	internal static bool IsLocalAccount(SecurityIdentifier sid)
	{
		if (sid.IsWellKnown(WellKnownSidType.NetworkServiceSid) || sid.IsWellKnown(WellKnownSidType.LocalServiceSid) || sid.IsWellKnown(WellKnownSidType.LocalSystemSid))
		{
			return true;
		}
		string text = SidToAccountName(sid);
		if (VirtualAccountEnabled && (IsNTServiceVirtualAccount(text) || IsIISAppPoolVirtualAccount(text)))
		{
			return true;
		}
		int num = text.IndexOf('\\');
		if (num <= 0)
		{
			return true;
		}
		string str = text.Substring(0, num);
		return SPUtility.StsCompareStrings(Environment.MachineName, str);
	}

	internal static void WarnIfLocalAccountOnFarm(SecurityIdentifier sid, string accountUser)
	{
		if (SPServerRole.SingleServer != SPServer.LocalServerRole && IsLocalAccount(sid))
		{
			string @string = SidToAccountName(sid);
			ULSEvent.eventWSSLocalAccountInFarmWarning.Send(accountUser, @string);
		}
	}

	internal static bool DoesUserMeetDirectoryPathRestriction(ResultPropertyCollection props, string userAccountDirectoryPath, bool includeServiceAccountDirectoryPaths, SPWebApplication webApp)
	{
		if (string.IsNullOrEmpty(userAccountDirectoryPath))
		{
			return true;
		}
		string text = SPLDAP.GetObjectProp(props, "distinguishedName") as string;
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		if (text.EndsWith(userAccountDirectoryPath, StringComparison.InvariantCultureIgnoreCase))
		{
			return true;
		}
		if (includeServiceAccountDirectoryPaths)
		{
			foreach (string serviceAccountDirectoryPath in webApp.PeoplePickerSettings.ServiceAccountDirectoryPaths)
			{
				if (text.EndsWith(serviceAccountDirectoryPath, StringComparison.InvariantCultureIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	[EnvironmentPermission(SecurityAction.Assert, Read = "COMPUTERNAME")]
	internal static SPActiveDirectoryDomain GetDomainControllerToSearch(SPWebApplication webApp, string domainName)
	{
		if (SPUtility.StsCompareStrings(domainName, Environment.MachineName) || SPUtility.StsCompareStrings(domainName, AccountNames.Builtin) || SPUtility.StsCompareStrings(domainName, AccountNames.NtAuthority) || IsNTServiceDomain(domainName) || IsIisAppPoolDomain(domainName))
		{
			return null;
		}
		string domainDnsName = null;
		string forestDnsName = null;
		bool flag = null != webApp && DisableNetbiosSupport;
		int ret = -1;
		SecurityContext.RunAsProcess(delegate
		{
			SPNetApi32.DomainControllerInfo dcInfo = default(SPNetApi32.DomainControllerInfo);
			ret = SPNetApi32.DsGetDcName(domainName, SPNetApi32.GET_DC_NAME_FLAGS.DS_IS_FLAT_NAME | SPNetApi32.GET_DC_NAME_FLAGS.DS_RETURN_DNS_NAME, out dcInfo);
			if (ret == 0)
			{
				domainDnsName = dcInfo.DomainName;
				forestDnsName = dcInfo.DnsForestName;
			}
			else
			{
				ULS.SendTraceTag(926049585u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to get domain DNS or forest DNS for domain {0}. ErrorCode={1}", domainName, ret);
			}
		});
		bool flag2 = string.IsNullOrEmpty(domainDnsName) || string.IsNullOrEmpty(forestDnsName);
		if (!flag && flag2)
		{
			throw new ArgumentException(SPResource.GetString("InvalidArgumentText", "domainName"));
		}
		if (webApp != null)
		{
			foreach (SPPeoplePickerSearchActiveDirectoryDomain searchActiveDirectoryDomain in webApp.PeoplePickerSettings.SearchActiveDirectoryDomains)
			{
				if ((searchActiveDirectoryDomain.IsForest && SPUtility.StsCompareStrings(forestDnsName, searchActiveDirectoryDomain.DomainName)) || (!searchActiveDirectoryDomain.IsForest && SPUtility.StsCompareStrings(domainDnsName, searchActiveDirectoryDomain.DomainName)))
				{
					return new SPActiveDirectoryDomain(searchActiveDirectoryDomain);
				}
				if (flag && !searchActiveDirectoryDomain.IsForest && searchActiveDirectoryDomain.ShortDomainName != null && SPUtility.StsCompareStrings(domainName, searchActiveDirectoryDomain.ShortDomainName))
				{
					return new SPActiveDirectoryDomain(searchActiveDirectoryDomain);
				}
			}
		}
		if (flag && flag2)
		{
			ULS.SendTraceTag(2446805u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "No matching picker domain DNS setting for domain {0}. ErrorCode={1}", domainName, ret);
			throw new ArgumentException(SPResource.GetString("InvalidArgumentText", "domainName"));
		}
		return new SPActiveDirectoryDomain(domainDnsName, isForest: false, null, null);
	}

	internal static void ReportMissingProvider(string providerName, bool isRole)
	{
		if (!string.IsNullOrEmpty(providerName) && s_ReportedMissingProviders[providerName] == null)
		{
			string text = (isRole ? SPResource.GetString("RoleManagerNotConfigured", providerName) : SPResource.GetString("MembershipProviderNotConfigured", providerName));
			ULSEvent.eventULS6143.Send(text);
			ULS.SendTraceTag(929456745u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "{0}", text);
			s_ReportedMissingProviders[providerName] = providerName;
		}
	}

	internal static SPGroup GetLimitedAccessGroup(SPWeb web)
	{
		if (web == null)
		{
			throw SPUtility.GetStandardArgumentNullException("web");
		}
		web.SiteGroups.EnsureHiddenGroup("Limited Access System Group", "Limited Access System Group");
		web.SiteGroups.Undirty();
		return web.SiteGroups.GetByName("Limited Access System Group");
	}

	internal static void AddToLimitedAccessSystemGroup(SPWeb elevatedSPWeb, SPListItem item, SPUser limitedAccessSPUser)
	{
		AddToLimitedAccessSystemGroup(elevatedSPWeb, item, new SPUser[1] { limitedAccessSPUser });
	}

	internal static void AddToLimitedAccessSystemGroup(SPWeb elevatedSPWeb, SPListItem item, IEnumerable<SPUser> limitedAccessSPUsers)
	{
		bool allowUnsafeUpdates = elevatedSPWeb.AllowUnsafeUpdates;
		bool allowUnsafeUpdates2 = elevatedSPWeb.Site.AllowUnsafeUpdates;
		elevatedSPWeb.AllowUnsafeUpdates = true;
		elevatedSPWeb.Site.AllowUnsafeUpdates = true;
		SPGroup sPGroup = null;
		try
		{
			sPGroup = GetLimitedAccessGroup(elevatedSPWeb);
			bool flag = false;
			foreach (SPUser limitedAccessSPUser in limitedAccessSPUsers)
			{
				if (sPGroup.Users.GetByIDNoThrow(limitedAccessSPUser.ID) == null)
				{
					sPGroup.AddUser(limitedAccessSPUser);
					flag = true;
				}
			}
			if (flag)
			{
				sPGroup.Update();
			}
		}
		catch (SPException ex)
		{
			if (ex.ErrorCode != -2146232060 && ex.ErrorCode != -2147024816 && ex.ErrorCode != -2130239158)
			{
				throw;
			}
			ULS.SendTraceTag(22889612u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AddToLimitedAccessSystemGroup : Limited access group or user add failed. Retrying.");
			elevatedSPWeb.SiteGroups.Undirty();
			sPGroup = GetLimitedAccessGroup(elevatedSPWeb);
			sPGroup.Users.Undirty();
			bool flag2 = false;
			foreach (SPUser limitedAccessSPUser2 in limitedAccessSPUsers)
			{
				if (sPGroup.Users.GetByIDNoThrow(limitedAccessSPUser2.ID) == null)
				{
					sPGroup.AddUser(limitedAccessSPUser2);
					flag2 = true;
				}
			}
			if (flag2)
			{
				sPGroup.Update();
			}
		}
		if (!SPKillSwitch.IsActivated(PerfImproveToAvoidElevatedObjectToRunDbQueryKillswitchId, "11/15/2017", "Performance improvement to avoid using elevated object to run Db query"))
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ManagePermissions))
			{
				item.RoleAssignments.Add(sPGroup);
			}
		}
		else
		{
			SPListItem sPListItem = null;
			SPResourcePath path = SPResourcePath.FromDecodedUrl(elevatedSPWeb.RootFolder.ServerRelativePath.DecodedUrl + item.Path.DecodedUrl);
			sPListItem = elevatedSPWeb.GetListItem(path);
			sPListItem.RoleAssignments.Add(sPGroup);
		}
		elevatedSPWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		elevatedSPWeb.Site.AllowUnsafeUpdates = allowUnsafeUpdates2;
	}

	internal static void AddToItemScopeAndLimitedAccessGroups(SPWeb web, bool isElevated, SPListItem item, SPUser user, SPRoleAssignment roleAssignment)
	{
		using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(SPAuditSuppressionFlags.SkipSharingEventsAudit))
		{
			if (!isElevated)
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using SPSite sPSite = new SPSite(web.Site.ID);
					using SPWeb elevatedSPWeb = sPSite.OpenWeb(web.ID);
					AddToLimitedAccessSystemGroup(elevatedSPWeb, item, user);
				});
			}
			else
			{
				AddToLimitedAccessSystemGroup(web, item, user);
			}
			item.RoleAssignments.AddToCurrentScopeOnly(roleAssignment);
		}
	}

	internal static List<SPPrincipalInfo> SearchUserInfoList(SPWeb web, string input, SPPrincipalType scopes, SPUserCollection usersContainer, int maxCount, out bool reachMaxCount)
	{
		ULS.SendTraceTag(17372948u, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Verbose, "Running a search in the user info list. SPWeb: '{0}', Input: '<name>{1}</name>', SPPrincipalType: '{2}', SPUserCollection: '{3}', MaxCount: '{4}'.", web.ID.ToString(), input, scopes.ToString(), (usersContainer == null) ? "null" : "non-null", maxCount.ToString());
		List<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
		reachMaxCount = false;
		string contentTypeFilter = GetContentTypeFilter(scopes);
		if (contentTypeFilter == null)
		{
			return list;
		}
		string text = string.Format(CultureInfo.InvariantCulture, SearchUserInfoFieldFilter, new object[1] { SPHttpUtility.XmlValueEncode(input) });
		if (web.Site.CompatibilityLevel >= 15)
		{
			text = string.Format(CultureInfo.InvariantCulture, SearchUserHiddenInUIFilter, new object[1] { text });
		}
		string text2 = (string.IsNullOrEmpty(contentTypeFilter) ? text : ("<And>" + contentTypeFilter + text + "</And>"));
		if (usersContainer != null && usersContainer.UserCollectionType == SPUserCollectionType.UCT_GroupUsers && usersContainer.WithinGroup != null)
		{
			string text3 = string.Format(CultureInfo.InvariantCulture, GroupMembershipFilter, new object[1] { SPHttpUtility.XmlValueEncode(usersContainer.WithinGroup.ID.ToString(CultureInfo.InvariantCulture)) });
			text2 = "<And>" + text2 + text3 + "</And>";
		}
		SPList siteUserInfoList = web.SiteUserInfoList;
		SPQuery sPQuery = new SPQuery();
		sPQuery.ViewFields = SearchUserInfoViewFieldsWithOtherMail;
		sPQuery.RowLimit = (uint)(maxCount + 1);
		sPQuery.Query = string.Format(CultureInfo.InvariantCulture, SearchUserInfoQuery, new object[1] { text2 });
		SPListItemCollection items = siteUserInfoList.GetItems(sPQuery);
		int num = 0;
		bool flag = false;
		bool flag2 = false;
		ULS.SendTraceTag(17372949u, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.VerboseEx, "Found items for user info list search. SPWeb: '{0}', Input: '<name>{1}</name>', SPPrincipalType: '{2}', SPUserCollection: '{3}', MaxCount: '{4}', Matches: '{5}',\r\n                addEveryone: '{6}', addEveryoneExceptExternal: '{7}'.", web.ID.ToString(), input, scopes.ToString(), (usersContainer == null) ? "null" : "non-null", maxCount.ToString(), items.Count.ToString(), flag.ToString(), flag2.ToString());
		foreach (SPListItem item in items)
		{
			SPPrincipalType principalTypeFromListItem = GetPrincipalTypeFromListItem(item);
			string text4 = (string)item["Name"];
			bool flag3 = true;
			if (usersContainer != null && principalTypeFromListItem != SPPrincipalType.SharePointGroup)
			{
				SPUser byLoginNoThrow = usersContainer.GetByLoginNoThrow(text4);
				flag3 = byLoginNoThrow != null;
			}
			if (flag3)
			{
				ULS.SendTraceTag(17372951u, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Verbose, "Found matching item in user info list search. UserName: '<name>{0}</name>', PrincipalType: '{1}'.", text4, principalTypeFromListItem.ToString());
				string displayName = (string)item["Title"];
				string email = (string)item["EMail"];
				int iD = item.ID;
				string department = (string)item["Department"];
				string jobTitle = (string)item["JobTitle"];
				string sip = (string)item["SipAddress"];
				string mobile = (string)item["MobilePhone"];
				string text5 = string.Empty;
				try
				{
					text5 = (string)item["OtherMail"];
					ULS.SendTraceTag(23696535u, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Medium, "SPUserUtility2::SearchUserInfoList:othermail field value is '{0}.", text5);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(23696536u, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Unexpected, "SPUserUtility2::SearchUserInfoList:could not get othermail field value. Exception thrown '{0}'.", ex.ToString());
				}
				if (!string.IsNullOrEmpty(text5))
				{
					list.Add(new SPPrincipalInfo(MatchType.Invalid, principalTypeFromListItem, text4, iD, email, sip, mobile, displayName, department, jobTitle, isShareByEmailGuestUser: false, string.Empty, string.Empty, text5));
					ULS.SendTraceTag(24924293u, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Medium, "SpUserUtility2::SearchUserInfoList: instantiating principalinfo oject with othermail of value: '{0}'.", text5);
				}
				else
				{
					list.Add(new SPPrincipalInfo(MatchType.Invalid, principalTypeFromListItem, text4, iD, email, sip, mobile, displayName, department, jobTitle));
				}
				num++;
				if (num >= maxCount)
				{
					reachMaxCount = true;
					break;
				}
			}
		}
		ULS.SendTraceTag(17372952u, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Verbose, "Returning items for user info list search. SPWeb: '{0}', Input: '<name>{1}</name>', SPPrincipalType: '{2}', SPUserCollection: '{3}', MaxCount: '{4}', Matches: '{5}'.", web.ID.ToString(), input, scopes.ToString(), (usersContainer == null) ? "null" : "non-null", maxCount.ToString(), list.Count.ToString());
		return list;
	}

	internal static string GetContentTypeFilter(SPPrincipalType scopes)
	{
		List<string> list = new List<string>();
		if ((scopes & SPPrincipalType.SecurityGroup) != SPPrincipalType.None)
		{
			string item = string.Format(CultureInfo.InvariantCulture, ContentTypeFilter, new object[1] { DomainGroupContentType });
			list.Add(item);
		}
		if ((scopes & SPPrincipalType.User) != SPPrincipalType.None)
		{
			string item2 = string.Format(CultureInfo.InvariantCulture, ContentTypeFilter, new object[1] { PersonContentType });
			list.Add(item2);
		}
		if ((scopes & SPPrincipalType.SharePointGroup) != SPPrincipalType.None)
		{
			string item3 = string.Format(CultureInfo.InvariantCulture, ContentTypeFilter, new object[1] { SharePointGroupContentType });
			list.Add(item3);
		}
		string result = string.Empty;
		if (list.Count == 0)
		{
			return null;
		}
		if (list.Count == 1)
		{
			result = list[0];
		}
		else if (list.Count == 2)
		{
			result = "<Or>" + list[0] + list[1] + "</Or>";
		}
		return result;
	}

	internal static string GetAndFilter(params string[] filters)
	{
		return GetAndFilter((IEnumerable<string>)filters);
	}

	internal static string GetAndFilter(IEnumerable<string> filters)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (filters != null)
		{
			foreach (string filter in filters)
			{
				if (!string.IsNullOrEmpty(filter))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Insert(0, "<And>" + filter);
						stringBuilder.Append("</And>");
					}
					else
					{
						stringBuilder.Append(filter);
					}
				}
			}
		}
		return stringBuilder.ToString();
	}

	private static SPPrincipalType GetPrincipalTypeFromListItem(SPListItem item)
	{
		SPContentTypeId id = (SPContentTypeId)item["ContentTypeId"];
		SPPrincipalType result = SPPrincipalType.User;
		if (SPBuiltInContentTypeId.SharePointGroup.IsParentOf(id))
		{
			result = SPPrincipalType.SharePointGroup;
		}
		else if (SPBuiltInContentTypeId.DomainGroup.IsParentOf(id))
		{
			result = SPPrincipalType.SecurityGroup;
		}
		return result;
	}

	internal static IDictionary<int, SPPrincipalInfo> GetPrincipalInfoByIds(SPWeb web, IList<int> ids, bool includeDeleted)
	{
		Dictionary<int, SPPrincipalInfo> dictionary = new Dictionary<int, SPPrincipalInfo>();
		for (int i = 0; i < ids.Count; i += 100)
		{
			int num = 100;
			if (i + num > ids.Count)
			{
				num = ids.Count - i;
			}
			GetPrincipalInfoByIds(dictionary, web, ids, i, num, includeDeleted);
		}
		return dictionary;
	}

	private static void GetPrincipalInfoByIds(IDictionary<int, SPPrincipalInfo> users, SPWeb web, IList<int> ids, int start, int size, bool includeDeleted)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = start; i < start + size; i++)
		{
			int num = ids[i];
			if (num > 0 && !users.ContainsKey(num))
			{
				string text = string.Format(CultureInfo.InvariantCulture, IDFilter, new object[1] { num.ToString(CultureInfo.InvariantCulture) });
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Insert(0, "<Or>" + text);
					stringBuilder.Append("</Or>");
				}
				else
				{
					stringBuilder.Append(text);
				}
			}
		}
		if (stringBuilder.Length <= 0)
		{
			return;
		}
		string text2 = "<Eq><FieldRef Name=\"Deleted\"/><Value Type=\"Boolean\">0</Value></Eq>";
		if (includeDeleted)
		{
			text2 = "<Or><Eq><FieldRef Name=\"Deleted\"/><Value Type=\"Boolean\">1</Value></Eq>" + text2 + "</Or>";
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.ViewFields = SearchUserInfoViewFieldsWithOtherMail;
		sPQuery.Query = "<Where><And>" + text2 + stringBuilder.ToString() + "</And></Where>";
		SPListItemCollection items = web.SiteUserInfoList.GetItems(sPQuery);
		foreach (SPListItem item in items)
		{
			SPPrincipalType principalTypeFromListItem = GetPrincipalTypeFromListItem(item);
			string loginName = (string)item["Name"];
			string displayName = (string)item["Title"];
			string email = (string)item["EMail"];
			int iD = item.ID;
			string department = (string)item["Department"];
			string jobTitle = (string)item["JobTitle"];
			string sip = (string)item["SipAddress"];
			string mobile = (string)item["MobilePhone"];
			string text3 = string.Empty;
			try
			{
				text3 = (string)item["OtherMail"];
				ULS.SendTraceTag(23696537u, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Medium, "SPUserUtility2::GetPrincipalInfoByIds:othermail field value is '{0}.", text3);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23696538u, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Unexpected, "SPUserUtility2::GetPrincipalInfoByIds:could not get othermail field value. Exception thrown is '{0}'.", ex.ToString());
			}
			users[iD] = new SPPrincipalInfo(MatchType.AccountName, principalTypeFromListItem, loginName, iD, email, sip, mobile, displayName, department, jobTitle, text3);
		}
	}

	internal static List<SPPrincipalInfo> GetPrincipalsInLocalGroup(SPWeb web, SPGroup group, int maxCount, out bool reachMaxCount)
	{
		List<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
		reachMaxCount = false;
		string text = string.Format(CultureInfo.InvariantCulture, GroupMembershipFilter, new object[1] { SPHttpUtility.XmlValueEncode(group.ID.ToString(CultureInfo.InvariantCulture)) });
		SPList siteUserInfoList = web.SiteUserInfoList;
		SPQuery sPQuery = new SPQuery();
		sPQuery.ViewFields = SearchUserInfoViewFieldsWithOtherMail;
		sPQuery.RowLimit = (uint)(maxCount + 1);
		sPQuery.Query = string.Format(CultureInfo.InvariantCulture, SearchUserInfoQuery, new object[1] { text });
		SPListItemCollection items = siteUserInfoList.GetItems(sPQuery);
		int num = 0;
		foreach (SPListItem item in items)
		{
			SPContentTypeId id = (SPContentTypeId)item["ContentTypeId"];
			SPPrincipalType principalType = SPPrincipalType.User;
			if (SPBuiltInContentTypeId.SharePointGroup.IsParentOf(id))
			{
				principalType = SPPrincipalType.SharePointGroup;
			}
			else if (SPBuiltInContentTypeId.DomainGroup.IsParentOf(id))
			{
				principalType = SPPrincipalType.SecurityGroup;
			}
			string loginName = (string)item["Name"];
			string displayName = (string)item["Title"];
			string email = (string)item["EMail"];
			int iD = item.ID;
			string department = (string)item["Department"];
			string jobTitle = (string)item["JobTitle"];
			string sip = (string)item["SipAddress"];
			string mobile = (string)item["MobilePhone"];
			list.Add(new SPPrincipalInfo(MatchType.Invalid, principalType, loginName, iD, email, sip, mobile, displayName, department, jobTitle));
			num++;
			if (num >= maxCount)
			{
				reachMaxCount = true;
				break;
			}
		}
		return list;
	}

	internal static List<SPPrincipalInfo> GetPrincipalsInSecurityGroup(SPWeb web, SecurityIdentifier sid, int maxCount, out bool reachedMaxCount)
	{
		reachedMaxCount = false;
		byte[] array = null;
		string domainName = null;
		string userName = null;
		SPAdvApi32.SID_NAME_USE sidUse = SPAdvApi32.SID_NAME_USE.SidTypeInvalid;
		array = new byte[sid.BinaryLength];
		sid.GetBinaryForm(array, 0);
		PeopleEditor.GetAccountFromSid(array, out domainName, out userName, out sidUse);
		SPActiveDirectoryDomain domainControllerToSearch = GetDomainControllerToSearch(web.Site.WebApplication, domainName);
		if (domainControllerToSearch == null)
		{
			string[] array2 = SPNetApi32.NetLocalGroupGetMembers(userName);
			List<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
			string[] array3 = array2;
			foreach (string input in array3)
			{
				SPPrincipalInfo sPPrincipalInfo = SPUtility.ResolvePrincipal(web, input, SPPrincipalType.All, SPPrincipalSource.All, null, inputIsEmailOnly: false);
				if (sPPrincipalInfo != null)
				{
					list.Add(sPPrincipalInfo);
					if (list.Count >= maxCount)
					{
						reachedMaxCount = true;
						break;
					}
				}
			}
			return list;
		}
		ResultPropertyCollection userPropCollectionBySID = PeopleEditor.GetUserPropCollectionBySID(domainControllerToSearch, array, SPUtility.ResolveUserAdProperties, null);
		string search = (string)userPropCollectionBySID["distinguishedName"][0];
		string strFilter = string.Format(CultureInfo.InvariantCulture, "(memberOf={0})", new object[1] { SPLDAP.EncodeLDAPFilterString(search) });
		ArrayList rgResults;
		int num = PeopleEditor.SearchFromGC(domainControllerToSearch, strFilter, SPUtility.ResolveUserAdProperties, 20, maxCount, null, out rgResults);
		if ((num == 0 || num == 1) && rgResults != null)
		{
			List<SPPrincipalInfo> list2 = new List<SPPrincipalInfo>();
			foreach (PeopleEditor.SearchedADResult item2 in rgResults)
			{
				SPPrincipalType principalType = GetPrincipalType(item2.SidNameUse, item2.ADResult);
				SPPrincipalInfo item = SPPrincipalInfo.CreateFromADResult(MatchType.Invalid, principalType, item2);
				list2.Add(item);
			}
			if (num == 1)
			{
				reachedMaxCount = true;
			}
			return list2;
		}
		return null;
	}

	private static string GetVirtualAccountFlightSentinelFilePath()
	{
		string localMachineRegistryValue = SPAdministrationServiceUtilities.GetLocalMachineRegistryValue(SPAdministrationServiceUtilities.VKEY_FPSEVer, "Location");
		return Path.Combine(localMachineRegistryValue, "config\\VirtualAccountEnabled.txt");
	}

	internal static SecurityIdentifier AccountNameToSid(string accName)
	{
		NTAccount nTAccount = new NTAccount(accName);
		return (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
	}

	internal static string SidToAccountName(SecurityIdentifier sid)
	{
		NTAccount nTAccount = (NTAccount)sid.Translate(typeof(NTAccount));
		return nTAccount.ToString();
	}

	internal static IdentityType GetIdentityType(SecurityIdentifier sid)
	{
		if (sid == null)
		{
			throw new ArgumentNullException("sid");
		}
		if (sid.IsWellKnown(WellKnownSidType.LocalSystemSid))
		{
			return IdentityType.LocalSystem;
		}
		if (sid.IsWellKnown(WellKnownSidType.LocalServiceSid))
		{
			return IdentityType.LocalService;
		}
		if (sid.IsWellKnown(WellKnownSidType.NetworkServiceSid))
		{
			return IdentityType.NetworkService;
		}
		if (IsIISAppPoolVirtualAccount(sid))
		{
			return IdentityType.ApplicationPoolIdentity;
		}
		if (IsNTServiceVirtualAccount(sid))
		{
			return IdentityType.WindowsServiceVirtualAccount;
		}
		return IdentityType.SpecificUser;
	}

	internal static bool IsIisAppPoolDomain(string domainName)
	{
		return string.Equals(domainName, "IIS AppPool", StringComparison.OrdinalIgnoreCase);
	}

	internal static string GetIisAppPoolVirtualAccountName(string appPoolName)
	{
		if (string.IsNullOrEmpty(appPoolName))
		{
			throw new ArgumentNullException("appPoolName");
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[2] { "IIS AppPool", appPoolName });
	}

	internal static SecurityIdentifier GetIisAppPoolVirtualAccountSid(string appPoolName)
	{
		SecurityIdentifier securityIdentifier = null;
		try
		{
			string iisAppPoolVirtualAccountName = GetIisAppPoolVirtualAccountName(appPoolName);
			return AccountNameToSid(iisAppPoolVirtualAccountName);
		}
		catch (IdentityNotMappedException ex)
		{
			ULS.SendTraceTag(25486597u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "Failed to get security identifier for app pool '{0}'. Exception {1}.", appPoolName, ex);
			throw;
		}
	}

	internal static bool IsIISAppPoolVirtualAccount(SecurityIdentifier sid)
	{
		if (null == sid)
		{
			throw new ArgumentNullException("sid");
		}
		string text = null;
		try
		{
			text = SidToAccountName(sid);
		}
		catch (IdentityNotMappedException ex)
		{
			ULS.SendTraceTag(25486598u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "Failed to translate security identifier '{0}' to account. Exception {1}.", sid, ex);
			throw;
		}
		return IsIISAppPoolVirtualAccount(text);
	}

	internal static bool IsIISAppPoolVirtualAccount(string accountName)
	{
		if (string.IsNullOrEmpty(accountName))
		{
			throw new ArgumentNullException("accountName");
		}
		int num = accountName.IndexOf('\\');
		if (num <= 0)
		{
			return false;
		}
		string domainName = accountName.Substring(0, num);
		return IsIisAppPoolDomain(domainName);
	}

	internal static string GetNTServiceVirtualAccountName(string serviceName)
	{
		if (string.IsNullOrEmpty(serviceName))
		{
			throw new ArgumentNullException("serviceName");
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[2] { "NT Service", serviceName });
	}

	internal static bool IsNTServiceDomain(string domainName)
	{
		return string.Equals(domainName, "NT Service", StringComparison.OrdinalIgnoreCase);
	}

	internal static SecurityIdentifier GetNTServiceVirtualAccountSid(string serviceName)
	{
		SecurityIdentifier securityIdentifier = null;
		string text = null;
		try
		{
			text = GetNTServiceVirtualAccountName(serviceName);
			return AccountNameToSid(text);
		}
		catch (IdentityNotMappedException ex)
		{
			ULS.SendTraceTag(25486599u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "Failed to get security identifier for Windows service virtual accout. Service name '{0}', account name '{1}', Exception {2}.", serviceName, text, ex);
			throw;
		}
	}

	internal static bool IsNTServiceVirtualAccount(SecurityIdentifier sid)
	{
		string text = null;
		try
		{
			text = SidToAccountName(sid);
		}
		catch (IdentityNotMappedException ex)
		{
			ULS.SendTraceTag(25486600u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "Failed to translate security identifier '{0}' to account. Exception {1}.", sid, ex);
			throw;
		}
		return IsNTServiceVirtualAccount(text);
	}

	internal static bool IsNTServiceVirtualAccount(string accoutName)
	{
		int num = accoutName.IndexOf('\\');
		if (num <= 0)
		{
			return false;
		}
		string domainName = accoutName.Substring(0, num);
		return IsNTServiceDomain(domainName);
	}

	internal static bool IsVirtualAccount(string accoutName)
	{
		if (!IsNTServiceVirtualAccount(accoutName))
		{
			return IsIISAppPoolVirtualAccount(accoutName);
		}
		return true;
	}

	internal static bool IsVirtualAccountIdentityType(IdentityType identityType)
	{
		if (IdentityType.ApplicationPoolIdentity != identityType)
		{
			return IdentityType.WindowsServiceVirtualAccount == identityType;
		}
		return true;
	}

	internal static bool IsIISAppPoolVirtualAccountIdentityType(IdentityType identityType)
	{
		return IdentityType.ApplicationPoolIdentity == identityType;
	}

	internal static bool IsNTServiceVirtualAccountIdentityType(IdentityType identityType)
	{
		return IdentityType.WindowsServiceVirtualAccount == identityType;
	}
}
