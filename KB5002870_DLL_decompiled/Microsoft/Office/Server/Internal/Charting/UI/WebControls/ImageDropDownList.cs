using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.UI.WebControls.Helpers;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ControlBuilder(typeof(ImageListControlBuilder))]
[ParseChildren(false)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[ToolboxData("<{0}:ImageDropDownList runat=\"server\"></{0}:ImageDropDownList>")]
[ValidationProperty("SelectedValues")]
public class ImageDropDownList : ImageListControl
{
	private int visibleListRows = 10;

	private string styleItem;

	private string styleItemFocused;

	private string styleDropDownItem;

	private string styleDropDownPanel;

	[Category("Layout")]
	public int VisibleListRows
	{
		get
		{
			return visibleListRows;
		}
		set
		{
			visibleListRows = value;
		}
	}

	[Browsable(false)]
	public string StyleItem
	{
		get
		{
			return styleItem;
		}
		set
		{
			styleItem = value;
		}
	}

	[Browsable(false)]
	public string StyleItemFocused
	{
		get
		{
			return styleItemFocused;
		}
		set
		{
			styleItemFocused = value;
		}
	}

	[Browsable(false)]
	public string StyleDropDownItem
	{
		get
		{
			return styleDropDownItem;
		}
		set
		{
			styleDropDownItem = value;
		}
	}

	[Browsable(false)]
	public string StyleDropDownPanel
	{
		get
		{
			return styleDropDownPanel;
		}
		set
		{
			styleDropDownPanel = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		Page.ClientScript.RegisterClientScriptBlock(GetType(), "Css_ImageDropDownList_" + base.BrowserThemePath, string.Format(CultureInfo.InvariantCulture, "<link rel=\"stylesheet\"  href=\"{0}\" type=\"text/css\">\n\r", new object[1] { (!string.IsNullOrEmpty(base.CustomStylesheetUrl) && !string.IsNullOrEmpty(base.CustomStylesheetUrl.Trim())) ? base.CustomStylesheetUrl : (Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/" + base.BrowserThemePath + "/ImageDropDownList.css") }));
		Page.ClientScript.RegisterClientScriptBlock(GetType(), "Js_ImageDropDownList", string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\" language=\"javascript\" src=\"{0}\"></script>\n\r", new object[1] { Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/ImageDropDownList.js" }));
		Page.ClientScript.RegisterClientScriptBlock(GetType(), "Js_ImageDropDownListConfig_" + base.BrowserThemePath, string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\" language=\"javascript\" src=\"{0}\"></script>\n\r", new object[1] { Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/" + base.BrowserThemePath + "/ImageDropDownListConfig.js" }));
		Page.ClientScript.RegisterStartupScript(GetType(), "Js_Startup_" + ClientID, string.Format(CultureInfo.InvariantCulture, "<script>_Iddlc.AjustListItemDivSize({0});_Iddlc.AjustArrowImageHeight({0});</script>", new object[1] { ClientID }));
	}

	protected StyleSheet LoadStylesFromEmbeddedResource()
	{
		Stream manifestResourceStream = GetType().Module.Assembly.GetManifestResourceStream(string.Format(CultureInfo.InvariantCulture, "Microsoft.Office.Server.Chart.WebControls.Resources.{0}.ImageDropDownList.css", new object[1] { base.BrowserThemePath }));
		using StreamReader streamReader = new StreamReader(manifestResourceStream);
		string css = streamReader.ReadToEnd();
		return new StyleSheet(css);
	}

	protected void RenderStyles(StyleSheet styleSheet, bool mergeMode)
	{
		Verify.ArgumentNotNull(styleSheet, "styleSheet", 0u, ULSCat.msoulscat_mosschart);
		string selector = (mergeMode ? string.Format(CultureInfo.InvariantCulture, ".iddl_TopTable_{0}", new object[1] { base.BrowserThemePath }) : string.Format(CultureInfo.InvariantCulture, "#{0}_ddlTable.iddl_TopTable_{1}", new object[2] { ClientID, base.BrowserThemePath }));
		if (!BackColor.IsEmpty)
		{
			styleSheet.AddProperty(selector, "background-color", ColorTranslator.ToHtml(BackColor));
		}
		if (!BorderColor.IsEmpty)
		{
			styleSheet.AddProperty(selector, "border-color", ColorTranslator.ToHtml(BorderColor));
		}
		if (BorderStyle != BorderStyle.NotSet)
		{
			styleSheet.AddProperty(selector, "border-style", BorderStyle.ToString());
		}
		if (!BorderWidth.IsEmpty)
		{
			styleSheet.AddProperty(selector, "border-width", BorderWidth.ToString());
		}
		styleSheet.AddProperties(selector, base.Style.Value);
		selector = (mergeMode ? string.Format(CultureInfo.InvariantCulture, ".iddl_Tr_{0}", new object[1] { base.BrowserThemePath }) : string.Format(CultureInfo.InvariantCulture, "#{0}_ddlTable .iddl_Tr_{1}", new object[2] { ClientID, base.BrowserThemePath }));
		if (!ForeColor.IsEmpty)
		{
			styleSheet.AddProperty(selector, "color", ColorTranslator.ToHtml(ForeColor));
		}
		styleSheet.AddFontProperties(selector, Font);
		styleSheet.AddProperties(selector, styleItem);
		selector = (mergeMode ? string.Format(CultureInfo.InvariantCulture, ".iddl_Focused_{0}", new object[1] { base.BrowserThemePath }) : string.Format(CultureInfo.InvariantCulture, "#{0}_ddlTable .iddl_Focused_{1}", new object[2] { ClientID, base.BrowserThemePath }));
		styleSheet.AddProperties(selector, styleItemFocused);
		selector = (mergeMode ? string.Format(CultureInfo.InvariantCulture, ".iddl_ListItemTr_{0}", new object[1] { base.BrowserThemePath }) : string.Format(CultureInfo.InvariantCulture, "#{0}_listDiv .iddl_ListItemTable_{1} .iddl_ListItemTr_{1}", new object[2] { ClientID, base.BrowserThemePath }));
		styleSheet.AddProperties(selector, styleDropDownItem);
		selector = (mergeMode ? string.Format(CultureInfo.InvariantCulture, ".iddl_ListItemDiv_{0}", new object[1] { base.BrowserThemePath }) : string.Format(CultureInfo.InvariantCulture, "#{0}_listDiv .iddl_ListItemDiv_{1}", new object[2] { ClientID, base.BrowserThemePath }));
		styleSheet.AddProperties(selector, styleDropDownPanel);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		string arg = (base.AutoPostBack ? Page.ClientScript.GetPostBackEventReference(this, "selectedIndexChanged") : "");
		if (Width.IsEmpty)
		{
			Width = Unit.Pixel(150);
		}
		checked
		{
			if (!base.DesignMode)
			{
				StyleSheet styleSheet = new StyleSheet();
				RenderStyles(styleSheet, mergeMode: false);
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
				writer.WriteLine("var {0} = new JImageDropDownList(\"{0}\", \"{1}\", {2}, {3}, \"{4}\", \"{5}\", JImageDropDownListConfig_{6}, {7}, \"{8}\");", ClientID, Width, visibleListRows, base.SelectedIndex, base.ImageUrlFormat, Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/Spacer.gif", base.BrowserThemePath, Enabled ? "true" : "false", (base.OnChangeJS != null) ? base.OnChangeJS : "null");
				writer.WriteLine("{0}.AddItems(", ClientID);
				int num = 0;
				foreach (ImageListItem item in base.Items)
				{
					writer.WriteLine("\"{0}\",\"{1}\",\"{2}\",{3},{4}{5}", item.Value, item.ImageUrl, item.Text.Replace("\\", "\\\\").Replace("\"", "\\\""), base.Items.CountParents(item), item.Selected ? 1 : 0, (num < base.Items.Count - 1) ? "," : "");
					num++;
				}
				writer.WriteLine(");");
				string browserThemePath;
				if ((browserThemePath = base.BrowserThemePath) != null && browserThemePath == "MacOS")
				{
					writer.WriteLine("{0}.AddImageList(\"btnArrow\", \"{1}\", \"{2}\", \"{3}\", {4}, {5});", ClientID, Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/" + base.BrowserThemePath + "/ArrowDownOff21.gif", Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/" + base.BrowserThemePath + "/ArrowDownOn21.gif", Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/" + base.BrowserThemePath + "/ArrowDownDisabled21.gif", 21, 21);
				}
				else
				{
					writer.WriteLine("{0}.AddImageList(\"btnArrow\", \"{1}\", \"{2}\", \"{3}\", {4}, {5});", ClientID, Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/" + base.BrowserThemePath + "/ArrowDownOff17.gif", Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/" + base.BrowserThemePath + "/ArrowDownOn17.gif", Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/" + base.BrowserThemePath + "/ArrowDownDisabled17.gif", 17, 17);
					writer.WriteLine("{0}.AddImageList(\"btnArrow\", \"{1}\", \"{2}\", \"{3}\", {4}, {5});", ClientID, Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/" + base.BrowserThemePath + "/ArrowDownOff20.gif", Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/" + base.BrowserThemePath + "/ArrowDownOn20.gif", Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/" + base.BrowserThemePath + "/ArrowDownDisabled20.gif", 17, 20);
				}
				writer.WriteLine("{0}.Render(\"{1}\");", ClientID, arg);
				writer.WriteEndTag("script");
			}
			else
			{
				OnPreRender(EventArgs.Empty);
				StyleSheet styleSheet2 = LoadStylesFromEmbeddedResource();
				RenderStyles(styleSheet2, mergeMode: true);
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
