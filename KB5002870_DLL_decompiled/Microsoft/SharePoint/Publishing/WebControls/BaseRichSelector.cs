using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class BaseRichSelector : WebControl, INamingContainer, IPostBackDataHandler
{
	internal const string SelectorTypeImage = "Image";

	internal const string SelectorTypeLink = "Link";

	internal const string DefaultAssetLocationParam = "DefaultAssetLocation";

	internal const string DefaultAssetImageLocationParam = "DefaultAssetImageLocation";

	private const string MyConstSelectorToolbarBeginHtml = "<div class=\"ms-toolbarContainer\">";

	private const string MyConstSelectorToolbarSeparatorHtml = "";

	private const string MyConstSelectorToolbarEndHtml = "<div style=\"clear:both\"></div></div>";

	private const string MyConstAssetDisplayBeginingHtml = "<div height=\"100%\" width=\"100%\" style=\"padding:4px\">";

	private const string MyConstAssetDisplayEndingHtml = "</div>";

	private const string MyConstEmptyPanelHtmlFormat = "<div height=\"100%\" width=\"100%\" class=\"ms-selectorlink\" style=\"padding:4px\" align=\"center\" valign=\"center\"><A href=\"#\" title=\"{2}\" ID=\"{0}____AddAssetPromptLink\" class=\"ms-toolbar ms-selectorlink\" SelectorID=\"{0}\" onclick=\"{3}\">{1}</a></div>";

	private const string MyConstEmptyPanelHtmlFormat15 = "<div height=\"100%\" width=\"100%\" style=\"padding:4px\" align=\"center\" valign=\"center\"><A href=\"#\" title=\"{2}\" ID=\"{0}____AddAssetPromptLink\" SelectorID=\"{0}\" onclick=\"{3}\">{1}</a></div>";

	private BaseRichField field;

	private string mylclDefaultAssetLocation;

	private string mylclDefaultAssetImageLocation;

	private HtmlValidationContext mylclValidationContext = new HtmlValidationContext();

	private HtmlGenericControl mylclAssetSelectedPanel = new HtmlGenericControl("SPAN");

	internal HtmlGenericControl mylclEmptyPanel = new HtmlGenericControl("SPAN");

	private SelectorToolbarButton insertAssetButton;

	private SelectorToolbarButton clearAssetButton;

	internal RepeatedControls selectorToolbar;

	public BaseRichField Field
	{
		get
		{
			return field;
		}
		set
		{
			field = value;
		}
	}

	[Browsable(true)]
	public string DefaultAssetLocation
	{
		get
		{
			return mylclDefaultAssetLocation;
		}
		set
		{
			mylclDefaultAssetLocation = value;
		}
	}

	[Browsable(true)]
	public string DefaultAssetImageLocation
	{
		get
		{
			return mylclDefaultAssetImageLocation;
		}
		set
		{
			mylclDefaultAssetImageLocation = value;
		}
	}

	internal HtmlValidationContext ValidationContext
	{
		get
		{
			if (Field != null)
			{
				return Field.ValidationContext;
			}
			if (mylclValidationContext == null)
			{
				mylclValidationContext = new HtmlValidationContext();
			}
			return mylclValidationContext;
		}
	}

	public abstract HtmlTagValue Value { get; set; }

	public abstract Control DisplayControl { get; }

	private bool hasSelectedAsset => !string.IsNullOrEmpty(Value.ToString());

	protected abstract string SelectorTypeString { get; }

	protected abstract string AssetInsertButtonImageUrl { get; }

	protected abstract string AssetRemoveButtonImageUrl { get; }

	protected abstract string EmptyPanelPromptString { get; }

	protected abstract string InsertButtonText { get; }

	protected abstract string InsertButtonTooltip { get; }

	private string ClientIDAssetText
	{
		get
		{
			EnsureChildControls();
			return UniqueID;
		}
	}

	internal string ClientIDEmptyPanel
	{
		get
		{
			EnsureChildControls();
			return mylclEmptyPanel.ClientID;
		}
	}

	private string ClientIDValContext
	{
		get
		{
			EnsureChildControls();
			return UniqueID + "__ValContext";
		}
	}

	internal string ClientIDAssetSelectedPanel
	{
		get
		{
			EnsureChildControls();
			return mylclAssetSelectedPanel.ClientID;
		}
	}

	private string ClientIDDisplayControl
	{
		get
		{
			EnsureChildControls();
			return DisplayControl.ClientID;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool LoadPostData(string postDataKey, NameValueCollection values)
	{
		CommonUtilities.ConfirmNotNull(values, "values");
		string packedAttributeString = Value.PackedAttributeString;
		string text = values[postDataKey];
		Value.PackedAttributeString = text;
		return !packedAttributeString.Equals(text);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostDataChangedEvent()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		RegisterGlobalClientScripts();
		base.OnLoad(e);
		CssRegistration.Register("Themable/portal.css");
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<div id=\"" + ClientID + "__ControlWrapper_" + GetType().Name + "\" style=\"display:inline\">");
		base.Render(output);
		output.Write("</div>");
	}

	internal static string javascriptVariableString(string varName, string varValue, bool declareVar)
	{
		string format = "\n{2} {0} = {1};";
		return string.Format(CultureInfo.InvariantCulture, format, new object[3]
		{
			varName,
			"\"" + SPEncode.ScriptEncode(varValue) + "\"",
			declareVar ? "var" : string.Empty
		});
	}

	internal static void UpdateHtmlControl(HtmlControl link, string emptyPanelClientId, string displayClientId)
	{
		if (GetVersion() >= 4)
		{
			link.Attributes["EmptyPanelId"] = emptyPanelClientId;
			link.Attributes["DisplayPanelId"] = displayClientId;
			link.Attributes["class"] += " ms-rtestate-write";
			link.Attributes["ContentEditable"] = "true";
			link.Attributes["AllowFonts"] = "False";
			link.Attributes["AllowReusableContent"] = "False";
			link.Attributes["AllowHeadings"] = "False";
			link.Attributes["AllowHyperlinks"] = "True";
			link.Attributes["AllowImages"] = "False";
			link.Attributes["AllowLists"] = "False";
			link.Attributes["AllowTables"] = "False";
			link.Attributes["AllowTextMarkup"] = "False";
			link.Attributes["AllowEmbedding"] = "False";
			link.Attributes["AllowHtmlSourceEditing"] = "False";
			link.Attributes["AllowStyles"] = "False";
			link.Attributes["AllowTableStyles"] = "False";
			link.Attributes["AllowImageStyles"] = "False";
			link.Attributes["AllowStandardFonts"] = "False";
			link.Attributes["AllowThemeFonts"] = "False";
			link.Attributes["AllowFontsMenu"] = "False";
			link.Attributes["AllowParagraphFormatting"] = "False";
			link.Attributes["AllowImageFormatting"] = "False";
			link.Attributes["AllowImagePositioning"] = "False";
			link.Attributes["AllowFontColorsMenu"] = "False";
			link.Attributes["AllowFontSizesMenu"] = "False";
			link.Attributes["AllowInsert"] = "False";
			link.Attributes["AllowDragDrop"] = "True";
			link.Attributes["UseInlineStyle"] = "True";
			link.Attributes["DisableCustomStyles"] = "True";
			link.Attributes["DisableBasicFormattingButtons"] = "True";
		}
	}

	internal void RegisterGlobalClientScripts()
	{
		SiteAdminUrls.RegisterClientScriptInclude("AssetPickers.js", Page);
		SiteAdminUrls.RegisterClientScriptInclude("SelectorControls.js", Page);
	}

	internal static int GetVersion()
	{
		return SPContext.Current.Web.UIVersion;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		switch (GetVersion())
		{
		case 1:
		case 2:
		case 3:
			AddAssetToolbar();
			AddDisplayControl();
			AddEmptyPanelControl();
			break;
		default:
			AddEmptyPanelControl();
			AddDisplayControl();
			RegisterScriptV4();
			HtmlEditor.RegisterRichTextTabs(Page);
			break;
		}
		base.CreateChildControls();
	}

	private void RegisterScriptV4()
	{
		HtmlEditor.DownloadPubRteFilesOnDemand(Page);
		SPPageContentManager.RegisterOnSubmitStatement(Page, typeof(BaseRichSelector), ClientID, "ASO_TransferAssetV4('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "');");
	}

	private void AddDisplayControl()
	{
		mylclAssetSelectedPanel.ID = "AssetSelectedPanel";
		mylclAssetSelectedPanel.Style["display"] = (hasSelectedAsset ? "inline" : "none");
		Controls.Add(mylclAssetSelectedPanel);
		mylclAssetSelectedPanel.Controls.Add(new LiteralControl(getAssetDisplayBeginingHtml()));
		mylclAssetSelectedPanel.Controls.Add(DisplayControl);
		mylclAssetSelectedPanel.Controls.Add(new LiteralControl(getAssetDisplayEndingHtml()));
	}

	private void AddEmptyPanelControl()
	{
		mylclEmptyPanel.ID = "EmptyPanel";
		mylclEmptyPanel.Style["display"] = (hasSelectedAsset ? "none" : "inline");
		Controls.Add(mylclEmptyPanel);
		mylclEmptyPanel.Controls.Add(new LiteralControl(getEmptyPanelHtml()));
	}

	private void AddAssetToolbar()
	{
		Controls.Add(getAssetToolbar());
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		SPPageContentManager.RegisterStartupScript(Page, GetType(), UniqueID + "__SelectorCode", getLocalSelectorScriptCode());
		string text = string.Empty;
		if (Value != null)
		{
			text = Value.PackedAttributeString;
		}
		SPPageContentManager.RegisterHiddenField(Page, UniqueID, text);
		SPPageContentManager.RegisterHiddenField(Page, UniqueID + "__ValContext", ValidationContext.SerializedValidationSettings);
		base.OnPreRender(e);
	}

	private Control getAssetToolbar()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		selectorToolbar = new RepeatedControls();
		selectorToolbar.HeaderHtml = "<div class=\"ms-toolbarContainer\">";
		selectorToolbar.FooterHtml = "<div style=\"clear:both\"></div></div>";
		selectorToolbar.SeparatorHtml = "";
		insertAssetButton = new SelectorToolbarButton();
		insertAssetButton.ID = "InsertAsset";
		insertAssetButton.SelectorClientID = ClientID;
		insertAssetButton.ImageUrl = AssetInsertButtonImageUrl;
		insertAssetButton.ButtonText = InsertButtonText;
		insertAssetButton.ToolTip = InsertButtonTooltip;
		insertAssetButton.ActionUrl = getOnClickInsertAssetScript();
		((Control)(object)selectorToolbar).Controls.Add(insertAssetButton);
		clearAssetButton = new SelectorToolbarButton();
		clearAssetButton.ID = "ClearAsset";
		clearAssetButton.SelectorClientID = ClientID;
		clearAssetButton.ImageUrl = AssetRemoveButtonImageUrl;
		SelectorToolbarButton selectorToolbarButton = clearAssetButton;
		string buttonText = (clearAssetButton.ToolTip = Resources.GetString("FieldSelectorControlsClearAssetButtonText"));
		selectorToolbarButton.ButtonText = buttonText;
		clearAssetButton.ActionUrl = getOnClickClearAssetScript();
		((Control)(object)selectorToolbar).Controls.Add(clearAssetButton);
		return (Control)(object)selectorToolbar;
	}

	private string getAssetDisplayBeginingHtml()
	{
		return "<div height=\"100%\" width=\"100%\" style=\"padding:4px\">";
	}

	private string getAssetDisplayEndingHtml()
	{
		return "</div>";
	}

	private string getOnClickInsertAssetScript()
	{
		if (GetVersion() <= 3)
		{
			return getOnClickScript("ASO_ClickInsertAsset");
		}
		return getOnClickScript("ASO_ClickInsertAssetV4");
	}

	private string getOnClickClearAssetScript()
	{
		return getOnClickScript("ASO_ClickClearAsset");
	}

	private string getOnClickScript(string scriptFunctionName)
	{
		return scriptFunctionName + "('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "'); return false;";
	}

	private string getEmptyPanelHtml()
	{
		string format = (SPUtility.IsCompatibilityLevel15Up ? "<div height=\"100%\" width=\"100%\" style=\"padding:4px\" align=\"center\" valign=\"center\"><A href=\"#\" title=\"{2}\" ID=\"{0}____AddAssetPromptLink\" SelectorID=\"{0}\" onclick=\"{3}\">{1}</a></div>" : "<div height=\"100%\" width=\"100%\" class=\"ms-selectorlink\" style=\"padding:4px\" align=\"center\" valign=\"center\"><A href=\"#\" title=\"{2}\" ID=\"{0}____AddAssetPromptLink\" class=\"ms-toolbar ms-selectorlink\" SelectorID=\"{0}\" onclick=\"{3}\">{1}</a></div>");
		return string.Format(CultureInfo.InvariantCulture, format, ClientID, EmptyPanelPromptString, InsertButtonTooltip, getOnClickInsertAssetScript());
	}

	private string getLocalSelectorScriptCode()
	{
		string format = "\n\nwith(\n new AssetSelector(\n   new AssetPickerConfig({0}),\n   new {1}Asset(\"\"),\n   \"{1}\") )\n";
		string text = string.Format(CultureInfo.InvariantCulture, format, new object[2]
		{
			"\"" + SPEncode.ScriptEncode(ClientID) + "\"",
			SelectorTypeString
		});
		text += "{\n";
		text += javascriptVariableString("AssetTextInputFieldClientID", ClientIDAssetText, declareVar: false);
		text += javascriptVariableString("EmptyPanelClientID", ClientIDEmptyPanel, declareVar: false);
		text += javascriptVariableString("AssetSelectedPanelClientID", ClientIDAssetSelectedPanel, declareVar: false);
		text += javascriptVariableString("DisplaySpanClientID", ClientIDDisplayControl, declareVar: false);
		text += javascriptVariableString("ValContextID", ClientIDValContext, declareVar: false);
		text += javascriptVariableString("Config.DefaultAssetLocation", DefaultAssetLocation, declareVar: false);
		text += javascriptVariableString("Config.DefaultAssetImageLocation", DefaultAssetImageLocation, declareVar: false);
		text += javascriptVariableString("Config.CurrentWebBaseUrl", SiteAdminUrls.GetServerRelativeWebUrl(encodeUrlPath: true), declareVar: false);
		if (!ValidationContext.AllowHyperlinks)
		{
			text += javascriptVariableString("Config.ManageHyperlink", "false", declareVar: false);
		}
		if (ValidationContext.RestrictUrlsToSiteCollection)
		{
			text += javascriptVariableString("Config.AllowExternalUrls", "false", declareVar: false);
		}
		return text + "\n InitializeSelectorControl();\n}";
	}
}
