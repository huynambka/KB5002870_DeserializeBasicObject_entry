using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class HtcMenuClientFiles : Control
{
	public const string kwzMenuClientFilesKey = "MenuClientFilesKey";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		OutputAndRegisterScript(Page, output, Context);
	}

	public static bool FIsScriptRegistered(Page page)
	{
		if (page != null)
		{
			return SPPageContentManager.IsClientScriptBlockRegistered(page, "MenuClientFilesKey");
		}
		return false;
	}

	public static void OutputAndRegisterScript(Page page, HtmlTextWriter output)
	{
		OutputAndRegisterScript(page, output, null);
	}

	public static void OutputAndRegisterScript(Page page, HtmlTextWriter output, HttpContext context)
	{
		if (context == null)
		{
			context = HttpContext.Current;
		}
		if (page != null && output != null && context != null && HtcMenu.FMenuSupportedOnBrowser(context) && !FIsScriptRegistered(page))
		{
			SPPageContentManager.RegisterClientScriptBlock(page, typeof(Page), "MenuClientFilesKey", HtcMenuUtility.WzScriptRegistration(page, context));
		}
	}

	public static void RegisterScript(Page page)
	{
		RegisterScript(page, HttpContext.Current);
	}

	public static void RegisterScript(Page page, HttpContext context)
	{
		if (page != null && context != null && HtcMenu.FMenuSupportedOnBrowser(context) && !FIsScriptRegistered(page))
		{
			SPPageContentManager.RegisterClientScriptBlock(page, typeof(Page), "MenuClientFilesKey", HtcMenuUtility.WzScriptRegistration(page, context));
		}
	}
}
