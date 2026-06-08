using System;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent;

internal abstract class SPClientSidePrefetchDataGenerator
{
	internal virtual Guid[] GetPreloadedComponentIds()
	{
		return null;
	}

	internal abstract void GetPrefetchedData(HttpResponse response);

	protected static string BuildScriptBlock(string jsCode)
	{
		if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
		{
			return string.Format(CultureInfo.InvariantCulture, "<script " + CSPHelpers.FullScriptNonceAttribute + " type=\"text/javascript\">//<!--\n{0}\n//--></script>\n", new object[1] { jsCode });
		}
		return string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\">//<!--\n{0}\n//--></script>\n", new object[1] { jsCode });
	}

	protected static string GetInlineTimestamp(string timestampVariableName)
	{
		return string.Format(CultureInfo.InvariantCulture, "var _sp{0} = new Date();", new object[1] { timestampVariableName });
	}
}
