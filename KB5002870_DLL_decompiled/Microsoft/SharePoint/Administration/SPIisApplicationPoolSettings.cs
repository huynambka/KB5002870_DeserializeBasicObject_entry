using System;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPIisApplicationPoolSettings
{
	private enum MarshalIndex
	{
		AutoStart,
		IdleTimeout,
		PeriodicRestartTime,
		GrantCreateProcessPrivileges,
		UpdateOnly,
		Length
	}

	private bool m_AutoStart = true;

	private TimeSpan m_IdleTimeout;

	private TimeSpan m_PeriodicRestartTime;

	private TimeSpan? m_PeriodicRestartSchedule = null;

	private bool m_GrantCreateProcessPrivileges;

	private bool m_UpdateOnly;

	private string m_ManagedRuntimeVersion = "v4.0";

	public string ManagedRuntimeVersion => m_ManagedRuntimeVersion;

	public bool AutoStart
	{
		get
		{
			return m_AutoStart;
		}
		set
		{
			m_AutoStart = value;
		}
	}

	public TimeSpan IdleTimeout
	{
		get
		{
			return m_IdleTimeout;
		}
		set
		{
			m_PeriodicRestartTime = value;
		}
	}

	public TimeSpan PeriodicRestartTime
	{
		get
		{
			return m_PeriodicRestartTime;
		}
		set
		{
			m_PeriodicRestartTime = value;
		}
	}

	public TimeSpan? PeriodicRestartSchedule
	{
		get
		{
			return m_PeriodicRestartSchedule;
		}
		set
		{
			m_PeriodicRestartSchedule = value;
		}
	}

	public bool GrantCreateProcessPrivileges
	{
		get
		{
			return m_GrantCreateProcessPrivileges;
		}
		set
		{
			m_GrantCreateProcessPrivileges = value;
		}
	}

	internal bool UpdateOnly
	{
		get
		{
			return m_UpdateOnly;
		}
		set
		{
			m_UpdateOnly = value;
		}
	}

	public SPIisApplicationPoolSettings()
	{
	}

	internal SPIisApplicationPoolSettings(object marshaledForAdminService)
	{
		if (marshaledForAdminService == null)
		{
			throw new ArgumentNullException("marshaledForAdminService");
		}
		object[] array = (object[])marshaledForAdminService;
		if (array == null || array.Length != 5)
		{
			throw new ArgumentOutOfRangeException("marshaledForAdminService");
		}
		m_AutoStart = (bool)array[0];
		m_IdleTimeout = TimeSpan.FromSeconds((double)array[1]);
		m_PeriodicRestartTime = TimeSpan.FromSeconds((double)array[2]);
		m_GrantCreateProcessPrivileges = (bool)array[3];
		m_UpdateOnly = (bool)array[4];
	}

	internal static object MarshalForAdminService(SPIisApplicationPoolSettings toMarshal)
	{
		if (toMarshal == null)
		{
			return null;
		}
		return new object[5]
		{
			toMarshal.m_AutoStart,
			toMarshal.m_IdleTimeout.TotalSeconds,
			toMarshal.m_PeriodicRestartTime.TotalSeconds,
			toMarshal.m_GrantCreateProcessPrivileges,
			toMarshal.UpdateOnly
		};
	}
}
