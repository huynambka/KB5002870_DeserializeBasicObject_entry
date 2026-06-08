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

namespace Microsoft.SharePoint.Utilities;

internal class SPActiveDirectoryPrincipalBySIDResolver : SPPrincipalResolver
{
	private SPWeb m_web;

	private SPWebApplication m_webApplication;

	private string m_domainName;

	private byte[] m_binarySid;

	private string m_ntAccountName;

	private SPAdvApi32.SID_NAME_USE m_sidNameUse;

	private bool m_bIncludeUpnInOperations;

	public override string Information
	{
		get
		{
			string text = null;
			try
			{
				text = SPGlobal.ConvertSidToStringSid(m_binarySid);
			}
			catch (Exception)
			{
				text = string.Empty;
			}
			return string.Format(CultureInfo.InvariantCulture, "SPActiveDirectoryPrincipalBySIDResolver, Web: '{0}', WebApplication: '{1}', DomainName: '{2}', NTAccountName: '{3}', BinarySid: '{4}'", (m_web == null) ? Guid.Empty : m_web.ID, (null == m_webApplication) ? Guid.Empty : m_webApplication.Id, m_domainName ?? string.Empty, m_ntAccountName ?? string.Empty, text ?? string.Empty);
		}
	}

	public string DomainName => m_domainName;

	public SPActiveDirectoryPrincipalBySIDResolver(SPWeb web, SPWebApplication webApp, string domainName, string ntAccountName, byte[] binarySid, SPAdvApi32.SID_NAME_USE sidNameUse, bool bIncludeUpnInOperations)
	{
		m_web = web;
		m_webApplication = webApp;
		m_domainName = domainName;
		m_ntAccountName = ntAccountName;
		m_binarySid = binarySid;
		m_sidNameUse = sidNameUse;
		m_bIncludeUpnInOperations = bIncludeUpnInOperations;
	}

	public override bool SupportsPrincipal(SPPrincipalType scopes, SPPrincipalSource sources)
	{
		if ((sources & SPPrincipalSource.Windows) == 0 || (scopes & (SPPrincipalType.User | SPPrincipalType.DistributionList | SPPrincipalType.SecurityGroup)) == 0)
		{
			return false;
		}
		return true;
	}

	public override SPPrincipalInfo ResolvePrincipal(string input, bool inputIsEmailOnly, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer)
	{
		if (!SupportsPrincipal(scopes, sources))
		{
			return null;
		}
		SPUser sPUser = null;
		if (usersContainer != null)
		{
			sPUser = usersContainer.GetByLoginNoThrow(m_ntAccountName);
		}
		if (usersContainer == null || sPUser != null)
		{
			SPWebApplication webApplication = m_webApplication;
			if (null == webApplication && SPUserUtility.DisableNetbiosSupport && m_web != null && m_web.Site != null && null != (webApplication = m_web.Site.WebApplication))
			{
				ULS.SendTraceTag(2446804u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Resolve principal is using SPWebApplication {0} for resolve.", webApplication.Id);
			}
			SPActiveDirectoryDomain domainControllerToSearch = SPUserUtility.GetDomainControllerToSearch(webApplication, DomainName);
			if (domainControllerToSearch == null)
			{
				SPPrincipalType principalType = SPUserUtility.GetPrincipalType(m_sidNameUse, null);
				if ((scopes & principalType) != SPPrincipalType.None)
				{
					return SPPrincipalInfo.CreateFromAccountName(MatchType.AccountName, principalType, m_ntAccountName, sPUser);
				}
			}
			else
			{
				ResultPropertyCollection resultPropertyCollection = null;
				string text = null;
				if (webApplication != null)
				{
					IEnumerable<SPPeoplePickerSearchActiveDirectoryDomain> searchActiveDirectoryDomains = webApplication.PeoplePickerSettings.SearchActiveDirectoryDomains;
					foreach (SPPeoplePickerSearchActiveDirectoryDomain item in searchActiveDirectoryDomains)
					{
						if (string.Compare(item.DomainName, domainControllerToSearch.Name, StringComparison.OrdinalIgnoreCase) == 0)
						{
							text = item.CustomFilter;
							break;
						}
					}
					if (string.IsNullOrEmpty(text))
					{
						text = webApplication.PeoplePickerSettings.ActiveDirectoryCustomFilter;
					}
				}
				resultPropertyCollection = PeopleEditor.GetUserPropCollectionBySID(domainControllerToSearch, m_binarySid, m_bIncludeUpnInOperations ? SPUtility.ResolveUserAdPropertiesWithUpn : SPUtility.ResolveUserAdProperties, text);
				if (resultPropertyCollection == null)
				{
					return null;
				}
				SPPrincipalType sPPrincipalType = SPUserUtility.GetPrincipalType(m_sidNameUse, resultPropertyCollection);
				if (sPPrincipalType == SPPrincipalType.User && resultPropertyCollection != null && SPWebService.ContentService.PeoplePickerSearchInMultipleForests && SPLDAP.GetObjectProp(resultPropertyCollection, "userAccountControl") is int num && (num & 2) != 0)
				{
					sPPrincipalType = SPPrincipalType.None;
				}
				if (resultPropertyCollection != null && m_web != null && !SPUserUtility.DoesUserMeetDirectoryPathRestriction(resultPropertyCollection, m_web.GetSiteUserAccountDirectoryPath(), includeServiceAccountDirectoryPaths: false, m_web.Site.WebApplication))
				{
					sPPrincipalType = SPPrincipalType.None;
				}
				if (HttpContext.Current != null && SPApplicationRequestHelper.IsWorkflowRequest(HttpContext.Current) && sPPrincipalType == SPPrincipalType.SecurityGroup)
				{
					ULS.SendTraceTag(19792833u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Workflow 2013 accessing Security Group Account Name = {0}, on Web ID = {1}", m_ntAccountName, m_web.ID.ToString());
				}
				if ((scopes & sPPrincipalType) != SPPrincipalType.None)
				{
					if (resultPropertyCollection != null)
					{
						return SPPrincipalInfo.CreateFromResultPropertyCollection(MatchType.AccountName, sPPrincipalType, m_ntAccountName, resultPropertyCollection, sPUser);
					}
					return SPPrincipalInfo.CreateFromAccountName(MatchType.AccountName, sPPrincipalType, m_ntAccountName, sPUser);
				}
			}
		}
		return null;
	}

	public override List<SPPrincipalInfo> SearchPrincipals(string input, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer, int maxCount, out bool reachMaxCount)
	{
		reachMaxCount = false;
		return new List<SPPrincipalInfo>();
	}
}
