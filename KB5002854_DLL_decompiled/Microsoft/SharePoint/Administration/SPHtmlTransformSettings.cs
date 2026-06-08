using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPHtmlTransformSettings : SPAutoSerializingObject
{
	[Persisted]
	private bool m_Enabled;

	[Persisted]
	private string m_ServerLocation = string.Empty;

	[Persisted]
	private int m_MaximumCacheSize;

	[Persisted]
	private int m_MaximumFileSize;

	[Persisted]
	private int m_Timeout = 300;

	public bool Enabled
	{
		get
		{
			return m_Enabled;
		}
		set
		{
			m_Enabled = value;
		}
	}

	public string ServerLocation
	{
		get
		{
			return m_ServerLocation;
		}
		set
		{
			m_ServerLocation = value;
		}
	}

	public int MaximumCacheSize
	{
		get
		{
			return m_MaximumCacheSize;
		}
		set
		{
			m_MaximumCacheSize = value;
		}
	}

	public int MaximumFileSize
	{
		get
		{
			return m_MaximumFileSize;
		}
		set
		{
			m_MaximumFileSize = value;
		}
	}

	public TimeSpan Timeout
	{
		get
		{
			return new TimeSpan(0, 0, m_Timeout);
		}
		set
		{
			m_Timeout = (int)value.TotalSeconds;
		}
	}
}
