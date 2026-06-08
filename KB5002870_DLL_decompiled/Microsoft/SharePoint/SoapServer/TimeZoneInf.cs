namespace Microsoft.SharePoint.SoapServer;

public struct TimeZoneInf
{
	public int bias;

	public SysTime standardDate;

	public int standardBias;

	public SysTime daylightDate;

	public int daylightBias;
}
