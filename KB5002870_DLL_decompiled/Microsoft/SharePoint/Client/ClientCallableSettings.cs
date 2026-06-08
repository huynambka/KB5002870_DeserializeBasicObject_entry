namespace Microsoft.SharePoint.Client;

public class ClientCallableSettings
{
	private int m_maxObjectPaths;

	private bool m_enableStackTrace;

	private int m_requestXmlMaxDepth;

	private bool m_enableXsdValidation;

	public int MaxObjectPaths
	{
		get
		{
			return m_maxObjectPaths;
		}
		set
		{
			m_maxObjectPaths = value;
		}
	}

	public bool EnableStackTrace
	{
		get
		{
			return m_enableStackTrace;
		}
		set
		{
			m_enableStackTrace = value;
		}
	}

	public int RequestXmlMaxDepth
	{
		get
		{
			return m_requestXmlMaxDepth;
		}
		set
		{
			m_requestXmlMaxDepth = value;
		}
	}

	public bool EnableXsdValidation
	{
		get
		{
			return m_enableXsdValidation;
		}
		set
		{
			m_enableXsdValidation = value;
		}
	}
}
