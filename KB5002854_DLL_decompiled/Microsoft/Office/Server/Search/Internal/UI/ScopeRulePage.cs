using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ScopeRulePage : ScopesPageBase
{
	private enum PageAction
	{
		Create,
		Edit
	}

	private enum PageType
	{
		None,
		WebAddress,
		PropertyQuery,
		ContentSource,
		AllContent
	}

	private enum WebAddressType
	{
		Folder,
		HostName,
		Domain
	}

	private const int ContentSourcePid = 315;

	private const int SitePid = 2147418095;

	protected Literal pageTitle;

	protected Literal pageHeader;

	protected TextBox parentUrlHiddenTextBox;

	protected PageLevelError pageLevelError;

	protected InputFormRadioButton webAddressRadioButton;

	protected InputFormRadioButton propertyQueryRadioButton;

	protected InputFormRadioButton contentSourceRadioButton;

	protected InputFormRadioButton allContentRadioButton;

	protected InputFormSection webAddressSection;

	protected InputFormRadioButton folderRadioButton;

	protected InputFormTextBox folderTextBox;

	protected InputFormRequiredFieldValidator folderTextBoxValidator;

	protected InputFormStringTypeValidator folderTextBoxUrlValidator;

	protected InputFormRadioButton hostNameRadioButton;

	protected InputFormTextBox hostNameTextBox;

	protected InputFormRequiredFieldValidator hostNameTextBoxValidator;

	protected InputFormRadioButton domainRadioButton;

	protected InputFormTextBox domainTextBox;

	protected InputFormRequiredFieldValidator domainTextBoxValidator;

	protected InputFormSection propertyQuerySection;

	protected InputFormSectionHelpText properyQueryHelpText;

	protected InputFormDropDownList scopablePropertiesDropDown;

	protected InputFormTextBox valueTextBox;

	protected InputFormSection contentSourceSection;

	protected InputFormDropDownList contentSourcesDropDown;

	protected InputFormSection scopeWideFilterSection;

	protected InputFormRadioButton includeRadioButton;

	protected InputFormRadioButton requireRadioButton;

	protected InputFormRadioButton excludeRadioButton;

	protected InputFormConfirmButtonAtBottom deleteButton;

	protected InputFormButtonAtBottom okButton;

	protected InputFormClientButtonAtBottom cancelButton;

	protected BreadcrumbSection breadcrumbs;

	private PageAction action;

	private PageType type;

	private WebAddressType webAddressType;

	private Scope scope;

	private ScopeRule rule;

	private bool fSiteSettingsUpgraded;

	public ScopeRulePage()
	{
		type = PageType.None;
		scope = null;
		rule = null;
	}

	private void Page_Load(object sender, EventArgs e)
	{
		try
		{
			setControlTooltips();
			string text = ((Page)(object)this).Request.QueryString["scope"];
			if (text == null)
			{
				DisplayError(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ScopeRule_Error_ScopeNotSpecified_Text), canRetry: false);
				return;
			}
			try
			{
				int id = int.Parse(text, NumberFormatInfo.CurrentInfo);
				scope = base.ScopesManager.AllScopes[id];
				if (scope == null || !scope.DisplayInAdminUI || (scope.IsShared && ((UnsecuredLayoutsPageBase)this).Web.WebTemplateId != 3))
				{
					DisplayError(ScopesUtilities.FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scope_Error_ScopeNotFound_FormatText, text), canRetry: false);
					return;
				}
			}
			catch (KeyNotFoundException)
			{
				DisplayError(ScopesUtilities.FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scope_Error_ScopeNotFound_FormatText, text), canRetry: false);
				return;
			}
			SiteSettings siteSettings = new SiteSettings(SPContext.Current.Site);
			if (siteSettings.GetUpgradeStatus() == SiteSettingsUpgradeStatus.UpgradeComplete)
			{
				fSiteSettingsUpgraded = true;
			}
			text = ((Page)(object)this).Request.QueryString["rule"];
			if (text == null)
			{
				action = PageAction.Create;
				if (fSiteSettingsUpgraded)
				{
					DisplayError(StringResourceManager.GetString(LocStringId.ScopeOperationObsolete), canRetry: false);
					return;
				}
			}
			else
			{
				try
				{
					int id2 = int.Parse(text, NumberFormatInfo.CurrentInfo);
					rule = scope.Rules[id2];
				}
				catch (KeyNotFoundException)
				{
					DisplayError(ScopesUtilities.FormatString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ScopeRule_Error_RuleNotFound_FormatText, text), canRetry: false);
					return;
				}
				action = PageAction.Edit;
			}
			if (!((Page)(object)this).IsPostBack)
			{
				Uri urlReferrer = HttpContext.Current.Request.UrlReferrer;
				if (null != urlReferrer && SPUtility.RedirectValidate(urlReferrer.ToString(), HttpContext.Current))
				{
					parentUrlHiddenTextBox.Text = urlReferrer.ToString();
				}
				else
				{
					parentUrlHiddenTextBox.Text = "viewscopesettings.aspx?scope=" + scope.ID;
				}
				string text2 = ((action != PageAction.Create) ? Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ScopeRule_Edit_PageTitle_Text) : Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ScopeRule_Add_PageTitle_Text));
				text2 = SPHttpUtility.HtmlEncode(text2);
				pageTitle.Text = text2;
				pageHeader.Text = text2;
				bool flag = false;
				if (rule is PropertyQueryScopeRule propertyQueryScopeRule && propertyQueryScopeRule.Property.Pid == 2147418095)
				{
					flag = true;
				}
				foreach (KeyValuePair<int, ManagedPropertyInfo> item in base.ScopesManager.ManagedPropertiesById)
				{
					ManagedPropertyInfo value = item.Value;
					if (value.Pid != 315 && value.EnabledForScoping && (value.Pid != 2147418095 || flag))
					{
						((ListControl)(object)scopablePropertiesDropDown).Items.Add(new ListItem(value.Name, value.Pid.ToString(NumberFormatInfo.CurrentInfo)));
					}
				}
				((CheckBox)(object)allContentRadioButton).Checked = false;
				((CheckBox)(object)propertyQueryRadioButton).Checked = false;
				((CheckBox)(object)webAddressRadioButton).Checked = false;
				if (SearchAdminUtils.IsHosted())
				{
					((Control)(object)propertyQueryRadioButton).Visible = false;
				}
				webAddressType = WebAddressType.Folder;
				if (action == PageAction.Create)
				{
					((WebControl)(object)webAddressRadioButton).Enabled = true;
					((WebControl)(object)propertyQueryRadioButton).Enabled = true;
					((WebControl)(object)contentSourceRadioButton).Enabled = true;
					((Control)(object)contentSourceRadioButton).Visible = false;
					((WebControl)(object)allContentRadioButton).Enabled = true;
					ScopeRuleType scopeRuleType = ScopeRuleType.Url;
					ScopeRuleFilterBehavior scopeRuleFilterBehavior = ScopeRuleFilterBehavior.Include;
					UrlScopeRuleType urlScopeRuleType = UrlScopeRuleType.Folder;
					ManagedPropertyInfo managedProp = null;
					string matchingValue = ((Page)(object)this).Request.QueryString["addmval"];
					string strA = ((Page)(object)this).Request.QueryString["addtype"];
					if (string.Compare(strA, RuleType.AllContent.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
					{
						scopeRuleType = ScopeRuleType.AllContent;
					}
					else if (string.Compare(strA, RuleType.PropertyQuery.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
					{
						scopeRuleType = ScopeRuleType.PropertyQuery;
						string text3 = ((Page)(object)this).Request.QueryString["addpropname"];
						if (!string.IsNullOrEmpty(text3))
						{
							managedProp = base.ScopesManager.ManagedPropertiesByName[text3];
						}
					}
					else if (string.Compare(strA, RuleType.ContentSource.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
					{
						scopeRuleType = ScopeRuleType.PropertyQuery;
						managedProp = base.ScopesManager.ManagedPropertiesById[315];
					}
					string strA2 = ((Page)(object)this).Request.QueryString["addbehavior"];
					if (string.Compare(strA2, ScopeRuleFilterBehavior.Exclude.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
					{
						scopeRuleFilterBehavior = ScopeRuleFilterBehavior.Exclude;
					}
					else if (string.Compare(strA2, ScopeRuleFilterBehavior.Require.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
					{
						scopeRuleFilterBehavior = ScopeRuleFilterBehavior.Require;
					}
					string strA3 = ((Page)(object)this).Request.QueryString["addurltype"];
					if (string.Compare(strA3, UrlScopeRuleType.HostName.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
					{
						urlScopeRuleType = UrlScopeRuleType.HostName;
					}
					else if (string.Compare(strA3, UrlScopeRuleType.Domain.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
					{
						urlScopeRuleType = UrlScopeRuleType.Domain;
					}
					PreFillProvisionValues(scopeRuleType, urlScopeRuleType, managedProp, matchingValue, scopeRuleFilterBehavior);
					if (!string.IsNullOrEmpty(((Page)(object)this).Request.QueryString["returnToList"]))
					{
						parentUrlHiddenTextBox.Text = "viewscopesettings.aspx?scope=" + scope.ID;
					}
				}
				else
				{
					((WebControl)(object)webAddressRadioButton).Enabled = false;
					((WebControl)(object)propertyQueryRadioButton).Enabled = false;
					((WebControl)(object)contentSourceRadioButton).Enabled = false;
					((Control)(object)contentSourceRadioButton).Visible = false;
					((WebControl)(object)allContentRadioButton).Enabled = false;
					((CheckBox)(object)includeRadioButton).Checked = false;
					((CheckBox)(object)requireRadioButton).Checked = false;
					((CheckBox)(object)excludeRadioButton).Checked = false;
					if (rule != null)
					{
						string matchingValue2 = string.Empty;
						UrlScopeRule urlScopeRule = rule as UrlScopeRule;
						UrlScopeRuleType urlScopeRuleType2 = UrlScopeRuleType.HostName;
						if (urlScopeRule != null)
						{
							urlScopeRuleType2 = urlScopeRule.UrlRuleType;
							matchingValue2 = urlScopeRule.MatchingString;
						}
						PropertyQueryScopeRule propertyQueryScopeRule2 = rule as PropertyQueryScopeRule;
						ManagedPropertyInfo managedProp2 = null;
						if (propertyQueryScopeRule2 != null)
						{
							managedProp2 = propertyQueryScopeRule2.Property;
							matchingValue2 = propertyQueryScopeRule2.Value;
						}
						PreFillProvisionValues(rule.RuleType, urlScopeRuleType2, managedProp2, matchingValue2, rule.FilterBehavior);
					}
					((WebControl)(object)okButton).Enabled = true;
					((Control)(object)deleteButton).Visible = true;
				}
			}
			properyQueryHelpText.Text = string.Format(CultureInfo.CurrentCulture, Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ScopeRule_PropertyQuery_Help_Text), new object[1] { Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ManagedProperty_Scopes_Allow_Label) });
			DeducePageTypeFromRadioButtonSettings();
			AdjustVisibilityOfSections();
			DeduceWebAddressTypeFromRadioButtonSettings();
			AdjustEnablementOfWebAddressFields();
			CreateClientScript();
			AttachClientScriptToControls();
			if (action == PageAction.Create)
			{
				AddBreadcrumbs(breadcrumbs, ScopesPageType.AddRule, scope.ID);
			}
			else
			{
				AddBreadcrumbs(breadcrumbs, ScopesPageType.EditRule, scope.ID);
			}
			((Button)(object)deleteButton).Click += DeleteButtonClick;
			((Button)(object)okButton).Click += OkButtonClick;
			if (fSiteSettingsUpgraded)
			{
				((Control)(object)deleteButton).Visible = false;
				DisableControls();
			}
		}
		catch (UnauthorizedAccessException ex3)
		{
			SPUtility.HandleAccessDenied((Exception)ex3);
		}
	}

	private void PreFillProvisionValues(ScopeRuleType scopeRuleType, UrlScopeRuleType urlScopeRuleType, ManagedPropertyInfo managedProp, string matchingValue, ScopeRuleFilterBehavior scopeRuleFilterBehavior)
	{
		switch (scopeRuleType)
		{
		case ScopeRuleType.AllContent:
			type = PageType.AllContent;
			((CheckBox)(object)allContentRadioButton).Checked = true;
			break;
		case ScopeRuleType.PropertyQuery:
			if (managedProp != null)
			{
				if (315 == managedProp.Pid)
				{
					type = PageType.ContentSource;
					((CheckBox)(object)contentSourceRadioButton).Checked = true;
					int num = 0;
					foreach (ListItem item in ((ListControl)(object)contentSourcesDropDown).Items)
					{
						if (item.Text == matchingValue)
						{
							((ListControl)(object)contentSourcesDropDown).SelectedIndex = num;
							break;
						}
						num++;
					}
					break;
				}
				type = PageType.PropertyQuery;
				((CheckBox)(object)propertyQueryRadioButton).Checked = true;
				((TextBox)(object)valueTextBox).Text = matchingValue;
				int num2 = 0;
				foreach (ListItem item2 in ((ListControl)(object)scopablePropertiesDropDown).Items)
				{
					if (managedProp.Name == item2.Text)
					{
						((ListControl)(object)scopablePropertiesDropDown).SelectedIndex = num2;
						break;
					}
					num2++;
				}
			}
			else
			{
				((CheckBox)(object)propertyQueryRadioButton).Checked = true;
				((TextBox)(object)valueTextBox).Text = matchingValue;
			}
			break;
		case ScopeRuleType.Url:
			type = PageType.WebAddress;
			((CheckBox)(object)webAddressRadioButton).Checked = true;
			((CheckBox)(object)folderRadioButton).Checked = false;
			((CheckBox)(object)hostNameRadioButton).Checked = false;
			((CheckBox)(object)domainRadioButton).Checked = false;
			switch (urlScopeRuleType)
			{
			case UrlScopeRuleType.Folder:
				webAddressType = WebAddressType.Folder;
				((CheckBox)(object)folderRadioButton).Checked = true;
				((TextBox)(object)folderTextBox).Text = matchingValue;
				break;
			case UrlScopeRuleType.HostName:
				webAddressType = WebAddressType.HostName;
				((CheckBox)(object)hostNameRadioButton).Checked = true;
				((TextBox)(object)hostNameTextBox).Text = matchingValue;
				break;
			case UrlScopeRuleType.Domain:
				webAddressType = WebAddressType.Domain;
				((CheckBox)(object)domainRadioButton).Checked = true;
				((TextBox)(object)domainTextBox).Text = matchingValue;
				break;
			}
			break;
		}
		switch (scopeRuleFilterBehavior)
		{
		case ScopeRuleFilterBehavior.Include:
			((CheckBox)(object)includeRadioButton).Checked = true;
			break;
		case ScopeRuleFilterBehavior.Require:
			((CheckBox)(object)requireRadioButton).Checked = true;
			break;
		case ScopeRuleFilterBehavior.Exclude:
			((CheckBox)(object)excludeRadioButton).Checked = true;
			break;
		}
	}

	private void DisableControls()
	{
		((WebControl)(object)webAddressRadioButton).Enabled = false;
		((WebControl)(object)propertyQueryRadioButton).Enabled = false;
		((WebControl)(object)contentSourceRadioButton).Enabled = false;
		((WebControl)(object)allContentRadioButton).Enabled = false;
		((WebControl)(object)folderRadioButton).Enabled = false;
		((WebControl)(object)folderTextBox).Enabled = false;
		((WebControl)(object)hostNameRadioButton).Enabled = false;
		((WebControl)(object)hostNameTextBox).Enabled = false;
		((WebControl)(object)domainRadioButton).Enabled = false;
		((WebControl)(object)domainTextBox).Enabled = false;
		((WebControl)(object)scopablePropertiesDropDown).Enabled = false;
		((WebControl)(object)valueTextBox).Enabled = false;
		((WebControl)(object)contentSourcesDropDown).Enabled = false;
		((WebControl)(object)includeRadioButton).Enabled = false;
		((WebControl)(object)requireRadioButton).Enabled = false;
		((WebControl)(object)excludeRadioButton).Enabled = false;
	}

	private void DisplayError(string message, bool canRetry)
	{
		pageLevelError.ErrorText = message;
		if (!canRetry)
		{
			DisableControls();
		}
	}

	private void CreateClientScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                    <script type=\"text/javascript\">\r\n                        function Cancel()\r\n                        {\r\n                            window.location = document.getElementById('");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(parentUrlHiddenTextBox.ClientID));
		stringBuilder.Append("').value;\r\n                        }\r\n                    </script>");
		((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "__Cancel__", stringBuilder.ToString());
	}

	private void AttachClientScriptToControls()
	{
		cancelButton.ClientOnClickScript = "Cancel(); return false";
	}

	private void FocusOnControlUsingJavaScript(WebControl control)
	{
		string key = "__FOCUS_ON_LOAD__";
		if (!((Control)(object)this).Page.ClientScript.IsStartupScriptRegistered(((object)this).GetType(), key))
		{
			((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), key, "<script type=\"text/javascript\">\ndocument.getElementById('" + control.ClientID + "').focus();\n</script>");
		}
	}

	private void DeducePageTypeFromRadioButtonSettings()
	{
		InputFormRadioButton val = null;
		if (((CheckBox)(object)webAddressRadioButton).Checked)
		{
			type = PageType.WebAddress;
			val = webAddressRadioButton;
		}
		else if (((CheckBox)(object)propertyQueryRadioButton).Checked)
		{
			type = PageType.PropertyQuery;
			val = propertyQueryRadioButton;
		}
		else if (((CheckBox)(object)contentSourceRadioButton).Checked)
		{
			type = PageType.ContentSource;
			val = contentSourceRadioButton;
		}
		else if (((CheckBox)(object)allContentRadioButton).Checked)
		{
			type = PageType.AllContent;
			val = allContentRadioButton;
		}
		else
		{
			type = PageType.None;
		}
		if (!type.Equals(((Control)(object)this).ViewState["type"]))
		{
			((Control)(object)this).ViewState["type"] = type;
			if (val != null)
			{
				FocusOnControlUsingJavaScript((WebControl)(object)val);
			}
		}
	}

	private void DeduceWebAddressTypeFromRadioButtonSettings()
	{
		InputFormRadioButton val = null;
		if (((CheckBox)(object)folderRadioButton).Checked)
		{
			webAddressType = WebAddressType.Folder;
			val = folderRadioButton;
		}
		else if (((CheckBox)(object)hostNameRadioButton).Checked)
		{
			webAddressType = WebAddressType.HostName;
			val = hostNameRadioButton;
		}
		else if (((CheckBox)(object)domainRadioButton).Checked)
		{
			webAddressType = WebAddressType.Domain;
			val = domainRadioButton;
		}
		if (!webAddressType.Equals(((Control)(object)this).ViewState["webAddressType"]))
		{
			((Control)(object)this).ViewState["webAddressType"] = webAddressType;
			if (val != null)
			{
				FocusOnControlUsingJavaScript((WebControl)(object)val);
			}
		}
	}

	private void AdjustVisibilityOfSections()
	{
		((Control)(object)webAddressSection).Visible = false;
		((Control)(object)propertyQuerySection).Visible = false;
		((Control)(object)contentSourceSection).Visible = false;
		((Control)(object)scopeWideFilterSection).Visible = true;
		((WebControl)(object)folderTextBoxValidator).Enabled = false;
		((WebControl)(object)hostNameTextBoxValidator).Enabled = false;
		((WebControl)(object)domainTextBoxValidator).Enabled = false;
		((WebControl)(object)okButton).Enabled = true;
		switch (type)
		{
		case PageType.WebAddress:
			((Control)(object)webAddressSection).Visible = true;
			break;
		case PageType.PropertyQuery:
			((Control)(object)propertyQuerySection).Visible = true;
			break;
		case PageType.ContentSource:
			((Control)(object)contentSourceSection).Visible = true;
			break;
		case PageType.AllContent:
			((Control)(object)scopeWideFilterSection).Visible = false;
			break;
		case PageType.None:
			((WebControl)(object)okButton).Enabled = false;
			break;
		}
	}

	private void AdjustEnablementOfWebAddressFields()
	{
		((WebControl)(object)folderTextBox).Enabled = false;
		((WebControl)(object)folderTextBoxValidator).Enabled = false;
		((WebControl)(object)folderTextBoxUrlValidator).Enabled = false;
		((WebControl)(object)hostNameTextBox).Enabled = false;
		((WebControl)(object)hostNameTextBoxValidator).Enabled = false;
		((WebControl)(object)domainTextBox).Enabled = false;
		((WebControl)(object)domainTextBoxValidator).Enabled = false;
		switch (webAddressType)
		{
		case WebAddressType.Folder:
			((WebControl)(object)folderTextBox).Enabled = true;
			((WebControl)(object)folderTextBoxValidator).Enabled = true;
			((WebControl)(object)folderTextBoxUrlValidator).Enabled = true;
			break;
		case WebAddressType.HostName:
			((WebControl)(object)hostNameTextBox).Enabled = true;
			((WebControl)(object)hostNameTextBoxValidator).Enabled = true;
			break;
		case WebAddressType.Domain:
			((WebControl)(object)domainTextBox).Enabled = true;
			((WebControl)(object)domainTextBoxValidator).Enabled = true;
			break;
		}
	}

	private void setControlTooltips()
	{
		((WebControl)(object)folderTextBox).ToolTip = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ScopeRule_WebAddress_Folder_Text);
		((WebControl)(object)hostNameTextBox).ToolTip = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ScopeRule_WebAddress_HostName_Text);
		((WebControl)(object)domainTextBox).ToolTip = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ScopeRule_WebAddress_Domain_Text);
		((WebControl)(object)scopablePropertiesDropDown).ToolTip = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ScopeRule_PropertyQuery_PropName);
		((WebControl)(object)valueTextBox).ToolTip = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ScopeRule_PropertyQuery_PropValue);
	}

	private void DeleteButtonClick(object sender, EventArgs e)
	{
		rule.Delete();
		if (SPUtility.RedirectValidate(parentUrlHiddenTextBox.Text, HttpContext.Current))
		{
			SPUtility.Redirect(parentUrlHiddenTextBox.Text, (SPRedirectFlags)64, HttpContext.Current);
		}
		else
		{
			SPUtility.Redirect("viewscopesettings.aspx?scope=" + scope.ID, (SPRedirectFlags)64, HttpContext.Current);
		}
	}

	private void OkButtonClick(object sender, EventArgs e)
	{
		if (!((Control)(object)this).Page.IsValid)
		{
			pageLevelError.ErrorText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ServerAdminValidator_Input_Page_Level_Error);
			return;
		}
		try
		{
			ScopeRuleFilterBehavior filterBehavior = ((!((CheckBox)(object)includeRadioButton).Checked) ? (((CheckBox)(object)requireRadioButton).Checked ? ScopeRuleFilterBehavior.Require : ScopeRuleFilterBehavior.Exclude) : ScopeRuleFilterBehavior.Include);
			if (action == PageAction.Create)
			{
				switch (type)
				{
				case PageType.WebAddress:
				{
					GetUrlRuleTypeAndMatchingString(out var urlRuleType, out var matchingString);
					scope.Rules.CreateUrlRule(filterBehavior, urlRuleType, matchingString);
					break;
				}
				case PageType.PropertyQuery:
				{
					ListItem selectedItem = ((ListControl)(object)scopablePropertiesDropDown).SelectedItem;
					scope.Rules.CreatePropertyQueryRule(filterBehavior, base.ScopesManager.ManagedPropertiesById[int.Parse(selectedItem.Value, NumberFormatInfo.CurrentInfo)], ((TextBox)(object)valueTextBox).Text);
					break;
				}
				case PageType.ContentSource:
					scope.Rules.CreatePropertyQueryRule(filterBehavior, base.ScopesManager.ManagedPropertiesById[315], ((ListControl)(object)contentSourcesDropDown).SelectedItem.Text);
					break;
				case PageType.AllContent:
					scope.Rules.CreateAllContentRule();
					break;
				}
			}
			else
			{
				switch (type)
				{
				case PageType.WebAddress:
				{
					UrlScopeRule urlScopeRule = rule as UrlScopeRule;
					urlScopeRule.FilterBehavior = filterBehavior;
					GetUrlRuleTypeAndMatchingString(out var urlRuleType2, out var matchingString2);
					urlScopeRule.UrlRuleType = urlRuleType2;
					urlScopeRule.MatchingString = matchingString2;
					break;
				}
				case PageType.PropertyQuery:
				{
					PropertyQueryScopeRule propertyQueryScopeRule = rule as PropertyQueryScopeRule;
					propertyQueryScopeRule.FilterBehavior = filterBehavior;
					ListItem selectedItem2 = ((ListControl)(object)scopablePropertiesDropDown).SelectedItem;
					propertyQueryScopeRule.Property = base.ScopesManager.ManagedPropertiesById[int.Parse(selectedItem2.Value, NumberFormatInfo.CurrentInfo)];
					propertyQueryScopeRule.Value = ((TextBox)(object)valueTextBox).Text;
					break;
				}
				case PageType.ContentSource:
				{
					PropertyQueryScopeRule propertyQueryScopeRule = rule as PropertyQueryScopeRule;
					propertyQueryScopeRule.FilterBehavior = filterBehavior;
					propertyQueryScopeRule.Value = ((ListControl)(object)contentSourcesDropDown).SelectedItem.Text;
					break;
				}
				}
				rule.Update();
			}
			if (SPUtility.RedirectValidate(parentUrlHiddenTextBox.Text, HttpContext.Current))
			{
				SPUtility.Redirect(parentUrlHiddenTextBox.Text, (SPRedirectFlags)64, HttpContext.Current);
			}
			else
			{
				SPUtility.Redirect("viewscopesettings.aspx?scope=" + scope.ID, (SPRedirectFlags)64, HttpContext.Current);
			}
		}
		catch (Exception ex)
		{
			DisplayError(ScopesUtilities.ComputeUiErrorMessage(Microsoft.SharePoint.Portal.WebControls.LocStringId.Scopes_Error_CouldNotSave_FormatText, ex), canRetry: true);
			if (PageAction.Edit == action)
			{
				rule = rule.Parent.Rules[rule.ID];
			}
		}
	}

	private void GetUrlRuleTypeAndMatchingString(out UrlScopeRuleType urlRuleType, out string matchingString)
	{
		switch (webAddressType)
		{
		case WebAddressType.Folder:
			urlRuleType = UrlScopeRuleType.Folder;
			matchingString = ((TextBox)(object)folderTextBox).Text;
			break;
		case WebAddressType.HostName:
			urlRuleType = UrlScopeRuleType.HostName;
			matchingString = ((TextBox)(object)hostNameTextBox).Text;
			break;
		case WebAddressType.Domain:
			urlRuleType = UrlScopeRuleType.Domain;
			matchingString = ((TextBox)(object)domainTextBox).Text;
			break;
		default:
			urlRuleType = UrlScopeRuleType.Domain;
			matchingString = string.Empty;
			break;
		}
	}
}
