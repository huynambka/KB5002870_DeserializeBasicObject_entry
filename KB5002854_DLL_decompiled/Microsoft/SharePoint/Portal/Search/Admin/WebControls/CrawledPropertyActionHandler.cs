using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Internal.UI;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.Search.Admin.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The CrawledPropertyActionHandler class is no longer supported and will be removed in a future release.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class CrawledPropertyActionHandler : Control, IPostBackEventHandler
{
	public const string EditMapPropertyText = "editmap";

	internal const string PropertyIDParam = "property";

	private Schema schemaManager;

	public CrawledPropertyActionHandler(Schema schemaManager)
	{
		this.schemaManager = schemaManager;
	}

	public void HookUpMenuItemToAction(HtmlMenuItem menuItem, string action)
	{
		string text = action + ";property";
		if (action.Equals("editmap", StringComparison.CurrentCultureIgnoreCase))
		{
			menuItem.ScriptFunc = "PerformAction('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "')";
		}
		menuItem.ScriptFuncReplaceMode = true;
		menuItem.Parameters = "property";
	}

	protected override void OnPreRender(EventArgs e)
	{
		string key = "CrawledPropertyActionHandler.DeletePrompt";
		if (!Page.ClientScript.IsClientScriptBlockRegistered(key))
		{
			string postBackEventReference = Page.ClientScript.GetPostBackEventReference(this, "%1");
			StringResourceManager.GetString(LocStringId.CrawledProperty_DeleteConfirm_Text);
			string script = "\r\n                    <script defer language=\"javascript\">\r\n                        function PerformAction(arguments)\r\n                        {\r\n                            " + postBackEventReference.Replace("'%1'", "arguments") + ";\r\n                        }\r\n                    </script>";
			Page.ClientScript.RegisterClientScriptBlock(GetType(), key, script);
		}
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		int num = eventArgument.IndexOf(";");
		if (-1 == num)
		{
			return;
		}
		string text = eventArgument.Substring(0, num);
		string text2 = eventArgument.Substring(num + 1);
		using (PortalApplication.BeginSecurityContext())
		{
			if (text.Equals("editmap", StringComparison.OrdinalIgnoreCase))
			{
				SPUtility.Redirect(SearchApplicationAdminPageBase.FormatPageUrl("crawledproperty.aspx?" + text2, (IBackupRestore)schemaManager.SearchApplication), (SPRedirectFlags)1, HttpContext.Current);
			}
			else
			{
				SPUtility.Redirect(SPUtility.OriginalServerRelativeRequestUrl, (SPRedirectFlags)64, HttpContext.Current);
			}
		}
	}
}
