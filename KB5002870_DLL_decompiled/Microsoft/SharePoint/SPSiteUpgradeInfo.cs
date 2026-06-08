using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "UpgradeInfo", ValueObject = true, ServerTypeId = "{a012e5fa-a28f-4232-9561-c4033f61c889}", SampleUrl = "{apiroot}/site/UpgradeInfo")]
public sealed class SPSiteUpgradeInfo
{
	private SPSiteUpgradeSessionInfo m_sessionInfo;

	[ClientCallable]
	public SPSiteUpgradeStatus Status => m_sessionInfo.Status;

	[ClientCallable]
	public SPSiteUpgradeType UpgradeType => m_sessionInfo.UpgradeType;

	[ClientCallable]
	public int Errors => m_sessionInfo.Errors;

	[ClientCallable]
	public int Warnings => m_sessionInfo.Warnings;

	[ClientCallable]
	public DateTime RequestDate => m_sessionInfo.RequestDate;

	[ClientCallable]
	public DateTime StartTime => m_sessionInfo.StartTime;

	[ClientCallable]
	public DateTime LastUpdated => m_sessionInfo.LastUpdated;

	[ClientCallable]
	public int RetryCount => m_sessionInfo.RetryCount;

	[ClientCallable]
	public string LogFile => m_sessionInfo.LogFile;

	[ClientCallable]
	public string ErrorFile => m_sessionInfo.ErrorFile;

	internal SPSiteUpgradeInfo(SPSiteUpgradeSessionInfo sessionInfo)
	{
		m_sessionInfo = sessionInfo;
	}
}
