using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities;

internal class SPMembershipProviderPrincipalResolver : SPPrincipalResolver
{
	private string m_providerName;

	private MembershipProvider m_membershipProvider;

	public override string Information => string.Format(CultureInfo.InvariantCulture, "SPMembershipProviderPrincipalResolver, MembershipProviderName: '{0}'", new object[1] { m_providerName ?? string.Empty });

	public string ProviderName => m_providerName;

	public MembershipProvider Provider
	{
		get
		{
			if (m_membershipProvider == null)
			{
				m_membershipProvider = Membership.Providers[ProviderName];
				if (m_membershipProvider == null && HttpContext.Current != null)
				{
					SPUserUtility.ReportMissingProvider(ProviderName, isRole: false);
				}
			}
			return m_membershipProvider;
		}
	}

	public SPMembershipProviderPrincipalResolver(string providerName)
	{
		m_providerName = providerName;
	}

	public override bool SupportsPrincipal(SPPrincipalType scopes, SPPrincipalSource sources)
	{
		if ((sources & SPPrincipalSource.MembershipProvider) == 0 || (scopes & SPPrincipalType.User) == 0 || Provider == null)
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
		}
		MembershipUser membershipUser = null;
		MatchType matchType = MatchType.Invalid;
		if (!inputIsEmailOnly)
		{
			try
			{
				membershipUser = Provider.GetUser(input, userIsOnline: false);
			}
			catch (NotImplementedException)
			{
			}
			catch (NotSupportedException)
			{
			}
			if (membershipUser != null)
			{
				matchType = MatchType.AccountName;
			}
		}
		if (membershipUser == null)
		{
			string text = null;
			try
			{
				text = Provider.GetUserNameByEmail(input);
			}
			catch (NotImplementedException)
			{
			}
			catch (NotSupportedException)
			{
			}
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					membershipUser = Provider.GetUser(text, userIsOnline: false);
				}
				catch (NotImplementedException)
				{
				}
				catch (NotSupportedException)
				{
				}
				if (membershipUser != null)
				{
					matchType = MatchType.EmailAddress;
				}
			}
		}
		if (membershipUser == null)
		{
			try
			{
				int totalRecords;
				MembershipUserCollection membershipUserCollection = Provider.FindUsersByEmail(input, 0, 2, out totalRecords);
				int num2 = 0;
				foreach (MembershipUser item in membershipUserCollection)
				{
					membershipUser = item;
					num2++;
					if (num2 > 1)
					{
						membershipUser = null;
						break;
					}
				}
				if (membershipUser != null)
				{
					matchType = MatchType.EmailAddress;
				}
			}
			catch (NotImplementedException)
			{
			}
			catch (NotSupportedException)
			{
			}
		}
		if (membershipUser != null)
		{
			if (membershipUser.UserName.IndexOf(':') >= 0)
			{
				return null;
			}
			SPUser sPUser = null;
			string loginName = SPUtility.FormatAccountName(ProviderName, membershipUser.UserName);
			if (usersContainer != null)
			{
				sPUser = usersContainer.GetByLoginNoThrow(loginName);
			}
			if (usersContainer == null || sPUser != null)
			{
				return SPPrincipalInfo.CreateFromMembershipUser(matchType, loginName, membershipUser, sPUser?.ID ?? (-1));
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
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		SPPrincipalInfo sPPrincipalInfo = ResolvePrincipal(input, inputIsEmailOnly: false, scopes, sources, usersContainer);
		if (sPPrincipalInfo != null)
		{
			dictionary.Add(sPPrincipalInfo.LoginName, null);
			list.Add(sPPrincipalInfo);
		}
		string membershipProviderWildCard = PeopleEditor.GetMembershipProviderWildCard(ProviderName);
		int num = 0;
		for (int i = 0; i < 2; i++)
		{
			MembershipUserCollection membershipUserCollection = null;
			try
			{
				int totalRecords;
				switch (i)
				{
				case 0:
					membershipUserCollection = Provider.FindUsersByName(input + membershipProviderWildCard, 0, maxCount + 1, out totalRecords);
					break;
				case 1:
					membershipUserCollection = Provider.FindUsersByEmail(input + membershipProviderWildCard, 0, maxCount + 1, out totalRecords);
					break;
				}
			}
			catch (NotImplementedException)
			{
			}
			catch (NotSupportedException)
			{
			}
			if (membershipUserCollection != null)
			{
				foreach (MembershipUser item2 in membershipUserCollection)
				{
					if (item2.UserName.IndexOf(':') >= 0)
					{
						continue;
					}
					string text = SPUtility.FormatAccountName(ProviderName, item2.UserName);
					int num2 = -1;
					if (usersContainer != null)
					{
						num2 = usersContainer.TryGetIdByLogin(text);
					}
					if ((usersContainer == null || num2 != -1) && !dictionary.ContainsKey(text))
					{
						SPPrincipalInfo item = SPPrincipalInfo.CreateFromMembershipUser(MatchType.Invalid, text, item2, num2);
						list.Add(item);
						dictionary.Add(text, null);
						num++;
						if (num >= maxCount)
						{
							bReachMaxCount = true;
							break;
						}
					}
				}
			}
			if (bReachMaxCount)
			{
				break;
			}
		}
		return list;
	}
}
