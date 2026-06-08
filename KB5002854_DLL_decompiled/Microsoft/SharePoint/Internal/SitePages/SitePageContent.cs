using System.Collections.Generic;

namespace Microsoft.SharePoint.Internal.SitePages;

internal sealed class SitePageContent
{
	public string CanvasContent1 { get; set; }

	public string LayoutWebpartsContent { get; set; }

	public Dictionary<string, string> AlternativeUrlMap { get; set; }
}
