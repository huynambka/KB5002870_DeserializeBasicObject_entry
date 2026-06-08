using System;
using System.Globalization;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002CFE RID: 11518
	public class AccessRequestsHideOldRequestsLink : WebPart
	{
		// Token: 0x0601BDEA RID: 114154 RVA: 0x00977BF4 File Offset: 0x00975DF4
		protected override void CreateChildControls()
		{
			string text = AccessRequestsHideOldRequestsLink.GenerateAllSharingRequestsTdIds(base.WebPartManager.WebParts);
			FoldHyperLink foldHyperLink = (FoldHyperLink)this.Page.LoadControl("/" + SPUtility.ContextControlTemplatesFolder + "/FoldHyperLink.ascx");
			foldHyperLink.LinkTitleWhenFoldOpened = SPResource.GetString(CultureInfo.CurrentUICulture, "AccReqHideAllSharingRequests", new object[0]);
			foldHyperLink.LinkTitleWhenFoldClosed = SPResource.GetString(CultureInfo.CurrentUICulture, "AccReqShowAllSharingRequests", new object[0]);
			foldHyperLink.CustomClientClick = "HideOldRequests('" + text + "');";
			foldHyperLink.CssClass = "ms-accReqHideOldReq";
			this.Controls.Add(foldHyperLink);
			base.CreateChildControls();
		}

		// Token: 0x0601BDEB RID: 114155 RVA: 0x00977CA0 File Offset: 0x00975EA0
		internal static string GenerateAllSharingRequestsTdIds(WebPartCollection webParts)
		{
			int num = 1;
			string text = string.Empty;
			foreach (object obj in webParts)
			{
				XsltListViewWebPart xsltListViewWebPart = obj as XsltListViewWebPart;
				if (xsltListViewWebPart != null)
				{
					SPView view = xsltListViewWebPart.View;
					if (view != null)
					{
						int num2 = -1;
						if (view != null && int.TryParse(view.BaseViewID, out num2) && num2 == 3)
						{
							text = SPHttpUtility.EcmaScriptStringLiteralEncode(xsltListViewWebPart.WebPartZoneCellID);
						}
					}
					num++;
				}
			}
			return text;
		}
	}
}
