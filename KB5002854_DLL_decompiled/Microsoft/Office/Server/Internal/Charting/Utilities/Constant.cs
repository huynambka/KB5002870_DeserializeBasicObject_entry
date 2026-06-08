using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.Utilities;

internal static class Constant
{
	internal static class Path
	{
		internal static readonly string WebControlResourcesUrl = WebControlsUrl + "/Resources";

		internal static readonly string CoreCssUrl = LayoutsUrl + "/" + CultureInfo.CurrentCulture.LCID.ToString(CultureInfo.InvariantCulture) + "/styles/core.css";

		internal static string webRelativeUrl => SPUtility.GetServerRelativeUrlFromPrefixedUrl(SPUtility.WebRelativeUrlPrefix);

		internal static string LayoutsUrl => webRelativeUrl + SPUtility.ContextLayoutsFolder;

		internal static string LayoutsChartUrl => LayoutsUrl + "/Chart";

		internal static string WebUIUrl => LayoutsChartUrl + "/WebUI";

		internal static string WebControlsUrl => LayoutsChartUrl + "/WebControls";

		internal static string TempUrl => LayoutsChartUrl + "/Temp";

		internal static string ContextLayoutsFolder => "/" + SPUtility.ContextLayoutsFolder;
	}

	internal static class Configuration
	{
		internal const int MaxPreviewRows = 100;

		internal const int DataParameterCount = 32;

		internal const string UnsupportedSeriesChartTypes = "ThreeLineBreak,Kagi,ThreeLineBreak";
	}
}
