namespace Microsoft.SharePoint.Client;

public class ClientRequestServiceSettings
{
	private int m_maxReceivedMessageSize;

	public int MaxReceivedMessageSize
	{
		get
		{
			return m_maxReceivedMessageSize;
		}
		set
		{
			m_maxReceivedMessageSize = value;
		}
	}

	public int MaxParseMessageSize { get; set; }

	internal bool ApiMetadataEnabled { get; set; }

	internal int MaxParseMessageSizeOrDefault
	{
		get
		{
			if (MaxParseMessageSize <= 0)
			{
				return 2097152;
			}
			return MaxParseMessageSize;
		}
	}

	internal int MaxReceivedMessageSizeOrDefault
	{
		get
		{
			if (MaxReceivedMessageSize <= 0)
			{
				return 52428800;
			}
			return MaxReceivedMessageSize;
		}
	}
}
