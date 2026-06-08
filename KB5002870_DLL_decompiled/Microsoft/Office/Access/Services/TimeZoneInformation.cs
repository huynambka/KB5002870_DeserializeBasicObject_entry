namespace Microsoft.Office.Access.Services;

internal struct TimeZoneInformation
{
	private int m_bias;

	private SystemTime m_standardDate;

	private int m_standardBias;

	private SystemTime m_daylightDate;

	private int m_daylightBias;

	internal int Bias => m_bias;

	internal SystemTime StandardDate => m_standardDate;

	internal int StandardBias => m_standardBias;

	internal SystemTime DaylightDate => m_daylightDate;

	internal int DaylightBias => m_daylightBias;

	internal TimeZoneInformation(int bias, SystemTime standardDate, int standardBias, SystemTime daylightDate, int daylightBias)
	{
		m_bias = bias;
		m_standardDate = standardDate;
		m_standardBias = standardBias;
		m_daylightDate = daylightDate;
		m_daylightBias = daylightBias;
	}
}
