using System;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Resources;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public static class ServerCommonResources
{
	private static ResourceManager _imageResources;

	public static string GetString(string name)
	{
		return ServerGlobalResources.GetString("ppsma.ServerCommon", name);
	}

	public static Image GetImage(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (_imageResources == null)
		{
			_imageResources = new ResourceManager("Microsoft.PerformancePoint.Scorecards.ServerCommon.ppsma.ServerCommon.Images", Assembly.GetExecutingAssembly());
		}
		object obj = _imageResources.GetObject(name, CultureInfo.CurrentUICulture);
		if (obj == null)
		{
			throw new ArgumentNullException("name");
		}
		return (Image)obj;
	}
}
