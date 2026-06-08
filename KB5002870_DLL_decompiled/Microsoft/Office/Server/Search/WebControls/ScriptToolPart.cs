using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Internal.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

public abstract class ScriptToolPart : ToolPart
{
	private Label _ErrorLabel;

	private ScriptApplicationManager appManager;

	protected ScriptApplicationManager AppManager
	{
		get
		{
			if (appManager == null && ((Control)(object)this).Page != null)
			{
				appManager = ScriptApplicationManager.GetCurrent(((Control)(object)this).Page);
			}
			return appManager;
		}
	}

	public virtual string ToolPartQualifier => "ScriptToolPart";

	protected override void OnLoad(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "Search.Configuration.js", false);
		((Control)this).OnLoad(e);
	}

	protected override void CreateChildControls()
	{
		((Control)this).CreateChildControls();
	}

	public override void ApplyChanges()
	{
		HideError();
		((ToolPart)this).ApplyChanges();
	}

	internal bool IsDesignTime()
	{
		if (!((Control)this).DesignMode)
		{
			if (SPContext.Current != null)
			{
				return SPContext.Current.IsDesignTime;
			}
			return false;
		}
		return true;
	}

	internal void ShowError(WebControl control, string error)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (_ErrorLabel == null)
		{
			_ErrorLabel = new Label();
			_ErrorLabel.CssClass = "ScriptToolPart-Error";
		}
		_ErrorLabel.Text = error;
		control.Parent.Controls.Add(_ErrorLabel);
		_ErrorLabel.Style.Add(HtmlTextWriterStyle.Display, "");
		throw new WebPartPageUserException(error);
	}

	internal void HideError()
	{
		if (_ErrorLabel != null)
		{
			_ErrorLabel.Text = "";
			_ErrorLabel.Style.Add(HtmlTextWriterStyle.Display, "None");
		}
	}

	internal static Panel GetSubSectionPanel()
	{
		Panel panel = new Panel();
		panel.Style.Add(HtmlTextWriterStyle.PaddingLeft, "20px");
		return panel;
	}

	internal static Panel AddToolPaneLabel(string text, bool textAlreadyEncoded, bool appendLineBreak)
	{
		Panel panel = new Panel();
		panel.Style.Add(HtmlTextWriterStyle.Width, "100%");
		panel.Controls.Add(new LiteralControl("<div>"));
		Label label = new Label();
		if (!textAlreadyEncoded)
		{
			text = SPHttpUtility.HtmlEncode(text);
		}
		label.Text = text;
		panel.Controls.Add(label);
		panel.Controls.Add(new LiteralControl("</div>"));
		if (appendLineBreak)
		{
			panel.Controls.Add(new LiteralControl("<br/>"));
		}
		return panel;
	}

	internal static Panel AddToolPaneCheckBox(CheckBox control, string text, string tooltip)
	{
		if (control == null)
		{
			return null;
		}
		Panel panel = new Panel();
		panel.Style.Add(HtmlTextWriterStyle.Width, "100%");
		panel.Controls.Add(new LiteralControl("<div>"));
		control.Text = SPHttpUtility.HtmlEncode(text);
		control.ToolTip = tooltip;
		panel.Controls.Add(control);
		panel.Controls.Add(new LiteralControl("</div>"));
		return panel;
	}

	internal static Panel AddToolPaneSubHeading(string name)
	{
		Panel panel = new Panel();
		panel.Style.Add(HtmlTextWriterStyle.Width, "100%");
		panel.Controls.Add(new LiteralControl("<div>"));
		Label label = new Label();
		label.Text = SPHttpUtility.HtmlEncode(name);
		label.Style.Add(HtmlTextWriterStyle.FontWeight, "bold");
		panel.Controls.Add(label);
		panel.Controls.Add(new LiteralControl("</div>"));
		return panel;
	}

	internal static Panel AddToolPaneProperty(string name, string tooltip, WebControl control)
	{
		return AddToolPaneProperty(name, tooltip, control, avoidTextWrapping: true);
	}

	internal static Panel AddToolPaneProperty(string name, string tooltip, WebControl control, bool avoidTextWrapping)
	{
		Panel panel = new Panel();
		panel.Style.Add(HtmlTextWriterStyle.Width, "100%");
		panel.Controls.Add(new LiteralControl("<div class=\"UserSectionHead\">"));
		Label label = new Label();
		label.Text = SPHttpUtility.HtmlEncode(name);
		panel.Controls.Add(label);
		panel.Controls.Add(new LiteralControl("</div>"));
		if (!string.IsNullOrEmpty(tooltip))
		{
			label.ToolTip = tooltip;
		}
		string text = "<div class=\"UserSectionBody\">";
		if (avoidTextWrapping)
		{
			text += "<nobr>";
		}
		panel.Controls.Add(new LiteralControl(text));
		control.Style.Add("width", "100%");
		panel.Controls.Add(control);
		string text2 = "</div><br/>";
		if (avoidTextWrapping)
		{
			text2 = "</nobr>" + text2;
		}
		panel.Controls.Add(new LiteralControl(text2));
		return panel;
	}

	internal static ManagedPropertyCollection GetManagedProperties()
	{
		if (SearchContext.Current != null)
		{
			Schema schema = new Schema(SearchContext.Current.SearchApplication);
			return schema.AllManagedProperties;
		}
		return null;
	}

	internal static string GetSetDisabledPropertyScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                function SetDisabledProperty(ctlIds, value)\r\n                {\r\n                    if (ctlIds == null)\r\n                        return;\r\n                    var ctlIdArr = ctlIds.split(';');\r\n                    for(var i = 0; i < ctlIdArr.length; i++){\r\n                        var ctrl = document.getElementById(ctlIdArr[i]);\r\n                        if (ctrl != null){\r\n                            ctrl.disabled = value;\r\n                        }\r\n                    }\r\n                }\r\n             ");
		return stringBuilder.ToString();
	}

	internal static string GetSetVisibilityStylePropertyScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                function SetVisibilityStyleProperty(ctlIds, visible)\r\n                {\r\n                    if (ctlIds == null)\r\n                        return;\r\n                    var ctlIdArr = ctlIds.split(';');\r\n                    for(var i = 0; i < ctlIdArr.length; i++){\r\n                        var ctrl = document.getElementById(ctlIdArr[i]);\r\n                        if (ctrl != null){\r\n                            ctrl.style.visibility = visible ? 'visible' : 'hidden';\r\n                        }\r\n                    }\r\n                }\r\n             ");
		return stringBuilder.ToString();
	}

	internal static string GetSearchSettingsLinkHtml(string text, string tooltip)
	{
		string text2 = null;
		if (SPContext.Current != null)
		{
			text2 = SPUtility.GetWebLayoutsFolder(SPContext.Current.Web);
		}
		if (text2 != null)
		{
			string text3 = HttpEncodingUtility.UrlPathEncode(text2) + "enhancedSearch.aspx?level=" + SPHttpUtility.UrlKeyValueEncode(SearchObjectAdminPageBase.LevelParameterValues[SearchObjectLevel.SPWeb]);
			return "<a href='" + SPHttpUtility.HtmlUrlAttributeEncode(text3) + "' target='_blank' title='" + HttpEncodingUtility.HtmlAttributeEncode(tooltip) + "'>" + SPHttpUtility.HtmlEncode(text) + "</a>";
		}
		return null;
	}
}
