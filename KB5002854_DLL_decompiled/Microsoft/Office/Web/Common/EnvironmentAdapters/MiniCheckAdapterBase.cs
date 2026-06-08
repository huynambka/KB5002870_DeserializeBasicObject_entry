using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Web;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class MiniCheckAdapterBase
{
	protected class MiniCheckKeyCacheEntry
	{
		public MiniCheckKeySet KeySet { get; set; }

		public DateTime LastUpdated { get; set; }

		public MiniCheckKeyCacheEntry()
		{
			KeySet = new MiniCheckKeySet();
			LastUpdated = DateTime.UtcNow;
		}
	}

	public static readonly string MiniCheckDataInfoParamName = "mci";

	public static readonly string MiniCheckTtlParamName = "mcttl";

	public static readonly string MiniCheckSignatureInfoParamName = "mcsi";

	public static readonly string SkipMiniCheckParamName = "wdNoMiniCheck";

	private static object _lock = new object();

	private static MiniCheckAdapterBase _miniCheckAdapter = null;

	protected ConcurrentDictionary<string, MiniCheckKeyCacheEntry> _miniCheckKeyCache;

	public static MiniCheckAdapterBase Instance
	{
		get
		{
			if (_miniCheckAdapter == null)
			{
				lock (_lock)
				{
					if (_miniCheckAdapter == null)
					{
						_miniCheckAdapter = new MiniCheckAdapterBase();
					}
				}
			}
			return _miniCheckAdapter;
		}
	}

	public MiniCheckAdapterBase()
	{
		_miniCheckKeyCache = new ConcurrentDictionary<string, MiniCheckKeyCacheEntry>(StringComparer.OrdinalIgnoreCase);
	}

	protected MiniCheckKeySet GetKeySet(string host)
	{
		if (!_miniCheckKeyCache.TryGetValue(host, out var value))
		{
			Log.TraceTag(5015450u, (LogCategory)828, Log.Level.Info, "Cound not find mini-check key set in cache. [Host:{0}]", host);
			return null;
		}
		int value2 = Config.GetValue("MiniCheckKeyExpiryMinutes", 45);
		if (DateTime.UtcNow.Subtract(value.LastUpdated).TotalMinutes > (double)value2)
		{
			Log.TraceTag(5015451u, (LogCategory)828, Log.Level.Info, "Found mini-check key set in cache but it has expired. [Host:{0}, LastUpdated:{1}, ExpiryMinutes:{2}]", host, value.LastUpdated, value2);
			return null;
		}
		return value.KeySet;
	}

	protected void SaveKeySet(string host, MiniCheckKeySet keySet)
	{
		MiniCheckKeyCacheEntry miniCheckKeyCacheEntry = new MiniCheckKeyCacheEntry();
		miniCheckKeyCacheEntry.KeySet = keySet;
		miniCheckKeyCacheEntry.LastUpdated = DateTime.UtcNow;
		_miniCheckKeyCache[host] = miniCheckKeyCacheEntry;
		Log.TraceTag(5015452u, (LogCategory)828, Log.Level.Verbose, "Mini-check SaveKeySet [Host:{0}, LastUpdated:{1}]", host, miniCheckKeyCacheEntry.LastUpdated);
	}

	public static bool MiniCheckBrsSettingIsEnabled(string host)
	{
		if (!Config.GetClusterSpecificValueWithFallback("MiniCheckIsEnabled", defaultValue: false))
		{
			return false;
		}
		List<string> value = Config.GetValue("MiniCheckEnabledHosts", new List<string>());
		if (value == null || value.Count == 0 || !value.Contains(host))
		{
			Log.TraceTag(5015453u, (LogCategory)828, Log.Level.Info, "Mini-check is disabled for the host {0}", host);
			return false;
		}
		return true;
	}

	public static bool BootAppFromMiniCheckBrsSettingIsEnabled(string host)
	{
		if (!MiniCheckBrsSettingIsEnabled(host))
		{
			return false;
		}
		return Config.GetClusterSpecificValueWithFallback("BootAppFromMiniCheckIsEnabled", defaultValue: false);
	}

	public static MiniCheckKeySet GetMiniCheckKey(BaseDocument baseDoc)
	{
		Log.ShipAssertTag(5015454u, (LogCategory)828, baseDoc != null, "baseDoc should not be null");
		string fileSource = baseDoc.FileSource;
		if (!MiniCheckBrsSettingIsEnabled(fileSource))
		{
			return null;
		}
		Log.TraceTag(5015455u, (LogCategory)828, Log.Level.Verbose, "Try to retrieve Mini-Check keys. [Host:{0}]", fileSource);
		MiniCheckKeySet miniCheckKeySet = null;
		miniCheckKeySet = Instance.GetKeySet(fileSource);
		if (miniCheckKeySet != null)
		{
			Log.TraceTag(5015456u, (LogCategory)828, Log.Level.Info, "Found cached mini-check keys for host {0}. [Keys:{1}]", fileSource, miniCheckKeySet.LogString());
			return miniCheckKeySet;
		}
		miniCheckKeySet = baseDoc.GetMiniCheckKey();
		if (miniCheckKeySet != null)
		{
			Log.TraceTag(5015457u, (LogCategory)828, Log.Level.Verbose, "Get mini-check key from host {0} and save it to cache.", fileSource);
			Instance.SaveKeySet(fileSource, miniCheckKeySet);
		}
		return miniCheckKeySet;
	}

	public static bool NoMiniCheckForSession(NameValueCollection miniCheckParames)
	{
		if (miniCheckParames == null)
		{
			return false;
		}
		return string.Equals(miniCheckParames[SkipMiniCheckParamName], "1");
	}

	public static bool NoMiniCheckForSession(HttpRequest request)
	{
		if (request == null)
		{
			return false;
		}
		return NoMiniCheckForSession(request.QueryString);
	}
}
