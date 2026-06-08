using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RichTextField : NoteField
{
	private class RTEFlags
	{
		internal static int RteInitialFocus = 2;
	}

	private const string EditableRegionSuffix = "_inplacerte";

	private const int LineHeight = 14;

	private const string HiddenInputRteFocusElementId = "ms-rtefocuselementid";

	private const string HiddenInputDirtyBitElementId = "ms-rtedirtybit";

	private const string RteCursorRegex = "<span id=\"ms-rterange[^-]*-(end|start)\"[^\\>]*>(?<other>[^\\>\\<]*)</span>";

	private const string RteCursorRegexReplacement = "${other}";

	private HtmlInputHidden hiddenInput;

	private WebPartInFieldHelper m_wpifh;

	private bool m_hideWikiLabel;

	private bool m_bSetFocus;

	internal static Guid RteNewValueChangeKillSwitch = new Guid("{BE81EB08-4398-46A6-9097-3A3F281DA2F8}");

	private bool m_valueHasChanged;

	private WebPartInFieldHelper WpHelper
	{
		get
		{
			if (m_wpifh == null)
			{
				m_wpifh = new WebPartInFieldHelper(this);
			}
			return m_wpifh;
		}
	}

	internal override bool WpcmEnabled => WpHelper.WpcmEnabled;

	protected override string DefaultTemplateName => "RichTextField";

	private bool UseV4RTE
	{
		get
		{
			if (Web.UIVersion > 3)
			{
				if (Field != null)
				{
					return SPRichTextMode.Compatible != ((SPFieldMultiLineText)Field).RichTextMode;
				}
				return true;
			}
			return false;
		}
	}

	public virtual string V4RTEClientId
	{
		get
		{
			if (textBox != null)
			{
				return textBox.ClientID + "_inplacerte";
			}
			return null;
		}
	}

	public bool HideWikiLabel
	{
		get
		{
			return m_hideWikiLabel;
		}
		set
		{
			m_hideWikiLabel = value;
		}
	}

	public virtual HtmlInputHidden HiddenInput
	{
		get
		{
			if (hiddenInput == null)
			{
				hiddenInput = (HtmlInputHidden)TemplateContainer.FindControl("TextField_spSave");
			}
			return hiddenInput;
		}
	}

	public override string Text
	{
		get
		{
			return base.Text;
		}
		set
		{
			if (Page.IsPostBack)
			{
				SPUtility.ValidateFormDigest();
			}
			if (!string.IsNullOrEmpty(value))
			{
				base.Text = value.Replace("\u00a0", "&#160;");
			}
			else
			{
				base.Text = value;
			}
		}
	}

	public string DefaultPasteModeResolver { get; set; }

	private string ClientRteFocusElementId
	{
		get
		{
			if (Page.IsPostBack)
			{
				return SPRequestParameterUtility.GetValue<string>(Context.Request, "ms-rtefocuselementid", SPRequestParameterSource.Form);
			}
			return string.Empty;
		}
	}

	private bool ValueHasChanged
	{
		get
		{
			if (!SPKillSwitch.IsActivated(RteNewValueChangeKillSwitch, "08/26/2016", "ValueHasChanged property of RichTextField is evaluated during field value update"))
			{
				return m_valueHasChanged;
			}
			string text = (ItemFieldValue as string) ?? string.Empty;
			string value = (Value as string) ?? string.Empty;
			return !text.Equals(value, StringComparison.CurrentCulture);
		}
		set
		{
			m_valueHasChanged = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (base.ControlMode != SPControlMode.Display && base.IsValid)
		{
			base.Validate();
			if (Field.Required && !string.IsNullOrEmpty(Text) && SPUtility.IsEmptyRichText(Text))
			{
				base.IsValid = false;
				base.ErrorMessage = SPResource.GetString("MissingRequiredField");
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		if (!base.InDesign)
		{
			m_bSetFocus = true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		EnsureChildControls();
		if (base.ControlMode == SPControlMode.Display)
		{
			CssClass += " ms-rtestate-field";
		}
		if (base.HandleTextField && Page.IsPostBack && base.ControlMode != SPControlMode.Display && HiddenInput != null && !string.IsNullOrEmpty(HiddenInput.Value))
		{
			string text = HiddenInput.Value;
			if (WpHelper.MayHaveWebParts)
			{
				text = WpHelper.RemoveWebPartsRendering(text);
			}
			Text = text;
			HiddenInput.Value = string.Empty;
		}
		if (UseV4RTE && base.ControlMode != SPControlMode.Display)
		{
			ScriptLink.RegisterScriptAfterUI(this, Page, "SP.UI.Rte.js", localizable: false, defer: true);
			ScriptLink.RegisterScriptAfterUI(this, Page, "SP.js", localizable: false, defer: true);
			ScriptLink.RegisterScriptAfterUI(this, Page, "SP.Runtime.js", localizable: false, defer: true);
			if (SPRibbon.GetCurrent(Page) != null)
			{
				SPRibbon.GetCurrent(Page).CommandUIVisible = true;
			}
			if (Page.IsPostBack && base.HandleTextField)
			{
				string rteClientId = SPHttpUtility.HtmlEncode(V4RTEClientId);
				Text = ModifyEditableLayoutsZoneAttributes(Text, rteClientId);
				SPUtility.SetRteRenderingFlag();
			}
		}
		if (WpHelper.WpcmEnabled && base.ControlMode != SPControlMode.Display)
		{
			ScriptLink.RegisterScriptAfterUI(this, Page, "wpcm.js", localizable: false);
			WpHelper.Wpmgr.WebPartDeleted += WpHelper.OnWebPartDeleted;
		}
		base.OnLoad(e);
	}

	internal static string RemoveRteCursor(string strValue)
	{
		return Regex.Replace(strValue, "<span id=\"ms-rterange[^-]*-(end|start)\"[^\\>]*>(?<other>[^\\>\\<]*)</span>", "${other}");
	}

	protected void RenderHtmlForInput(HtmlTextWriter output, string html)
	{
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		if (string.IsNullOrEmpty(html))
		{
			return;
		}
		string text = html;
		string text2 = SPHttpUtility.HtmlEncode(V4RTEClientId);
		text = text.Replace("id=\"layoutsData\"", "id=\"" + text2 + "_layoutsData\"");
		text = text.Replace("id=\"layoutsTable\"", "id=\"" + text2 + "_layoutsTable\"");
		text = Regex.Replace(text, "<div(?<other>[^\\>]+)class=\"ms-rte-layoutszone-inner\"", "<div${other}class=\"ms-rte-layoutszone-inner-editable ms-rtestate-write\"");
		text = Regex.Replace(text, "<div\\s+([^\\>]*\\s+)?class=\"ms-rtestate-read ms-rte-wpbox\"[^\\>]*>", "<div class=\"ms-rtestate-read ms-rte-wpbox\" contentEditable=\"false\">");
		if (ClientRteFocusElementId != V4RTEClientId)
		{
			text = RemoveRteCursor(text);
		}
		if (WpHelper.MayHaveWebParts)
		{
			using (SPChunkedStringBuffer bufHtml = new SPChunkedStringBuffer(text))
			{
				WpHelper.RenderHtmlWithWebParts(output, bufHtml);
				return;
			}
		}
		output.Write(text);
	}

	protected override void RenderFieldForInput(HtmlTextWriter output)
	{
		SPFieldMultiLineText sPFieldMultiLineText = (SPFieldMultiLineText)Field;
		if (sPFieldMultiLineText == null)
		{
			return;
		}
		string text = null;
		if (!string.IsNullOrEmpty(sPFieldMultiLineText.Direction) && !sPFieldMultiLineText.Direction.Equals("none", StringComparison.OrdinalIgnoreCase))
		{
			text = sPFieldMultiLineText.Direction;
		}
		else if (base.List != null && !base.List.Direction.Equals("none", StringComparison.OrdinalIgnoreCase))
		{
			text = base.List.Direction;
		}
		if (textBox != null && !string.IsNullOrEmpty(text))
		{
			textBox.Attributes["dir"] = SPHttpUtility.HtmlEncode(text);
		}
		if (UseV4RTE && base.HandleTextField)
		{
			textBox.Style.Add(HtmlTextWriterStyle.Display, "none");
			textBox.Style.Add(HtmlTextWriterStyle.Visibility, "hidden");
			textBox.Visible = false;
			string text2 = SPHttpUtility.HtmlEncode(V4RTEClientId);
			int num = sPFieldMultiLineText.NumberOfLines * 14;
			string text3 = ((WpHelper.MayHaveWebParts && base.ControlMode == SPControlMode.New) ? "300px" : (num.ToString(CultureInfo.InvariantCulture) + "px"));
			string text4 = "";
			string text5 = "";
			string text6 = (base.IsInInlineEditMode ? "ms-rtestate-field ms-rtefield2" : "ms-rtestate-field ms-rtefield");
			string text7 = "";
			if (base.List == null || SPListTemplateType.WebPageLibrary != base.List.BaseTemplate)
			{
				text5 += " ms-rtestate-write";
				text4 = " contentEditable='true' ";
			}
			else
			{
				text7 = "border: none; ";
			}
			int num2 = 0;
			if ((m_bSetFocus && string.IsNullOrEmpty(ClientRteFocusElementId)) || ClientRteFocusElementId == V4RTEClientId)
			{
				num2 |= RTEFlags.RteInitialFocus;
			}
			text5 = text5 + " ms-rteflags-" + num2;
			string value = string.Format(CultureInfo.InvariantCulture, "<div class='{0}' style='{3}'><div id='{2}_label' style='display:none'>{5}</div><div class='{1}' id='{2}' style='min-height:{4}' aria-labelledby='{2}_label' {6}>", text6, text5, text2, text7, text3, SPHttpUtility.HtmlEncode(SPResource.GetString("RTELabel") + ' ' + base.FieldTitle), text4);
			output.Write(value);
			RenderHtmlForInput(output, Text);
			output.Write("</div>");
			output.Write("<div style=\"clear:both;\"></div>");
			output.Write("</div>");
		}
		base.RenderFieldForInput(output);
		if (!UseV4RTE && base.HandleTextField)
		{
			SPRichTextMode sPRichTextMode = (Field as SPFieldMultiLineText).RichTextMode;
			if (sPRichTextMode == SPRichTextMode.ThemeHtml)
			{
				sPRichTextMode = SPRichTextMode.HtmlAsXml;
			}
			string script = SPUtility.TextAreaToRichTextClientScript(output, textBox.ClientID, sPFieldMultiLineText.RestrictedMode, sPFieldMultiLineText.AllowHyperlink, text, (uint)Thread.CurrentThread.CurrentUICulture.LCID, sPRichTextMode, m_bSetFocus, Web.ServerRelativeUrl, enabled: true);
			SPPageContentManager.RegisterStartupScript((Control)Page, typeof(RichTextField), "fieldScript" + Guid.NewGuid(), script);
		}
	}

	public override void UpdateFieldValueInItem()
	{
		if (!SPKillSwitch.IsActivated(RteNewValueChangeKillSwitch, "08/26/2016", "ValueHasChanged property of RichTextField is evaluated during field value update"))
		{
			string text = ((ItemFieldValue != null) ? (HttpUtility.HtmlDecode(ItemFieldValue as string) ?? string.Empty) : string.Empty);
			string value = ((Value != null) ? (HttpUtility.HtmlDecode(Value as string) ?? string.Empty) : string.Empty);
			ValueHasChanged = !text.Equals(value, StringComparison.CurrentCulture);
		}
		base.UpdateFieldValueInItem();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (Visible && base.ControlMode != SPControlMode.Display)
		{
			if (UseV4RTE && V4RTEClientId != null)
			{
				WpHelper.RegisterScriptsForWebParts();
				RegisterScripts();
				if (Page.Items["rte-canvas-state-registered"] == null)
				{
					Page.Items["rte-canvas-state-registered"] = true;
					SPPageContentManager.RegisterHiddenField(Page, "ms-rtefocuselementid", "");
					string text = string.Empty;
					if (Page.IsPostBack)
					{
						text = SPRequestParameterUtility.GetValue<string>(Context.Request, "ms-rtedirtybit", SPRequestParameterSource.Form);
						if (text == null)
						{
							text = string.Empty;
						}
					}
					SPPageContentManager.RegisterHiddenField(Page, "ms-rtedirtybit", text);
				}
				if (Page != null && (Page.IsPostBack || Page.IsCallback) && !SPPageContentManager.IsStartupScriptRegistered(Page, GetType(), "RTERegionIsDirty") && ValueHasChanged)
				{
					SPPageContentManager.RegisterStartupScript(this, GetType(), "RTERegionIsDirty", "var rteRegionIsDirty = true;");
				}
			}
			else
			{
				if (textBox != null)
				{
					SPUtility.RegisterRichTextOnSubmitClientScript(Page, textBox.ClientID);
				}
				CssRegistration.Register(this, "forms.css");
			}
			if (WpHelper.MayHaveWebParts)
			{
				WpHelper.RegisterScriptsForWebPartUpdates();
			}
			else
			{
				current?.TrimById("Ribbon.EditingTools.CPInsert.WebParts");
			}
		}
		if (base.RequiredFieldValidator != null)
		{
			base.RequiredFieldValidator.EnableClientScript = false;
		}
		if (current != null && SPPageStateControl.GetCurrent(Page) == null)
		{
			current.MakeRTETabsAvailable();
		}
		base.OnPreRender(e);
	}

	private void RegisterScripts()
	{
		Control control = Context.Items["WikiField"] as Control;
		if (control == null)
		{
			control = Page;
		}
		if (!(Page is WikiEditPage))
		{
			ScriptManager.RegisterOnSubmitStatement(control, typeof(RichTextField), V4RTEClientId, "RTE.RichTextEditor.transferContentsToInputField('" + SPHttpUtility.EcmaScriptStringLiteralEncode(V4RTEClientId) + "');");
		}
		else
		{
			SPPageContentManager.RegisterStartupScript(Page, typeof(WikiEditPage), "markElemForSaving_" + V4RTEClientId, "_markElemForSaving('" + SPHttpUtility.EcmaScriptStringLiteralEncode(V4RTEClientId) + "');");
		}
		string text = ((!(Field is SPFieldMultiLineText) || !((SPFieldMultiLineText)Field).WikiLinking) ? string.Empty : "\r\ndocument.getElementById('{0}').ListId = '{2}';\r\ndocument.getElementById('{0}').WikiLinking = 'on';");
		string text2 = ((base.List == null || SPListTemplateType.WebPageLibrary != base.List.BaseTemplate) ? string.Empty : "\r\ndocument.getElementById('{0}').isWiki = true;");
		SPFieldMultiLineText sPFieldMultiLineText = Field as SPFieldMultiLineText;
		SPRichTextMode sPRichTextMode = SPRichTextMode.HtmlAsXml;
		if (sPFieldMultiLineText != null)
		{
			sPRichTextMode = sPFieldMultiLineText.RichTextMode;
		}
		SPListTemplateType sPListTemplateType = ((base.List != null) ? base.List.BaseTemplate : SPListTemplateType.NoListTemplate);
		string text3 = ((sPRichTextMode != SPRichTextMode.ThemeHtml && SPListTemplateType.WebPageLibrary != sPListTemplateType && SPListTemplateType.Posts != sPListTemplateType && SPListTemplateType.DiscussionBoard != sPListTemplateType) ? "\r\ndocument.getElementById('{0}').UseInlineStyle = 'True';" : "\r\ndocument.getElementById('{0}').UseInlineStyle = 'False';");
		string text4 = "";
		if (WpHelper.MayHaveWebParts)
		{
			text4 = "\r\ndocument.getElementById('{0}').AllowWebParts = 'True';";
		}
		string text5 = "";
		if (sPFieldMultiLineText != null && sPFieldMultiLineText.SupportsEmbedding)
		{
			text5 = "\r\ndocument.getElementById('{0}').AllowEmbedding = 'True';";
		}
		string text6 = "";
		if (Web.AllowContributorsToEditScriptableParts || Web.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages))
		{
			text6 = "\r\ndocument.getElementById('{0}').AllowScriptWebParts = 'True';\r\ndocument.getElementById('{0}').EmbeddingWPId = '{3}';";
		}
		string text7 = "";
		if (!string.IsNullOrEmpty(DefaultPasteModeResolver))
		{
			text7 = "\r\ndocument.getElementById('{0}').DefaultPasteModeResolver = '{4}';";
		}
		string format = text + text2 + text3 + text4 + text5 + text6 + text7 + "\r\nif (typeof(_spRteScriptLoaded) != 'undefined' && _spRteScriptLoaded)\r\n{{\r\n    RTE.Canvas.fixRegion('{0}', false);\r\n}}\r\nelse\r\n{{\r\n    if (typeof(_spRteFieldEditableRegionIds) == 'undefined' || _spRteFieldEditableRegionIds == null)\r\n    {{\r\n        _spRteFieldEditableRegionIds = new Array();\r\n    }}\r\n    _spRteFieldEditableRegionIds.push('{0}');\r\n}}\r\nvar region = document.getElementById('{0}');\r\nregion.InputFieldId = '{1}';\r\nvar inputField = document.getElementById('{1}');\r\nif (inputField != null && inputField.value == '') {{ inputField.value = region.innerHTML; }}";
		string scriptLiteralToEncode = "";
		if (HiddenInput != null)
		{
			scriptLiteralToEncode = HiddenInput.ClientID;
			ViewState["WikiTextHidden"] = HiddenInput.Name;
		}
		SPPageContentManager.RegisterStartupScript(Page, typeof(RichTextField), V4RTEClientId, string.Format(CultureInfo.InvariantCulture, format, SPHttpUtility.EcmaScriptStringLiteralEncode(V4RTEClientId), SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode), SPHttpUtility.EcmaScriptStringLiteralEncode(Convert.ToString(base.ListId, CultureInfo.InvariantCulture)), ScriptEditorWebPart.WebPartAdderId, SPHttpUtility.EcmaScriptStringLiteralEncode(DefaultPasteModeResolver)));
	}

	private string ModifyEditableLayoutsZoneAttributes(string layoutsZoneHtml, string rteClientId)
	{
		layoutsZoneHtml = Regex.Replace(layoutsZoneHtml, "id=\"?" + rteClientId + "_layoutsData\"?", "id=\"layoutsData\"");
		layoutsZoneHtml = Regex.Replace(layoutsZoneHtml, "id=\"?" + rteClientId + "_layoutsTable\"?", "id=\"layoutsTable\"");
		layoutsZoneHtml = Regex.Replace(layoutsZoneHtml, "<div(?<other>[^\\>]+)class=\"ms-rte-layoutszone-inner-editable\\s+ms-rtestate-write\"", "<div${other}class=\"ms-rte-layoutszone-inner\"");
		layoutsZoneHtml = Regex.Replace(layoutsZoneHtml, "<div(?<other>[^\\>]+)role=\"textbox\"", "<div${other}");
		layoutsZoneHtml = Regex.Replace(layoutsZoneHtml, "<div(?<other>[^\\>]+)aria-autocomplete=\"both\"", "<div${other}");
		layoutsZoneHtml = Regex.Replace(layoutsZoneHtml, "<div(?<other>[^\\>]+)aria-haspopup=\"true\"", "<div${other}");
		layoutsZoneHtml = Regex.Replace(layoutsZoneHtml, "<div(?<other>[^\\>]+)aria-multiline=\"true\"", "<div${other}");
		layoutsZoneHtml = Regex.Replace(layoutsZoneHtml, "<span id=\"ms-rterange[^-]*-(end|start)\"[^\\>]*>(?<other>[^\\>\\<]*)</span>", "${other}");
		return layoutsZoneHtml;
	}

	internal int SaveWebPartsAndUpdateRichTextField(bool overwriteVersion)
	{
		string text = ViewState["WikiTextHidden"] as string;
		int result = 0;
		if (!string.IsNullOrEmpty(text))
		{
			string value = SPRequestParameterUtility.GetValue<string>(Context.Request, text, SPRequestParameterSource.Form);
			result = WpHelper.SaveWebPartUpdates();
			string layoutsZoneHtml = WpHelper.RemoveWebPartsRendering(value);
			string text2 = text.Replace('$', '_');
			if (text2.EndsWith("_spSave", StringComparison.InvariantCulture))
			{
				text2 = text2.Substring(0, text2.Length - "_spSave".Length);
			}
			text2 += "_inplacerte";
			layoutsZoneHtml = ModifyEditableLayoutsZoneAttributes(layoutsZoneHtml, text2);
			if (base.Item is SPListItem sPListItem)
			{
				sPListItem[Field.InternalName] = layoutsZoneHtml;
				if (overwriteVersion)
				{
					sPListItem.UpdateOverwriteVersion();
				}
				else
				{
					sPListItem.Update();
				}
				Control parent = Parent;
				string initWpcmScript = WikiEditPage.GetInitWpcmScript(WpHelper.Wpmgr, reset: false);
				SPPageContentManager.RegisterStartupScript(parent, typeof(FormField), "rte4", "g_aToolBarButtons = null; g_fRTEFirstTimeGenerateCalled=true;g_fRTEFirstCallToGetMenu = true; if(typeof(InitWpcm) != 'undefined') {" + initWpcmScript + "}");
			}
		}
		return result;
	}

	protected void RenderHtmlForDisplay(HtmlTextWriter output, string html)
	{
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		if (string.IsNullOrEmpty(html))
		{
			return;
		}
		if (WpHelper.MayHaveWebParts)
		{
			using (SPChunkedStringBuffer bufHtml = new SPChunkedStringBuffer(html))
			{
				WpHelper.RenderHtmlWithWebParts(output, bufHtml);
				return;
			}
		}
		output.Write(html);
	}

	protected override void RenderFieldForDisplay(HtmlTextWriter output)
	{
		SPFieldMultiLineText sPFieldMultiLineText = (SPFieldMultiLineText)Field;
		if (sPFieldMultiLineText == null)
		{
			return;
		}
		if (sPFieldMultiLineText.WikiLinking && base.ItemContext.IsCurrentItemVersion)
		{
			output.Write("<div class=\"ms-wikicontent ms-rtestate-field\" style=\"padding-right: 10px\"");
			if (!string.IsNullOrEmpty(sPFieldMultiLineText.Direction) && !sPFieldMultiLineText.Direction.Equals("none", StringComparison.OrdinalIgnoreCase))
			{
				output.Write(" dir=\"" + sPFieldMultiLineText.Direction + "\"");
			}
			output.Write(">");
			using (SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer())
			{
				if (WpHelper.MayHaveWebParts)
				{
					sPFieldMultiLineText.GetFieldValueAsHtmlInternal(ItemFieldValue, ListItem, sPChunkedStringBuffer);
					WpHelper.RenderHtmlWithWebParts(output, sPChunkedStringBuffer);
				}
				else
				{
					sPFieldMultiLineText.GetFieldValueAsHtmlInternal(ItemFieldValue, ListItem, sPChunkedStringBuffer);
					sPChunkedStringBuffer.WriteTo(output);
				}
			}
			output.Write("</div>");
		}
		else
		{
			output.Write("<div class=\"ms-rtestate-field\">");
			base.RenderFieldForDisplay(output);
			output.Write("</div>");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (base.ControlMode != SPControlMode.Display && Field != null && base.HandleTextField)
		{
			hiddenInput = (HtmlInputHidden)TemplateContainer.FindControl("TextField_spSave");
			if (hiddenInput != null)
			{
				hiddenInput.Value = string.Empty;
			}
		}
	}
}
