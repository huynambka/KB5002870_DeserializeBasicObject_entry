using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200228E RID: 8846
	internal static class FeatureLinkHelper
	{
		// Token: 0x06015B8F RID: 88975 RVA: 0x008528A4 File Offset: 0x00850AA4
		internal static HyperLink ActionToHyperLink(SPCustomActionElement action)
		{
			HyperLink hyperLink = new HyperLink();
			string serverRelativeUrlAction = action.ServerRelativeUrlAction;
			hyperLink.NavigateUrl = SPHttpUtility.UrlPathEncode(serverRelativeUrlAction, false);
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
}
