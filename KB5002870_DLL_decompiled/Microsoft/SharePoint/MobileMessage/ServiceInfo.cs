namespace Microsoft.SharePoint.MobileMessage;

internal class ServiceInfo
{
	private string m_RawCookies = string.Empty;

	private string m_RedirectedUrl = string.Empty;

	public string RawCookies
	{
		get
		{
			return m_RawCookies;
		}
		set
		{
			m_RawCookies = value;
		}
	}

	public string RedirectedUrl
	{
		get
		{
			return m_RedirectedUrl;
		}
		set
		{
			m_RedirectedUrl = value;
		}
	}

	public ServiceInfo()
	{
	}

	public ServiceInfo(string rawCookies, string redirectedUrl)
	{
		m_RawCookies = rawCookies;
		m_RedirectedUrl = redirectedUrl;
	}
}
