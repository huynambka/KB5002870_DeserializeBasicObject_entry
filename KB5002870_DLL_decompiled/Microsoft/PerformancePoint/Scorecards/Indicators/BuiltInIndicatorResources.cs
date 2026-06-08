using System;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Resources;

namespace Microsoft.PerformancePoint.Scorecards.Indicators;

internal static class BuiltInIndicatorResources
{
	private static ResourceManager _stringResources;

	private static ResourceManager _imageResources;

	private static string RMGetString(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (_stringResources == null)
		{
			_stringResources = new ResourceManager("Microsoft.PerformancePoint.Scorecards.Indicators.ppsma.BuiltInIndicator", Assembly.GetExecutingAssembly());
		}
		string text = _stringResources.GetString(name, CultureInfo.CurrentUICulture);
		if (text == null)
		{
			throw new ArgumentNullException("name");
		}
		return text;
	}

	public static string GetString(string name)
	{
		if (ServerGlobalResources.IsEnabled)
		{
			return ServerGlobalResources.GetString("ppsma.BuiltInIndicator", name);
		}
		return RMGetString(name);
	}

	public static Bitmap GetBitmap(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (_imageResources == null)
		{
			_imageResources = new ResourceManager("Microsoft.PerformancePoint.Scorecards.Indicators.ppsma.BuiltInIndicator.Images", Assembly.GetExecutingAssembly());
		}
		object obj = _imageResources.GetObject(name, CultureInfo.CurrentUICulture);
		if (obj == null)
		{
			throw new ArgumentNullException("name");
		}
		return (Bitmap)obj;
	}
}
