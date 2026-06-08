using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200211E RID: 8478
	internal class SPActiveDirectoryPrincipalBySIDResolver : SPPrincipalResolver
	{
		// Token: 0x06014CAD RID: 85165 RVA: 0x008035B7 File Offset: 0x008017B7
		public SPActiveDirectoryPrincipalBySIDResolver(SPWeb web, SPWebApplication webApp, string domainName, string ntAccountName, byte[] binarySid, SPAdvApi32.SID_NAME_USE sidNameUse, bool bIncludeUpnInOperations)
		{
			this.m_web = web;
			this.m_webApplication = webApp;
			this.m_domainName = domainName;
			this.m_ntAccountName = ntAccountName;
			this.m_binarySid = binarySid;
			this.m_sidNameUse = sidNameUse;
			this.m_bIncludeUpnInOperations = bIncludeUpnInOperations;
		}

		// Token: 0x170063D1 RID: 25553
		// (get) Token: 0x06014CAE RID: 85166 RVA: 0x008035F4 File Offset: 0x008017F4
		public override string Information
		{
			get
			{
				string text = null;
				try
				{
					text = SPGlobal.ConvertSidToStringSid(this.m_binarySid);
				}
				catch (Exception)
				{
					text = string.Empty;
				}
				return string.Format(CultureInfo.InvariantCulture, "SPActiveDirectoryPrincipalBySIDResolver, Web: '{0}', WebApplication: '{1}', DomainName: '{2}', NTAccountName: '{3}', BinarySid: '{4}'", new object[]
				{
					(this.m_web == null) ? Guid.Empty : this.m_web.ID,
					(null == this.m_webApplication) ? Guid.Empty : this.m_webApplication.Id,
					this.m_domainName ?? string.Empty,
					this.m_ntAccountName ?? string.Empty,
					text ?? string.Empty
				});
			}
		}

		// Token: 0x170063D2 RID: 25554
		// (get) Token: 0x06014CAF RID: 85167 RVA: 0x008036C0 File Offset: 0x008018C0
		public string DomainName
		{
			get
			{
				return this.m_domainName;
			}
		}

		// Token: 0x06014CB0 RID: 85168 RVA: 0x008036C8 File Offset: 0x008018C8
		public override bool SupportsPrincipal(SPPrincipalType scopes, SPPrincipalSource sources)
		{
			return (sources & SPPrincipalSource.Windows) != SPPrincipalSource.None && (scopes & (SPPrincipalType.User | SPPrincipalType.DistributionList | SPPrincipalType.SecurityGroup)) != SPPrincipalType.None;
		}

		// Token: 0x06014CB1 RID: 85169 RVA: 0x008036D8 File Offset: 0x008018D8
		public override SPPrincipalInfo ResolvePrincipal(string input, bool inputIsEmailOnly, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer)
		{
			if (!this.SupportsPrincipal(scopes, sources))
			{
				return null;
			}
			SPUser spuser = null;
			if (usersContainer != null)
			{
				spuser = usersContainer.GetByLoginNoThrow(this.m_ntAccountName);
			}
			if (usersContainer == null || spuser != null)
			{
				SPWebApplication spwebApplication = this.m_webApplication;
				if (null == spwebApplication && SPUserUtility.DisableNetbiosSupport && this.m_web != null && this.m_web.Site != null && null != (spwebApplication = this.m_web.Site.WebApplication))
				{
					ULS.SendTraceTag(2446804U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Resolve principal is using SPWebApplication {0} for resolve.", new object[] { spwebApplication.Id });
				}
				SPActiveDirectoryDomain domainControllerToSearch = SPUserUtility.GetDomainControllerToSearch(spwebApplication, this.DomainName);
				if (domainControllerToSearch == null)
				{
					SPPrincipalType principalType = SPUserUtility.GetPrincipalType(this.m_sidNameUse, null);
					if ((scopes & principalType) != SPPrincipalType.None)
					{
						return SPPrincipalInfo.CreateFromAccountName(MatchType.AccountName, principalType, this.m_ntAccountName, spuser);
					}
				}
				else
				{
					string text = null;
					if (spwebApplication != null)
					{
						IEnumerable<SPPeoplePickerSearchActiveDirectoryDomain> searchActiveDirectoryDomains = spwebApplication.PeoplePickerSettings.SearchActiveDirectoryDomains;
						foreach (SPPeoplePickerSearchActiveDirectoryDomain sppeoplePickerSearchActiveDirectoryDomain in searchActiveDirectoryDomains)
						{
							if (string.Compare(sppeoplePickerSearchActiveDirectoryDomain.DomainName, domainControllerToSearch.Name, StringComparison.OrdinalIgnoreCase) == 0)
							{
								text = sppeoplePickerSearchActiveDirectoryDomain.CustomFilter;
								break;
							}
						}
						if (string.IsNullOrEmpty(text))
						{
							text = spwebApplication.PeoplePickerSettings.ActiveDirectoryCustomFilter;
						}
					}
					ResultPropertyCollection userPropCollectionBySID = PeopleEditor.GetUserPropCollectionBySID(domainControllerToSearch, this.m_binarySid, this.m_bIncludeUpnInOperations ? SPUtility.ResolveUserAdPropertiesWithUpn : SPUtility.ResolveUserAdProperties, text);
					if (userPropCollectionBySID == null)
					{
						return null;
					}
					SPPrincipalType spprincipalType = SPUserUtility.GetPrincipalType(this.m_sidNameUse, userPropCollectionBySID);
					if (spprincipalType == SPPrincipalType.User && userPropCollectionBySID != null && SPWebService.ContentService.PeoplePickerSearchInMultipleForests)
					{
						object objectProp = SPLDAP.GetObjectProp(userPropCollectionBySID, "userAccountControl");
						if (objectProp is int)
						{
							int num = (int)objectProp;
							if ((num & 2) != 0)
							{
								spprincipalType = SPPrincipalType.None;
							}
						}
					}
					if (userPropCollectionBySID != null && this.m_web != null && !SPUserUtility.DoesUserMeetDirectoryPathRestriction(userPropCollectionBySID, this.m_web.GetSiteUserAccountDirectoryPath(), false, this.m_web.Site.WebApplication))
					{
						spprincipalType = SPPrincipalType.None;
					}
					if (HttpContext.Current != null && SPApplicationRequestHelper.IsWorkflowRequest(HttpContext.Current) && spprincipalType == SPPrincipalType.SecurityGroup)
					{
						ULS.SendTraceTag(19792833U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Workflow 2013 accessing Security Group Account Name = {0}, on Web ID = {1}", new object[]
						{
							this.m_ntAccountName,
							this.m_web.ID.ToString()
						});
					}
					if ((scopes & spprincipalType) != SPPrincipalType.None)
					{
						if (userPropCollectionBySID != null)
						{
							return SPPrincipalInfo.CreateFromResultPropertyCollection(MatchType.AccountName, spprincipalType, this.m_ntAccountName, userPropCollectionBySID, spuser);
						}
						return SPPrincipalInfo.CreateFromAccountName(MatchType.AccountName, spprincipalType, this.m_ntAccountName, spuser);
					}
				}
			}
			return null;
		}

		// Token: 0x06014CB2 RID: 85170 RVA: 0x00803980 File Offset: 0x00801B80
		public override List<SPPrincipalInfo> SearchPrincipals(string input, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer, int maxCount, out bool reachMaxCount)
		{
			reachMaxCount = false;
			return new List<SPPrincipalInfo>();
		}

		// Token: 0x0400D86B RID: 55403
		private SPWeb m_web;

		// Token: 0x0400D86C RID: 55404
		private SPWebApplication m_webApplication;

		// Token: 0x0400D86D RID: 55405
		private string m_domainName;

		// Token: 0x0400D86E RID: 55406
		private byte[] m_binarySid;

		// Token: 0x0400D86F RID: 55407
		private string m_ntAccountName;

		// Token: 0x0400D870 RID: 55408
		private SPAdvApi32.SID_NAME_USE m_sidNameUse;

		// Token: 0x0400D871 RID: 55409
		private bool m_bIncludeUpnInOperations;
	}
}
