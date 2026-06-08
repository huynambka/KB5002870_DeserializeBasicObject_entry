using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDiagnosticsConditions : SPAutoSerializingObject
{
	[Persisted]
	private List<SPDiagnosticsCondition> m_List;

	[Persisted]
	private List<SPDiagnosticsCondition> m_BuiltIns;

	[Persisted]
	private bool m_Enabled;

	public SPDiagnosticsCondition this[int index]
	{
		get
		{
			if (m_List != null)
			{
				return m_List[index];
			}
			return null;
		}
	}

	public int Count
	{
		get
		{
			if (m_List != null)
			{
				return m_List.Count;
			}
			return 0;
		}
	}

	public SPDiagnosticsConditions()
	{
	}

	public SPDiagnosticsConditions(bool enabled)
	{
		m_List = new List<SPDiagnosticsCondition>();
		m_BuiltIns = new List<SPDiagnosticsCondition>();
		m_Enabled = enabled;
		AddDefaultConditions();
	}

	public void AddCondition(SPDiagnosticsCondition c)
	{
		if (m_List == null)
		{
			m_List = new List<SPDiagnosticsCondition>();
		}
		TrimList();
		m_List.Add(c);
	}

	public bool RemoveCondition(SPDiagnosticsCondition c)
	{
		if (m_List != null)
		{
			return m_List.Remove(c);
		}
		return false;
	}

	public bool Enable()
	{
		bool enabled = m_Enabled;
		m_Enabled = true;
		return enabled;
	}

	public bool Disable()
	{
		bool enabled = m_Enabled;
		m_Enabled = false;
		return enabled;
	}

	private void AddDefaultConditions()
	{
		SPDiagnosticsCondition item = new SPDiagnosticsCondition("DeveloperDashboard", "true", SPDiagnosticsConditionField.UrlParam);
		m_BuiltIns.Add(item);
		item = new SPDiagnosticsCondition("WSS_DeveloperDashboard", "true", SPDiagnosticsConditionField.Cookie);
		m_BuiltIns.Add(item);
	}

	internal bool Matches(string userName)
	{
		using (new SPMonitoredScope("Matching per user conditions for ULS boosting", TraceSeverity.Verbose, new SPExecutionTimeCounter()))
		{
			if (!m_Enabled)
			{
				return false;
			}
			return ListMatches(m_BuiltIns, userName) || ListMatches(m_List, userName);
		}
	}

	private bool ListMatches(List<SPDiagnosticsCondition> list, string userName)
	{
		return list?.Exists((SPDiagnosticsCondition c) => c.Matches(userName)) ?? false;
	}

	internal bool Matches(HttpRequest request)
	{
		using (new SPMonitoredScope("Matching conditions for ULS boosting", TraceSeverity.Verbose, new SPExecutionTimeCounter()))
		{
			if (!m_Enabled)
			{
				return false;
			}
			return ListMatches(m_BuiltIns, request) || ListMatches(m_List, request);
		}
	}

	private bool ListMatches(List<SPDiagnosticsCondition> list, HttpRequest request)
	{
		return list?.Exists((SPDiagnosticsCondition c) => c.Matches(request)) ?? false;
	}

	private void TrimList()
	{
		SPWebService contentService = SPWebService.ContentService;
		if (null == contentService)
		{
			return;
		}
		List<SPDiagnosticsCondition> list = new List<SPDiagnosticsCondition>();
		bool flag = false;
		foreach (SPDiagnosticsCondition item in m_List)
		{
			if (!item.IsExpired)
			{
				list.Add(item);
			}
			else
			{
				flag = true;
			}
		}
		if (flag)
		{
			m_List = list;
		}
	}
}
