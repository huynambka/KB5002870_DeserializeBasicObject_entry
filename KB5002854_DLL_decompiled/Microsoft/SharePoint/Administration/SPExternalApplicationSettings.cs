using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPExternalApplicationSettings : SPAutoSerializingObject
{
	internal const int SaltSize = 16;

	[Persisted]
	private byte[] m_Salt;

	[Persisted]
	private TimeSpan m_TokenTimeout = new TimeSpan(0, 30, 0);

	[Persisted]
	private SPExternalApplicationProvider m_Provider;

	[Persisted]
	private bool m_enabled;

	[Persisted]
	private int m_applicationXMLMaximum = 10000;

	internal byte[] Salt
	{
		get
		{
			return m_Salt;
		}
		set
		{
			m_Salt = value;
		}
	}

	public bool Enabled
	{
		get
		{
			return m_enabled;
		}
		set
		{
			m_enabled = value;
		}
	}

	public TimeSpan TokenTimeout
	{
		get
		{
			return m_TokenTimeout;
		}
		set
		{
			m_TokenTimeout = value;
		}
	}

	public SPExternalApplicationProvider Provider
	{
		get
		{
			return m_Provider;
		}
		set
		{
			m_Provider = value;
		}
	}

	public int ApplicationXMLMaximum
	{
		get
		{
			return m_applicationXMLMaximum;
		}
		set
		{
			if (value <= 0)
			{
				throw new SPException(SPResource.GetString("ApplicationXMLMaximumValueShouldBeGreaterThanZero"));
			}
			m_applicationXMLMaximum = value;
		}
	}
}
