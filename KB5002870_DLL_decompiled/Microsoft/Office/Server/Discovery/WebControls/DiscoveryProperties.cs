using System;
using System.ComponentModel;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.WebControls;

public class DiscoveryProperties : UserControl
{
	internal const string DISCOVERY_FEDERATIONSETTINGS = "Discovery_FederationSettings";

	protected internal DateTimeControl Discovery_Start_Date;

	protected internal DateTimeControl Discovery_End_Date;

	protected internal ClientPeoplePicker Discovery_People_Picker;

	protected internal TextBox Discovery_Search_Textarea;

	protected internal HtmlAnchor advancedOptionsLink;

	protected internal Literal apply_button_text;

	protected internal HtmlContainerControl domainFilteringDiv;

	protected internal HtmlContainerControl filteringDiv;

	protected internal HtmlContainerControl peoplePickerDiv;

	protected internal HtmlContainerControl filterPropertiesDiv;

	protected internal TextBox Discovery_Domain_Textarea;

	protected internal Button DiscoveySearchButton;

	protected internal Label DiscoveySearchButtonLabel;

	private string buttonText;

	[Bindable(true)]
	[Category("Appearance")]
	public string ButtonText
	{
		get
		{
			if (buttonText != null)
			{
				return buttonText;
			}
			return SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoverySearchButton;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		}
		set
		{
			buttonText = value;
		}
	}

	[Bindable(true)]
	[Category("Appearance")]
	[DefaultValue(false)]
	[Localizable(false)]
	public bool ShowAdvancedOptionsLink
	{
		get
		{
			object obj = ViewState["discoveryGlobalShowSave"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["discoveryGlobalShowSave"] = value;
		}
	}

	[Bindable(true)]
	[Category("Appearance")]
	[DefaultValue(false)]
	[Localizable(false)]
	public bool ShowDomainFiltering
	{
		get
		{
			if (ShowFiltering)
			{
				object obj = ViewState["discoveryGlobalShowDomain"];
				if (obj == null)
				{
					return false;
				}
				return (bool)obj;
			}
			return false;
		}
		set
		{
			ViewState["discoveryGlobalShowDomain"] = value;
		}
	}

	[Bindable(true)]
	[Category("Appearance")]
	[DefaultValue(true)]
	[Localizable(false)]
	public bool ShowFiltering
	{
		get
		{
			object obj = ViewState["discoveryGlobalShowFiltering"];
			if (obj == null)
			{
				return true;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["discoveryGlobalShowFiltering"] = value;
		}
	}

	[Bindable(true)]
	[Category("Appearance")]
	public int Columns
	{
		get
		{
			return Discovery_Search_Textarea.Columns;
		}
		set
		{
			Discovery_Search_Textarea.Columns = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		HtmlAnchor htmlAnchor = advancedOptionsLink;
		string innerText = (advancedOptionsLink.Title = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryAdvancedQueryOptionsDialogName;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID));
		htmlAnchor.InnerText = innerText;
		advancedOptionsLink.Visible = ShowAdvancedOptionsLink;
		domainFilteringDiv.Visible = ShowDomainFiltering;
		if (ShowDomainFiltering)
		{
			Discovery_Search_Textarea.Rows = 7;
			Discovery_Search_Textarea.CssClass = "edisc-SearchBox-DiscSet";
			peoplePickerDiv.Attributes["class"] = "edisc-DomainIncludedSpacing";
		}
		if (!ShowFiltering)
		{
			filteringDiv.Attributes["Class"] = "ms-hide";
			Discovery_Search_Textarea.Rows = 3;
			Discovery_Search_Textarea.CssClass = "edisc-SearchBox-HideFiltering";
			filterPropertiesDiv.Attributes["class"] = "edisc-FilterProperties-HideFiltering";
		}
		Discovery_Start_Date.LocaleId = CultureInfo.CurrentCulture.LCID;
		Discovery_End_Date.LocaleId = CultureInfo.CurrentCulture.LCID;
		Button discoveySearchButton = DiscoveySearchButton;
		string text = (DiscoveySearchButtonLabel.Text = ButtonText);
		discoveySearchButton.Text = text;
		base.OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		ScriptLink.RegisterOnDemand(Page, "sp.search.js", false);
		ScriptLink.RegisterOnDemand(Page, "Search.ClientControls.js", false);
		ScriptLink.RegisterScriptAfterUI(Page, "EDiscovery.DiscoverySearchControls.js", false);
		Page.ClientScript.RegisterStartupScript(GetType(), "dialogText", DiscoveryGlobalControl.WaitScreenRegistrationScript, addScriptTags: true);
	}
}
