using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Reporting;

internal class ReportPrettyPrintInfo
{
	private SPWeb m_web;

	private SPUserCollection m_users;

	private IEnumerable<SPSiteAppPrincipalInfo> m_appPrincipals;

	private Dictionary<int, string> m_userNames = new Dictionary<int, string>(100);

	private Dictionary<int, string> m_appPrincipalNames = new Dictionary<int, string>(100);

	private IEnumerable<SPSiteAppPrincipalInfo> AppPrincipals
	{
		get
		{
			if (m_appPrincipals == null)
			{
				m_appPrincipals = m_web.GetSiteAppPrincipals();
			}
			return m_appPrincipals;
		}
	}

	public ReportPrettyPrintInfo(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		m_web = web;
		m_users = web.SiteUsers;
	}

	public string StrPrettyPrintUserName(int userId)
	{
		string value = null;
		if (!m_userNames.TryGetValue(userId, out value))
		{
			if (userId == -1)
			{
				value = Utility.GetResourceString(PolicyResourceManager.Ids.Reporting_SharepointSystemAccountDisplayName);
			}
			else
			{
				try
				{
					SPUser byID = m_users.GetByID(userId);
					value = ((SPPrincipal)byID).Name + " <" + ((SPPrincipal)byID).LoginName + ">";
				}
				catch
				{
					value = userId.ToString(CultureInfo.InvariantCulture);
				}
			}
			m_userNames[userId] = value;
		}
		return value;
	}

	public string StrPrettyPrintAppPrincipalName(int? appPrincipalId)
	{
		string value = string.Empty;
		if (appPrincipalId.HasValue && !m_appPrincipalNames.TryGetValue(appPrincipalId.Value, out value))
		{
			if (appPrincipalId.Value > 0)
			{
				SPSiteAppPrincipalInfo val = AppPrincipals.FirstOrDefault((SPSiteAppPrincipalInfo p) => p.Id == appPrincipalId.Value);
				value = ((val != null) ? (val.DisplayName + " <" + val.EncodedIdentityClaim + ">") : appPrincipalId.Value.ToString(CultureInfo.InvariantCulture));
			}
			m_appPrincipalNames[appPrincipalId.Value] = value;
		}
		return value;
	}
}
