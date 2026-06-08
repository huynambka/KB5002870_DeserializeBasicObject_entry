using System;

namespace AbsBlobStore;

public class GeoAndManagementInfo : IEquatable<GeoAndManagementInfo>
{
	public string GeoRegion;

	public AbsServiceType ServiceType;

	private object _logObject;

	public object LogObject => _logObject ?? (_logObject = new { GeoRegion, ServiceType });

	public bool Equals(GeoAndManagementInfo other)
	{
		if (other != null && GeoRegion == other.GeoRegion)
		{
			return ServiceType == other.ServiceType;
		}
		return false;
	}
}
