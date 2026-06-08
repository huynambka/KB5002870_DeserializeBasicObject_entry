using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ValidationProperty("AssetUrl")]
public sealed class AssetUrlSelector : WebControl, INamingContainer, IPostBackEventHandler, ICompositeInputControl
{
	private const string CssLaunchButton = "ms-ButtonHeightWidth";

	private const string CssLaunchImageButton = "ms-assetpicker-imagebutton";

	private const string ControlBeginMarkup = "<NOBR>";

	private const string ControlMiddleMarkup = "&nbsp;";

	private const string ControlEndMarkup = "</NOBR>";

	private string cssTextBox = "ms-input";

	private int maxLength;

	private string defaultOpenLocationUrl;

	private bool autoPostBack;

	private bool useImageAssetPicker;

	private bool defaultToLastUsedLocation = true;

	private bool displayLookInSection = true;

	private bool decodeUrlPath = true;

	private ButtonType buttonType;

	private string msaaName;

	private InputFormTextBox textBox;

	private IButtonControl pickerButtonControl;

	private InputFormCustomValidator customUrlValidator;

	private Unit textBoxWidth;

	private bool assetUrlTextBoxVisible = true;

	private bool assetPickerButtonVisible = true;

	private string assetUrlClientID = string.Empty;

	private string assetTextClientID = string.Empty;

	private string clientCallback = string.Empty;

	private bool assetPickerConfigScriptIsRegistered;

	public ButtonType ButtonType
	{
		get
		{
			return buttonType;
		}
		set
		{
			if (pickerButtonControl != null)
			{
				throw new InvalidOperationException();
			}
			if (value != ButtonType.Button && value != ButtonType.Image)
			{
				throw new InvalidOperationException();
			}
			buttonType = value;
		}
	}

	public string CssTextBox
	{
		get
		{
			return cssTextBox;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				cssTextBox = value;
			}
		}
	}

	public int MaxLength
	{
		get
		{
			return maxLength;
		}
		set
		{
			maxLength = value;
		}
	}

	public string PickerButtonImage
	{
		get
		{
			if (ViewState["PickerButtonImage"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["PickerButtonImage"] = value;
		}
	}

	public string PickerButtonText
	{
		get
		{
			if (ViewState["PickerButtonText"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["PickerButtonText"] = value;
		}
	}

	public Unit PickerTextBoxWidth
	{
		get
		{
			return textBoxWidth;
		}
		set
		{
			textBoxWidth = value;
		}
	}

	public string AccessibilityName
	{
		get
		{
			return msaaName;
		}
		set
		{
			msaaName = value;
		}
	}

	public bool UseImageAssetPicker
	{
		get
		{
			return useImageAssetPicker;
		}
		set
		{
			useImageAssetPicker = value;
		}
	}

	public bool DisplayLookInSection
	{
		get
		{
			return displayLookInSection;
		}
		set
		{
			displayLookInSection = value;
		}
	}

	public bool DefaultToLastUsedLocation
	{
		get
		{
			return defaultToLastUsedLocation;
		}
		set
		{
			defaultToLastUsedLocation = value;
		}
	}

	public bool DecodeUrlPath
	{
		get
		{
			return decodeUrlPath;
		}
		set
		{
			decodeUrlPath = value;
		}
	}

	public bool AssetUrlTextBoxVisible
	{
		get
		{
			return assetUrlTextBoxVisible;
		}
		set
		{
			assetUrlTextBoxVisible = value;
		}
	}

	public bool AssetPickerButtonVisible
	{
		get
		{
			return assetPickerButtonVisible;
		}
		set
		{
			assetPickerButtonVisible = value;
		}
	}

	public string AssetUrlClientID
	{
		get
		{
			return assetUrlClientID;
		}
		set
		{
			assetUrlClientID = value;
		}
	}

	public string AssetTextClientID
	{
		get
		{
			return assetTextClientID;
		}
		set
		{
			assetTextClientID = value;
		}
	}

	public bool IsUrlRequired
	{
		get
		{
			if (ViewState["IsUrlRequired"] == null)
			{
				return false;
			}
			return (bool)ViewState["IsUrlRequired"];
		}
		set
		{
			ViewState["IsUrlRequired"] = value;
		}
	}

	public bool ValidateUrl
	{
		get
		{
			if (ViewState["ValidateUrl"] == null)
			{
				return false;
			}
			return (bool)ViewState["ValidateUrl"];
		}
		set
		{
			ViewState["ValidateUrl"] = value;
		}
	}

	public string OverrideDialogImageUrl
	{
		get
		{
			if (ViewState["OverrideDialogImageUrl"] == null)
			{
				return string.Empty;
			}
			return (string)ViewState["OverrideDialogImageUrl"];
		}
		set
		{
			ViewState["OverrideDialogImageUrl"] = value;
		}
	}

	public string OverrideDialogFeatures
	{
		get
		{
			if (ViewState["OverrideDialogFeatures"] == null)
			{
				return string.Empty;
			}
			return (string)ViewState["OverrideDialogFeatures"];
		}
		set
		{
			ViewState["OverrideDialogFeatures"] = value;
		}
	}

	public string OverrideDialogTitle
	{
		get
		{
			if (ViewState["OverrideDialogTitle"] == null)
			{
				return string.Empty;
			}
			return (string)ViewState["OverrideDialogTitle"];
		}
		set
		{
			ViewState["OverrideDialogTitle"] = value;
		}
	}

	public string OverrideDialogDescription
	{
		get
		{
			if (ViewState["OverrideDialogDescription"] == null)
			{
				return string.Empty;
			}
			return (string)ViewState["OverrideDialogDescription"];
		}
		set
		{
			ViewState["OverrideDialogDescription"] = value;
		}
	}

	public bool AllowExternalUrls
	{
		get
		{
			if (ViewState["AllowExternalUrls"] == null)
			{
				return true;
			}
			return (bool)ViewState["AllowExternalUrls"];
		}
		set
		{
			ViewState["AllowExternalUrls"] = value;
		}
	}

	public string AssetUrl
	{
		get
		{
			EnsureChildControls();
			if (DecodeUrlPath)
			{
				return SPHttpUtility.UrlPathDecode(UserInputUrl, true);
			}
			return UserInputUrl;
		}
		set
		{
			EnsureChildControls();
			UserInputUrl = value;
		}
	}

	private string UserInputUrl
	{
		get
		{
			EnsureChildControls();
			if (textBox != null)
			{
				return ((TextBox)(object)textBox).Text;
			}
			return string.Empty;
		}
		set
		{
			EnsureChildControls();
			if (textBox != null)
			{
				((TextBox)(object)textBox).Text = value;
			}
		}
	}

	public string ClientCallback
	{
		get
		{
			return clientCallback;
		}
		set
		{
			clientCallback = value;
		}
	}

	public string DefaultOpenLocationUrl
	{
		get
		{
			if (string.IsNullOrEmpty(defaultOpenLocationUrl) && HttpContext.Current != null)
			{
				if (UseImageAssetPicker)
				{
					return HttpContext.Current.Request.QueryString["DefaultAssetImageLocation"];
				}
				return HttpContext.Current.Request.QueryString["DefaultAssetLocation"];
			}
			return defaultOpenLocationUrl;
		}
		set
		{
			defaultOpenLocationUrl = value;
		}
	}

	public bool AutoPostBack
	{
		get
		{
			return autoPostBack;
		}
		set
		{
			autoPostBack = value;
		}
	}

	private WebControl PickerButton => (WebControl)pickerButtonControl;

	public Control PrimaryInputControl
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			EnsureChildControls();
			if (textBox != null)
			{
				return (Control)(object)textBox;
			}
			return null;
		}
	}

	public event EventHandler AssetUrlChanged;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		addUIControlChildren();
		addValidatorChildren();
	}

	private void addUIControlChildren()
	{
		createTextBox();
		createPickerButton();
		if (AssetUrlTextBoxVisible || AssetPickerButtonVisible)
		{
			Controls.Add(new LiteralControl("<NOBR>"));
		}
		Controls.Add((Control)(object)textBox);
		if (AssetUrlTextBoxVisible && string.IsNullOrEmpty(AssetUrlClientID))
		{
			AssetUrlClientID = ((Control)(object)textBox).ClientID;
		}
		if (AssetUrlTextBoxVisible && AssetPickerButtonVisible)
		{
			Controls.Add(new LiteralControl("&nbsp;"));
		}
		Controls.Add((Control)pickerButtonControl);
		if (AssetUrlTextBoxVisible || AssetPickerButtonVisible)
		{
			Controls.Add(new LiteralControl("</NOBR>"));
		}
	}

	private void createTextBox()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		textBox = new InputFormTextBox();
		((Control)(object)textBox).ID = "AssetUrlInput";
		((TextBox)(object)textBox).TextChanged += delegate
		{
			OnAssetUrlChanged(new EventArgs());
		};
		((WebControl)(object)textBox).Attributes["dir"] = "ltr";
		((WebControl)(object)textBox).Attributes["Size"] = "35";
		((WebControl)(object)textBox).Attributes["excludeFromSpellCheck"] = "true";
		((WebControl)(object)textBox).CssClass = CssTextBox;
		if (maxLength > 0)
		{
			((TextBox)(object)textBox).MaxLength = maxLength;
		}
		((Control)(object)textBox).Visible = AssetUrlTextBoxVisible;
	}

	private void createPickerButton()
	{
		if (ButtonType == ButtonType.Button)
		{
			Button button = new Button();
			button.UseSubmitBehavior = false;
			button.CssClass = "ms-ButtonHeightWidth";
			button.ID = "PickerLaunchButton";
			button.UseSubmitBehavior = false;
			button.Visible = AssetPickerButtonVisible;
			pickerButtonControl = button;
		}
		else
		{
			if (ButtonType != ButtonType.Image)
			{
				throw new InvalidOperationException();
			}
			ImageButton imageButton = new ImageButton();
			imageButton.ImageUrl = "/_layouts/images/ListPicker.gif";
			imageButton.CssClass = "ms-assetpicker-imagebutton";
			imageButton.ID = "PickerLaunchButton";
			imageButton.Visible = AssetPickerButtonVisible;
			imageButton.ToolTip = Resources.GetString("AssetUrlSelectorBrowseButtonText");
			pickerButtonControl = imageButton;
		}
		pickerButtonControl.Text = Resources.GetString("AssetUrlSelectorBrowseButtonText");
	}

	private void addValidatorChildren()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		if (ValidateUrl)
		{
			customUrlValidator = new InputFormCustomValidator();
			((Control)(object)customUrlValidator).ID = "UrlValidator";
			((BaseValidator)(object)customUrlValidator).EnableClientScript = false;
			((BaseValidator)(object)customUrlValidator).Display = ValidatorDisplay.Dynamic;
			((WebControl)(object)customUrlValidator).CssClass = "ms-formvalidation";
			((BaseValidator)(object)customUrlValidator).ControlToValidate = ((Control)(object)textBox).ID;
			((CustomValidator)(object)customUrlValidator).ServerValidate += UrlValidationEventHandler;
			((BaseValidator)(object)customUrlValidator).ErrorMessage = SPHttpUtility.NoEncode(Resources.GetString("AssetPickerDialogInvalidUrlErrorMessageText"));
			Controls.Add((Control)(object)customUrlValidator);
			if (IsUrlRequired)
			{
				RequiredFieldValidator requiredFieldValidator = new RequiredFieldValidator();
				requiredFieldValidator.ID = "UrlRequiredValidator";
				requiredFieldValidator.EnableClientScript = false;
				requiredFieldValidator.Display = ValidatorDisplay.Dynamic;
				requiredFieldValidator.CssClass = "ms-formvalidation";
				requiredFieldValidator.ControlToValidate = ((Control)(object)textBox).ID;
				requiredFieldValidator.ErrorMessage = "<br/>" + SPHttpUtility.NoEncode(Resources.GetString("AssetPickerDialogUrlRequiredErrorMessageText"));
				Controls.Add(requiredFieldValidator);
			}
		}
	}

	private void UrlValidationEventHandler(object sender, ServerValidateEventArgs eventArgs)
	{
		string value = eventArgs.Value;
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		if (!CommonUtilities.IsLinkUrlValid(value))
		{
			eventArgs.IsValid = false;
			((BaseValidator)(object)customUrlValidator).ErrorMessage = SPHttpUtility.NoEncode(Resources.GetString("AssetPickerDialogInvalidUrlErrorMessageText"));
			return;
		}
		HtmlValidationContext htmlValidationContext = new HtmlValidationContext();
		htmlValidationContext.SetDefaultLinkValueConstraints();
		if (!AllowExternalUrls)
		{
			htmlValidationContext.RestrictUrlsToSiteCollection = true;
			htmlValidationContext.GuidOfThisSiteCollection = BaseRichField.DefaultValidSiteId(SPControl.GetContextSite(Context));
		}
		LinkFieldValue linkFieldValue = new LinkFieldValue();
		linkFieldValue.NavigateUrl = value;
		bool tagsWereDropped = false;
		bool urlsWereDropped = false;
		htmlValidationContext.ValidateLinkValue(linkFieldValue, out tagsWereDropped, out urlsWereDropped);
		if (urlsWereDropped)
		{
			eventArgs.IsValid = false;
			if (!AllowExternalUrls)
			{
				((BaseValidator)(object)customUrlValidator).ErrorMessage = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Resources.GetString("AssetUrlSelectorExternalUrlsValidationError"));
			}
			else
			{
				((BaseValidator)(object)customUrlValidator).ErrorMessage = SPHttpUtility.NoEncode(Resources.GetString("AssetPickerDialogInvalidUrlErrorMessageText"));
			}
		}
	}

	private void OnAssetUrlChanged(EventArgs e)
	{
		if (this.AssetUrlChanged != null)
		{
			this.AssetUrlChanged(this, e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		CssRegistration.Register("Themable/portal.css");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		EnsureChildControls();
		if (textBox != null)
		{
			((TextBox)(object)textBox).AutoPostBack = autoPostBack;
			((WebControl)(object)textBox).Width = ((PickerTextBoxWidth.Value != 0.0) ? PickerTextBoxWidth : Width);
			((TextBox)(object)textBox).Text = ((AssetUrl == null) ? string.Empty : AssetUrl);
			string text = ((!string.IsNullOrEmpty(ToolTip)) ? ToolTip : (string.IsNullOrEmpty(AccessibilityName) ? Resources.GetString("AssetPickerDialogAssetTitle") : null));
			if (!string.IsNullOrEmpty(text))
			{
				((WebControl)(object)textBox).ToolTip = text;
			}
		}
		if (PickerButton != null)
		{
			PickerButton.Attributes["onclick"] = GetClientLaunchPickerReference() + "; return false; ";
		}
		if (pickerButtonControl is ImageButton imageButton && !string.IsNullOrEmpty(PickerButtonImage))
		{
			imageButton.ImageUrl = PickerButtonImage;
		}
		if (pickerButtonControl != null && !string.IsNullOrEmpty(PickerButtonText))
		{
			pickerButtonControl.Text = SPHttpUtility.HtmlEncode(PickerButtonText);
		}
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderContents(HtmlTextWriter writer)
	{
		if (!string.IsNullOrEmpty(AccessibilityName))
		{
			string format = "<label style=\"DISPLAY: none;\" for=\"{0}\">{1}</label>";
			string text = string.Format(CultureInfo.InvariantCulture, format, new object[2]
			{
				PrimaryInputControl.ClientID,
				SPHttpUtility.HtmlEncode(AccessibilityName)
			});
			writer.Write(SPHttpUtility.NoEncode(text));
		}
		base.RenderContents(writer);
	}

	public string GetClientLaunchPickerReference()
	{
		string currentAssetUrl = ((string.IsNullOrEmpty(DefaultOpenLocationUrl) || !string.IsNullOrEmpty(AssetUrl) || DefaultToLastUsedLocation) ? null : string.Format(CultureInfo.InvariantCulture, "'{0}'", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode((string)SPUrlExpressionBuilder.EvaluateUrlExpression(DefaultOpenLocationUrl)) }));
		return GetClientLaunchPickerReference(currentAssetUrl);
	}

	public string GetClientLaunchPickerReference(string currentAssetUrl)
	{
		RegisterAssetPickerConfigScript();
		if (string.IsNullOrEmpty(currentAssetUrl))
		{
			return "APD_LaunchAssetPickerUseConfigCurrentUrl( '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "' )";
		}
		return "APD_LaunchAssetPicker( " + SPHttpUtility.NoEncode(currentAssetUrl) + ", '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "' )";
	}

	private void EnsureUniqueClientID()
	{
		if (!assetPickerConfigScriptIsRegistered && SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(AssetUrlSelector), ClientID))
		{
			ID = Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture);
		}
	}

	private void RegisterAssetPickerConfigScript()
	{
		if (!assetPickerConfigScriptIsRegistered)
		{
			EnsureUniqueClientID();
			SiteAdminUrls.RegisterClientScriptInclude("AssetPickers.js", Page);
			StringBuilder stringBuilder = new StringBuilder(255);
			stringBuilder.Append("with(new AssetPickerConfig(\"");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID));
			stringBuilder.Append("\"))\r\n{\r\n    ");
			stringBuilder.Append(UseImageAssetPicker ? "DefaultAssetImageLocation" : "DefaultAssetLocation");
			stringBuilder.Append("='");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(DefaultOpenLocationUrl));
			stringBuilder.Append("';\r\n    CurrentWebBaseUrl='");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SiteAdminUrls.GetServerRelativeWebUrl(encodeUrlPath: true)));
			stringBuilder.Append("';\n");
			stringBuilder.Append(" OverrideDialogFeatures=");
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				stringBuilder.Append(SPHttpUtility.AddQuote(SPHttpUtility.EcmaScriptStringLiteralEncode(OverrideDialogFeatures)));
			}
			else
			{
				string text = (string.IsNullOrEmpty(OverrideDialogFeatures) ? "null" : OverrideDialogFeatures);
				stringBuilder.Append(SPHttpUtility.NoEncode(text));
			}
			stringBuilder.Append(";\n OverrideDialogTitle='");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(OverrideDialogTitle));
			stringBuilder.Append("';\n OverrideDialogDesc='");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(OverrideDialogDescription));
			stringBuilder.Append("';\n OverrideDialogImageUrl='");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(OverrideDialogImageUrl));
			stringBuilder.Append("';\n AssetUrlClientID='");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(AssetUrlClientID));
			stringBuilder.Append("';\n AssetTextClientID='");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(AssetTextClientID));
			stringBuilder.Append("';\n\n UseImageAssetPicker=");
			stringBuilder.Append(UseImageAssetPicker ? "true" : "false");
			stringBuilder.Append(";\n DefaultToLastUsedLocation=");
			stringBuilder.Append(DefaultToLastUsedLocation ? "true" : "false");
			stringBuilder.Append(";\n DisplayLookInSection=");
			stringBuilder.Append(DisplayLookInSection ? "true" : "false");
			stringBuilder.Append(";\n\n ReturnCallback = ");
			if (!string.IsNullOrEmpty(ClientCallback))
			{
				stringBuilder.Append(SPHttpUtility.NoEncode(ClientCallback));
			}
			else
			{
				stringBuilder.Append("null");
			}
			stringBuilder.Append(";");
			if (AutoPostBack)
			{
				stringBuilder.Append("\r\n\r\n    var oldUrl = GetCurrentAssetUrlValue();\r\n    var userReturnCallbackClientScript = ReturnCallback;\r\n\r\n    ReturnCallback = function(newAssetUrl, newAssetText, configObject, retVal)\r\n    {\r\n        if (!AP_IsEmpty(retVal))\r\n        {\r\n            if(typeof(userReturnCallbackClientScript) == 'function')\r\n            {\r\n                userReturnCallbackClientScript(newAssetUrl, newAssetText, configObject, retVal);\r\n            }\r\n        \r\n            if (retVal.AssetUrl != oldUrl)\r\n            {\r\n                ");
				PostBackOptions options = new PostBackOptions(this, "AssetUrlChanged", null, autoPostBack: true, requiresJavaScriptProtocol: false, trackFocus: true, clientSubmit: true, performValidation: true, null);
				stringBuilder.Append(Page.ClientScript.GetPostBackEventReference(options));
				stringBuilder.Append(";\r\n            }\r\n        }\r\n    }\r\n");
			}
			stringBuilder.Append("}");
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(AssetUrlSelector), ClientID, stringBuilder.ToString());
			assetPickerConfigScriptIsRegistered = true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		OnAssetUrlChanged(new EventArgs());
	}
}
