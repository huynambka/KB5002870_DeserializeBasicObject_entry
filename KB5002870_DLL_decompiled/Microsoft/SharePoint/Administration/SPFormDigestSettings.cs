using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("CBABD173-17C9-4a8f-9EC0-7A2A313ED8ED")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFormDigestSettings : SPAutoSerializingObject
{
	[Persisted]
	private bool m_Enabled;

	[Persisted]
	private bool m_Expires;

	[Persisted]
	private int m_Timeout;

	public bool Enabled
	{
		get
		{
			return m_Enabled;
		}
		set
		{
			if (null == m_ContainingObject || !m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (value)
			{
				m_ContainingObject.m_SkipCanaryValidation = true;
			}
			m_Enabled = value;
		}
	}

	public bool Expires
	{
		get
		{
			return m_Expires;
		}
		set
		{
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_Expires = value;
		}
	}

	public TimeSpan Timeout
	{
		get
		{
			return new TimeSpan(0, m_Timeout, 0);
		}
		set
		{
			if (!m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_Timeout = Convert.ToInt32(value.TotalMinutes);
		}
	}

	public SPFormDigestSettings()
	{
		m_Enabled = true;
		m_Expires = true;
		m_Timeout = 30;
	}
}
