using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:LayoutDivContainer runat=\"server\" />")]
public class LayoutDivContainer : HtmlContainerControl
{
	public LayoutDivContainer()
		: base("div")
	{
	}

	protected override void RenderAttributes(HtmlTextWriter writer)
	{
		try
		{
			SPContext current = SPContext.Current;
			string text = "";
			if (current != null && current.ListItem != null && !string.IsNullOrEmpty(current.ListItem.Title))
			{
				string text2 = SPHttpUtility.HtmlEncode(current.ListItem.Title.ToString().Trim().Replace(' ', '-'));
				string[] cssClassNames = GetCssClassNames(base.Attributes["class"]);
				string[] array = cssClassNames;
				foreach (string text3 in array)
				{
					if (!string.IsNullOrEmpty(text3.Trim()))
					{
						string text4 = text;
						text = text4 + " " + text3.Trim() + "-" + text2;
					}
				}
				if (string.IsNullOrEmpty(base.Attributes["class"]))
				{
					base.Attributes["class"] = text;
				}
				else
				{
					base.Attributes["class"] += text;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2425156u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "LayoutDivContainer: Error extending css classes with page title:" + ex.Message);
		}
		base.RenderAttributes(writer);
	}

	private static string[] GetCssClassNames(string cssClasses)
	{
		if (string.IsNullOrEmpty(cssClasses))
		{
			return new string[0];
		}
		return cssClasses.Split(' ');
	}
}
