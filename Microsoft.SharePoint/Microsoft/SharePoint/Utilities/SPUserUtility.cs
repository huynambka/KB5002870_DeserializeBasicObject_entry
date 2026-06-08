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

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002121 RID: 8481
	internal static class SPUserUtility
	{
		// Token: 0x170063D9 RID: 25561
		// (get) Token: 0x06014CC1 RID: 85185 RVA: 0x00803FEC File Offset: 0x008021EC
		internal static bool DisableNetbiosSupport
		{
			get
			{
				bool flag = false;
				if (SPUserUtility.s_DisableNetbiosDomainControllerResolveEnableEmailResolveSet)
				{
					flag = SPUserUtility.s_DisableNetbiosDomainControllerResolveEnableEmailResolve;
				}
				else
				{
					lock (SPUserUtility.s_DisableNetbiosDomainControllerResolveLockOject)
					{
						if (SPUserUtility.s_DisableNetbiosDomainControllerResolveEnableEmailResolveSet)
						{
							flag = SPUserUtility.s_DisableNetbiosDomainControllerResolveEnableEmailResolve;
						}
						else
						{
							SPFarm local = SPFarm.Local;
							string text;
							if (null != local && local.Properties != null && (text = local.Properties["disable-netbios-dc-resolve"] as string) != null && string.Equals(text, "true", StringComparison.OrdinalIgnoreCase))
							{
								SPUserUtility.s_DisableNetbiosDomainControllerResolveEnableEmailResolveSet = true;
								SPUserUtility.s_DisableNetbiosDomainControllerResolveEnableEmailResolve = true;
							}
							else
							{
								SPUserUtility.s_DisableNetbiosDomainControllerResolveEnableEmailResolveSet = true;
								SPUserUtility.s_DisableNetbiosDomainControllerResolveEnableEmailResolve = false;
							}
							flag = SPUserUtility.s_DisableNetbiosDomainControllerResolveEnableEmailResolve;
						}
					}
				}
				return flag;
			}
		}

		// Token: 0x06014CC2 RID: 85186 RVA: 0x008040AC File Offset: 0x008022AC
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		[DirectoryServicesPermission(SecurityAction.Assert, Unrestricted = true)]
		private static void GetTrustedDomains(List<string> trustedForestNames, List<string> trustedDomainNames)
		{
			Domain domain = null;
			try
			{
				try
				{
					domain = Domain.GetCurrentDomain();
					string text = domain.Forest.Name.ToLowerInvariant();
					trustedForestNames.Add(text);
				}
				catch (ActiveDirectoryObjectNotFoundException ex)
				{
					ULS.SendTraceTag(926049400U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to get computer domain or forest name. Exception message {0}, callstack {1}", new object[] { ex.Message, ex.StackTrace });
				}
				if (SPWebService.ContentService.PeoplePickerSearchInMultipleForests)
				{
					if (domain != null)
					{
						TrustRelationshipInformationCollection trustRelationshipInformationCollection = domain.Forest.GetAllTrustRelationships();
						foreach (object obj in trustRelationshipInformationCollection)
						{
							TrustRelationshipInformation trustRelationshipInformation = (TrustRelationshipInformation)obj;
							if (trustRelationshipInformation.TrustType == TrustType.Forest && trustRelationshipInformation.TrustDirection == TrustDirection.Bidirectional)
							{
								string text2 = trustRelationshipInformation.TargetName.ToLowerInvariant();
								if (!trustedForestNames.Contains(text2))
								{
									trustedForestNames.Add(text2);
								}
							}
						}
						trustRelationshipInformationCollection = domain.GetAllTrustRelationships();
						foreach (object obj2 in trustRelationshipInformationCollection)
						{
							TrustRelationshipInformation trustRelationshipInformation2 = (TrustRelationshipInformation)obj2;
							if (trustRelationshipInformation2.TrustType == TrustType.External && trustRelationshipInformation2.TrustDirection == TrustDirection.Bidirectional)
							{
								string text3 = trustRelationshipInformation2.TargetName.ToLowerInvariant();
								SPNetApi32.DomainControllerInfo domainControllerInfo = default(SPNetApi32.DomainControllerInfo);
								if (SPNetApi32.DsGetDcName(text3, SPNetApi32.GET_DC_NAME_FLAGS.DS_RETURN_DNS_NAME, out domainControllerInfo) == 0)
								{
									string text4 = domainControllerInfo.DnsForestName.ToLowerInvariant();
									if (!trustedForestNames.Contains(text4) && !trustedDomainNames.Contains(text3))
									{
										trustedDomainNames.Add(text3);
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(946614838U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error when trying to get trusted forests and domains. Exception message: {0}, callstack: {1}", new object[] { ex2.Message, ex2.StackTrace });
			}
			finally
			{
				if (domain != null)
				{
					domain.Dispose();
				}
				domain = null;
			}
		}

		// Token: 0x170063DA RID: 25562
		// (get) Token: 0x06014CC3 RID: 85187 RVA: 0x0080432C File Offset: 0x0080252C
		private static List<SPActiveDirectoryDomain> TrustedDomains
		{
			get
			{
				if (SPUserUtility.s_trustedDomains == null)
				{
					List<string> trustedForestNames = new List<string>();
					List<string> trustedDomainNames = new List<string>();
					SecurityContext.RunAsProcess(delegate
					{
						SPUserUtility.GetTrustedDomains(trustedForestNames, trustedDomainNames);
					});
					List<SPActiveDirectoryDomain> list = new List<SPActiveDirectoryDomain>();
					foreach (string text in trustedForestNames)
					{
						list.Add(new SPActiveDirectoryDomain(text, true, null, null));
					}
					foreach (string text2 in trustedDomainNames)
					{
						list.Add(new SPActiveDirectoryDomain(text2, false, null, null));
					}
					if (Interlocked.CompareExchange<List<SPActiveDirectoryDomain>>(ref SPUserUtility.s_trustedDomains, list, null) == null)
					{
						StringBuilder stringBuilder = new StringBuilder();
						foreach (string text3 in trustedForestNames)
						{
							if (stringBuilder.Length > 0)
							{
								stringBuilder.Append(" ,");
							}
							stringBuilder.Append(text3);
						}
						ULS.SendTraceTag(926049402U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Found {0} trusted forests {1}.", new object[]
						{
							trustedForestNames.Count,
							stringBuilder.ToString()
						});
						stringBuilder.Length = 0;
						foreach (string text4 in trustedDomainNames)
						{
							if (stringBuilder.Length > 0)
							{
								stringBuilder.Append(",");
							}
							stringBuilder.Append(text4);
						}
						ULS.SendTraceTag(926049584U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Found {0} trusted domains {1}", new object[]
						{
							trustedDomainNames.Count,
							stringBuilder.ToString()
						});
					}
				}
				return SPUserUtility.s_trustedDomains;
			}
		}

		// Token: 0x06014CC4 RID: 85188 RVA: 0x0080457C File Offset: 0x0080277C
		internal static List<SPPrincipalResolver> GetWindowsPrincipalResolvers(SPWebApplication webApp, bool includeUpnInOperations, string userAccountDirectoryPathRestriction, SPPrincipalResolver bySidResolver)
		{
			List<SPPrincipalResolver> list = new List<SPPrincipalResolver>();
			if (string.IsNullOrEmpty(userAccountDirectoryPathRestriction))
			{
				Dictionary<string, bool> dictionary = new Dictionary<string, bool>(StringComparer.InvariantCultureIgnoreCase);
				foreach (string text in webApp.PeoplePickerSettings.DistributionListSearchDomains)
				{
					if (!dictionary.ContainsKey(text))
					{
						dictionary.Add(text, true);
					}
				}
				foreach (SPPeoplePickerSearchActiveDirectoryDomain sppeoplePickerSearchActiveDirectoryDomain in webApp.PeoplePickerSettings.SearchActiveDirectoryDomains)
				{
					SPActiveDirectoryDomain spactiveDirectoryDomain = new SPActiveDirectoryDomain(sppeoplePickerSearchActiveDirectoryDomain);
					bool flag = dictionary.Count == 0 || dictionary.ContainsKey(spactiveDirectoryDomain.Name);
					string text2 = sppeoplePickerSearchActiveDirectoryDomain.CustomFilter;
					if (string.IsNullOrEmpty(text2))
					{
						text2 = webApp.PeoplePickerSettings.ActiveDirectoryCustomFilter;
					}
					list.Add(new SPActiveDirectoryPrincipalResolver(spactiveDirectoryDomain, webApp.PeoplePickerSettings.ActiveDirectoryCustomQuery, text2, webApp.PeoplePickerSettings.ActiveDirectorySearchTimeout, flag, includeUpnInOperations));
				}
				if (list.Count == 0)
				{
					foreach (SPActiveDirectoryDomain spactiveDirectoryDomain2 in SPUserUtility.TrustedDomains)
					{
						bool flag2 = dictionary.Count == 0 || dictionary.ContainsKey(spactiveDirectoryDomain2.Name);
						list.Add(new SPActiveDirectoryPrincipalResolver(spactiveDirectoryDomain2, webApp.PeoplePickerSettings.ActiveDirectoryCustomQuery, webApp.PeoplePickerSettings.ActiveDirectoryCustomFilter, webApp.PeoplePickerSettings.ActiveDirectorySearchTimeout, flag2, includeUpnInOperations));
					}
				}
				if (list.Count == 0)
				{
					SPActiveDirectoryDomain spactiveDirectoryDomain3 = new SPActiveDirectoryDomain();
					list.Add(new SPActiveDirectoryPrincipalResolver(spactiveDirectoryDomain3, webApp.PeoplePickerSettings.ActiveDirectoryCustomQuery, webApp.PeoplePickerSettings.ActiveDirectoryCustomFilter, webApp.PeoplePickerSettings.ActiveDirectorySearchTimeout, true, includeUpnInOperations));
				}
			}
			else
			{
				list.Add(new SPActiveDirectoryPrincipalResolver(new SPActiveDirectoryDomainWithPath(userAccountDirectoryPathRestriction, webApp.PeoplePickerSettings.ReferralChasingOption), webApp.PeoplePickerSettings.ActiveDirectoryCustomQuery, webApp.PeoplePickerSettings.ActiveDirectoryCustomFilter, webApp.PeoplePickerSettings.ActiveDirectorySearchTimeout, true, includeUpnInOperations));
			}
			if (bySidResolver != null)
			{
				list.Insert(0, bySidResolver);
			}
			return list;
		}

		// Token: 0x06014CC5 RID: 85189 RVA: 0x008047BC File Offset: 0x008029BC
		internal static List<SPPrincipalResolver> CreatePrincipalResolvers(SPWebApplication webApp, ICollection<SPUrlZone> urlZones, SPUrlZone? currentZone, SPPrincipalResolver bySidResolver, string userAccountDirectoryPathRestriction, bool alwaysAddWindowsResolver, bool includeUpnInOperations)
		{
			List<SPPrincipalResolver> list = new List<SPPrincipalResolver>();
			if (webApp == null)
			{
				SPActiveDirectoryDomain spactiveDirectoryDomain = new SPActiveDirectoryDomain();
				list.Add(new SPActiveDirectoryPrincipalResolver(spactiveDirectoryDomain, null, null, new TimeSpan(0, 0, SPUserUtility.DefaultActiveDirectorySearchTimeout), true, includeUpnInOperations));
				if (bySidResolver != null)
				{
					list.Insert(0, bySidResolver);
				}
			}
			else
			{
				bool flag = false;
				foreach (SPUrlZone spurlZone in urlZones)
				{
					SPIisSettings spiisSettings = webApp.IisSettings[spurlZone];
					if (!flag && (spiisSettings.AuthenticationMode == AuthenticationMode.Windows || spiisSettings.UseClaimsAuthentication))
					{
						List<SPPrincipalResolver> windowsPrincipalResolvers = SPUserUtility.GetWindowsPrincipalResolvers(webApp, includeUpnInOperations, userAccountDirectoryPathRestriction, bySidResolver);
						if (currentZone == spurlZone)
						{
							list.InsertRange(0, windowsPrincipalResolvers);
						}
						else
						{
							list.AddRange(windowsPrincipalResolvers);
						}
						flag = true;
					}
					if ((!spiisSettings.UseClaimsAuthentication && spiisSettings.AuthenticationMode == AuthenticationMode.Forms) || (spiisSettings.UseClaimsAuthentication && spiisSettings.UseFormsClaimsAuthenticationProvider))
					{
						SPPrincipalResolver spprincipalResolver = null;
						SPPrincipalResolver spprincipalResolver2 = null;
						if (!string.IsNullOrEmpty(spiisSettings.MembershipProviderName))
						{
							spprincipalResolver = new SPMembershipProviderPrincipalResolver(spiisSettings.MembershipProviderName);
						}
						if (!string.IsNullOrEmpty(spiisSettings.RoleManagerName))
						{
							spprincipalResolver2 = new SPRoleProviderPrincipalResolver(spiisSettings.RoleManagerName);
						}
						if (currentZone == spurlZone)
						{
							if (spprincipalResolver != null)
							{
								list.Insert(0, spprincipalResolver);
							}
							if (spprincipalResolver2 != null)
							{
								list.Insert(0, spprincipalResolver2);
							}
						}
						else
						{
							if (spprincipalResolver2 != null)
							{
								list.Add(spprincipalResolver2);
							}
							if (spprincipalResolver != null)
							{
								list.Add(spprincipalResolver);
							}
						}
					}
				}
				if (alwaysAddWindowsResolver && !flag)
				{
					List<SPPrincipalResolver> windowsPrincipalResolvers2 = SPUserUtility.GetWindowsPrincipalResolvers(webApp, includeUpnInOperations, userAccountDirectoryPathRestriction, bySidResolver);
					flag = true;
					list.AddRange(windowsPrincipalResolvers2);
				}
			}
			return list;
		}

		// Token: 0x06014CC6 RID: 85190 RVA: 0x00804998 File Offset: 0x00802B98
		internal static SPPrincipalInfo ResolveAgainstUserInfoList(SPWeb web, string input, bool inputIsEmailOnly, string accountName, SPPrincipalType scopes)
		{
			SPSite site = web.Site;
			new List<SPPrincipalInfo>();
			SPPrincipalInfo spprincipalInfo = null;
			SPIncomingEmailService value = SPFarm.Local.Services.GetValue<SPIncomingEmailService>("");
			string serverDisplayAddress = value.ServerDisplayAddress;
			int num = input.IndexOf('@');
			string text;
			string text2;
			if (num > 0 && num < input.Length && !string.IsNullOrEmpty(serverDisplayAddress) && SPUtility.StsCompareStrings(input.Substring(num + 1), serverDisplayAddress))
			{
				text = input.Substring(0, num);
				text2 = serverDisplayAddress;
			}
			else
			{
				text = null;
				text2 = null;
			}
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, web))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecResolvePrincipal(new Guid?(site.ID), input, new bool?(inputIsEmailOnly), accountName, text, text2, new int?((int)scopes)))
				{
					using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(spsqlCommand))
					{
						if (sqlDataReader.Read())
						{
							int num2 = 0;
							int @int = sqlDataReader.GetInt32(num2++);
							SPPrincipalType int2 = (SPPrincipalType)sqlDataReader.GetInt32(num2++);
							int int3 = sqlDataReader.GetInt32(num2++);
							string @string = sqlDataReader.GetString(num2++);
							string text3 = null;
							if (!sqlDataReader.IsDBNull(num2))
							{
								text3 = sqlDataReader.GetString(num2);
							}
							num2++;
							string text4 = null;
							if (!sqlDataReader.IsDBNull(num2))
							{
								text4 = sqlDataReader.GetString(num2);
							}
							num2++;
							spprincipalInfo = new SPPrincipalInfo((MatchType)@int, int2, @string, int3, text3, string.Empty, string.Empty, text4, string.Empty, string.Empty);
							if (!SPGlobal.GetIsSPO(true) && spprincipalInfo != null && SPActiveDirectoryClaimProvider.IsEmailResolveDisabled(web.Site.WebApplication) && MatchType.EmailAddress == spprincipalInfo.MatchType && SPPrincipalType.User == int2 && SPClaimEncodingManager.IsEncodedClaim(@string))
							{
								SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(@string);
								if (spclaim != null && SPOriginalIssuers.IsIssuerType(SPOriginalIssuerType.Windows, spclaim.OriginalIssuer))
								{
									ULS.SendTraceTag(9244899U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Discarding matching resolve principal '{0}'.", new object[] { @string });
									spprincipalInfo = null;
								}
							}
						}
					}
				}
			}
			if (spprincipalInfo != null && web.UserInfoListId != Guid.Empty)
			{
				IDictionary<int, SPPrincipalInfo> principalInfoByIds = SPUserUtility.GetPrincipalInfoByIds(web, new List<int> { spprincipalInfo.PrincipalId }, false);
				SPPrincipalInfo spprincipalInfo2 = null;
				if (principalInfoByIds.TryGetValue(spprincipalInfo.PrincipalId, out spprincipalInfo2) && spprincipalInfo2 != null)
				{
					spprincipalInfo2.MatchType = spprincipalInfo.MatchType;
					spprincipalInfo = spprincipalInfo2;
				}
			}
			return spprincipalInfo;
		}

		// Token: 0x06014CC7 RID: 85191 RVA: 0x00804C5C File Offset: 0x00802E5C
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
				if ((num & (int)scopes) != 0)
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
			string text2 = "(|" + stringBuilder.ToString() + ")";
			text2 = string.Format(CultureInfo.InvariantCulture, text2, new object[] { SPLDAP.EncodeLDAPFilterString(input) });
			if (!string.IsNullOrEmpty(customFilter))
			{
				customFilter = customFilter.Trim();
				if (customFilter.Length != 0)
				{
					text2 = "(&" + text2 + customFilter + ")";
				}
			}
			ArrayList arrayList = null;
			int num2;
			try
			{
				num2 = PeopleEditor.SearchFromGC(globalCatalog, text2, useUpnInResolve ? SPUtility.ResolveUserAdPropertiesWithUpn : SPUtility.ResolveUserAdProperties, (int)searchTimeout.TotalSeconds, 20, usersContainer, out arrayList);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(929456743U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Exception when resolve principal \"{0}\" from domain \"{1}\". Exception: \"{2}\", StackTrace: \"{3}\".", new object[] { input, globalCatalog.Name, ex.Message, ex.StackTrace });
				throw;
			}
			if (num2 == 0 && arrayList != null)
			{
				return SPUserUtility.GetExactMatchFromCandidates(input, scopes, ref arrayList);
			}
			return null;
		}

		// Token: 0x06014CC8 RID: 85192 RVA: 0x00804DEC File Offset: 0x00802FEC
		private static SPPrincipalInfo GetExactMatchFromCandidates(string input, SPPrincipalType scopes, ref ArrayList rgResults)
		{
			List<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
			List<SPPrincipalInfo> list2 = new List<SPPrincipalInfo>();
			List<SPPrincipalInfo> list3 = new List<SPPrincipalInfo>();
			List<SPPrincipalInfo> list4 = new List<SPPrincipalInfo>();
			List<SPPrincipalInfo> list5 = new List<SPPrincipalInfo>();
			List<SPPrincipalInfo> list6 = new List<SPPrincipalInfo>();
			foreach (object obj in rgResults)
			{
				PeopleEditor.SearchedADResult searchedADResult = (PeopleEditor.SearchedADResult)obj;
				SPPrincipalType principalType = SPUserUtility.GetPrincipalType(searchedADResult.SidNameUse, searchedADResult.ADResult);
				if ((principalType & scopes) != SPPrincipalType.None)
				{
					SPPrincipalInfo userInfoFromResultProperties = SPUserUtility.GetUserInfoFromResultProperties(input, principalType, searchedADResult);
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

		// Token: 0x06014CC9 RID: 85193 RVA: 0x00804F70 File Offset: 0x00803170
		private static SPPrincipalInfo GetUserInfoFromResultProperties(string input, SPPrincipalType principalType, PeopleEditor.SearchedADResult adResult)
		{
			ResultPropertyCollection adresult = adResult.ADResult;
			string stringProp = SPLDAP.GetStringProp(adresult, "samAccountName");
			string stringProp2 = SPLDAP.GetStringProp(adresult, "userPrincipalName");
			List<string> list = new List<string>();
			string text = SPLDAP.GetStringProp(adresult, "mail");
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(text);
			}
			List<string> list2 = new List<string>();
			text = SPLDAP.GetStringProp(adresult, "displayName");
			if (!string.IsNullOrEmpty(text))
			{
				list2.Add(text);
			}
			text = SPLDAP.GetStringProp(adresult, "cn");
			if (!string.IsNullOrEmpty(text))
			{
				list2.Add(text);
			}
			byte[] array = SPLDAP.GetObjectProp(adresult, "objectSID") as byte[];
			string text2 = ((array == null) ? "" : SPGlobal.ConvertSidToStringSid(array));
			List<string> list3 = new List<string>();
			ResultPropertyValueCollection resultPropertyValueCollection = adresult["proxyAddresses"];
			if (resultPropertyValueCollection != null)
			{
				foreach (object obj in resultPropertyValueCollection)
				{
					text = obj as string;
					if (!string.IsNullOrEmpty(text))
					{
						if (SPUtility.StsStartsWith(text, "sip:"))
						{
							string text3 = text.Substring("sip:".Length);
							if (text3.Length > 0)
							{
								list3.Add(text3);
							}
						}
						else if (SPUtility.StsStartsWith(text, "smtp:"))
						{
							string text4 = text.Substring("smtp:".Length);
							if (text4.Length > 0)
							{
								list.Add(text4);
							}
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
				foreach (string text5 in list)
				{
					if (SPUtility.StsCompareStrings(text5, input))
					{
						matchType = MatchType.EmailAddress;
						break;
					}
				}
			}
			if (matchType == MatchType.Invalid)
			{
				foreach (string text6 in list3)
				{
					if (SPUtility.StsCompareStrings(text6, input))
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
				foreach (string text7 in list2)
				{
					if (SPUtility.StsCompareStrings(text7, input))
					{
						matchType = MatchType.DisplayName;
						break;
					}
				}
			}
			if (matchType == MatchType.Invalid && SPUtility.StsCompareStrings(text2, input))
			{
				matchType = MatchType.SID;
			}
			if (matchType == MatchType.Invalid)
			{
				return null;
			}
			return SPPrincipalInfo.CreateFromADResult(matchType, principalType, adResult);
		}

		// Token: 0x06014CCA RID: 85194 RVA: 0x0080521C File Offset: 0x0080341C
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
				if ((num & (int)scopes) != 0)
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
			string text2 = "(|" + stringBuilder.ToString() + ")";
			string text3 = null;
			int num2 = input.IndexOf('\\');
			if (num2 > 0 && num2 != input.Length - 1)
			{
				text3 = input.Substring(num2 + 1);
			}
			else
			{
				num2 = input.IndexOf('@');
				if (num2 > 0)
				{
					text3 = input.Substring(0, num2);
				}
			}
			if (string.IsNullOrEmpty(text3))
			{
				text3 = input;
			}
			if (!string.IsNullOrEmpty(customQuery))
			{
				customQuery = string.Format(CultureInfo.InvariantCulture, customQuery, new object[] { SPLDAP.EncodeLDAPFilterString(input) });
			}
			text2 = string.Format(CultureInfo.InvariantCulture, text2, new object[]
			{
				SPLDAP.EncodeLDAPFilterString(input),
				SPLDAP.EncodeLDAPFilterString(text3),
				customQuery
			});
			if (customFilter != null)
			{
				customFilter = customFilter.Trim();
				if (customFilter.Length != 0)
				{
					text2 = "(&" + text2 + customFilter + ")";
				}
			}
			ArrayList arrayList = null;
			int num3;
			try
			{
				num3 = PeopleEditor.SearchFromGC(domainController, text2, useUpnInResolve ? SPUtility.ResolveUserAdPropertiesWithUpn : SPUtility.ResolveUserAdProperties, (int)searchTimeout.TotalSeconds, maxCount, usersContainer, out arrayList);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(929456744U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Exception when search \"{0}\" from domain \"{1}\". Exception: \"{2}\", StackTrace: \"{3}\".", new object[] { input, domainController.Name, ex.Message, ex.StackTrace });
				throw;
			}
			reachMaxCount = num3 == 1;
			if (arrayList != null)
			{
				foreach (object obj in arrayList)
				{
					PeopleEditor.SearchedADResult searchedADResult = (PeopleEditor.SearchedADResult)obj;
					SPPrincipalType principalType = SPUserUtility.GetPrincipalType(searchedADResult.SidNameUse, searchedADResult.ADResult);
					if ((principalType & scopes) != SPPrincipalType.None)
					{
						SPPrincipalInfo spprincipalInfo = SPPrincipalInfo.CreateFromADResult(MatchType.Invalid, principalType, searchedADResult);
						list.Add(spprincipalInfo);
					}
				}
			}
			return list;
		}

		// Token: 0x06014CCB RID: 85195 RVA: 0x008054A4 File Offset: 0x008036A4
		internal static SPPrincipalType GetPrincipalType(SPAdvApi32.SID_NAME_USE sidNameUse, ResultPropertyCollection props)
		{
			SPPrincipalType spprincipalType = SPPrincipalType.None;
			if (sidNameUse == SPAdvApi32.SID_NAME_USE.SidTypeUser)
			{
				spprincipalType = SPPrincipalType.User;
			}
			if (sidNameUse == SPAdvApi32.SID_NAME_USE.SidTypeGroup || sidNameUse == SPAdvApi32.SID_NAME_USE.SidTypeWellKnownGroup || sidNameUse == SPAdvApi32.SID_NAME_USE.SidTypeAlias)
			{
				spprincipalType = SPPrincipalType.SecurityGroup;
				if (props != null)
				{
					object objectProp = SPLDAP.GetObjectProp(props, "groupType");
					if (objectProp is int)
					{
						int num = (int)objectProp;
						if (((long)num & (long)((ulong)(-2147483648))) == 0L)
						{
							spprincipalType = SPPrincipalType.DistributionList;
						}
						else if ((num & 4) != 0 && !SPUserUtility.IsAccountInCurrentDomain(props))
						{
							spprincipalType = SPPrincipalType.None;
						}
					}
				}
			}
			return spprincipalType;
		}

		// Token: 0x06014CCC RID: 85196 RVA: 0x00805508 File Offset: 0x00803708
		private static bool IsAccountInCurrentDomain(ResultPropertyCollection props)
		{
			SPAdvApi32.SID_NAME_USE sid_NAME_USE = SPAdvApi32.SID_NAME_USE.SidTypeInvalid;
			string text = null;
			string text2 = null;
			byte[] sid = PeopleEditor.GetSID(props);
			PeopleEditor.GetAccountFromSid(sid, out text, out text2, out sid_NAME_USE);
			return SPUtility.StsCompareStrings(SPServer.Domain, text);
		}

		// Token: 0x06014CCD RID: 85197 RVA: 0x0080553C File Offset: 0x0080373C
		internal static bool ShouldWellknownGroupBeTreatedAsUser(SecurityIdentifier sid)
		{
			for (int i = 0; i < SPUserUtility.s_WellKnownSidShouldBeTreatedAsUser.Length; i++)
			{
				if (sid.IsWellKnown(SPUserUtility.s_WellKnownSidShouldBeTreatedAsUser[i]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06014CCE RID: 85198 RVA: 0x00805570 File Offset: 0x00803770
		internal static bool SidIsUser(byte[] bSid)
		{
			string text;
			string text2;
			SPAdvApi32.SID_NAME_USE sid_NAME_USE;
			PeopleEditor.GetAccountFromSid(bSid, out text, out text2, out sid_NAME_USE);
			if (SPAdvApi32.SID_NAME_USE.SidTypeUser == sid_NAME_USE)
			{
				return true;
			}
			if (SPAdvApi32.SID_NAME_USE.SidTypeWellKnownGroup == sid_NAME_USE)
			{
				SecurityIdentifier securityIdentifier = new SecurityIdentifier(bSid, 0);
				if (SPUserUtility.ShouldWellknownGroupBeTreatedAsUser(securityIdentifier))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06014CCF RID: 85199 RVA: 0x008055A7 File Offset: 0x008037A7
		internal static bool IsAllowedAccount(string domainName, SPWeb web, SPWebApplication webApp)
		{
			if (web != null)
			{
				webApp = web.Site.WebApplication;
			}
			return webApp == null || !SPUtility.StsCompareStrings(domainName, Environment.MachineName) || webApp.PeoplePickerSettings.AllowLocalAccount;
		}

		// Token: 0x06014CD0 RID: 85200 RVA: 0x008055E4 File Offset: 0x008037E4
		internal static bool IsLocalAccount(string loginName)
		{
			SecurityIdentifier securityIdentifier = SPUserUtility.AccountNameToSid(loginName);
			return SPUserUtility.IsLocalAccount(securityIdentifier);
		}

		// Token: 0x06014CD1 RID: 85201 RVA: 0x00805600 File Offset: 0x00803800
		internal static bool IsLocalAccount(SecurityIdentifier sid)
		{
			if (sid.IsWellKnown(WellKnownSidType.NetworkServiceSid) || sid.IsWellKnown(WellKnownSidType.LocalServiceSid) || sid.IsWellKnown(WellKnownSidType.LocalSystemSid))
			{
				return true;
			}
			string text = SPUserUtility.SidToAccountName(sid);
			if (SPUserUtility.VirtualAccountEnabled && (SPUserUtility.IsNTServiceVirtualAccount(text) || SPUserUtility.IsIISAppPoolVirtualAccount(text)))
			{
				return true;
			}
			int num = text.IndexOf('\\');
			if (num <= 0)
			{
				return true;
			}
			string text2 = text.Substring(0, num);
			return SPUtility.StsCompareStrings(Environment.MachineName, text2);
		}

		// Token: 0x06014CD2 RID: 85202 RVA: 0x00805670 File Offset: 0x00803870
		internal static void WarnIfLocalAccountOnFarm(SecurityIdentifier sid, string accountUser)
		{
			if (SPServerRole.SingleServer == SPServer.LocalServerRole || !SPUserUtility.IsLocalAccount(sid))
			{
				return;
			}
			string text = SPUserUtility.SidToAccountName(sid);
			ULSEvent.eventWSSLocalAccountInFarmWarning.Send(accountUser, text);
		}

		// Token: 0x06014CD3 RID: 85203 RVA: 0x008056A4 File Offset: 0x008038A4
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
				foreach (string text2 in webApp.PeoplePickerSettings.ServiceAccountDirectoryPaths)
				{
					if (text.EndsWith(text2, StringComparison.InvariantCultureIgnoreCase))
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x170063DB RID: 25563
		// (get) Token: 0x06014CD4 RID: 85204 RVA: 0x00805734 File Offset: 0x00803934
		private static SPUserUtility.WellknownAccountNames AccountNames
		{
			get
			{
				SPUserUtility.WellknownAccountNames wellknownAccountNames = SPUserUtility.s_AccountNames;
				if (wellknownAccountNames == null)
				{
					wellknownAccountNames = new SPUserUtility.WellknownAccountNames();
					SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null);
					byte[] array = new byte[securityIdentifier.BinaryLength];
					securityIdentifier.GetBinaryForm(array, 0);
					string text;
					string text2;
					SPAdvApi32.SID_NAME_USE sid_NAME_USE;
					PeopleEditor.GetAccountFromSid(array, out text, out text2, out sid_NAME_USE);
					wellknownAccountNames.NtAuthority = text;
					securityIdentifier = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null);
					array = new byte[securityIdentifier.BinaryLength];
					securityIdentifier.GetBinaryForm(array, 0);
					PeopleEditor.GetAccountFromSid(array, out text, out text2, out sid_NAME_USE);
					wellknownAccountNames.Builtin = text;
					SPUserUtility.s_AccountNames = wellknownAccountNames;
				}
				return wellknownAccountNames;
			}
		}

		// Token: 0x06014CD5 RID: 85205 RVA: 0x00805858 File Offset: 0x00803A58
		[EnvironmentPermission(SecurityAction.Assert, Read = "COMPUTERNAME")]
		internal static SPActiveDirectoryDomain GetDomainControllerToSearch(SPWebApplication webApp, string domainName)
		{
			if (SPUtility.StsCompareStrings(domainName, Environment.MachineName) || SPUtility.StsCompareStrings(domainName, SPUserUtility.AccountNames.Builtin) || SPUtility.StsCompareStrings(domainName, SPUserUtility.AccountNames.NtAuthority) || SPUserUtility.IsNTServiceDomain(domainName) || SPUserUtility.IsIisAppPoolDomain(domainName))
			{
				return null;
			}
			string domainDnsName = null;
			string forestDnsName = null;
			bool flag = null != webApp && SPUserUtility.DisableNetbiosSupport;
			int ret = -1;
			SecurityContext.RunAsProcess(delegate
			{
				SPNetApi32.DomainControllerInfo domainControllerInfo = default(SPNetApi32.DomainControllerInfo);
				ret = SPNetApi32.DsGetDcName(domainName, SPNetApi32.GET_DC_NAME_FLAGS.DS_IS_FLAT_NAME | SPNetApi32.GET_DC_NAME_FLAGS.DS_RETURN_DNS_NAME, out domainControllerInfo);
				if (ret == 0)
				{
					domainDnsName = domainControllerInfo.DomainName;
					forestDnsName = domainControllerInfo.DnsForestName;
					return;
				}
				ULS.SendTraceTag(926049585U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to get domain DNS or forest DNS for domain {0}. ErrorCode={1}", new object[] { domainName, ret });
			});
			bool flag2 = string.IsNullOrEmpty(domainDnsName) || string.IsNullOrEmpty(forestDnsName);
			if (!flag && flag2)
			{
				throw new ArgumentException(SPResource.GetString("InvalidArgumentText", new object[] { "domainName" }));
			}
			if (webApp != null)
			{
				foreach (SPPeoplePickerSearchActiveDirectoryDomain sppeoplePickerSearchActiveDirectoryDomain in webApp.PeoplePickerSettings.SearchActiveDirectoryDomains)
				{
					if ((sppeoplePickerSearchActiveDirectoryDomain.IsForest && SPUtility.StsCompareStrings(forestDnsName, sppeoplePickerSearchActiveDirectoryDomain.DomainName)) || (!sppeoplePickerSearchActiveDirectoryDomain.IsForest && SPUtility.StsCompareStrings(domainDnsName, sppeoplePickerSearchActiveDirectoryDomain.DomainName)))
					{
						return new SPActiveDirectoryDomain(sppeoplePickerSearchActiveDirectoryDomain);
					}
					if (flag && !sppeoplePickerSearchActiveDirectoryDomain.IsForest && sppeoplePickerSearchActiveDirectoryDomain.ShortDomainName != null && SPUtility.StsCompareStrings(domainName, sppeoplePickerSearchActiveDirectoryDomain.ShortDomainName))
					{
						return new SPActiveDirectoryDomain(sppeoplePickerSearchActiveDirectoryDomain);
					}
				}
			}
			if (flag && flag2)
			{
				ULS.SendTraceTag(2446805U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "No matching picker domain DNS setting for domain {0}. ErrorCode={1}", new object[] { domainName, ret });
				throw new ArgumentException(SPResource.GetString("InvalidArgumentText", new object[] { "domainName" }));
			}
			return new SPActiveDirectoryDomain(domainDnsName, false, null, null);
		}

		// Token: 0x06014CD6 RID: 85206 RVA: 0x00805A88 File Offset: 0x00803C88
		internal static void ReportMissingProvider(string providerName, bool isRole)
		{
			if (!string.IsNullOrEmpty(providerName) && SPUserUtility.s_ReportedMissingProviders[providerName] == null)
			{
				string text = (isRole ? SPResource.GetString("RoleManagerNotConfigured", new object[] { providerName }) : SPResource.GetString("MembershipProviderNotConfigured", new object[] { providerName }));
				ULSEvent.eventULS6143.Send(text);
				ULS.SendTraceTag(929456745U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "{0}", new object[] { text });
				SPUserUtility.s_ReportedMissingProviders[providerName] = providerName;
			}
		}

		// Token: 0x06014CD7 RID: 85207 RVA: 0x00805B15 File Offset: 0x00803D15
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

		// Token: 0x06014CD8 RID: 85208 RVA: 0x00805B58 File Offset: 0x00803D58
		internal static void AddToLimitedAccessSystemGroup(SPWeb elevatedSPWeb, SPListItem item, SPUser limitedAccessSPUser)
		{
			SPUserUtility.AddToLimitedAccessSystemGroup(elevatedSPWeb, item, new SPUser[] { limitedAccessSPUser });
		}

		// Token: 0x06014CD9 RID: 85209 RVA: 0x00805B78 File Offset: 0x00803D78
		internal static void AddToLimitedAccessSystemGroup(SPWeb elevatedSPWeb, SPListItem item, IEnumerable<SPUser> limitedAccessSPUsers)
		{
			bool allowUnsafeUpdates = elevatedSPWeb.AllowUnsafeUpdates;
			bool allowUnsafeUpdates2 = elevatedSPWeb.Site.AllowUnsafeUpdates;
			elevatedSPWeb.AllowUnsafeUpdates = true;
			elevatedSPWeb.Site.AllowUnsafeUpdates = true;
			SPGroup spgroup = null;
			try
			{
				spgroup = SPUserUtility.GetLimitedAccessGroup(elevatedSPWeb);
				bool flag = false;
				foreach (SPUser spuser in limitedAccessSPUsers)
				{
					if (spgroup.Users.GetByIDNoThrow(spuser.ID) == null)
					{
						spgroup.AddUser(spuser);
						flag = true;
					}
				}
				if (flag)
				{
					spgroup.Update();
				}
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode != -2146232060 && ex.ErrorCode != -2147024816 && ex.ErrorCode != -2130239158)
				{
					throw;
				}
				ULS.SendTraceTag(22889612U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "AddToLimitedAccessSystemGroup : Limited access group or user add failed. Retrying.");
				elevatedSPWeb.SiteGroups.Undirty();
				spgroup = SPUserUtility.GetLimitedAccessGroup(elevatedSPWeb);
				spgroup.Users.Undirty();
				bool flag2 = false;
				foreach (SPUser spuser2 in limitedAccessSPUsers)
				{
					if (spgroup.Users.GetByIDNoThrow(spuser2.ID) == null)
					{
						spgroup.AddUser(spuser2);
						flag2 = true;
					}
				}
				if (flag2)
				{
					spgroup.Update();
				}
			}
			if (!SPKillSwitch.IsActivated(SPUserUtility.PerfImproveToAvoidElevatedObjectToRunDbQueryKillswitchId, "11/15/2017", "Performance improvement to avoid using elevated object to run Db query"))
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ManagePermissions))
				{
					item.RoleAssignments.Add(spgroup);
					goto IL_01C3;
				}
			}
			SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(elevatedSPWeb.RootFolder.ServerRelativePath.DecodedUrl + item.Path.DecodedUrl);
			SPListItem listItem = elevatedSPWeb.GetListItem(spresourcePath);
			listItem.RoleAssignments.Add(spgroup);
			IL_01C3:
			elevatedSPWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			elevatedSPWeb.Site.AllowUnsafeUpdates = allowUnsafeUpdates2;
		}

		// Token: 0x06014CDA RID: 85210 RVA: 0x00805E14 File Offset: 0x00804014
		internal static void AddToItemScopeAndLimitedAccessGroups(SPWeb web, bool isElevated, SPListItem item, SPUser user, SPRoleAssignment roleAssignment)
		{
			using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(SPAuditSuppressionFlags.SkipSharingEventsAudit, null))
			{
				if (!isElevated)
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						using (SPSite spsite = new SPSite(web.Site.ID))
						{
							using (SPWeb spweb = spsite.OpenWeb(web.ID))
							{
								SPUserUtility.AddToLimitedAccessSystemGroup(spweb, item, user);
							}
						}
					});
				}
				else
				{
					SPUserUtility.AddToLimitedAccessSystemGroup(web, item, user);
				}
				item.RoleAssignments.AddToCurrentScopeOnly(roleAssignment);
			}
		}

		// Token: 0x06014CDB RID: 85211 RVA: 0x00805EB0 File Offset: 0x008040B0
		internal static List<SPPrincipalInfo> SearchUserInfoList(SPWeb web, string input, SPPrincipalType scopes, SPUserCollection usersContainer, int maxCount, out bool reachMaxCount)
		{
			ULS.SendTraceTag(17372948U, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Verbose, "Running a search in the user info list. SPWeb: '{0}', Input: '<name>{1}</name>', SPPrincipalType: '{2}', SPUserCollection: '{3}', MaxCount: '{4}'.", new object[]
			{
				web.ID.ToString(),
				input,
				scopes.ToString(),
				(usersContainer == null) ? "null" : "non-null",
				maxCount.ToString()
			});
			List<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
			reachMaxCount = false;
			string contentTypeFilter = SPUserUtility.GetContentTypeFilter(scopes);
			if (contentTypeFilter == null)
			{
				return list;
			}
			string text = string.Format(CultureInfo.InvariantCulture, SPUserUtility.SearchUserInfoFieldFilter, new object[] { SPHttpUtility.XmlValueEncode(input) });
			if (web.Site.CompatibilityLevel >= 15)
			{
				text = string.Format(CultureInfo.InvariantCulture, SPUserUtility.SearchUserHiddenInUIFilter, new object[] { text });
			}
			string text2;
			if (!string.IsNullOrEmpty(contentTypeFilter))
			{
				text2 = "<And>" + contentTypeFilter + text + "</And>";
			}
			else
			{
				text2 = text;
			}
			if (usersContainer != null && usersContainer.UserCollectionType == SPUserCollectionType.UCT_GroupUsers && usersContainer.WithinGroup != null)
			{
				string text3 = string.Format(CultureInfo.InvariantCulture, SPUserUtility.GroupMembershipFilter, new object[] { SPHttpUtility.XmlValueEncode(usersContainer.WithinGroup.ID.ToString(CultureInfo.InvariantCulture)) });
				text2 = "<And>" + text2 + text3 + "</And>";
			}
			SPList siteUserInfoList = web.SiteUserInfoList;
			SPListItemCollection items = siteUserInfoList.GetItems(new SPQuery
			{
				ViewFields = SPUserUtility.SearchUserInfoViewFieldsWithOtherMail,
				RowLimit = (uint)(maxCount + 1),
				Query = string.Format(CultureInfo.InvariantCulture, SPUserUtility.SearchUserInfoQuery, new object[] { text2 })
			});
			int num = 0;
			bool flag = false;
			bool flag2 = false;
			ULS.SendTraceTag(17372949U, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.VerboseEx, "Found items for user info list search. SPWeb: '{0}', Input: '<name>{1}</name>', SPPrincipalType: '{2}', SPUserCollection: '{3}', MaxCount: '{4}', Matches: '{5}',\r\n                addEveryone: '{6}', addEveryoneExceptExternal: '{7}'.", new object[]
			{
				web.ID.ToString(),
				input,
				scopes.ToString(),
				(usersContainer == null) ? "null" : "non-null",
				maxCount.ToString(),
				items.Count.ToString(),
				flag.ToString(),
				flag2.ToString()
			});
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				SPPrincipalType principalTypeFromListItem = SPUserUtility.GetPrincipalTypeFromListItem(splistItem);
				string text4 = (string)splistItem["Name"];
				bool flag3 = true;
				if (usersContainer != null && principalTypeFromListItem != SPPrincipalType.SharePointGroup)
				{
					SPUser byLoginNoThrow = usersContainer.GetByLoginNoThrow(text4);
					flag3 = byLoginNoThrow != null;
				}
				if (flag3)
				{
					ULS.SendTraceTag(17372951U, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Verbose, "Found matching item in user info list search. UserName: '<name>{0}</name>', PrincipalType: '{1}'.", new object[]
					{
						text4,
						principalTypeFromListItem.ToString()
					});
					string text5 = (string)splistItem["Title"];
					string text6 = (string)splistItem["EMail"];
					int id = splistItem.ID;
					string text7 = (string)splistItem["Department"];
					string text8 = (string)splistItem["JobTitle"];
					string text9 = (string)splistItem["SipAddress"];
					string text10 = (string)splistItem["MobilePhone"];
					string text11 = string.Empty;
					try
					{
						text11 = (string)splistItem["OtherMail"];
						ULS.SendTraceTag(23696535U, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Medium, "SPUserUtility2::SearchUserInfoList:othermail field value is '{0}.", new object[] { text11 });
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(23696536U, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Unexpected, "SPUserUtility2::SearchUserInfoList:could not get othermail field value. Exception thrown '{0}'.", new object[] { ex.ToString() });
					}
					if (!string.IsNullOrEmpty(text11))
					{
						list.Add(new SPPrincipalInfo(MatchType.Invalid, principalTypeFromListItem, text4, id, text6, text9, text10, text5, text7, text8, false, string.Empty, string.Empty, text11));
						ULS.SendTraceTag(24924293U, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Medium, "SpUserUtility2::SearchUserInfoList: instantiating principalinfo oject with othermail of value: '{0}'.", new object[] { text11 });
					}
					else
					{
						list.Add(new SPPrincipalInfo(MatchType.Invalid, principalTypeFromListItem, text4, id, text6, text9, text10, text5, text7, text8));
					}
					num++;
					if (num >= maxCount)
					{
						reachMaxCount = true;
						break;
					}
				}
			}
			ULS.SendTraceTag(17372952U, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Verbose, "Returning items for user info list search. SPWeb: '{0}', Input: '<name>{1}</name>', SPPrincipalType: '{2}', SPUserCollection: '{3}', MaxCount: '{4}', Matches: '{5}'.", new object[]
			{
				web.ID.ToString(),
				input,
				scopes.ToString(),
				(usersContainer == null) ? "null" : "non-null",
				maxCount.ToString(),
				list.Count.ToString()
			});
			return list;
		}

		// Token: 0x06014CDC RID: 85212 RVA: 0x008063EC File Offset: 0x008045EC
		internal static string GetContentTypeFilter(SPPrincipalType scopes)
		{
			List<string> list = new List<string>();
			if ((scopes & SPPrincipalType.SecurityGroup) != SPPrincipalType.None)
			{
				string text = string.Format(CultureInfo.InvariantCulture, SPUserUtility.ContentTypeFilter, new object[] { SPUserUtility.DomainGroupContentType });
				list.Add(text);
			}
			if ((scopes & SPPrincipalType.User) != SPPrincipalType.None)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, SPUserUtility.ContentTypeFilter, new object[] { SPUserUtility.PersonContentType });
				list.Add(text2);
			}
			if ((scopes & SPPrincipalType.SharePointGroup) != SPPrincipalType.None)
			{
				string text3 = string.Format(CultureInfo.InvariantCulture, SPUserUtility.ContentTypeFilter, new object[] { SPUserUtility.SharePointGroupContentType });
				list.Add(text3);
			}
			string text4 = string.Empty;
			if (list.Count == 0)
			{
				return null;
			}
			if (list.Count == 1)
			{
				text4 = list[0];
			}
			else if (list.Count == 2)
			{
				text4 = "<Or>" + list[0] + list[1] + "</Or>";
			}
			return text4;
		}

		// Token: 0x06014CDD RID: 85213 RVA: 0x008064DB File Offset: 0x008046DB
		internal static string GetAndFilter(params string[] filters)
		{
			return SPUserUtility.GetAndFilter((IEnumerable<string>)filters);
		}

		// Token: 0x06014CDE RID: 85214 RVA: 0x008064E8 File Offset: 0x008046E8
		internal static string GetAndFilter(IEnumerable<string> filters)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (filters != null)
			{
				foreach (string text in filters)
				{
					if (!string.IsNullOrEmpty(text))
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Insert(0, "<And>" + text);
							stringBuilder.Append("</And>");
						}
						else
						{
							stringBuilder.Append(text);
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06014CDF RID: 85215 RVA: 0x00806574 File Offset: 0x00804774
		private static SPPrincipalType GetPrincipalTypeFromListItem(SPListItem item)
		{
			SPContentTypeId spcontentTypeId = (SPContentTypeId)item["ContentTypeId"];
			SPPrincipalType spprincipalType = SPPrincipalType.User;
			if (SPBuiltInContentTypeId.SharePointGroup.IsParentOf(spcontentTypeId))
			{
				spprincipalType = SPPrincipalType.SharePointGroup;
			}
			else if (SPBuiltInContentTypeId.DomainGroup.IsParentOf(spcontentTypeId))
			{
				spprincipalType = SPPrincipalType.SecurityGroup;
			}
			return spprincipalType;
		}

		// Token: 0x06014CE0 RID: 85216 RVA: 0x008065BC File Offset: 0x008047BC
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
				SPUserUtility.GetPrincipalInfoByIds(dictionary, web, ids, i, num, includeDeleted);
			}
			return dictionary;
		}

		// Token: 0x06014CE1 RID: 85217 RVA: 0x00806604 File Offset: 0x00804804
		private static void GetPrincipalInfoByIds(IDictionary<int, SPPrincipalInfo> users, SPWeb web, IList<int> ids, int start, int size, bool includeDeleted)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = start; i < start + size; i++)
			{
				int num = ids[i];
				if (num > 0 && !users.ContainsKey(num))
				{
					string text = string.Format(CultureInfo.InvariantCulture, SPUserUtility.IDFilter, new object[] { num.ToString(CultureInfo.InvariantCulture) });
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
			if (stringBuilder.Length > 0)
			{
				string text2 = "<Eq><FieldRef Name=\"Deleted\"/><Value Type=\"Boolean\">0</Value></Eq>";
				if (includeDeleted)
				{
					text2 = "<Or><Eq><FieldRef Name=\"Deleted\"/><Value Type=\"Boolean\">1</Value></Eq>" + text2 + "</Or>";
				}
				SPQuery spquery = new SPQuery();
				spquery.ViewFields = SPUserUtility.SearchUserInfoViewFieldsWithOtherMail;
				spquery.Query = "<Where><And>" + text2 + stringBuilder.ToString() + "</And></Where>";
				SPListItemCollection items = web.SiteUserInfoList.GetItems(spquery);
				foreach (object obj in items)
				{
					SPListItem splistItem = (SPListItem)obj;
					SPPrincipalType principalTypeFromListItem = SPUserUtility.GetPrincipalTypeFromListItem(splistItem);
					string text3 = (string)splistItem["Name"];
					string text4 = (string)splistItem["Title"];
					string text5 = (string)splistItem["EMail"];
					int id = splistItem.ID;
					string text6 = (string)splistItem["Department"];
					string text7 = (string)splistItem["JobTitle"];
					string text8 = (string)splistItem["SipAddress"];
					string text9 = (string)splistItem["MobilePhone"];
					string text10 = string.Empty;
					try
					{
						text10 = (string)splistItem["OtherMail"];
						ULS.SendTraceTag(23696537U, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Medium, "SPUserUtility2::GetPrincipalInfoByIds:othermail field value is '{0}.", new object[] { text10 });
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(23696538U, ULSCat.msoulscat_WSS_Search, ULSTraceLevel.Unexpected, "SPUserUtility2::GetPrincipalInfoByIds:could not get othermail field value. Exception thrown is '{0}'.", new object[] { ex.ToString() });
					}
					users[id] = new SPPrincipalInfo(MatchType.AccountName, principalTypeFromListItem, text3, id, text5, text8, text9, text4, text6, text7, text10);
				}
			}
		}

		// Token: 0x06014CE2 RID: 85218 RVA: 0x008068A0 File Offset: 0x00804AA0
		internal static List<SPPrincipalInfo> GetPrincipalsInLocalGroup(SPWeb web, SPGroup group, int maxCount, out bool reachMaxCount)
		{
			List<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
			reachMaxCount = false;
			string text = string.Format(CultureInfo.InvariantCulture, SPUserUtility.GroupMembershipFilter, new object[] { SPHttpUtility.XmlValueEncode(group.ID.ToString(CultureInfo.InvariantCulture)) });
			SPList siteUserInfoList = web.SiteUserInfoList;
			SPListItemCollection items = siteUserInfoList.GetItems(new SPQuery
			{
				ViewFields = SPUserUtility.SearchUserInfoViewFieldsWithOtherMail,
				RowLimit = (uint)(maxCount + 1),
				Query = string.Format(CultureInfo.InvariantCulture, SPUserUtility.SearchUserInfoQuery, new object[] { text })
			});
			int num = 0;
			foreach (object obj in items)
			{
				SPListItem splistItem = (SPListItem)obj;
				SPContentTypeId spcontentTypeId = (SPContentTypeId)splistItem["ContentTypeId"];
				SPPrincipalType spprincipalType = SPPrincipalType.User;
				if (SPBuiltInContentTypeId.SharePointGroup.IsParentOf(spcontentTypeId))
				{
					spprincipalType = SPPrincipalType.SharePointGroup;
				}
				else if (SPBuiltInContentTypeId.DomainGroup.IsParentOf(spcontentTypeId))
				{
					spprincipalType = SPPrincipalType.SecurityGroup;
				}
				string text2 = (string)splistItem["Name"];
				string text3 = (string)splistItem["Title"];
				string text4 = (string)splistItem["EMail"];
				int id = splistItem.ID;
				string text5 = (string)splistItem["Department"];
				string text6 = (string)splistItem["JobTitle"];
				string text7 = (string)splistItem["SipAddress"];
				string text8 = (string)splistItem["MobilePhone"];
				list.Add(new SPPrincipalInfo(MatchType.Invalid, spprincipalType, text2, id, text4, text7, text8, text3, text5, text6));
				num++;
				if (num >= maxCount)
				{
					reachMaxCount = true;
					break;
				}
			}
			return list;
		}

		// Token: 0x06014CE3 RID: 85219 RVA: 0x00806A98 File Offset: 0x00804C98
		internal static List<SPPrincipalInfo> GetPrincipalsInSecurityGroup(SPWeb web, SecurityIdentifier sid, int maxCount, out bool reachedMaxCount)
		{
			reachedMaxCount = false;
			string text = null;
			string text2 = null;
			SPAdvApi32.SID_NAME_USE sid_NAME_USE = SPAdvApi32.SID_NAME_USE.SidTypeInvalid;
			byte[] array = new byte[sid.BinaryLength];
			sid.GetBinaryForm(array, 0);
			PeopleEditor.GetAccountFromSid(array, out text, out text2, out sid_NAME_USE);
			SPActiveDirectoryDomain domainControllerToSearch = SPUserUtility.GetDomainControllerToSearch(web.Site.WebApplication, text);
			if (domainControllerToSearch == null)
			{
				string[] array2 = SPNetApi32.NetLocalGroupGetMembers(text2);
				List<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
				foreach (string text3 in array2)
				{
					SPPrincipalInfo spprincipalInfo = SPUtility.ResolvePrincipal(web, text3, SPPrincipalType.All, SPPrincipalSource.All, null, false);
					if (spprincipalInfo != null)
					{
						list.Add(spprincipalInfo);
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
			string text4 = (string)userPropCollectionBySID["distinguishedName"][0];
			string text5 = string.Format(CultureInfo.InvariantCulture, "(memberOf={0})", new object[] { SPLDAP.EncodeLDAPFilterString(text4) });
			ArrayList arrayList;
			int num = PeopleEditor.SearchFromGC(domainControllerToSearch, text5, SPUtility.ResolveUserAdProperties, 20, maxCount, null, out arrayList);
			if ((num == 0 || num == 1) && arrayList != null)
			{
				List<SPPrincipalInfo> list2 = new List<SPPrincipalInfo>();
				foreach (object obj in arrayList)
				{
					PeopleEditor.SearchedADResult searchedADResult = (PeopleEditor.SearchedADResult)obj;
					SPPrincipalType principalType = SPUserUtility.GetPrincipalType(searchedADResult.SidNameUse, searchedADResult.ADResult);
					SPPrincipalInfo spprincipalInfo2 = SPPrincipalInfo.CreateFromADResult(MatchType.Invalid, principalType, searchedADResult);
					list2.Add(spprincipalInfo2);
				}
				if (num == 1)
				{
					reachedMaxCount = true;
				}
				return list2;
			}
			return null;
		}

		// Token: 0x170063DC RID: 25564
		// (get) Token: 0x06014CE4 RID: 85220 RVA: 0x00806C3C File Offset: 0x00804E3C
		internal static bool VirtualAccountEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06014CE5 RID: 85221 RVA: 0x00806C40 File Offset: 0x00804E40
		private static string GetVirtualAccountFlightSentinelFilePath()
		{
			string localMachineRegistryValue = SPAdministrationServiceUtilities.GetLocalMachineRegistryValue(SPAdministrationServiceUtilities.VKEY_FPSEVer, "Location");
			return Path.Combine(localMachineRegistryValue, "config\\VirtualAccountEnabled.txt");
		}

		// Token: 0x06014CE6 RID: 85222 RVA: 0x00806C68 File Offset: 0x00804E68
		internal static SecurityIdentifier AccountNameToSid(string accName)
		{
			NTAccount ntaccount = new NTAccount(accName);
			return (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
		}

		// Token: 0x06014CE7 RID: 85223 RVA: 0x00806C94 File Offset: 0x00804E94
		internal static string SidToAccountName(SecurityIdentifier sid)
		{
			NTAccount ntaccount = (NTAccount)sid.Translate(typeof(NTAccount));
			return ntaccount.ToString();
		}

		// Token: 0x06014CE8 RID: 85224 RVA: 0x00806CC0 File Offset: 0x00804EC0
		internal static IdentityType GetIdentityType(SecurityIdentifier sid)
		{
			if (sid == null)
			{
				throw new ArgumentNullException("sid");
			}
			IdentityType identityType;
			if (sid.IsWellKnown(WellKnownSidType.LocalSystemSid))
			{
				identityType = IdentityType.LocalSystem;
			}
			else if (sid.IsWellKnown(WellKnownSidType.LocalServiceSid))
			{
				identityType = IdentityType.LocalService;
			}
			else if (sid.IsWellKnown(WellKnownSidType.NetworkServiceSid))
			{
				identityType = IdentityType.NetworkService;
			}
			else if (SPUserUtility.IsIISAppPoolVirtualAccount(sid))
			{
				identityType = IdentityType.ApplicationPoolIdentity;
			}
			else if (SPUserUtility.IsNTServiceVirtualAccount(sid))
			{
				identityType = IdentityType.WindowsServiceVirtualAccount;
			}
			else
			{
				identityType = IdentityType.SpecificUser;
			}
			return identityType;
		}

		// Token: 0x06014CE9 RID: 85225 RVA: 0x00806D27 File Offset: 0x00804F27
		internal static bool IsIisAppPoolDomain(string domainName)
		{
			return string.Equals(domainName, "IIS AppPool", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06014CEA RID: 85226 RVA: 0x00806D38 File Offset: 0x00804F38
		internal static string GetIisAppPoolVirtualAccountName(string appPoolName)
		{
			if (string.IsNullOrEmpty(appPoolName))
			{
				throw new ArgumentNullException("appPoolName");
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[] { "IIS AppPool", appPoolName });
		}

		// Token: 0x06014CEB RID: 85227 RVA: 0x00806D7C File Offset: 0x00804F7C
		internal static SecurityIdentifier GetIisAppPoolVirtualAccountSid(string appPoolName)
		{
			SecurityIdentifier securityIdentifier = null;
			try
			{
				string iisAppPoolVirtualAccountName = SPUserUtility.GetIisAppPoolVirtualAccountName(appPoolName);
				securityIdentifier = SPUserUtility.AccountNameToSid(iisAppPoolVirtualAccountName);
			}
			catch (IdentityNotMappedException ex)
			{
				ULS.SendTraceTag(25486597U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "Failed to get security identifier for app pool '{0}'. Exception {1}.", new object[] { appPoolName, ex });
				throw;
			}
			return securityIdentifier;
		}

		// Token: 0x06014CEC RID: 85228 RVA: 0x00806DD8 File Offset: 0x00804FD8
		internal static bool IsIISAppPoolVirtualAccount(SecurityIdentifier sid)
		{
			if (null == sid)
			{
				throw new ArgumentNullException("sid");
			}
			string text = null;
			try
			{
				text = SPUserUtility.SidToAccountName(sid);
			}
			catch (IdentityNotMappedException ex)
			{
				ULS.SendTraceTag(25486598U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "Failed to translate security identifier '{0}' to account. Exception {1}.", new object[] { sid, ex });
				throw;
			}
			return SPUserUtility.IsIISAppPoolVirtualAccount(text);
		}

		// Token: 0x06014CED RID: 85229 RVA: 0x00806E44 File Offset: 0x00805044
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
			string text = accountName.Substring(0, num);
			return SPUserUtility.IsIisAppPoolDomain(text);
		}

		// Token: 0x06014CEE RID: 85230 RVA: 0x00806E84 File Offset: 0x00805084
		internal static string GetNTServiceVirtualAccountName(string serviceName)
		{
			if (string.IsNullOrEmpty(serviceName))
			{
				throw new ArgumentNullException("serviceName");
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}\\{1}", new object[] { "NT Service", serviceName });
		}

		// Token: 0x06014CEF RID: 85231 RVA: 0x00806EC7 File Offset: 0x008050C7
		internal static bool IsNTServiceDomain(string domainName)
		{
			return string.Equals(domainName, "NT Service", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06014CF0 RID: 85232 RVA: 0x00806ED8 File Offset: 0x008050D8
		internal static SecurityIdentifier GetNTServiceVirtualAccountSid(string serviceName)
		{
			SecurityIdentifier securityIdentifier = null;
			string text = null;
			try
			{
				text = SPUserUtility.GetNTServiceVirtualAccountName(serviceName);
				securityIdentifier = SPUserUtility.AccountNameToSid(text);
			}
			catch (IdentityNotMappedException ex)
			{
				ULS.SendTraceTag(25486599U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "Failed to get security identifier for Windows service virtual accout. Service name '{0}', account name '{1}', Exception {2}.", new object[] { serviceName, text, ex });
				throw;
			}
			return securityIdentifier;
		}

		// Token: 0x06014CF1 RID: 85233 RVA: 0x00806F38 File Offset: 0x00805138
		internal static bool IsNTServiceVirtualAccount(SecurityIdentifier sid)
		{
			string text = null;
			try
			{
				text = SPUserUtility.SidToAccountName(sid);
			}
			catch (IdentityNotMappedException ex)
			{
				ULS.SendTraceTag(25486600U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "Failed to translate security identifier '{0}' to account. Exception {1}.", new object[] { sid, ex });
				throw;
			}
			return SPUserUtility.IsNTServiceVirtualAccount(text);
		}

		// Token: 0x06014CF2 RID: 85234 RVA: 0x00806F90 File Offset: 0x00805190
		internal static bool IsNTServiceVirtualAccount(string accoutName)
		{
			int num = accoutName.IndexOf('\\');
			if (num <= 0)
			{
				return false;
			}
			string text = accoutName.Substring(0, num);
			return SPUserUtility.IsNTServiceDomain(text);
		}

		// Token: 0x06014CF3 RID: 85235 RVA: 0x00806FBB File Offset: 0x008051BB
		internal static bool IsVirtualAccount(string accoutName)
		{
			return SPUserUtility.IsNTServiceVirtualAccount(accoutName) || SPUserUtility.IsIISAppPoolVirtualAccount(accoutName);
		}

		// Token: 0x06014CF4 RID: 85236 RVA: 0x00806FCD File Offset: 0x008051CD
		internal static bool IsVirtualAccountIdentityType(IdentityType identityType)
		{
			return IdentityType.ApplicationPoolIdentity == identityType || IdentityType.WindowsServiceVirtualAccount == identityType;
		}

		// Token: 0x06014CF5 RID: 85237 RVA: 0x00806FDA File Offset: 0x008051DA
		internal static bool IsIISAppPoolVirtualAccountIdentityType(IdentityType identityType)
		{
			return IdentityType.ApplicationPoolIdentity == identityType;
		}

		// Token: 0x06014CF6 RID: 85238 RVA: 0x00806FE0 File Offset: 0x008051E0
		internal static bool IsNTServiceVirtualAccountIdentityType(IdentityType identityType)
		{
			return IdentityType.WindowsServiceVirtualAccount == identityType;
		}

		// Token: 0x0400D876 RID: 55414
		private const string LimitedAccessGroupName = "Limited Access System Group";

		// Token: 0x0400D877 RID: 55415
		private const string IIS_APPPOOL_DOMAINNAME = "IIS AppPool";

		// Token: 0x0400D878 RID: 55416
		private const string NT_SERVICE_DOMAINNAME = "NT Service";

		// Token: 0x0400D879 RID: 55417
		internal static readonly int DefaultActiveDirectorySearchTimeout = 30;

		// Token: 0x0400D87A RID: 55418
		private static readonly Guid PerfImproveToAvoidElevatedObjectToRunDbQueryKillswitchId = new Guid("24867074-C59E-4444-9EB0-76E34A0F04BB");

		// Token: 0x0400D87B RID: 55419
		private static object s_DisableNetbiosDomainControllerResolveLockOject = new object();

		// Token: 0x0400D87C RID: 55420
		private static bool s_DisableNetbiosDomainControllerResolveEnableEmailResolveSet = false;

		// Token: 0x0400D87D RID: 55421
		private static bool s_DisableNetbiosDomainControllerResolveEnableEmailResolve = false;

		// Token: 0x0400D87E RID: 55422
		private static List<SPActiveDirectoryDomain> s_trustedDomains;

		// Token: 0x0400D87F RID: 55423
		private static WellKnownSidType[] s_WellKnownSidShouldBeTreatedAsUser = new WellKnownSidType[]
		{
			WellKnownSidType.NetworkServiceSid,
			WellKnownSidType.LocalServiceSid,
			WellKnownSidType.LocalSystemSid
		};

		// Token: 0x0400D880 RID: 55424
		private static SPUserUtility.WellknownAccountNames s_AccountNames;

		// Token: 0x0400D881 RID: 55425
		private static SPVolatileCache<string, string> s_ReportedMissingProviders = new SPVolatileCache<string, string>();

		// Token: 0x0400D882 RID: 55426
		internal static string DomainGroupContentType = "DomainGroup";

		// Token: 0x0400D883 RID: 55427
		internal static string PersonContentType = "Person";

		// Token: 0x0400D884 RID: 55428
		internal static string SharePointGroupContentType = "SharePointGroup";

		// Token: 0x0400D885 RID: 55429
		internal static string SearchUserInfoQuery = "<Where>{0}</Where><OrderBy><FieldRef Name=\"Name\"/></OrderBy>";

		// Token: 0x0400D886 RID: 55430
		internal static string SearchUserInfoViewFieldsWithOtherMail = "<FieldRef Name=\"ContentTypeId\"/><FieldRef Name=\"ContentType\"/><FieldRef Name=\"Title\"/><FieldRef Name=\"Name\"/><FieldRef Name=\"EMail\"/><FieldRef Name=\"JobTitle\"/><FieldRef Name=\"Department\"/><FieldRef Name=\"SipAddress\"/><FieldRef Name=\"MobilePhone\"/><FieldRef Name=\"OtherMail\"/>";

		// Token: 0x0400D887 RID: 55431
		internal static string SearchUserInfoViewFields = "<FieldRef Name=\"ContentTypeId\"/><FieldRef Name=\"ContentType\"/><FieldRef Name=\"Title\"/><FieldRef Name=\"Name\"/><FieldRef Name=\"EMail\"/><FieldRef Name=\"JobTitle\"/><FieldRef Name=\"Department\"/><FieldRef Name=\"SipAddress\"/><FieldRef Name=\"MobilePhone\"/>";

		// Token: 0x0400D888 RID: 55432
		internal static string SearchUserInfoFieldFilter = "<Or><Or><Contains><FieldRef Name=\"Name\"/><Value Type=\"Text\">{0}</Value></Contains><BeginsWith><FieldRef Name=\"Title\"/><Value Type=\"Text\">{0}</Value></BeginsWith></Or><Or><BeginsWith><FieldRef Name=\"EMail\"/><Value Type=\"Text\">{0}</Value></BeginsWith><Contains><FieldRef Name=\"MobilePhone\"/><Value Type=\"Text\">{0}</Value></Contains></Or></Or>";

		// Token: 0x0400D889 RID: 55433
		internal static string SearchUserHiddenInUIFilter = "<And>{0}<Neq><FieldRef Name=\"UserInfoHidden\"/><Value Type=\"Boolean\">1</Value></Neq></And>";

		// Token: 0x0400D88A RID: 55434
		internal static string ContentTypeFilter = "<Eq><FieldRef Name=\"ContentType\"/><Value Type=\"Text\">{0}</Value></Eq>";

		// Token: 0x0400D88B RID: 55435
		internal static string GroupMembershipFilter = "<Membership Type=\"SPGroup\" ID=\"{0}\"><FieldRef Name=\"ID\"/></Membership>";

		// Token: 0x0400D88C RID: 55436
		internal static string IDFilter = "<Eq><FieldRef Name=\"ID\"/><Value Type=\"Integer\">{0}</Value></Eq>";

		// Token: 0x0400D88D RID: 55437
		internal static string IDNotFilter = "<Neq><FieldRef Name=\"ID\"/><Value Type=\"Integer\">{0}</Value></Neq>";

		// Token: 0x02002122 RID: 8482
		private class WellknownAccountNames
		{
			// Token: 0x0400D88E RID: 55438
			public string Builtin;

			// Token: 0x0400D88F RID: 55439
			public string NtAuthority;
		}
	}
}
