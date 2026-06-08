using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery;

internal class DiscoverySourceAdder : WebControl, INamingContainer
{
	private const string SourceAdderIdConstant = "__SOURCEADD";

	private const string SERVICE_URL = "/_vti_bin/DiscoveryInternalService.asmx";

	private Panel m_container;

	private TextBox m_textbox;

	private HiddenField m_validatedData;

	private HiddenField m_validatedDisplayString;

	private HtmlGenericControl m_errortext;

	private SourceValidation m_sourceValidation;

	private HtmlImage m_validatedImage;

	private bool m_previouslyValidated;

	public bool IsLocation { get; set; }

	public bool IsRequired { get; set; }

	public bool ValidateUniqueness { get; set; }

	public bool OnlyValidateHoldableSources { get; set; }

	public bool IsValid
	{
		get
		{
			EnsureValidated();
			return m_sourceValidation.IsValid;
		}
	}

	public bool PreviouslyValidated
	{
		get
		{
			if (m_sourceValidation == null)
			{
				if (!string.IsNullOrEmpty(m_validatedData.Value))
				{
					return m_validatedDisplayString.Value == m_textbox.Text;
				}
				return false;
			}
			return m_previouslyValidated;
		}
	}

	public string Value
	{
		get
		{
			if (!string.IsNullOrEmpty(m_validatedData.Value) && m_validatedDisplayString.Value == m_textbox.Text)
			{
				return m_validatedData.Value;
			}
			return m_textbox.Text;
		}
		set
		{
			m_textbox.Text = value;
		}
	}

	public string ContainerId
	{
		get
		{
			EnsureValidated();
			return m_sourceValidation.ContainerId;
		}
	}

	public SourceType SourceType
	{
		get
		{
			EnsureValidated();
			return m_sourceValidation.SourceType;
		}
	}

	public string SmtpAddress
	{
		get
		{
			EnsureValidated();
			return m_sourceValidation.SmtpAddress;
		}
	}

	public Guid SiteId
	{
		get
		{
			EnsureValidated();
			return m_sourceValidation.SiteId;
		}
	}

	public Guid WebId
	{
		get
		{
			EnsureValidated();
			return m_sourceValidation.WebId;
		}
	}

	public Guid FederationId
	{
		get
		{
			EnsureValidated();
			return m_sourceValidation.FederationId;
		}
	}

	public Guid ExternalFederationId
	{
		get
		{
			EnsureValidated();
			return m_sourceValidation.ExternalFederationId;
		}
	}

	public bool IsMembershipGroup
	{
		get
		{
			EnsureValidated();
			return m_sourceValidation.IsMembershipGroup;
		}
	}

	public string Title
	{
		get
		{
			EnsureValidated();
			return m_sourceValidation.Title;
		}
	}

	public bool IsTopLevelSiteCollection
	{
		get
		{
			EnsureValidated();
			return m_sourceValidation.IsTopLevelSiteCollection;
		}
	}

	internal SourceValidation SourceValidator
	{
		get
		{
			EnsureValidated();
			return m_sourceValidation;
		}
	}

	internal static Uri WebServiceUrl => new Uri(SPContext.Current.Web.Url + "/_vti_bin/DiscoveryInternalService.asmx");

	public override void RenderControl(HtmlTextWriter writer)
	{
		base.RenderControl(writer);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		htmlGenericControl.Attributes["class"] = "discovery-addsource-validation";
		m_validatedImage = new HtmlImage();
		m_validatedImage.Src = "/" + SPUtility.ContextLayoutsFolder + "/images/SourceValidated.png";
		m_validatedImage.Alt = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryValidated;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		m_validatedImage.Attributes["Title"] = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryValidated;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		htmlGenericControl.Controls.Add(m_validatedImage);
		Controls.Add(htmlGenericControl);
		m_container = new Panel();
		m_container.CssClass = "discovery-addsource-container";
		m_container.Attributes.Add("onkeydown", "javascript:return Discovery.SourceAdderControl.handleKeyDown(event, this, \"" + WebServiceUrl.AbsoluteUri + "\", " + (IsLocation ? "true" : "false") + ", " + (OnlyValidateHoldableSources ? "true" : "false") + ")");
		m_container.Attributes.Add("onkeypress", "javascript:return Discovery.SourceAdderControl.handleKeyDown(event, this, \"" + WebServiceUrl.AbsoluteUri + "\", " + (IsLocation ? "true" : "false") + ", " + (OnlyValidateHoldableSources ? "true" : "false") + ")");
		m_textbox = new TextBox();
		m_textbox.ClientIDMode = ClientIDMode.Static;
		m_textbox.ID = ID + "__SOURCEADD";
		m_textbox.Attributes["class"] = "discovery-text-input";
		m_validatedDisplayString = new HiddenField();
		m_container.Controls.Add(m_validatedDisplayString);
		m_validatedData = new HiddenField();
		m_container.Controls.Add(m_validatedData);
		m_container.Controls.Add(m_textbox);
		HtmlImage htmlImage = new HtmlImage();
		htmlImage.Attributes["onClick"] = "javascript:Discovery.SourceAdderControl.validateControl(this.parentNode, \"" + WebServiceUrl.AbsoluteUri + "\", " + (IsLocation ? "true" : "false") + ", " + (OnlyValidateHoldableSources ? "true" : "false") + ")";
		htmlImage.Attributes["onkeypress"] = "javascript:Discovery.SourceAdderControl.handleEnterPressed(event, this)";
		htmlImage.Attributes["onkeydown"] = "javascript:Discovery.SourceAdderControl.handleEnterPressed(event, this)";
		htmlImage.Attributes["tabIndex"] = "0";
		htmlImage.Attributes["class"] = "discovery-addsource-validatebutton";
		if (IsLocation)
		{
			htmlImage.Src = "/" + SPUtility.ContextLayoutsFolder + "/images/LocationValidate.png";
			htmlImage.Alt = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryValidateAltText;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			htmlImage.Attributes["Title"] = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryValidateAltText;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			m_container.Controls.Add(htmlImage);
		}
		else
		{
			htmlImage.Alt = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryMailboxValidateAltText;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			htmlImage.Attributes["Title"] = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryMailboxValidateAltText;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			htmlImage.Src = "/" + SPUtility.ContextLayoutsFolder + "/images/checknames.png";
			m_container.Controls.Add(htmlImage);
			HtmlImage htmlImage2 = new HtmlImage();
			htmlImage2.Src = "/" + SPUtility.ContextLayoutsFolder + "/images/addressbook.gif";
			htmlImage2.Attributes["class"] = "discovery-addsource-validatebutton";
			htmlImage2.Attributes["tabIndex"] = "0";
			htmlImage2.Alt = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryBrowseAltText;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			htmlImage2.Attributes["Title"] = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryBrowseAltText;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			htmlImage2.Attributes["onkeypress"] = "javascript:Discovery.SourceAdderControl.handleEnterPressed(event, this)";
			htmlImage2.Attributes["onkeydown"] = "javascript:Discovery.SourceAdderControl.handleEnterPressed(event, this)";
			htmlImage2.Attributes["onClick"] = "javascript:Discovery.SourceAdderControl.openBrowseDialog('" + m_textbox.ClientID + "', \"" + SPUtility.GetWebLayoutsFolder(SPContext.Current.Web) + "ExchangeBrowser.aspx\");";
			htmlImage2.Attributes["onkeypress"] = "javascript:Discovery.SourceAdderControl.handleEnterPressed(event, this)";
			m_container.Controls.Add(htmlImage2);
		}
		m_errortext = new HtmlGenericControl("DIV");
		m_errortext.Attributes["class"] = "ms-hide";
		m_container.Controls.Add(m_errortext);
		Controls.Add(m_container);
		CssRegistration.Register("EDiscovery.css");
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!Page.IsPostBack)
		{
			m_validatedImage.Attributes["Class"] = "ms-hide";
		}
		else if (IsValid && !string.IsNullOrEmpty(SourceValidator.ContainerId))
		{
			m_validatedDisplayString.Value = SourceValidator.Title;
			m_validatedData.Value = SourceValidator.DisplayId;
			m_validatedImage.Attributes["Class"] = string.Empty;
		}
		else
		{
			m_validatedData.Value = string.Empty;
			m_validatedImage.Attributes["Class"] = "ms-hide";
		}
		ScriptLink.RegisterOnDemand(Page, "SP.js", false);
		ScriptLink.RegisterOnDemand(Page, "EDiscovery.SourceAdderControl.js", false);
		string text = "EDiscoverySourceAdderControlIncludeOnce";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, GetType(), text))
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), text, getJavascriptBlock());
		}
	}

	private static string getJavascriptBlock()
	{
		return "\r\n            function loadDiscoveryAdder()\r\n            {\r\n                EnsureScript('EDiscovery.SourceAdderControl.js', typeof(EDiscovery), null);\r\n            }\r\n            function loadDiscoveryAdderSP()\r\n            {\r\n                EnsureScript('SP.js', TypeofFullName('SP.BaseType'), null);\r\n                ExecuteOrDelayUntilScriptLoaded(loadDiscoveryAdder, 'SP.js');\r\n            }\r\n            _spBodyOnLoadFunctionNames.push('loadDiscoveryAdderSP');\r\n                    ";
	}

	internal Source CreateLocation(Case currentCase)
	{
		if (currentCase == null)
		{
			throw new ArgumentNullException("currentCase");
		}
		if (IsLocation)
		{
			Source source = currentCase.CreateLocation();
			source.WebId = WebId;
			source.SiteId = SiteId;
			source.SetSourceType(SourceType);
			if (SourceType == SourceType.FileShare || SourceType == SourceType.SharePointLegacy)
			{
				source.SetPreservationStatus((DiscoveryStatus)0);
			}
			source.DisplayId = ContainerId;
			source.ContainerId = ContainerId;
			source.FederationId = FederationId;
			source.Name = Title;
			return source;
		}
		throw new InvalidOperationException("Can only create a location.");
	}

	private void EnsureValidated()
	{
		if (m_sourceValidation != null)
		{
			return;
		}
		EnsureChildControls();
		m_previouslyValidated = PreviouslyValidated;
		if (IsLocation)
		{
			m_sourceValidation = Source.ValidateLocation(Case.Current, Value, OnlyValidateHoldableSources);
		}
		else
		{
			m_sourceValidation = Source.ValidateMailbox(Case.Current, Value);
		}
		m_errortext.Attributes["class"] = "error-text-shown";
		if (IsRequired && string.IsNullOrEmpty(Value))
		{
			m_sourceValidation.IsValid = false;
			m_errortext.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryRequiredField;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			return;
		}
		if (ValidateUniqueness && m_sourceValidation.IsValid && !string.IsNullOrEmpty(Value) && ((IsLocation && ((m_sourceValidation.WebId != Guid.Empty && Case.Current.TryGetLocationBySiteIdAndWebId(m_sourceValidation.SiteId, m_sourceValidation.WebId, out var source)) || (m_sourceValidation.WebId == Guid.Empty && Case.Current.TryGetSourceByContainerId(m_sourceValidation.ContainerId, out source)))) || (!IsLocation && Case.Current.TryGetSourceByContainerId(m_sourceValidation.ContainerId, out source))))
		{
			m_sourceValidation.IsValid = false;
			m_errortext.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoverySourceNotUnique;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
			return;
		}
		m_errortext.InnerText = m_sourceValidation.ValidationText;
		if (m_sourceValidation.IsValid)
		{
			m_validatedData.Value = m_sourceValidation.DisplayId;
			m_validatedDisplayString.Value = m_sourceValidation.Title;
			m_textbox.Text = m_sourceValidation.Title;
			m_errortext.Attributes["class"] = "validated-text-shown";
		}
	}
}
