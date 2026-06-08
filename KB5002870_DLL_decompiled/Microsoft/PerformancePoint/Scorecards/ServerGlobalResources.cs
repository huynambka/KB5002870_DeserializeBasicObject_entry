using System;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.PerformancePoint.Scorecards;

public static class ServerGlobalResources
{
	private const string GlobalStringResources_Enabled = "Enabled";

	private static bool _initialized;

	private static bool _isEnabled;

	public static bool IsEnabled
	{
		get
		{
			if (!_initialized)
			{
				_initialized = true;
				try
				{
					string text = GetString("ppsma.Client", "GlobalStringResources_Enabled");
					_isEnabled = text.Equals("Enabled", StringComparison.Ordinal);
				}
				catch
				{
				}
			}
			return _isEnabled;
		}
		set
		{
			_isEnabled = value;
		}
	}

	public static string GetString(string classKey, string resourceKey)
	{
		return SPGetString(classKey, resourceKey, CultureInfo.CurrentUICulture);
	}

	public static string GetStringUICulture(string classKey, string resourceKey, CultureInfo uiCulture)
	{
		return SPGetString(classKey, resourceKey, uiCulture);
	}

	private static string SPGetString(string classKey, string resourceKey, CultureInfo uiCulture)
	{
		if (string.IsNullOrEmpty(classKey))
		{
			throw new ArgumentNullException("classKey");
		}
		if (string.IsNullOrEmpty(resourceKey))
		{
			throw new ArgumentNullException("resourceKey");
		}
		string text = string.Format(CultureInfo.InvariantCulture, "$Resources:{0},{1}", new object[2] { classKey, resourceKey });
		string text2 = null;
		try
		{
			text2 = SPUtility.GetLocalizedString(text, classKey, (uint)uiCulture.LCID);
		}
		finally
		{
			if (text2 == null)
			{
				text2 = text;
			}
		}
		return text2;
	}
}
