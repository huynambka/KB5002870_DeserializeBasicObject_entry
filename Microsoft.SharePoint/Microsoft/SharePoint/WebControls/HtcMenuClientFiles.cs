using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002C9E RID: 11422
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class HtcMenuClientFiles : Control
	{
		// Token: 0x0601BBB4 RID: 113588 RVA: 0x0096E48F File Offset: 0x0096C68F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			HtcMenuClientFiles.OutputAndRegisterScript(this.Page, output, this.Context);
		}

		// Token: 0x0601BBB5 RID: 113589 RVA: 0x0096E4A3 File Offset: 0x0096C6A3
		public static bool FIsScriptRegistered(Page page)
		{
			return page != null && SPPageContentManager.IsClientScriptBlockRegistered(page, "MenuClientFilesKey");
		}

		// Token: 0x0601BBB6 RID: 113590 RVA: 0x0096E4B5 File Offset: 0x0096C6B5
		public static void OutputAndRegisterScript(Page page, HtmlTextWriter output)
		{
			HtcMenuClientFiles.OutputAndRegisterScript(page, output, null);
		}

		// Token: 0x0601BBB7 RID: 113591 RVA: 0x0096E4C0 File Offset: 0x0096C6C0
		public static void OutputAndRegisterScript(Page page, HtmlTextWriter output, HttpContext context)
		{
			if (context == null)
			{
				context = HttpContext.Current;
			}
			if (page != null && output != null && context != null && HtcMenu.FMenuSupportedOnBrowser(context) && !HtcMenuClientFiles.FIsScriptRegistered(page))
			{
				SPPageContentManager.RegisterClientScriptBlock(page, typeof(Page), "MenuClientFilesKey", HtcMenuUtility.WzScriptRegistration(page, context));
			}
		}

		// Token: 0x0601BBB8 RID: 113592 RVA: 0x0096E50C File Offset: 0x0096C70C
		public static void RegisterScript(Page page)
		{
			HtcMenuClientFiles.RegisterScript(page, HttpContext.Current);
		}

		// Token: 0x0601BBB9 RID: 113593 RVA: 0x0096E519 File Offset: 0x0096C719
		public static void RegisterScript(Page page, HttpContext context)
		{
			if (page != null && context != null && HtcMenu.FMenuSupportedOnBrowser(context) && !HtcMenuClientFiles.FIsScriptRegistered(page))
			{
				SPPageContentManager.RegisterClientScriptBlock(page, typeof(Page), "MenuClientFilesKey", HtcMenuUtility.WzScriptRegistration(page, context));
			}
		}

		// Token: 0x0401523F RID: 86591
		public const string kwzMenuClientFilesKey = "MenuClientFilesKey";
	}
}
