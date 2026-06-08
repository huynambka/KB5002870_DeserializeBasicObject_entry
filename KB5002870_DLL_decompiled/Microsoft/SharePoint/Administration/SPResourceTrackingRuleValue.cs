using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPResourceTrackingRuleValue : SPAutoSerializingObject
{
	[Persisted]
	private int m_throttlingLimit;

	[Persisted]
	private int m_loggingLimit;

	[Persisted]
	private Dictionary<string, SPResourceThrottlingThresholds> m_CustomThrottlingLimits;

	internal int ThrottlingLimit => m_throttlingLimit;

	internal Dictionary<string, SPResourceThrottlingThresholds> CustomThrottlingLimits => m_CustomThrottlingLimits;

	internal int LoggingLimit => m_loggingLimit;

	public SPResourceTrackingRuleValue()
	{
	}

	internal SPResourceTrackingRuleValue(int throttlingLimit, int loggingLimit, Dictionary<string, SPResourceThrottlingThresholds> customThrottlingLimits = null)
	{
		m_throttlingLimit = throttlingLimit;
		m_loggingLimit = loggingLimit;
		m_CustomThrottlingLimits = customThrottlingLimits;
	}
}
