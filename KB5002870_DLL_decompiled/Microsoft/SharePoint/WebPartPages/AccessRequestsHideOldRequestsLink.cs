using System.Globalization;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

public class AccessRequestsHideOldRequestsLink : WebPart
{
	protected override void CreateChildControls()
	{
		string text = GenerateAllSharingRequestsTdIds(base.WebPartManager.WebParts);
		FoldHyperLink foldHyperLink = (FoldHyperLink)Page.LoadControl("/" + SPUtility.ContextControlTemplatesFolder + "/FoldHyperLink.ascx");
		foldHyperLink.LinkTitleWhenFoldOpened = SPResource.GetString(CultureInfo.CurrentUICulture, "AccReqHideAllSharingRequests");
		foldHyperLink.LinkTitleWhenFoldClosed = SPResource.GetString(CultureInfo.CurrentUICulture, "AccReqShowAllSharingRequests");
		foldHyperLink.CustomClientClick = "HideOldRequests('" + text + "');";
		foldHyperLink.CssClass = "ms-accReqHideOldReq";
		Controls.Add(foldHyperLink);
		base.CreateChildControls();
	}

	internal static string GenerateAllSharingRequestsTdIds(WebPartCollection webParts)
	{
		int num = 1;
		string result = string.Empty;
		foreach (object webPart in webParts)
		{
			if (!(webPart is XsltListViewWebPart { View: var view } xsltListViewWebPart))
			{
				continue;
			}
			if (view != null)
			{
				int result2 = -1;
				if (view != null && int.TryParse(view.BaseViewID, out result2) && result2 == 3)
				{
					result = SPHttpUtility.EcmaScriptStringLiteralEncode(xsltListViewWebPart.WebPartZoneCellID);
				}
			}
			num++;
		}
		return result;
	}
}
