using System;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific;

internal struct ThrottleConfigValues
{
	public int Max;

	public int Default;

	public bool Enabled;

	public Guid ProxyId;

	public ThrottleConfigValues(int maxValue, int defaultValue, bool enabled, Guid proxyId)
	{
		Max = maxValue;
		Default = defaultValue;
		Enabled = enabled;
		ProxyId = proxyId;
	}
}
