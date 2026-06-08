using System;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002219 RID: 8729
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class BpScript : SPControl
	{
		// Token: 0x060156DE RID: 87774 RVA: 0x0083DB90 File Offset: 0x0083BD90
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			SPWebPartManager spwebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(this.Page);
			if (spwebPartManager != null)
			{
				spwebPartManager.IsBasicPage = true;
			}
		}

		// Token: 0x060156DF RID: 87775 RVA: 0x0083DBC0 File Offset: 0x0083BDC0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("BpScript Control Render"))
			{
				try
				{
					if (SPUtilityInternal.IsUserAuthenticated)
					{
						SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
						SPWebPartManager spwebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(this.Page);
						if (spwebPartManager.WebParts != null && spwebPartManager.WebParts.Count > 0 && spwebPartManager.GetPermissions(spwebPartManager.WebParts[0]) != Permissions.None)
						{
							string text = Thread.CurrentThread.CurrentUICulture.LCID.ToString();
							string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(contextWeb.ServerRelativeUrl);
							string text3 = (SPWebPartManager.IsIE50UpRender(this.Context) ? SPWebPartManager.GetClientName(spwebPartManager.WebParts[0]) : "null");
							output.Write(string.Concat(new string[]
							{
								"<a style=\"cursor:hand;width:100%;padding:2 2 2 2;\" tabindex=\"0\" accesskey=\"E\" id=\"EditContent\" title=\"",
								SPHttpUtility.HtmlEncode(SPResource.GetString("EditContentTooltip", new object[0])),
								"\" href=\"#\" onclick=\"javascript:BasicPageEditContentEventHandler('",
								text2,
								"','",
								text,
								"','",
								SPHttpUtility.EcmaScriptStringLiteralEncode(WSSProps.GetStorageKeyAsString(spwebPartManager.WebParts[0], spwebPartManager.AttachedProperties)),
								"',",
								text3,
								");\">",
								SPHttpUtility.HtmlEncode(SPResource.GetString("EditContentLiteral", new object[0])),
								"</a>"
							}));
							SPPageContentManager.RegisterStartupScript(this.Page, typeof(BpScript), "BPScript", string.Concat(new string[]
							{
								"BasicPageOnLoadeventHandler('",
								text2,
								"','",
								text,
								"','",
								SPHttpUtility.EcmaScriptStringLiteralEncode(WSSProps.GetStorageKeyAsString(spwebPartManager.WebParts[0], spwebPartManager.AttachedProperties)),
								"',",
								text3,
								");"
							}));
						}
					}
				}
				catch (Exception)
				{
				}
			}
		}
	}
}
