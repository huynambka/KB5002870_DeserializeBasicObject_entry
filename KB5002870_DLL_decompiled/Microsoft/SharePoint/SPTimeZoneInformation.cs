using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "TimeZoneInformation", ServerTypeId = "09e18222-7e4d-488b-811d-6ef43f31d17f", ValueObject = true)]
public struct SPTimeZoneInformation
{
	private int m_iBias;

	private SPSystemTime m_stStandardDate;

	private int m_iStandardBias;

	private SPSystemTime m_stDaylightDate;

	private int m_iDaylightBias;

	[ClientCallableProperty]
	public int Bias => m_iBias;

	public SPSystemTime StandardDate => m_stStandardDate;

	[ClientCallableProperty]
	public int StandardBias => m_iStandardBias;

	public SPSystemTime DaylightDate => m_stDaylightDate;

	[ClientCallableProperty]
	public int DaylightBias => m_iDaylightBias;

	public SPTimeZoneInformation(int iBias, SPSystemTime stStandardDate, int iStandardBias, SPSystemTime stDaylightDate, int iDaylightBias)
	{
		m_iBias = iBias;
		m_stStandardDate = stStandardDate;
		m_iStandardBias = iStandardBias;
		m_stDaylightDate = stDaylightDate;
		m_iDaylightBias = iDaylightBias;
	}
}
