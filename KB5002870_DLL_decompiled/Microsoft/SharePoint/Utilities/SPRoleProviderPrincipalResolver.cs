using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.Security;

namespace Microsoft.SharePoint.Utilities;

internal class SPRoleProviderPrincipalResolver : SPPrincipalResolver
{
	private string m_providerName;

	private RoleProvider m_roleProvider;

	public override string Information => string.Format(CultureInfo.InvariantCulture, "SPRoleProviderPrincipalResolver, RoleProviderNane: '{0}'", new object[1] { m_providerName ?? string.Empty });

	public string ProviderName => m_providerName;

	public RoleProvider Provider
	{
		get
		{
			if (m_roleProvider == null)
			{
				m_roleProvider = Roles.Providers[ProviderName];
				if (m_roleProvider == null && HttpContext.Current != null)
				{
					SPUserUtility.ReportMissingProvider(ProviderName, isRole: true);
				}
			}
			return m_roleProvider;
		}
	}

	public SPRoleProviderPrincipalResolver(string providerName)
	{
		m_providerName = providerName;
	}

	public override bool SupportsPrincipal(SPPrincipalType scopes, SPPrincipalSource sources)
	{
		if ((scopes & SPPrincipalType.SecurityGroup) == 0 || (sources & SPPrincipalSource.RoleProvider) == 0 || !Roles.Enabled || Provider == null)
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
		if (inputIsEmailOnly)
		{
			return null;
		}
		int num = input.IndexOf(':');
		if (num >= 0)
		{
			if (num == input.Length - 1)
			{
				return null;
			}
			if (!SPUtility.StsCompareStrings(input.Substring(0, num), ProviderName))
			{
				return null;
			}
			input = input.Substring(num + 1);
			if (input.IndexOf(':') >= 0)
			{
				return null;
			}
		}
		MatchType matchType = MatchType.Invalid;
		bool flag = false;
		try
		{
			flag = Provider.RoleExists(input);
		}
		catch (NotImplementedException)
		{
		}
		catch (NotSupportedException)
		{
		}
		if (flag)
		{
			matchType = MatchType.AccountName;
			string loginName = SPUtility.FormatAccountName(ProviderName, input);
			SPUser sPUser = null;
			if (usersContainer != null)
			{
				sPUser = usersContainer.GetByLoginNoThrow(loginName);
			}
			if (usersContainer == null || sPUser != null)
			{
				return new SPPrincipalInfo(matchType, SPPrincipalType.SecurityGroup, loginName, sPUser?.ID ?? (-1), string.Empty, string.Empty, string.Empty, input, string.Empty, string.Empty, sPUser?.IsShareByEmailGuestUser ?? false);
			}
		}
		return null;
	}

	public override List<SPPrincipalInfo> SearchPrincipals(string input, SPPrincipalType scopes, SPPrincipalSource sources, SPUserCollection usersContainer, int maxCount, out bool bReachMaxCount)
	{
		List<SPPrincipalInfo> list = new List<SPPrincipalInfo>();
		bReachMaxCount = false;
		if (!SupportsPrincipal(scopes, sources))
		{
			return list;
		}
		SPPrincipalInfo sPPrincipalInfo = ResolvePrincipal(input, inputIsEmailOnly: false, SPPrincipalType.SecurityGroup, SPPrincipalSource.RoleProvider, usersContainer);
		if (sPPrincipalInfo != null)
		{
			list.Add(sPPrincipalInfo);
		}
		return list;
	}
}
