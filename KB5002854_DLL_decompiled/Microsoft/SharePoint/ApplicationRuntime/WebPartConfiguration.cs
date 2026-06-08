using System.Collections;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class WebPartConfiguration
{
	private SafeControls _safeControls;

	private TypeCache _typeCache;

	private SafeModeSettings _safeModeSettings;

	private static object _syncRoot;

	private static Hashtable _virtualServerWPInfo;

	internal SafeControls SafeControls
	{
		get
		{
			return _safeControls;
		}
		set
		{
			_safeControls = value;
		}
	}

	internal TypeCache TypeCache
	{
		get
		{
			return _typeCache;
		}
		set
		{
			_typeCache = value;
		}
	}

	internal SafeModeSettings SafeModeSettings
	{
		get
		{
			return _safeModeSettings;
		}
		set
		{
			_safeModeSettings = value;
		}
	}

	private static object SyncRoot
	{
		get
		{
			if (_syncRoot == null)
			{
				Interlocked.CompareExchange(ref _syncRoot, new object(), null);
			}
			return _syncRoot;
		}
	}

	internal static WebPartConfiguration GetWPInfo(SPWebApplication app, SPUrlZone zone)
	{
		WebPartConfiguration webPartConfiguration = null;
		if (null != app)
		{
			string text = app.Id.ToString() + zone;
			text = text.ToUpperInvariant();
			webPartConfiguration = GetWPInfo(text);
			if (webPartConfiguration == null)
			{
				lock (SyncRoot)
				{
					webPartConfiguration = GetWPInfo(text);
					if (webPartConfiguration == null)
					{
						webPartConfiguration = new WebPartConfiguration();
						webPartConfiguration.SafeControls = new SafeControls(app, zone);
						webPartConfiguration.TypeCache = new TypeCache(webPartConfiguration.SafeControls);
						if (_virtualServerWPInfo == null)
						{
							_virtualServerWPInfo = new Hashtable();
						}
						_virtualServerWPInfo[text] = webPartConfiguration;
					}
				}
			}
		}
		return webPartConfiguration;
	}

	private static WebPartConfiguration GetWPInfo(string virtualServerKey)
	{
		if (_virtualServerWPInfo != null && _virtualServerWPInfo.Contains(virtualServerKey))
		{
			return _virtualServerWPInfo[virtualServerKey] as WebPartConfiguration;
		}
		return null;
	}
}
