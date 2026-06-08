using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities;

internal class SPActiveDirectoryPrincipalResolver : SPPrincipalResolver
{
	private SPActiveDirectoryDomain m_domain;

	private string m_customSearchQuery;

	private string m_customSearchFilter;

	private bool m_bSearchDistributionList;

	private bool m_bIncludeUpnInOperations;

	private TimeSpan m_searchTimeout;

	public override string Information => string.Format(CultureInfo.InvariantCulture, "SPActiveDirectoryPrincipalResolver, DomainName: '{0}', DomainIsForest: '{1}', DomainLoginName: '{2}', CustomSearchQuery: '{3}', CustomSearchFilter: '{4}', Timeout: '{5}', IncludeDistributionList: '{6}'", (m_domain == null) ? string.Empty : m_domain.Name, m_domain != null && m_domain.IsForest, (m_domain == null) ? string.Empty : m_domain.LoginName, m_customSearchQuery ?? string.Empty, m_customSearchFilter ?? string.Empty, m_searchTimeout, m_bSearchDistributionList);

	public SPActiveDirectoryDomain Domain => m_domain;

	public TimeSpan SearchTimeout => m_searchTimeout;

	public SPActiveDirectoryPrincipalResolver(SPActiveDirectoryDomain globalCatalog, string customSearchQuery, string customSearchFilter, TimeSpan searchTimeout, bool bSearchDistributionList, bool bIncludeUpnInOperations)
	{
		m_domain = globalCatalog;
		m_customSearchQuery = customSearchQuery;
		m_customSearchFilter = customSearchFilter;
		m_searchTimeout = searchTimeout;
		m_bSearchDistributionList = bSearchDistributionList;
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
		return SPUserUtility.ResolveAgainstAD(input, inputIsEmailOnly, m_bIncludeUpnInOperations, Domain, scopes, usersContainer, SearchTimeout, m_customSearchFilter);
	}

	public override List<SPPrincipalInfo> SearchPrincipals(string input, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer, int maxCount, out bool reachMaxCount)
	{
		reachMaxCount = false;
		if (!m_bSearchDistributionList)
		{
			scopes &= ~SPPrincipalType.DistributionList;
		}
		new List<SPPrincipalInfo>();
		if (!SupportsPrincipal(scopes, sources))
		{
			return new List<SPPrincipalInfo>();
		}
		string text = m_customSearchQuery;
		if (text == null)
		{
			text = string.Empty;
		}
		return SPUserUtility.SearchAgainstAD(input, m_bIncludeUpnInOperations, Domain, scopes, usersContainer, maxCount, text, m_customSearchFilter, SearchTimeout, out reachMaxCount);
	}
}
