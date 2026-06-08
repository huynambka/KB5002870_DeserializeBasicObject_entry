using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("425A0057-FA12-45BF-8145-65FFBAF66831")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPRequestManagementRule
{
	private string m_Name;

	private List<SPRequestManagementRuleCriteria> m_Criteria;

	private int m_ExecutionGroup;

	private DateTime m_Expiration = DateTime.MaxValue;

	private Guid m_ParentId;

	private bool? m_RequiresAuthentication = null;

	internal static Guid AppNameThrottling = new Guid("C88052B0-487E-4979-A4A8-9227C08C7A22");

	public string Name
	{
		get
		{
			return m_Name;
		}
		set
		{
			m_Name = value;
		}
	}

	public IEnumerable<SPRequestManagementRuleCriteria> Criteria
	{
		get
		{
			if (m_Criteria == null)
			{
				m_Criteria = new List<SPRequestManagementRuleCriteria>();
			}
			return m_Criteria;
		}
		set
		{
			m_Criteria = new List<SPRequestManagementRuleCriteria>(value);
		}
	}

	public int ExecutionGroup
	{
		get
		{
			return m_ExecutionGroup;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_ExecutionGroup = value;
		}
	}

	public DateTime Expiration
	{
		get
		{
			return m_Expiration;
		}
		set
		{
			m_Expiration = value;
		}
	}

	internal Guid ParentId
	{
		get
		{
			return m_ParentId;
		}
		set
		{
			m_ParentId = value;
		}
	}

	internal bool RequiresAuthentication
	{
		get
		{
			if (!m_RequiresAuthentication.HasValue)
			{
				foreach (SPRequestManagementRuleCriteria criterion in m_Criteria)
				{
					if (criterion.PropertyType == SPRequestManagementRulePropertyType.AppId || criterion.PropertyType == SPRequestManagementRulePropertyType.AppTitle)
					{
						m_RequiresAuthentication = true;
						break;
					}
				}
				if (!m_RequiresAuthentication.HasValue)
				{
					m_RequiresAuthentication = false;
				}
				ULS.SendTraceTag(25262038u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Medium, "Throttling rule {0} requiresauthentication= {1}", Name, m_RequiresAuthentication.Value);
			}
			return m_RequiresAuthentication.Value;
		}
	}

	protected SPRequestManagementRule()
	{
	}

	protected SPRequestManagementRule(string displayName)
	{
		m_Name = displayName;
	}

	internal virtual bool EvaluateRule(HttpRequest request)
	{
		bool flag = true;
		try
		{
			if (!SPKillSwitch.IsActivated(AppNameThrottling, "11/2/2017", "AppNameThrottling") && RequiresAuthentication && !SPAppRequestContext.IsInitialized)
			{
				flag = false;
			}
			else if (Expiration < DateTime.Now)
			{
				flag = false;
			}
			else
			{
				foreach (SPRequestManagementRuleCriteria criterion in Criteria)
				{
					if (!criterion.EvaluateAgainstRequest(request))
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(104642u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Rule '{0}' matched request", Name);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25014407u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Couldn't evaluate throttling rule {0} {1}", Name, ex.Message);
			flag = false;
		}
		return flag;
	}

	internal static string GetRuleName(string input)
	{
		return input.ToUpperInvariant();
	}
}
