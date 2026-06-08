using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteSolutionResourceUsageQuotaRecord
{
	private readonly double m_ResourceQuota;

	private readonly int m_RecentInvocations;

	private readonly bool m_ResourceQuotaExceeded;

	public double ResourceQuota => m_ResourceQuota;

	public int RecentInvocations => m_RecentInvocations;

	public bool ResourceQuotaExceeded => m_ResourceQuotaExceeded;

	internal SPSiteSolutionResourceUsageQuotaRecord(double resourceQuota, int recentInvocations, bool resourceQuotaExceeded)
	{
		m_ResourceQuota = resourceQuota;
		m_RecentInvocations = recentInvocations;
		m_ResourceQuotaExceeded = resourceQuotaExceeded;
	}
}
