using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRemoteEventServiceSettings : SPAutoSerializingObject
{
	[Persisted]
	private TimeSpan m_closeTimeout;

	[Persisted]
	private TimeSpan m_openTimeout;

	[Persisted]
	private TimeSpan m_receiveTimeout;

	[Persisted]
	private TimeSpan m_sendTimeout;

	public TimeSpan CloseTimeout
	{
		get
		{
			return m_closeTimeout;
		}
		set
		{
			m_closeTimeout = value;
		}
	}

	public TimeSpan OpenTimeout
	{
		get
		{
			return m_openTimeout;
		}
		set
		{
			m_openTimeout = value;
		}
	}

	public TimeSpan ReceiveTimeout
	{
		get
		{
			return m_receiveTimeout;
		}
		set
		{
			m_receiveTimeout = value;
		}
	}

	public TimeSpan SendTimeout
	{
		get
		{
			return m_sendTimeout;
		}
		set
		{
			m_sendTimeout = value;
		}
	}

	public SPRemoteEventServiceSettings()
	{
		CloseTimeout = new TimeSpan(0, 0, 30);
		OpenTimeout = new TimeSpan(0, 0, 30);
		ReceiveTimeout = new TimeSpan(0, 0, 30);
		SendTimeout = new TimeSpan(0, 0, 30);
	}
}
