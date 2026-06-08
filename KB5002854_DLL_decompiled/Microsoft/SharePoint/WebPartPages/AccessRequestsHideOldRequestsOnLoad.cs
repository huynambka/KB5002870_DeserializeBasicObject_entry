using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

public class AccessRequestsHideOldRequestsOnLoad : WebPart
{
	protected override void Render(HtmlTextWriter writer)
	{
		string text = AccessRequestsHideOldRequestsLink.GenerateAllSharingRequestsTdIds(base.WebPartManager.WebParts);
		string script = "EnsureScriptParams('accessrequestscontrol.js', 'HideOldRequests' , '" + text + "');";
		SPPageContentManager.RegisterStartupScript(Page, typeof(AccessRequestsHideOldRequestsOnLoad), "HideOldRqOnStrtUp", script);
	}
}
