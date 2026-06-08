using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("DCB63590-5B13-49FF-9187-AE515D1F4EBB")]
public sealed class SPHttpStrictTransportSecuritySettings : SPAutoSerializingObject
{
	private const int DefaultMaxAge = 31536000;

	[Persisted]
	private bool m_Enabled;

	[Persisted]
	private int m_MaxAge = 31536000;

	public bool IsEnabled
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
			m_Enabled = value;
		}
	}

	public int MaxAge
	{
		get
		{
			return m_MaxAge;
		}
		set
		{
			if (null == m_ContainingObject || !m_ContainingObject.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("MaxAge", SPResource.GetString("NeedZeroOrGreater", value));
			}
			m_MaxAge = value;
		}
	}

	public SPHttpStrictTransportSecuritySettings()
	{
	}

	internal SPHttpStrictTransportSecuritySettings(SPPersistedObject containingObject)
	{
		m_ContainingObject = containingObject;
		InitializeSettingsFromFarm(m_ContainingObject.Farm);
	}

	private void InitializeSettingsFromFarm(SPFarm farm)
	{
		if (farm == null)
		{
			throw new ArgumentNullException("farm");
		}
		IsEnabled = farm.InitializationSettings.GetValueOrDefault("HttpStrictTransportSecurityEnabled", defaultValue: false);
		MaxAge = farm.InitializationSettings.GetValueOrDefault("HttpStrictTransportSecurityMaxAge", 31536000);
	}
}
