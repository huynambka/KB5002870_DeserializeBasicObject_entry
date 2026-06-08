using System;
using System.Web;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

internal class DesignerCompatibility
{
	public static bool PlatformSupportsDesigner(HttpRequest httpRequest)
	{
		if (!httpRequest.Browser.Win32)
		{
			return false;
		}
		if (string.Equals(httpRequest.Headers["UA-CPU"], "ARM", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return true;
	}
}
