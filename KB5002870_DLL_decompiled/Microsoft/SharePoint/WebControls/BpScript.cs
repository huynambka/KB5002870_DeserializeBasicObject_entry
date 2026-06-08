using System;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class BpScript : SPControl
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		SPWebPartManager sPWebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(Page);
		if (sPWebPartManager != null)
		{
			sPWebPartManager.IsBasicPage = true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (SPControl.NewSPMonitoredScope("BpScript Control Render"))
		{
			try
			{
				if (SPUtilityInternal.IsUserAuthenticated)
				{
					SPWeb contextWeb = SPControl.GetContextWeb(Context);
					SPWebPartManager sPWebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(Page);
					if (sPWebPartManager.WebParts != null && sPWebPartManager.WebParts.Count > 0 && sPWebPartManager.GetPermissions(sPWebPartManager.WebParts[0]) != Permissions.None)
					{
						string text = Thread.CurrentThread.CurrentUICulture.LCID.ToString();
						string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(contextWeb.ServerRelativeUrl);
						string text3 = (SPWebPartManager.IsIE50UpRender(Context) ? SPWebPartManager.GetClientName(sPWebPartManager.WebParts[0]) : "null");
						output.Write("<a style=\"cursor:hand;width:100%;padding:2 2 2 2;\" tabindex=\"0\" accesskey=\"E\" id=\"EditContent\" title=\"" + SPHttpUtility.HtmlEncode(SPResource.GetString("EditContentTooltip")) + "\" href=\"#\" onclick=\"javascript:BasicPageEditContentEventHandler('" + text2 + "','" + text + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(WSSProps.GetStorageKeyAsString(sPWebPartManager.WebParts[0], sPWebPartManager.AttachedProperties)) + "'," + text3 + ");\">" + SPHttpUtility.HtmlEncode(SPResource.GetString("EditContentLiteral")) + "</a>");
						SPPageContentManager.RegisterStartupScript(Page, typeof(BpScript), "BPScript", "BasicPageOnLoadeventHandler('" + text2 + "','" + text + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(WSSProps.GetStorageKeyAsString(sPWebPartManager.WebParts[0], sPWebPartManager.AttachedProperties)) + "'," + text3 + ");");
					}
				}
			}
			catch (Exception)
			{
			}
		}
	}
}
