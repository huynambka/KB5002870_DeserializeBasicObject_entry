using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal static class FeatureLinkHelper
{
	internal static HyperLink ActionToHyperLink(SPCustomActionElement action)
	{
		HyperLink hyperLink = new HyperLink();
		string serverRelativeUrlAction = action.ServerRelativeUrlAction;
		hyperLink.NavigateUrl = SPHttpUtility.UrlPathEncode(serverRelativeUrlAction, allowHashParameter: false);
		hyperLink.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(action.Title);
		hyperLink.ID = SPHttpUtility.HtmlEncode(action.Id);
		string description = action.Description;
		if (!string.IsNullOrEmpty(description))
		{
			hyperLink.Attributes["title"] = SPHttpUtility.NoEncode(description);
		}
		return hyperLink;
	}
}
