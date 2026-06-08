using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("fdb2aaa5-5635-4d2c-a841-82618c8c2aba")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPSyncClientThrottlingSettings : SPPersistedObject
{
	[Persisted]
	private SPHealthScoreThrottlingThresholds m_healthScoreThrottlingThresholds;

	[Persisted]
	private SPSiteNGSCResourceTrackingSettings m_resourceTrackingSettings;

	[Persisted]
	private SPExponentialRetrySettings m_retrySettings;

	public SPHealthScoreThrottlingThresholds HealthScoreThrottlingThresholds
	{
		get
		{
			if (m_healthScoreThrottlingThresholds == null)
			{
				m_healthScoreThrottlingThresholds = SPHealthScoreThrottlingThresholds.GetDefault(this);
			}
			return m_healthScoreThrottlingThresholds;
		}
	}

	public SPSiteNGSCResourceTrackingSettings SiteResourceTrackingSettings
	{
		get
		{
			if (m_resourceTrackingSettings == null)
			{
				SPSiteNGSCResourceTrackingSettings resourceTrackingSettings = new SPSiteNGSCResourceTrackingSettings(base.Farm);
				m_resourceTrackingSettings = resourceTrackingSettings;
			}
			return m_resourceTrackingSettings;
		}
	}

	public SPExponentialRetrySettings RetrySettings
	{
		get
		{
			if (m_retrySettings == null)
			{
				m_retrySettings = SPExponentialRetrySettings.GetDefault(this);
			}
			return m_retrySettings;
		}
	}

	public SPSyncClientThrottlingSettings()
	{
	}

	public SPSyncClientThrottlingSettings(SPWebApplication webApp)
		: base(string.Empty, webApp)
	{
	}

	public HealthScoreThrottingState GetThrottingState(SPWebApplication spWebApp)
	{
		return HealthScoreThrottlingThresholds.GetHealthScoreThrottingState(spWebApp);
	}

	public int GetRetryInterval(int retriedTimes)
	{
		return RetrySettings.GetRetryInterval(retriedTimes);
	}

	public override void Update()
	{
		if (m_healthScoreThrottlingThresholds != null)
		{
			m_healthScoreThrottlingThresholds.Update();
		}
		base.Update();
	}
}
