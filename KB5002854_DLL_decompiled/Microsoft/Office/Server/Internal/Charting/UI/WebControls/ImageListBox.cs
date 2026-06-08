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
[ToolboxData("<{0}:ImageListBox runat=\"server\"></{0}:ImageListBox>")]
[ValidationProperty("SelectedValues")]
public class ImageListBox : ImageListControl
{
	private const int hierarchyOffset = 17;

	private string styleItem;

	private string styleItemSelected;

	private string styleItemFocused;

	private string styleItemHighlighted;

	private string styleItemSelectedHighlighted;

	private string styleItemFocusedHighlighted;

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
	public string StyleItemSelected
	{
		get
		{
			return styleItemSelected;
		}
		set
		{
			styleItemSelected = value;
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
	public string StyleItemHighlighted
	{
		get
		{
			return styleItemHighlighted;
		}
		set
		{
			styleItemHighlighted = value;
		}
	}

	[Browsable(false)]
	public string StyleItemSelectedHighlighted
	{
		get
		{
			return styleItemSelectedHighlighted;
		}
		set
		{
			styleItemSelectedHighlighted = value;
		}
	}

	[Browsable(false)]
	public string StyleItemFocusedHighlighted
	{
		get
		{
			return styleItemFocusedHighlighted;
		}
		set
		{
			styleItemFocusedHighlighted = value;
		}
	}

	[Category("Misc")]
	public override ListSelectionMode SelectionMode
	{
		get
		{
			return base.SelectionMode;
		}
		set
		{
			base.SelectionMode = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		Page.ClientScript.RegisterClientScriptBlock(GetType(), "Css_ImageListBox_" + base.BrowserThemePath, (!string.IsNullOrEmpty(base.CustomStylesheetUrl) && !string.IsNullOrEmpty(base.CustomStylesheetUrl.Trim())) ? base.CustomStylesheetUrl : string.Format(CultureInfo.InvariantCulture, "<link rel=\"stylesheet\"  href=\"{0}\" type=\"text/css\">\n\r", new object[1] { Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/" + base.BrowserThemePath + "/ImageListBox.css" }));
		Page.ClientScript.RegisterClientScriptBlock(GetType(), "Js_ImageListBox", string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\" language=\"javascript\" src=\"{0}\"></script>\n\r", new object[1] { Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/ImageListBox.js" }));
		Page.ClientScript.RegisterClientScriptBlock(GetType(), "Js_ImageListBoxConfig_" + base.BrowserThemePath, string.Format(CultureInfo.InvariantCulture, "<script type=\"text/javascript\" language=\"javascript\" src=\"{0}\"></script>\n\r", new object[1] { Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/" + base.BrowserThemePath + "/ImageListBoxConfig.js" }));
		Page.ClientScript.RegisterStartupScript(GetType(), "Js_Startup_" + ClientID, string.Format(CultureInfo.InvariantCulture, "<script>_Ilbxc.ChangeHighlight({0}, {0}.SelectedIndex, true, true);_Ilbxc.AjustListItemDivSize({0});</script>", new object[1] { ClientID }));
	}

	protected StyleSheet LoadStylesFromEmbeddedResource()
	{
		Stream manifestResourceStream = GetType().Module.Assembly.GetManifestResourceStream(string.Format(CultureInfo.InvariantCulture, "Microsoft.Office.Server.Chart.WebControls.Resources.{0}.ImageListBox.css", new object[1] { base.BrowserThemePath }));
		using StreamReader streamReader = new StreamReader(manifestResourceStream);
		string css = streamReader.ReadToEnd();
		return new StyleSheet(css);
	}

	protected void RenderStyles(StyleSheet styleSheet, bool mergeMode)
	{
		Verify.ArgumentNotNull(styleSheet, "styleSheet", 0u, ULSCat.msoulscat_mosschart);
		string selector = (mergeMode ? string.Format(CultureInfo.InvariantCulture, ".ilbx_Div_{0}", new object[1] { base.BrowserThemePath }) : string.Format(CultureInfo.InvariantCulture, "#{0}_listDiv.ilbx_Div_{1}", new object[2] { ClientID, base.BrowserThemePath }));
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
		selector = (mergeMode ? string.Format(CultureInfo.InvariantCulture, ".ilbx_ListItemTr_{0}", new object[1] { base.BrowserThemePath }) : string.Format(CultureInfo.InvariantCulture, "#{0}_listDiv .ilbx_ListItemTable_{1} .ilbx_ListItemTr_{1}", new object[2] { ClientID, base.BrowserThemePath }));
		if (!ForeColor.IsEmpty)
		{
			styleSheet.AddProperty(selector, "color", ColorTranslator.ToHtml(ForeColor));
		}
		styleSheet.AddFontProperties(selector, Font);
		styleSheet.AddProperties(selector, styleItem);
		selector = (mergeMode ? string.Format(CultureInfo.InvariantCulture, ".ilbx_On_{0}", new object[1] { base.BrowserThemePath }) : string.Format(CultureInfo.InvariantCulture, "#{0}_listDiv table .ilbx_On_{1}", new object[2] { ClientID, base.BrowserThemePath }));
		styleSheet.AddProperties(selector, styleItemSelected);
		selector = (mergeMode ? string.Format(CultureInfo.InvariantCulture, ".ilbx_On_Focused_{0}", new object[1] { base.BrowserThemePath }) : string.Format(CultureInfo.InvariantCulture, "#{0}_listDiv table .ilbx_On_Focused_{1}", new object[2] { ClientID, base.BrowserThemePath }));
		styleSheet.AddProperties(selector, styleItemFocused);
		selector = (mergeMode ? string.Format(CultureInfo.InvariantCulture, ".ilbx_Over_{0}", new object[1] { base.BrowserThemePath }) : string.Format(CultureInfo.InvariantCulture, "#{0}_listDiv table .ilbx_Over_{1}", new object[2] { ClientID, base.BrowserThemePath }));
		styleSheet.AddProperties(selector, styleItemHighlighted);
		selector = (mergeMode ? string.Format(CultureInfo.InvariantCulture, ".ilbx_On_Over_{0}", new object[1] { base.BrowserThemePath }) : string.Format(CultureInfo.InvariantCulture, "#{0}_listDiv table .ilbx_On_Over_{1}", new object[2] { ClientID, base.BrowserThemePath }));
		styleSheet.AddProperties(selector, styleItemSelectedHighlighted);
		selector = (mergeMode ? string.Format(CultureInfo.InvariantCulture, ".ilbx_On_Focused_Over_{0}", new object[1] { base.BrowserThemePath }) : string.Format(CultureInfo.InvariantCulture, "#{0}_listDiv table .ilbx_On_Focused_Over_{1}", new object[2] { ClientID, base.BrowserThemePath }));
		styleSheet.AddProperties(selector, styleItemFocusedHighlighted);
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
				writer.WriteLine("var {0} = new JImageListBox(\"{0}\", \"{1}\", \"{2}\", {3}, \"{4}\", \"{5}\", {6}, JImageListBoxConfig_{7}, {8});", ClientID, Width, Height, base.SelectedIndex, base.ImageUrlFormat, Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/Spacer.gif", (SelectionMode == ListSelectionMode.Multiple) ? "true" : "false", base.BrowserThemePath, Enabled ? "true" : "false");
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
				return;
			}
			OnPreRender(EventArgs.Empty);
			StyleSheet styleSheet2 = LoadStylesFromEmbeddedResource();
			RenderStyles(styleSheet2, mergeMode: true);
			writer.WriteLine("\t<div id=\"{0}_listDiv\" style=\"{1}width:{2};height:{3}\">", ClientID, styleSheet2.GetStyleProperties(".ilbx_Div_" + base.BrowserThemePath), Width, Height);
			writer.WriteLine("\t\t<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" width=\"100%\">");
			for (int i = 0; i < base.Items.Count; i++)
			{
				ImageListItem imageListItem2 = base.Items[i];
				writer.WriteLine("\t\t<tr><td>");
				writer.WriteLine("\t\t\t<table style=\"{0}margin-left:{1}px;\">", styleSheet2.GetStyleProperties(".ilbx_ListItemTable_" + base.BrowserThemePath), base.Items.CountParents(imageListItem2) * 17);
				writer.WriteLine("\t\t\t<tr style=\"{0}\">", styleSheet2.GetStyleProperties(".ilbx_ListItemTr_" + base.BrowserThemePath));
				writer.WriteLine("\t\t\t\t<td style=\"{0}\">", styleSheet2.GetStyleProperties(".ilbx_ListItemTdIcon_" + base.BrowserThemePath));
				writer.WriteLine("\t\t\t\t\t<img style=\"{0};\" src=\"{1}\">", styleSheet2.GetStyleProperties(".ilbx_ListItemIcon_" + base.BrowserThemePath), (!string.IsNullOrEmpty(imageListItem2.ImageUrl)) ? base.ImageUrlFormat.Replace("{0}", imageListItem2.ImageUrl) : (Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/Spacer.gif"));
				writer.WriteLine("\t\t\t\t</td>");
				writer.WriteLine("\t\t\t\t<td style=\"{0}\">", styleSheet2.GetStyleProperties(".ilbx_ListItemTdText_" + base.BrowserThemePath));
				if (SelectionMode == ListSelectionMode.Multiple)
				{
					writer.WriteLine("\t\t\t\t<input type=\"checkbox\" {0} />", imageListItem2.Selected ? "checked=\"checked\"" : "");
				}
				writer.WriteLine("\t\t\t\t\t<span>" + imageListItem2.Text + "</span></td></tr>");
				writer.WriteLine("\t\t\t</table>");
				writer.WriteLine("\t\t</td></tr>");
			}
			writer.WriteLine("\t\t</table>");
			writer.WriteLine("\t</div>");
		}
	}
}
