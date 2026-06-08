using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SpecialTermActionHandler : Control, IPostBackEventHandler
{
	public const string EditCommand = "edit";

	public const string DeleteCommand = "delete";

	public const string m_strSpecialTerm = "SpecialTermKeyword";

	public void HookupMenuItemToAction(HtmlMenuItem itm, string strAction)
	{
		string text = strAction + ";SpecialTermKeyword";
		string postBackEventReference = Page.ClientScript.GetPostBackEventReference(this, text);
		if ("delete".Equals(strAction, StringComparison.OrdinalIgnoreCase))
		{
			itm.ScriptFunc = "ConfirmDelete('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "')";
		}
		else
		{
			itm.ScriptFunc = postBackEventReference;
		}
		itm.ScriptFuncReplaceMode = true;
		itm.Parameters = "SpecialTermKeyword";
	}

	protected override void OnPreRender(EventArgs e)
	{
		string key = "SpecialTermActionHandler.DeletePrompt";
		if (!Page.ClientScript.IsClientScriptBlockRegistered(key))
		{
			string postBackEventReference = Page.ClientScript.GetPostBackEventReference(this, "%1");
			string text = StringResourceManager.GetString(LocStringId.SpecialTermList_DeletePrompt_Text);
			string script = "                \r\n<script language=\"javascript\">\r\n    function ConfirmDelete(strArguments)\r\n    {\r\n        if (confirm('" + text + "'))\r\n        {\r\n            " + postBackEventReference.Replace("'%1'", "strArguments") + ";\r\n        }\r\n    }\r\n    \r\n</script>";
			Page.ClientScript.RegisterClientScriptBlock(GetType(), key, script);
		}
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		if (string.IsNullOrEmpty(eventArgument))
		{
			return;
		}
		string[] array = eventArgument.Split(';');
		if (array.Length != 2)
		{
			return;
		}
		string text = array[0];
		if (text == null)
		{
			return;
		}
		string text2 = HttpUtility.UrlDecode(array[1]);
		if (text2 == null)
		{
			return;
		}
		try
		{
			Keyword keyword = null;
			try
			{
				string url = SPContext.Current.Web.Url;
				keyword = new Keywords((SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current), new Uri(url)).AllKeywords[text2];
			}
			catch
			{
				return;
			}
			if (text.Equals("edit", StringComparison.OrdinalIgnoreCase))
			{
				SPUtility.Redirect("Keyword.aspx?k=" + SPHttpUtility.UrlKeyValueEncode(text2), (SPRedirectFlags)69, HttpContext.Current);
			}
			else if (text.Equals("delete", StringComparison.OrdinalIgnoreCase))
			{
				keyword.Delete();
			}
			SPUtility.Redirect(SPUtility.OriginalServerRelativeRequestUrl, (SPRedirectFlags)64, HttpContext.Current);
		}
		catch
		{
			throw;
		}
	}
}
