using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint;

[Serializable]
public class SPResourceThrottlingThresholds : SPAutoSerializingObject
{
	[Persisted]
	private int m_WarningThreshold;

	[Persisted]
	private int m_ThrottlingThreshold;

	public int WarningThreshold
	{
		get
		{
			return m_WarningThreshold;
		}
		set
		{
			m_WarningThreshold = value;
		}
	}

	public int ThrottlingThreshold
	{
		get
		{
			return m_ThrottlingThreshold;
		}
		set
		{
			m_ThrottlingThreshold = value;
		}
	}

	public SPResourceThrottlingThresholds()
	{
	}

	public SPResourceThrottlingThresholds(int warningThreshold, int throttlingThreshold)
	{
		WarningThreshold = warningThreshold;
		ThrottlingThreshold = throttlingThreshold;
	}
}
