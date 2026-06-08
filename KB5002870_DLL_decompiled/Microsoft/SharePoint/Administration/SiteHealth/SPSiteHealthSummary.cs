using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth;

[ClientCallableType(Name = "SiteHealthSummary", ServerTypeId = "9b6a775c-ee99-4df4-b251-3e004216d5b0")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPSiteHealthSummary
{
	private SPSite m_Site;

	private List<SPSiteHealthResult> m_Results;

	private int m_PassedCount;

	private int m_FailedWarningCount;

	private int m_FailedErrorCount;

	public SPSite Site
	{
		get
		{
			return m_Site;
		}
		set
		{
			m_Site = value;
		}
	}

	[ClientCallableProperty]
	public List<SPSiteHealthResult> Results => m_Results;

	[ClientCallableProperty]
	public int PassedCount => m_PassedCount;

	[ClientCallableProperty]
	public int FailedWarningCount => m_FailedWarningCount;

	[ClientCallableProperty]
	public int FailedErrorCount => m_FailedErrorCount;

	internal SPSiteHealthSummary(SPSite spSite, List<SPSiteHealthResult> results)
	{
		m_Site = spSite;
		m_Results = results;
		foreach (SPSiteHealthResult result in results)
		{
			IncrementCount(result);
		}
	}

	private void IncrementCount(SPSiteHealthResult result)
	{
		switch (result.Status)
		{
		case SPSiteHealthStatusType.Passed:
			m_PassedCount++;
			break;
		case SPSiteHealthStatusType.FailedWarning:
			m_FailedWarningCount++;
			break;
		case SPSiteHealthStatusType.FailedError:
			m_FailedErrorCount++;
			break;
		}
	}
}
