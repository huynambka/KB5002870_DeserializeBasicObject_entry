namespace Microsoft.Office.Access.Services.WebService;

public sealed class OpenWorkbookInParameters
{
	private string m_url;

	private string m_canary;

	private string m_subscriberId;

	private OpenWorkbookFlags m_flags;

	private CultureCommandParameter m_cultureCommandParameter;

	public string Url
	{
		get
		{
			return m_url;
		}
		set
		{
			m_url = value;
		}
	}

	public string Canary
	{
		get
		{
			return m_canary;
		}
		set
		{
			m_canary = value;
		}
	}

	public string SubscriberId
	{
		get
		{
			return m_subscriberId;
		}
		set
		{
			m_subscriberId = value;
		}
	}

	public OpenWorkbookFlags Flags
	{
		get
		{
			return m_flags;
		}
		set
		{
			m_flags = value;
		}
	}

	public CultureCommandParameter CultureCommandParameter
	{
		get
		{
			return m_cultureCommandParameter;
		}
		set
		{
			m_cultureCommandParameter = value;
		}
	}
}
