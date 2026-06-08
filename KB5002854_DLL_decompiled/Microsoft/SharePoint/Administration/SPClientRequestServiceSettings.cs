using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPClientRequestServiceSettings : SPAutoSerializingObject
{
	[Persisted]
	private int m_MaxReceivedMessageSize;

	[Persisted]
	private int m_MaxParseMessageSize;

	[Persisted]
	private int m_ExecutionTimeVerboseLoggingThreshold;

	[Persisted]
	private int m_SqlQueryVerboseLoggingThreshold;

	public int MaxReceivedMessageSize
	{
		get
		{
			return m_MaxReceivedMessageSize;
		}
		set
		{
			m_MaxReceivedMessageSize = value;
		}
	}

	public int MaxParseMessageSize
	{
		get
		{
			return m_MaxParseMessageSize;
		}
		set
		{
			m_MaxParseMessageSize = value;
		}
	}

	public int ExecutionTimeVerboseLoggingThreshold
	{
		get
		{
			return m_ExecutionTimeVerboseLoggingThreshold;
		}
		set
		{
			m_ExecutionTimeVerboseLoggingThreshold = value;
		}
	}

	public int SqlQueryVerboseLoggingThreshold
	{
		get
		{
			return m_SqlQueryVerboseLoggingThreshold;
		}
		set
		{
			m_SqlQueryVerboseLoggingThreshold = value;
		}
	}
}
