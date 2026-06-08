using System;
using System.Security;
using System.Threading;

namespace Microsoft.SharePoint.Administration;

public sealed class SPBackgroundFileSyncThrottlingSettings : SPAutoSerializingObject
{
	[Persisted]
	private int m_perSiteBackgroundTransferLimit;

	[Persisted]
	private int m_globalBackgroundTransferLimit;

	[Persisted]
	private TimeSpan m_windowSize;

	[Persisted]
	private int m_windowCount;

	private SPFarm m_farm;

	private SPResourceTally m_globalTally;

	private SPAgeOutCache<string, SPResourceTally> m_cache;

	public int BackgroundTransferLimit
	{
		get
		{
			return m_perSiteBackgroundTransferLimit;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_perSiteBackgroundTransferLimit = value;
			InvalidateCache();
		}
	}

	public int GlobalBackgroundTransferLimit
	{
		get
		{
			return m_globalBackgroundTransferLimit;
		}
		set
		{
			AssertCurrentUserIsAdministrator();
			m_globalBackgroundTransferLimit = value;
			InvalidateCache();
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

	internal SPResourceTally GlobalTally
	{
		get
		{
			if (m_globalTally == null && WindowCount > 0 && WindowSize > TimeSpan.Zero && GlobalBackgroundTransferLimit > 0)
			{
				SPResourceTallySettings settings = new SPResourceTallySettings(new SPLongTickTimer(WindowSize.Ticks), SPResourceKind.CobaltHostBlobBytesRead, null, GlobalBackgroundTransferLimit * 2, GlobalBackgroundTransferLimit, SPResourceTallyType.BackgroundFileSyncGlobal);
				SPResourceTally value = new SPResourceTally(settings, WindowCount);
				Interlocked.CompareExchange(ref m_globalTally, value, null);
			}
			return m_globalTally;
		}
	}

	internal SPAgeOutCache<string, SPResourceTally> Cache
	{
		get
		{
			if (m_cache == null && WindowCount > 0 && WindowSize > TimeSpan.Zero && BackgroundTransferLimit > 0)
			{
				SPAgeOutCache<string, SPResourceTally> value = new SPAgeOutCache<string, SPResourceTally>(TallyFactory, new SPLongTickTimer(WindowSize.Ticks * WindowCount), StringComparer.OrdinalIgnoreCase);
				Interlocked.CompareExchange(ref m_cache, value, null);
			}
			return m_cache;
		}
	}

	public SPBackgroundFileSyncThrottlingSettings()
	{
	}

	internal SPBackgroundFileSyncThrottlingSettings(SPFarm farm)
		: this()
	{
		m_farm = farm;
	}

	protected override void OnDeserialization()
	{
		m_farm = m_ContainingObject.Farm;
		base.OnDeserialization();
		InvalidateCache();
	}

	internal static SPBackgroundFileSyncThrottlingSettings GetDefault(SPFarm farm)
	{
		SPBackgroundFileSyncThrottlingSettings sPBackgroundFileSyncThrottlingSettings = new SPBackgroundFileSyncThrottlingSettings(farm);
		sPBackgroundFileSyncThrottlingSettings.m_windowSize = TimeSpan.FromSeconds(1.0);
		sPBackgroundFileSyncThrottlingSettings.m_windowCount = 5;
		sPBackgroundFileSyncThrottlingSettings.m_perSiteBackgroundTransferLimit = (int)((double)(10240 * sPBackgroundFileSyncThrottlingSettings.m_windowCount) * sPBackgroundFileSyncThrottlingSettings.m_windowSize.TotalSeconds);
		sPBackgroundFileSyncThrottlingSettings.m_globalBackgroundTransferLimit = (int)((double)(102400 * sPBackgroundFileSyncThrottlingSettings.m_windowCount) * sPBackgroundFileSyncThrottlingSettings.m_windowSize.TotalSeconds);
		return sPBackgroundFileSyncThrottlingSettings;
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
		SPResourceTallySettings settings = new SPResourceTallySettings(new SPLongTickTimer(WindowSize.Ticks), SPResourceKind.CobaltHostBlobBytesRead, null, BackgroundTransferLimit * 2, BackgroundTransferLimit, SPResourceTallyType.BackgroundFileSyncPerSite);
		return new SPResourceTally(settings, WindowCount);
	}

	private void InvalidateCache()
	{
		m_cache = null;
		m_globalTally = null;
	}
}
