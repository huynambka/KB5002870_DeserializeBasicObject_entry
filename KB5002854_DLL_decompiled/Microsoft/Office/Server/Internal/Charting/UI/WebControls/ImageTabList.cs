using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls.Helpers;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ControlBuilder(typeof(ImageListControlBuilder))]
[ParseChildren(false)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[ToolboxData("<{0}:ImageTabList runat=\"server\"></{0}:ImageTabList>")]
[ValidationProperty("SelectedValues")]
public class ImageTabList : ImageListControl
{
	private string divClientIdFormatString;

	[Browsable(true)]
	[Category("Miscellaneous")]
	public string DivClientIdFormatString
	{
		get
		{
			return divClientIdFormatString;
		}
		set
		{
			divClientIdFormatString = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		Page.ClientScript.RegisterClientScriptBlock(GetType(), "Css_ImageTabList_" + base.BrowserThemePath, string.Format(CultureInfo.InvariantCulture, "<link rel=\"stylesheet\"  href=\"{0}\" type=\"text/css\">\n\r", new object[1] { (!string.IsNullOrEmpty(base.CustomStylesheetUrl) && !string.IsNullOrEmpty(base.CustomStylesheetUrl.Trim())) ? base.CustomStylesheetUrl : (Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/" + base.BrowserThemePath + "/ImageTabList.css") }));
		Page.ClientScript.RegisterClientScriptBlock(GetType(), "Js_ImageTabList", string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\" language=\"javascript\" src=\"{0}\"></script>\n\r", new object[1] { "/_Layouts/Chart/WebControls/Resources/ImageTabList.js" }));
		Page.ClientScript.RegisterClientScriptBlock(GetType(), "Js_ImageTabListConfig_" + base.BrowserThemePath, string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\" language=\"javascript\" src=\"{0}\"></script>\n\r", new object[1] { Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/" + base.BrowserThemePath + "/ImageTabListConfig.js" }));
		Page.ClientScript.RegisterStartupScript(GetType(), "Js_Startup_" + ClientID, string.Format(CultureInfo.InvariantCulture, "<script>_Itabc.HidePassiveDivs({0});</script>", new object[1] { ClientID }));
	}

	protected StyleSheet LoadStylesFromEmbeddedResource()
	{
		Stream manifestResourceStream = GetType().Module.Assembly.GetManifestResourceStream(string.Format(CultureInfo.InvariantCulture, "Microsoft.Office.Server.Chart.WebControls.Resources.{0}.ImageTabList.css", new object[1] { base.BrowserThemePath }));
		using StreamReader streamReader = new StreamReader(manifestResourceStream);
		string css = streamReader.ReadToEnd();
		return new StyleSheet(css);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		string arg = (base.AutoPostBack ? Page.ClientScript.GetPostBackEventReference(this, "selectedIndexChanged") : "");
		checked
		{
			if (!base.DesignMode)
			{
				StyleSheet styleSheet = new StyleSheet();
				string value = styleSheet.ToString();
				if (!string.IsNullOrEmpty(value))
				{
					writer.WriteBeginTag("style");
					writer.Write('>');
					writer.Write(value);
					writer.WriteEndTag("style");
				}
				writer.WriteBeginTag("script");
				writer.WriteAttribute("language", "javascript");
				writer.Write('>');
				writer.WriteLine("var {0} = new JImageTabList(\"{0}\", \"{1}\", {2}, \"{3}\", \"{4}\", \"{5}\", JImageTabListConfig_{6}, {7}, {8});", ClientID, Width, base.SelectedIndex, base.ImageUrlFormat, Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/Spacer.gif", divClientIdFormatString, base.BrowserThemePath, Enabled ? "true" : "false", SPUtility.IsRightToLeft(SPContext.Current.Web, (uint)CultureInfo.CurrentUICulture.LCID) ? "true" : "false");
				writer.WriteLine("{0}.AddItems(", ClientID);
				int num = 0;
				foreach (ImageListItem item in base.Items)
				{
					writer.WriteLine("\"{0}\",\"{1}\",\"{2}\",{3},{4}{5}", item.Value, item.ImageUrl, item.Text.Replace("\\", "\\\\").Replace("\"", "\\\""), base.Items.CountParents(item), item.Selected ? 1 : 0, (num < base.Items.Count - 1) ? "," : "");
					num++;
				}
				writer.WriteLine(");");
				writer.WriteLine("{0}.Render(\"{1}\");", ClientID, arg);
				writer.WriteEndTag("script");
			}
			else
			{
				OnPreRender(EventArgs.Empty);
				StyleSheet styleSheet2 = LoadStylesFromEmbeddedResource();
				writer.WriteLine("<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" style=\"{0}width:{1};\">", styleSheet2.GetStyleProperties(".iddl_TopTable_" + base.BrowserThemePath), Width);
				writer.WriteLine("<tr style=\"{0}\">", styleSheet2.GetStyleProperties(".iddl_Tr_" + base.BrowserThemePath));
				writer.WriteLine("\t<td style=\"{0}\">", styleSheet2.GetStyleProperties(".iddl_TdIcon_" + base.BrowserThemePath));
				string text = base.SelectedItem.ImageUrl;
				bool flag = base.Unbound;
				if (text == null || text.Trim().Length == 0)
				{
					text = Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/Spacer.gif";
					flag = true;
				}
				writer.WriteLine("\t\t<img src=\"{0}\" style=\"{1}\">", flag ? text : base.ImageUrlFormat.Replace("{0}", text), styleSheet2.GetStyleProperties(".iddl_Icon_" + base.BrowserThemePath));
				writer.WriteLine("\t</td>");
				writer.WriteLine("\t<td style=\"{0}\">", styleSheet2.GetStyleProperties(".iddl_TdText_" + base.BrowserThemePath));
				writer.WriteLine("\t\t<div style=\"{0}\">{1}</div>", styleSheet2.GetStyleProperties(".iddl_Text_" + base.BrowserThemePath), base.SelectedItem.Text);
				writer.WriteLine("\t</td>");
				writer.WriteLine("\t<td style=\"{0}\">", styleSheet2.GetStyleProperties(".iddl_TdArrowDown_" + base.BrowserThemePath));
				writer.WriteLine("\t\t<img src=\"{0}\"/></td>", string.Format(CultureInfo.InvariantCulture, Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/{0}.ArrowDownOff{1}.gif", new object[2]
				{
					base.BrowserThemePath,
					(base.BrowserTheme == BrowserTheme.MacOS) ? "21" : "17"
				}));
				writer.WriteLine("</td></tr>");
				writer.WriteLine("</table>");
				if (base.Unbound)
				{
					base.Items.Clear();
				}
			}
		}
	}
}
