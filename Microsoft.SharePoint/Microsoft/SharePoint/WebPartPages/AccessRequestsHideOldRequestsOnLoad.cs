using System;
using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002CFF RID: 11519
	public class AccessRequestsHideOldRequestsOnLoad : WebPart
	{
		// Token: 0x0601BDED RID: 114157 RVA: 0x00977D44 File Offset: 0x00975F44
		protected override void Render(HtmlTextWriter writer)
		{
			string text = AccessRequestsHideOldRequestsLink.GenerateAllSharingRequestsTdIds(base.WebPartManager.WebParts);
			string text2 = "EnsureScriptParams('accessrequestscontrol.js', 'HideOldRequests' , '" + text + "');";
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(AccessRequestsHideOldRequestsOnLoad), "HideOldRqOnStrtUp", text2);
		}
	}
}
