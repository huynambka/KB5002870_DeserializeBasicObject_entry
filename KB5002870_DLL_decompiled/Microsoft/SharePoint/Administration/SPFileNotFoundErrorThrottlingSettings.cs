using System;
using System.Security;
using System.Threading;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration;

public sealed class SPFileNotFoundErrorThrottlingSettings : SPAutoSerializingObject
{
	[Persisted]
	private TimeSpan m_windowSize;

	[Persisted]
	private int m_windowCount;

	[Persisted]
	private int m_fileNotFoundErrorlimit;

	[Persisted]
	private string m_throttledClientID;

	[Persisted]
	private string m_throttledBuildNumber;

	[Persisted]
	private bool m_throttlingEnabled;

	[Persisted]
	private int m_errorCode;

	private SPFarm m_farm;

	private SPAgeOutCache<string, SPResourceTally> m_cache;

	internal SPAgeOutCache<string, SPResourceTally> Cache
	{
		get
		{
			if (m_cache == null && WindowCount > 0 && WindowSize > TimeSpan.Zero && FileNotFoundErrorLimit > 0)
			{
				SPAgeOutCache<string, SPResourceTally> value = new SPAgeOutCache<string, SPResourceTally>(TallyFactory, new SPLongTickTimer(WindowSize.Ticks * WindowCount), StringComparer.OrdinalIgnoreCase);
				Interlocked.CompareExchange(ref m_cache, value, null);
			}
			return m_cache;
		}
	}

	public TimeSpan WindowSize
	{
		get
		{
			return m_windowSize;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_windowSize = value;
			InvalidateCache();
		}
	}

	public int WindowCount
	{
		get
		{
			return m_windowCount;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_windowCount = value;
			InvalidateCache();
		}
	}

	public int FileNotFoundErrorLimit
	{
		get
		{
			return m_fileNotFoundErrorlimit;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_fileNotFoundErrorlimit = value;
			InvalidateCache();
		}
	}

	public string ThrottledClientID
	{
		get
		{
			return m_throttledClientID;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_throttledClientID = value;
			InvalidateCache();
		}
	}

	public string ThrottledBuildNumber
	{
		get
		{
			return m_throttledBuildNumber;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_throttledBuildNumber = value;
			InvalidateCache();
		}
	}

	public bool ThrottlingEnabled
	{
		get
		{
			return m_throttlingEnabled;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_throttlingEnabled = value;
			InvalidateCache();
		}
	}

	public int ErrorCode
	{
		get
		{
			return m_errorCode;
		}
		set
		{
			m_errorCode = value;
		}
	}

	public SPFileNotFoundErrorThrottlingSettings()
	{
	}

	internal SPFileNotFoundErrorThrottlingSettings(SPFarm farm)
		: this()
	{
		m_farm = farm;
	}

	private void AssertCurrentUserIsAdministrator()
	{
		if (!m_farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
	}

	private SPResourceTally TallyFactory(string key)
	{
		SPResourceTallySettings settings = new SPResourceTallySettings(new SPLongTickTimer(WindowSize.Ticks), SPResourceKind.CobaltFileNotFoundError, null, FileNotFoundErrorLimit * 2, FileNotFoundErrorLimit, SPResourceTallyType.FileNotFound);
		return new SPResourceTally(settings, WindowCount);
	}

	private void InvalidateCache()
	{
		m_cache = null;
	}

	protected override void OnDeserialization()
	{
		m_farm = m_ContainingObject.Farm;
		base.OnDeserialization();
		InvalidateCache();
	}

	internal static SPFileNotFoundErrorThrottlingSettings GetDefault(SPFarm farm)
	{
		SPFileNotFoundErrorThrottlingSettings sPFileNotFoundErrorThrottlingSettings = new SPFileNotFoundErrorThrottlingSettings(farm);
		sPFileNotFoundErrorThrottlingSettings.m_windowSize = TimeSpan.FromSeconds(5.0);
		sPFileNotFoundErrorThrottlingSettings.m_windowCount = 6;
		sPFileNotFoundErrorThrottlingSettings.m_fileNotFoundErrorlimit = 2;
		sPFileNotFoundErrorThrottlingSettings.m_throttledClientID = "msosync";
		sPFileNotFoundErrorThrottlingSettings.m_throttledBuildNumber = "15.0.4551.1011";
		sPFileNotFoundErrorThrottlingSettings.m_throttlingEnabled = false;
		sPFileNotFoundErrorThrottlingSettings.m_errorCode = (int)SPWin32ErrorHelper.HresultFromWin32(87u);
		return sPFileNotFoundErrorThrottlingSettings;
	}
}
