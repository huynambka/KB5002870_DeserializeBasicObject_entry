using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class DesignTimeHtmlProviderHelper
{
	public static bool IsRenderingDesignTime => SPUtility.IsDesignTimeRender();

	public static string HtmlToHideControl => "&nbsp;";
}
