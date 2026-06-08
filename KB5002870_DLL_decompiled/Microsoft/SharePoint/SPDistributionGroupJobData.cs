using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDistributionGroupJobData
{
	private int m_JobId;

	private SPDistributionGroupJobType m_JobType;

	public int JobId => m_JobId;

	public SPDistributionGroupJobType JobType => m_JobType;

	internal SPDistributionGroupJobData(int jobId, SPDistributionGroupJobType jobType)
	{
		m_JobId = jobId;
		m_JobType = jobType;
	}
}
