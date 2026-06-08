namespace Microsoft.SharePoint.Utilities;

internal class HttpStreamByteRange
{
	private long m_min;

	private long m_max;

	public long Min
	{
		get
		{
			return m_min;
		}
		set
		{
			m_min = value;
		}
	}

	public long Max
	{
		get
		{
			return m_max;
		}
		set
		{
			m_max = value;
		}
	}

	public HttpStreamByteRange()
	{
		m_min = long.MaxValue;
		m_max = long.MaxValue;
	}

	public long Length()
	{
		return m_max - m_min + 1;
	}

	public bool ApplyStreamLength(long contentLength)
	{
		if (contentLength <= 0)
		{
			return false;
		}
		if (m_min == long.MaxValue)
		{
			if (contentLength < m_max)
			{
				return false;
			}
			m_min = contentLength + -m_max;
			m_max = contentLength - 1;
		}
		else if (m_max == long.MaxValue || m_max > contentLength - 1)
		{
			m_max = contentLength - 1;
		}
		if (m_max < m_min)
		{
			return false;
		}
		return true;
	}
}
