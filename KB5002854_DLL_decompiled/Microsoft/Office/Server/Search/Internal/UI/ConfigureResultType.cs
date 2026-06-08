using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ConfigureResultType : SearchObjectAdminPageBase
{
	internal enum ResultTypePageAction
	{
		View,
		New,
		Copy,
		Edit
	}

	protected Literal pageTitle;

	protected Literal pageHeader;

	protected SPPageStatusSetter pageStatus;

	protected PageLevelError pageLevelError;

	protected InputFormTextBox nameTextBox;

	protected InputFormRequiredFieldValidator nameValidator;

	protected Label openSearchNoPropertyMatchingMessage;

	protected InputFormControl commonTypeDropDownControl;

	protected HtmlGenericControl commonTypeDropDownSection;

	protected DropDownList commonTypeDropDownHidden;

	protected InputFormControl conditionsSeparatorControl;

	protected TextBox propertyTextboxHidden;

	protected DropDownList propertyDropDownHidden;

	protected DropDownList operatorDropDownHidden;

	protected DropDownList sourceDropDownList;

	protected DropDownList providerDropDownHidden;

	protected HtmlGenericControl customRuleSection;

	protected HtmlGenericControl customRuleSectionHidden;

	protected TextBox valueTextBoxHidden;

	protected InputFormSection advancedConditionsSection;

	protected HtmlInputHidden commonTypesHidden;

	protected HtmlAnchor addCommonTypeLink;

	protected HtmlGenericControl advancedConditionsTitle;

	protected HtmlInputHidden propertyIdsHidden;

	protected HtmlInputHidden ruleIdsHidden;

	protected HtmlInputHidden serializedRuleIdsHidden;

	protected DropDownList displayTemplateDropDownList;

	protected Label displayTemplateUrl;

	protected InputFormControl optimizeCheckBoxControl;

	protected CheckBox optimizeCheckBox;

	protected InputFormButtonAtBottom okButton;

	protected InputFormButtonAtBottom cancelButton;

	protected ToolBarButton copyResultTypeButton;

	protected ToolBarButton editResultTypeButton;

	protected string propertySuffix = "_property";

	protected string operatorSuffix = "_operator";

	protected string valueSuffix = "_value";

	protected string commonTypeSuffix = "_commonType";

	protected string managedPropertiesAttribute = "ManagedProperties";

	private string inlineControlClass = "ms-srch-admin-rt-inlineControl";

	protected HtmlGenericControl ruleText;

	private ResultItemTypeManager resultTypeManager;

	private FederationManager federationManager;

	private ResultTypePageAction _PageAction;

	private ResultItemType _PageResultType;

	private SchemaManager schemaManager;

	private Dictionary<string, SPListItem> displayTemplates;

	private IEnumerable<ManagedPropertyInfo> managedProperties;

	private bool usingAllManagedProps;

	internal static readonly string pageUrl = "ConfigureResultType.aspx";

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		ConfigureManagers();
		GetDisplayTemplates();
		EnsureManagedProperties();
		string text = string.Empty;
		ResultItemType resultItemType = null;
		if (!string.IsNullOrEmpty(HttpContext.Current.Request["action"]))
		{
			text = HttpContext.Current.Request["action"];
		}
		if (!string.IsNullOrEmpty(HttpContext.Current.Request["id"]))
		{
			string s = HttpContext.Current.Request["id"];
			if (int.TryParse(s, out var result))
			{
				resultItemType = resultTypeManager.GetResultItemTypeByID(result, _PageOwner);
			}
		}
		LocStringId lsid;
		switch (text)
		{
		case "new":
			if (resultItemType != null)
			{
				_PageAction = ResultTypePageAction.Copy;
				_PageResultType = new ResultItemType(resultItemType, _PageOwner);
			}
			else
			{
				_PageAction = ResultTypePageAction.New;
				_PageResultType = new ResultItemType(_PageOwner);
			}
			lsid = LocStringId.AddResultType_PageTitle_Text;
			break;
		case "edit":
			if (resultItemType != null)
			{
				if (resultItemType.BuiltIn)
				{
					_PageAction = ResultTypePageAction.View;
					lsid = LocStringId.ViewResultType_PageTitle_Text;
				}
				else
				{
					_PageAction = ResultTypePageAction.Edit;
					lsid = LocStringId.EditResultType_PageTitle_Text;
				}
				_PageResultType = resultItemType;
				break;
			}
			throw new InvalidOperationException();
		default:
			_PageAction = ResultTypePageAction.View;
			if (resultItemType != null)
			{
				_PageResultType = resultItemType;
				lsid = LocStringId.ViewResultType_PageTitle_Text;
				break;
			}
			throw new InvalidOperationException();
		}
		RegisterScripts();
		SearchObjectLevel? pageLevel = _PageLevel;
		if (pageLevel == SearchObjectLevel.SPSite && pageLevel.HasValue && _PageAction == ResultTypePageAction.New)
		{
			string text2 = "<a href='" + pageUrl + "?action=new&" + SearchObjectAdminPageBase.GetPageLevelParam(SearchObjectLevel.SPWeb) + "'>" + StringResourceManager.GetString(LocStringId.ConfigureResultType_SiteResultTypesLink) + "</a>";
			string text3 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ConfigureResultType_ScopeStatusMessage), new object[1] { text2 });
			pageStatus.AddStatus(StringResourceManager.GetString(LocStringId.ConfigureResultType_StatusTitle), text3, (SPPageStatusColor)0);
		}
		if (_PageResultType.BuiltIn)
		{
			pageStatus.AddStatus(StringResourceManager.GetString(LocStringId.ConfigureResultType_StatusTitle), StringResourceManager.GetString(LocStringId.ConfigureResultType_BuiltInStatusMessage), (SPPageStatusColor)0);
		}
		if (((UnsecuredLayoutsPageBase)this).Site.ReadOnly)
		{
			pageStatus.AddStatus(StringResourceManager.GetString(LocStringId.ConfigureResultType_StatusTitle), StringResourceManager.GetString(LocStringId.ConfigureResultType_ReadOnlyMode), (SPPageStatusColor)2);
		}
		pageTitle.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(lsid));
		pageHeader.Text = pageTitle.Text;
		SetControlStates();
		SetActionLinks();
		advancedConditionsTitle.Attributes["onclick"] = "ToggleSectionTitle(this, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.ConfigureResultType_FewerConditionsSection_Text)) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.ConfigureResultType_MoreConditionsSection_Text)) + "');";
		if (!((Page)(object)this).IsPostBack)
		{
			PopulateControls();
		}
	}

	private void ConfigureManagers()
	{
		if (resultTypeManager == null)
		{
			resultTypeManager = new ResultItemTypeManager(_SearchApplication);
		}
		if (federationManager == null)
		{
			if (_SearchApplication is SearchServiceApplication)
			{
				federationManager = new FederationManager(_SearchApplication as SearchServiceApplication);
			}
			else if (_SearchApplication is SearchServiceApplicationProxy)
			{
				federationManager = new FederationManager(_SearchApplication as SearchServiceApplicationProxy);
			}
		}
		if (schemaManager == null)
		{
			schemaManager = new SchemaManager(_SearchApplication, new SearchObjectAccessChecker(), _PageOwner);
		}
	}

	private void PopulateControls()
	{
		if (_PageResultType == null)
		{
			throw new InvalidOperationException();
		}
		if (!string.IsNullOrEmpty(_PageResultType.Name))
		{
			((TextBox)(object)nameTextBox).Text = _PageResultType.Name;
		}
		if (_PageResultType.DisplayTemplateUrl != null && !string.IsNullOrEmpty(_PageResultType.DisplayTemplateUrl))
		{
			displayTemplateUrl.Text = _PageResultType.DisplayTemplateUrl;
		}
		if (federationManager != null)
		{
			SearchObjectFilter filter = new SearchObjectFilter(_PageOwner);
			ListItem item = new ListItem(StringResourceManager.GetString(LocStringId.ConfigureResultType_AllSources), Guid.Empty.ToString());
			sourceDropDownList.Items.Add(item);
			providerDropDownHidden.Items.Add(item);
			sourceDropDownList.SelectedIndex = sourceDropDownList.Items.IndexOf(item);
			providerDropDownHidden.SelectedIndex = sourceDropDownList.Items.IndexOf(item);
			IEnumerable<Source> enumerable = federationManager.ListSources(filter, includeInactive: false);
			QueryRulesUtilities.PopulateResultSourceDropDownList(sourceDropDownList, enumerable, _PageLevel ?? SearchObjectLevel.Ssa);
			foreach (Source item3 in enumerable)
			{
				ListItem item2 = new ListItem(item3.Name, item3.ProviderId.ToString());
				providerDropDownHidden.Items.Add(item2);
			}
			sourceDropDownList.Attributes["onchange"] = "OnSourceChanged(this, document.getElementById('" + providerDropDownHidden.ClientID + "'));";
		}
		if (_PageResultType.SourceID != Guid.Empty)
		{
			ListItem listItem = sourceDropDownList.Items.FindByValue(_PageResultType.SourceID.ToString());
			if (listItem != null)
			{
				sourceDropDownList.SelectedIndex = sourceDropDownList.Items.IndexOf(listItem);
			}
		}
		propertyTextboxHidden.Text = StringResourceManager.GetString(LocStringId.ConfigureResultType_SelectProperty);
		PopulatePropertiesDropDown(propertyDropDownHidden, null);
		PopulateOperatorsDropDown(operatorDropDownHidden, null);
		PopulateConditionsSection();
		PopulateAdvancedConditionsSection();
		PopulateDisplayTemplateData();
		PopulateCommonTypesDropDown(commonTypeDropDownHidden, null);
		optimizeCheckBox.Checked = _PageResultType.OptimizeForFrequentUse;
	}

	private void GetInputValues()
	{
		_PageResultType.Name = ((TextBox)(object)nameTextBox).Text;
		if (!string.IsNullOrEmpty(displayTemplateDropDownList.SelectedValue))
		{
			_PageResultType.DisplayTemplateUrl = displayTemplateDropDownList.SelectedValue;
			if (displayTemplates.ContainsKey(displayTemplateDropDownList.SelectedValue))
			{
				string displayProperties = RichResultsUtils.ParseManagePropertyMappings(DisplayTemplateDropDown.GetPropertyMappings(displayTemplates[displayTemplateDropDownList.SelectedValue]));
				_PageResultType.DisplayProperties = displayProperties;
			}
		}
		_PageResultType.SourceID = new Guid(sourceDropDownList.SelectedItem.Value);
		Guid guid = new Guid(providerDropDownHidden.Items[sourceDropDownList.SelectedIndex].Value);
		if (guid != SearchProvider.OpenSearchProviderGuid && guid != SearchProvider.RemoteSharePointProviderGuid)
		{
			_PageResultType.OptimizeForFrequentUse = optimizeCheckBox.Checked;
		}
		PropertyRuleCollection propertyRuleCollection = new PropertyRuleCollection();
		if (guid != SearchProvider.OpenSearchProviderGuid && !string.IsNullOrEmpty(commonTypesHidden.Value))
		{
			string[] array = commonTypesHidden.Value.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]) && Enum.TryParse<LocStringId>(array[i], out var result) && PropertyRule.MappedPropertyRules.Map.ContainsKey(result))
				{
					propertyRuleCollection.Add(PropertyRule.MappedPropertyRules.Map[result]);
				}
			}
		}
		if (guid != SearchProvider.OpenSearchProviderGuid && !string.IsNullOrEmpty(serializedRuleIdsHidden.Value))
		{
			string text = StringResourceManager.GetString(LocStringId.ConfigureResultType_SelectProperty);
			string[] array2 = serializedRuleIdsHidden.Value.Split(new string[1] { "||" }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text2 in array2)
			{
				if (!string.IsNullOrEmpty(text2))
				{
					PropertyRule ruleFromInputFields = GetRuleFromInputFields(text2);
					if (ruleFromInputFields != null && ruleFromInputFields.PropertyName != text)
					{
						propertyRuleCollection.Add(ruleFromInputFields);
					}
				}
			}
		}
		_PageResultType.Rules = propertyRuleCollection;
	}

	private PropertyRule GetRuleFromInputFields(string serializedIds)
	{
		string[] array = serializedIds.Split('|');
		if (array.Length == 3)
		{
			string text = ((Page)(object)this).Request.Form[array[0]];
			if (!string.IsNullOrEmpty(text))
			{
				string value = ((Page)(object)this).Request.Form[array[1]];
				if (!string.IsNullOrEmpty(value) && Enum.TryParse<PropertyRuleOperator.DefaultOperator>(value, out var result))
				{
					PropertyRuleOperator propertyRuleOperator = PropertyRuleOperator.DefaultOperators[result];
					PropertyRule propertyRule = new PropertyRule(text, propertyRuleOperator);
					string[] array2 = array[2].Split(';');
					for (int i = 0; i < array2.Length; i++)
					{
						if (!string.IsNullOrEmpty(array2[i]))
						{
							string value2 = ((Page)(object)this).Request.Form[array2[i]];
							if (!string.IsNullOrEmpty(value2) || propertyRuleOperator.IsQuoted)
							{
								propertyRule.AddValue(value2);
							}
						}
					}
					return propertyRule;
				}
			}
		}
		return null;
	}

	public void OnClickSubmit(object sender, EventArgs e)
	{
		bool flag = ((Control)(object)this).Page.IsValid;
		if (!((BaseValidator)(object)nameValidator).IsValid)
		{
			flag = false;
		}
		if (!flag)
		{
			pageLevelError.ErrorText = "Error";
		}
		else
		{
			PersistChanges();
		}
	}

	private void RedirectToManagePage()
	{
		SPUtility.Redirect(ManageResultTypes.pageUrl, (SPRedirectFlags)5, HttpContext.Current, base.PageLevelParam);
	}

	public void OnClickCancel(object sender, EventArgs e)
	{
		RedirectToManagePage();
	}

	private void PersistChanges()
	{
		if (resultTypeManager == null)
		{
			resultTypeManager = new ResultItemTypeManager(_SearchApplication);
		}
		if (_PageResultType == null)
		{
			throw new InvalidOperationException();
		}
		GetInputValues();
		try
		{
			if (_PageAction == ResultTypePageAction.Edit)
			{
				resultTypeManager.UpdateResultItemType(_PageResultType);
			}
			else if (_PageAction == ResultTypePageAction.Copy || _PageAction == ResultTypePageAction.New)
			{
				resultTypeManager.AddResultItemType(_PageResultType);
			}
			RedirectToManagePage();
		}
		catch (Exception ex)
		{
			((Control)(object)pageLevelError).Visible = true;
			pageLevelError.ErrorText = SPHttpUtility.HtmlEncode(ex.Message);
		}
	}

	private bool ShouldEnableControls()
	{
		return _PageAction != ResultTypePageAction.View;
	}

	private void SetControlStates()
	{
		bool enabled = ShouldEnableControls();
		((WebControl)(object)nameTextBox).Enabled = enabled;
		displayTemplateDropDownList.Enabled = enabled;
		sourceDropDownList.Enabled = enabled;
		optimizeCheckBox.Enabled = enabled;
		((WebControl)(object)okButton).Enabled = !((UnsecuredLayoutsPageBase)this).Site.ReadOnly;
	}

	private void EnsureManagedProperties()
	{
		if (managedProperties != null)
		{
			return;
		}
		managedProperties = SearchUtilities.GetAllManagedProperties((bool?)true, (bool?)null);
		usingAllManagedProps = true;
		int num = managedProperties.Count();
		if (num < 2000)
		{
			ULS.SendTraceTag(5248902u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Returning {0} managed properties from the SPSite level", new object[1] { num }));
			return;
		}
		usingAllManagedProps = false;
		managedProperties = SearchUtilities.GetAllManagedProperties((SPSite)null, (bool?)true, (bool?)null, (bool?)true);
		num = managedProperties.Count();
		if (num >= 2000)
		{
			ULS.SendTraceTag(5248903u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Number of managed properties at the SSA level is higher than limit. Limit: {0}. Got: {1}. Using MPs with PID < 1000 || > 1000000000 (all OOB properties).", new object[2] { 2000, num }));
			managedProperties = managedProperties.Where((ManagedPropertyInfo mp) => mp.Pid < 1000 || mp.Pid > 1000000000);
		}
	}

	private void PopulatePropertiesDropDown(DropDownList ddl, string selected)
	{
		if (ddl == null)
		{
			ddl = new DropDownList();
		}
		ddl.ToolTip = StringResourceManager.GetString(LocStringId.ConfigureResultType_SelectProperty_ToolTip);
		ListItem item = new ListItem(StringResourceManager.GetString(LocStringId.ConfigureResultType_SelectProperty), string.Empty);
		ddl.Items.Add(item);
		ddl.SelectedIndex = ddl.Items.IndexOf(item);
		EnsureManagedProperties();
		if (managedProperties == null || !managedProperties.Any())
		{
			return;
		}
		foreach (ManagedPropertyInfo managedProperty in managedProperties)
		{
			if (managedProperty.Retrievable)
			{
				ListItem item2 = new ListItem(managedProperty.Name, managedProperty.Name);
				ddl.Items.Add(item2);
			}
		}
		if (selected != null)
		{
			ListItem listItem = ddl.Items.FindByValue(selected);
			if (listItem != null)
			{
				ddl.SelectedIndex = ddl.Items.IndexOf(listItem);
			}
		}
	}

	private void PopulateAdvancedConditionsSection()
	{
		ShouldEnableControls();
		bool flag = false;
		if (_PageResultType.Rules != null)
		{
			bool first = true;
			foreach (PropertyRule propertyRule in _PageResultType.Rules.PropertyRules)
			{
				if (!propertyRule.RuleNameLSID.HasValue)
				{
					flag = true;
					advancedConditionsSection.Collapsed = false;
					advancedConditionsTitle.InnerHtml = StringResourceManager.GetString(LocStringId.ConfigureResultType_FewerConditionsSection_Text);
					advancedConditionsTitle.Attributes.Add("expanded", "true");
					AddPropertySection(customRuleSection, propertyRule.PropertyName, propertyRule.PropertyOperator, propertyRule.PropertyValues, first);
					first = false;
				}
			}
		}
		if (_PageResultType.Rules == null || !flag)
		{
			AddPropertySection(customRuleSection, null, null, new List<string> { null }, first: true);
		}
	}

	private void RegisterPropertyId(string id)
	{
		HtmlInputHidden htmlInputHidden = propertyIdsHidden;
		htmlInputHidden.Value = htmlInputHidden.Value + id + ";";
	}

	private HyperLink GetAddValueLink(string valueSectionId, string propertyId)
	{
		HyperLink hyperLink = new HyperLink();
		hyperLink.NavigateUrl = "javascript:AddValueItem('" + SPHttpUtility.EcmaScriptStringLiteralEncode(valueSectionId) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(propertyId) + "')";
		hyperLink.CssClass = "ms-srch-admin-rt-subAction";
		hyperLink.Text = StringResourceManager.GetString(LocStringId.ConfigureResultType_AddValue);
		hyperLink.ToolTip = StringResourceManager.GetString(LocStringId.ConfigureResultType_AddPropertyValue_ToolTip);
		return hyperLink;
	}

	private HyperLink GetRemoveValueLink(string valueSectionId, string parentId)
	{
		HyperLink hyperLink = new HyperLink();
		hyperLink.NavigateUrl = "javascript:RemoveValueSection('" + SPHttpUtility.EcmaScriptStringLiteralEncode(valueSectionId) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(parentId) + "')";
		hyperLink.Text = StringResourceManager.GetString(LocStringId.ConfigureResultType_RemoveValue);
		hyperLink.CssClass = "ms-srch-admin-rt-inlineAction";
		return hyperLink;
	}

	private void AddPropertySection(HtmlGenericControl container, string propertyName, PropertyRuleOperator op, List<string> values, bool first)
	{
		bool flag = ShouldEnableControls();
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		if (!first)
		{
			htmlGenericControl.Attributes.Add("class", "ms-srch-admin-rt-controlRow");
		}
		container.Controls.Add(htmlGenericControl);
		TextBox textBox = new TextBox();
		textBox.Text = (string.IsNullOrEmpty(propertyName) ? StringResourceManager.GetString(LocStringId.ConfigureResultType_SelectProperty) : propertyName);
		textBox.Enabled = flag;
		textBox.CssClass = inlineControlClass;
		textBox.Style.Add(HtmlTextWriterStyle.BackgroundColor, "white");
		textBox.Style.Add("display", usingAllManagedProps ? "none" : null);
		textBox.ID = propertyName + "txt";
		htmlGenericControl.Controls.Add(textBox);
		DropDownList dropDownList = new DropDownList();
		PopulatePropertiesDropDown(dropDownList, propertyName);
		dropDownList.Enabled = flag;
		dropDownList.CssClass = inlineControlClass;
		dropDownList.ID = propertyName + "dd";
		htmlGenericControl.Controls.Add(dropDownList);
		dropDownList.Attributes.Add("onchange", "SetTextBoxFromDropDown('" + SPHttpUtility.EcmaScriptStringLiteralEncode(textBox.ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(dropDownList.ClientID) + "');");
		DropDownList dropDownList2 = new DropDownList();
		PopulateOperatorsDropDown(dropDownList2, op);
		dropDownList2.Enabled = flag;
		dropDownList2.CssClass = inlineControlClass;
		htmlGenericControl.Controls.Add(dropDownList2);
		dropDownList2.Attributes.Add("name", dropDownList.ClientID + operatorSuffix);
		RegisterPropertyId(htmlGenericControl.ClientID);
		HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("div");
		htmlGenericControl.Controls.Add(htmlGenericControl2);
		int num = 0;
		foreach (string value in values)
		{
			AddPropertyValueRow(htmlGenericControl2, value, dropDownList.ClientID + valueSuffix, num == 0);
			num++;
		}
		if (flag)
		{
			htmlGenericControl.Controls.Add(GetAddValueLink(htmlGenericControl2.ClientID, dropDownList.ClientID));
			htmlGenericControl.Controls.Add(GetPropertyActionsRow(htmlGenericControl.ClientID, container.ClientID, first));
		}
	}

	private void AddPropertyValueRow(HtmlGenericControl container, string value, string name, bool first)
	{
		bool flag = ShouldEnableControls();
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		htmlGenericControl.Attributes.Add("class", "ms-srch-admin-rt-controlRow");
		container.Controls.Add(htmlGenericControl);
		TextBox textBox = new TextBox();
		textBox.Enabled = ShouldEnableControls();
		textBox.CssClass = "ms-long";
		textBox.Attributes.Add("name", name);
		textBox.ToolTip = StringResourceManager.GetString(LocStringId.ConfigureResultType_PropertyValue_ToolTip);
		if (!string.IsNullOrEmpty(value))
		{
			textBox.Text = value;
		}
		htmlGenericControl.Controls.Add(textBox);
		if (!first && flag)
		{
			htmlGenericControl.Controls.Add(GetRemoveValueLink(htmlGenericControl.ClientID, container.ClientID));
		}
	}

	private HtmlGenericControl GetPropertyActionsRow(string sectionId, string parentId, bool first)
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl();
		htmlGenericControl.Attributes.Add("class", "ms-srch-admin-rt-propertyActions");
		HyperLink hyperLink = new HyperLink();
		hyperLink.NavigateUrl = "javascript:AddPropertySection('" + SPHttpUtility.EcmaScriptStringLiteralEncode(parentId) + "')";
		hyperLink.CssClass = "ms-srch-admin-rt-actionLink";
		hyperLink.Text = StringResourceManager.GetString(LocStringId.ConfigureResultType_AddProperty);
		hyperLink.ToolTip = StringResourceManager.GetString(LocStringId.ConfigureResultType_AddProperty_ToolTip);
		htmlGenericControl.Controls.Add(hyperLink);
		if (!first)
		{
			HyperLink hyperLink2 = new HyperLink();
			hyperLink2.NavigateUrl = "javascript:RemovePropertySection('" + SPHttpUtility.EcmaScriptStringLiteralEncode(sectionId) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(parentId) + "')";
			hyperLink2.Text = StringResourceManager.GetString(LocStringId.ConfigureResultType_RemoveProperty);
			hyperLink2.CssClass = "ms-srch-admin-rt-actionLink";
			htmlGenericControl.Controls.Add(hyperLink2);
		}
		return htmlGenericControl;
	}

	private void AddCommonTypeRow(HtmlGenericControl container, LocStringId? ruleNameLSID, bool first)
	{
		bool flag = ShouldEnableControls();
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		container.Controls.Add(htmlGenericControl);
		DropDownList dropDownList = new DropDownList();
		PopulateCommonTypesDropDown(dropDownList, ruleNameLSID);
		dropDownList.Enabled = flag;
		dropDownList.CssClass = "ms-srch-admin-rt-stackedControl";
		htmlGenericControl.Controls.Add(dropDownList);
		if (!first && flag)
		{
			htmlGenericControl.Controls.Add(GetRemoveValueLink(htmlGenericControl.ClientID, container.ClientID));
		}
	}

	private void PopulateConditionsSection()
	{
		bool visible = ShouldEnableControls();
		bool flag = false;
		if (_PageResultType.Rules != null)
		{
			int num = 0;
			foreach (PropertyRule propertyRule in _PageResultType.Rules.PropertyRules)
			{
				if (propertyRule.RuleNameLSID.HasValue)
				{
					flag = true;
					AddCommonTypeRow(commonTypeDropDownSection, propertyRule.RuleNameLSID, num == 0);
					num++;
				}
			}
		}
		if (_PageResultType.Rules == null || !flag)
		{
			AddCommonTypeRow(commonTypeDropDownSection, null, first: true);
		}
		addCommonTypeLink.Visible = visible;
	}

	private void PopulateOperatorsDropDown(DropDownList ddl, PropertyRuleOperator selected)
	{
		if (ddl == null)
		{
			ddl = new DropDownList();
		}
		ddl.ToolTip = StringResourceManager.GetString(LocStringId.ConfigureResultType_SelectOperator_ToolTip);
		foreach (PropertyRuleOperator.DefaultOperator key in PropertyRuleOperator.DefaultOperators.Keys)
		{
			PropertyRuleOperator propertyRuleOperator = PropertyRuleOperator.DefaultOperators[key];
			string text = propertyRuleOperator.Name;
			if (propertyRuleOperator.NameLSID.HasValue)
			{
				text = StringResourceManager.GetString(propertyRuleOperator.NameLSID.Value);
			}
			ListItem item = new ListItem(text, key.ToString());
			ddl.Items.Add(item);
		}
		if (selected != null && PropertyRuleOperator.RepresentationDictionary.ContainsKey(selected.Representation))
		{
			PropertyRuleOperator.DefaultOperator defaultOperator = PropertyRuleOperator.RepresentationDictionary[selected.Representation];
			ListItem listItem = ddl.Items.FindByValue(defaultOperator.ToString());
			if (listItem != null)
			{
				ddl.SelectedIndex = ddl.Items.IndexOf(listItem);
			}
		}
		ddl.Enabled = ShouldEnableControls();
	}

	private void PopulateCommonTypesDropDown(DropDownList ddl, LocStringId? selected)
	{
		if (ddl == null)
		{
			ddl = new DropDownList();
		}
		ddl.ToolTip = StringResourceManager.GetString(LocStringId.ConfigureResultType_SelectValue_DropDown_ToolTip);
		ListItem item = new ListItem(StringResourceManager.GetString(LocStringId.ConfigureResultType_SelectValue), string.Empty);
		ddl.Items.Add(item);
		ddl.SelectedIndex = ddl.Items.IndexOf(item);
		foreach (LocStringId key in PropertyRule.MappedPropertyRules.Map.Keys)
		{
			ListItem item2 = new ListItem(StringResourceManager.GetString(key), key.ToString());
			ddl.Items.Add(item2);
		}
		if (selected.HasValue)
		{
			ListItem listItem = ddl.Items.FindByValue(selected.Value.ToString());
			if (listItem != null)
			{
				ddl.SelectedIndex = ddl.Items.IndexOf(listItem);
			}
		}
		ddl.Enabled = ShouldEnableControls();
	}

	private void GetDisplayTemplates()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (displayTemplates == null)
		{
			displayTemplates = new Dictionary<string, SPListItem>();
		}
		SPListItemCollection applicableDisplayTemplates = DisplayTemplateDropDown.GetApplicableDisplayTemplates("SearchResults", "Item");
		foreach (SPListItem item in (SPBaseCollection)applicableDisplayTemplates)
		{
			SPListItem val = item;
			if (!string.IsNullOrEmpty(val.Url))
			{
				string key = SPUtility.SiteRelativeUrlPrefix + val.Url;
				displayTemplates.Add(key, val);
			}
		}
	}

	private void PopulateDisplayTemplateData()
	{
		ListItem item = new ListItem(StringResourceManager.GetString(LocStringId.ConfigureResultType_SelectDisplayTemplate), string.Empty);
		displayTemplateDropDownList.Items.Add(item);
		displayTemplateDropDownList.SelectedIndex = displayTemplateDropDownList.Items.IndexOf(item);
		foreach (SPListItem value2 in displayTemplates.Values)
		{
			if (!string.IsNullOrEmpty(value2.Url))
			{
				string value = SPUtility.SiteRelativeUrlPrefix + value2.Url;
				ListItem item2 = new ListItem(value2.Title, value);
				displayTemplateDropDownList.Items.Add(item2);
			}
		}
		displayTemplateDropDownList.Attributes["onchange"] = "var url = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(displayTemplateUrl.ClientID) + "');if(url){ url.innerHTML = this.value; if(this.value == \"\"){ url.style.display = \"none\";}else{ url.style.display = \"\";}}";
		if (!string.IsNullOrEmpty(_PageResultType.DisplayTemplateUrl))
		{
			displayTemplateUrl.Text = _PageResultType.DisplayTemplateUrl;
			displayTemplateUrl.Style.Add(HtmlTextWriterStyle.Display, "");
			ListItem listItem = displayTemplateDropDownList.Items.FindByValue(_PageResultType.DisplayTemplateUrl);
			if (listItem != null)
			{
				displayTemplateDropDownList.SelectedIndex = displayTemplateDropDownList.Items.IndexOf(listItem);
			}
		}
	}

	private void RegisterScripts()
	{
		string text = "                    \r\n                    var propertyIdx = 0;\r\n                    var commonTypeIdx = 1;\r\n\r\n                    function InitializeSectionExpansion(){\r\n                        var img = document.getElementById('" + advancedConditionsSection.ImageClientId + "');\r\n                        if(img && img.parentNode && img.parentNode.parentNode){\r\n                            img.parentNode.parentNode.style.display = 'inline';\r\n                        }                  \r\n                    }\r\n\r\n                    _spBodyOnLoadFunctionNames.push('InitializeSectionExpansion');\r\n                  \r\n                    function setFocusToFirstChild(element) {\r\n                        var element = getFirstElementChild(element);\r\n                        if (element && element.focus) {\r\n                            element.focus();\r\n                        }\r\n                    }\r\n                    \r\n                    function getFirstElementChild(element) {\r\n                        if (element == null) {\r\n                            return element;\r\n                        }\r\n\r\n                        var node = element.firstChild;\r\n                        var firstElementChild = null;  \r\n\r\n                        while (node != null) {\r\n                             if (node.nodeType === 1) { \r\n                                firstElementChild = node; \r\n                                break; \r\n                            } \r\n                            node = node.nextSibling\r\n                        }\r\n                        return firstElementChild;\r\n                    }\r\n\r\n                    function AddCommonTypeDropDown() \r\n                    {\r\n                        var container = document.createElement('div');\r\n                        var dropdown = document.getElementById('" + commonTypeDropDownHidden.ClientID + "');\r\n                        if(dropdown && container){\r\n                            var clone = dropdown.cloneNode(true);\r\n                            if(clone){                                \r\n                                container.id = '" + operatorSuffix + "' + commonTypeIdx;\r\n                                clone.id += commonTypeIdx;\r\n                                var remove = GetRemoveValueLink(container.id, '" + commonTypeDropDownSection.ClientID + "');\r\n                                container.appendChild(clone);\r\n                                container.appendChild(remove);\r\n                                clone.style.display = ''; \r\n                                var section = document.getElementById('" + commonTypeDropDownSection.ClientID + "');                               \r\n                                if(section){\r\n                                    section.appendChild(container);\r\n                                    clone.focus();\r\n                                }                               \r\n                                commonTypeIdx++;\r\n                            }\r\n                        }\r\n                    }    \r\n                    \r\n                    function GetAddPropertyLink()\r\n                    {\r\n                        var href = 'javascript:AddPropertySection()';\r\n                        return GetLink(href, '" + StringResourceManager.GetString(LocStringId.ConfigureResultType_AddProperty) + "');\r\n                    }\r\n\r\n                    function GetAddValueLink(valueSectionid, propertyId)\r\n                    {\r\n                        var href = 'javascript:AddValueItem(\\'' + valueSectionid + '\\', \\'' + propertyId + '\\')';\r\n                        var link = GetLink(href, '" + StringResourceManager.GetString(LocStringId.ConfigureResultType_AddValue) + "');\r\n                        link.className = 'ms-srch-admin-rt-subAction';\r\n                        return link;\r\n                    }\r\n\r\n                    function GetRemovePropertyLink(id, sectionIdToFocus)\r\n                    {\r\n                        var href = 'javascript:RemovePropertySection(\\'' + id + '\\', \\'' + sectionIdToFocus + '\\')';\r\n                        return GetLink(href, '" + StringResourceManager.GetString(LocStringId.ConfigureResultType_RemoveProperty) + "');\r\n                    }\r\n\r\n                    function GetRemoveValueLink(id, sectionIdToFocus)\r\n                    {\r\n                        var link = GetRemoveLink('" + StringResourceManager.GetString(LocStringId.ConfigureResultType_RemoveValue) + "', id, sectionIdToFocus);\r\n                        link.className = 'ms-srch-admin-rt-inlineAction';\r\n                        return link;\r\n                    }\r\n\r\n                    function GetRemoveLink(text, id, sectionIdToFocus)\r\n                    {\r\n                        var href = 'javascript:RemoveValueSection(\\'' + id + '\\', \\'' + sectionIdToFocus + '\\')';\r\n                        return GetLink(href, text);\r\n                    }\r\n\r\n                    function GetLink(href, text)\r\n                    {\r\n                        var link = document.createElement('a');\r\n                        link.className = 'ms-srch-admin-rt-actionLink';\r\n                        link.href = href;\r\n                        link.innerHTML = text;\r\n                        return link;\r\n                    }\r\n\r\n                    function RegisterPropertyId(id)\r\n                    {\r\n                        var propertyIds = document.getElementById('" + propertyIdsHidden.ClientID + "');\r\n                        if(propertyIds){\r\n                            propertyIds.value += id + ';';\r\n                        }\r\n                    }\r\n\r\n                    function UnregisterPropertyId(id)\r\n                    {\r\n                        var propertyIds = document.getElementById('" + propertyIdsHidden.ClientID + "');\r\n                        if(propertyIds){\r\n                            propertyIds.value = propertyIds.value.replace(id + ';','');\r\n                        }\r\n                    }\r\n\r\n                    function SetTextBoxFromDropDown(txtId, ddId)\r\n                    {\r\n                        var txt = document.getElementById(txtId);\r\n                        var dd = document.getElementById(ddId);\r\n                        \r\n                        txt.value = dd.value;\r\n                    }\r\n\r\n                    function AddPropertySection()\r\n                    {\r\n                        var propSection = document.getElementById('" + customRuleSectionHidden.ClientID + "');\r\n                        if(propSection){\r\n                            var clone = propSection.cloneNode(true);\r\n                            if(clone){\r\n                                clone.id += propertyIdx++;\r\n                                var baseId = clone.id + '" + propertySuffix + "';\r\n                                var propTextbox = document.getElementById('" + propertyTextboxHidden.ClientID + "');\r\n                                if(propTextbox){\r\n                                    var clonePropTextbox = propTextbox.cloneNode(true);                                    \r\n                                    if(clonePropTextbox){\r\n                                        clonePropTextbox.id = baseId + 'txt';                                         \r\n                                        clonePropTextbox.name = clonePropTextbox.id;\r\n                                        clonePropTextbox.style.display = '" + (usingAllManagedProps ? "none" : "") + "';\r\n                                        clone.appendChild(clonePropTextbox);\r\n                                    }\r\n                                }\r\n                                var propDropDown = document.getElementById('" + propertyDropDownHidden.ClientID + "');\r\n                                if(propDropDown){\r\n                                    var clonePropDropDown = propDropDown.cloneNode(true);                                    \r\n                                    if(clonePropDropDown){\r\n                                        clonePropDropDown.id = baseId;                                         \r\n                                        clonePropDropDown.name = clonePropDropDown.id;\r\n                                        clonePropDropDown.style.display = '';\r\n                                        clonePropDropDown.onchange = function(){SetTextBoxFromDropDown(clonePropTextbox.id, clonePropDropDown.id);};\r\n                                        clone.appendChild(clonePropDropDown);\r\n                                    }\r\n                                }\r\n                                var opDropDown = document.getElementById('" + operatorDropDownHidden.ClientID + "');\r\n                                if(opDropDown){\r\n                                    var cloneOpDropDown = opDropDown.cloneNode(true);\r\n                                    if(cloneOpDropDown){\r\n                                        cloneOpDropDown.id = baseId + '" + operatorSuffix + "';\r\n                                        cloneOpDropDown.name = cloneOpDropDown.id;\r\n                                        cloneOpDropDown.style.display = '';\r\n                                        clone.appendChild(cloneOpDropDown);\r\n                                    }\r\n                                }\r\n                                var valueSection = document.createElement('div');\r\n                                if(valueSection){\r\n                                    var valueContainer = GetValueSection(baseId);\r\n                                    valueSection.appendChild(valueContainer);\r\n                                    var add = GetAddValueLink(valueContainer.id, clonePropDropDown.id);\r\n                                    valueSection.appendChild(add);   \r\n                                    clone.appendChild(valueSection);\r\n                                }\r\n                                var propertyActions = document.createElement('div');\r\n                                propertyActions.className = 'ms-srch-admin-rt-propertyActions';\r\n                                var add = GetAddPropertyLink();\r\n                                propertyActions.appendChild(add);\r\n                                var remove = GetRemovePropertyLink(clone.id, '" + customRuleSection.ClientID + "');\r\n                                propertyActions.appendChild(remove);\r\n                                clone.appendChild(propertyActions);\r\n                                clone.style.display = '';\r\n                                var pageSection = document.getElementById('" + customRuleSection.ClientID + "');\r\n                                if(pageSection){\r\n                                    pageSection.appendChild(clone);\r\n                                    RegisterPropertyId(clone.id);\r\n                                }\r\n                            }\r\n                        }\r\n                    }\r\n\r\n                    function GetValueSection(propertySectionId)\r\n                    {\r\n                        var div = document.createElement('div');\r\n                        div.id = propertySectionId + '_values';\r\n                        div.values = 0;\r\n                        var item = GetValueItem(div.values, true, propertySectionId);\r\n                        if(item){\r\n                            div.appendChild(item);\r\n                            div.values++;    \r\n                        }                        \r\n                        return div;\r\n                    }\r\n\r\n                    function AddValueItem(valuesSectionId, propertyId)\r\n                    {\r\n                        var section = document.getElementById(valuesSectionId);\r\n                        if(section){\r\n                            if(section.childNodes){\r\n                                var children = section.childNodes.length;\r\n                            }\r\n                            if(!section.values){\r\n                                if(section.childNodes){\r\n                                    section.values = children;\r\n                                }else{\r\n                                    section.values = 0;\r\n                                }\r\n                            }\r\n                            var item = GetValueItem(section.values, children == 0, propertyId, valuesSectionId);\r\n                            if(item){\r\n                                section.appendChild(item);\r\n                                section.values++;\r\n                                setFocusToFirstChild(item);\r\n                            }\r\n                        }\r\n                    }\r\n\r\n                    function GetValueItem(currentValueIndex, isFirst, propertyId, sectionIdToFocus)\r\n                    {\r\n                        var textBox = document.getElementById('" + valueTextBoxHidden.ClientID + "');\r\n                        if(textBox){\r\n                            var clone = textBox.cloneNode(true);\r\n                            if(clone){\r\n                                var div = document.createElement('div');\r\n                                var nextIndex = currentValueIndex + 1;\r\n                                clone.id += propertyIdx + '_value' + nextIndex;\r\n                                clone.name = clone.id;\r\n                                div.id += propertyIdx + '_parent' + nextIndex;\r\n                                div.className = 'ms-srch-admin-rt-controlRow';\r\n                                clone.style.display = '';\r\n                                clone.title = '" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ConfigureResultType_PropertyValue_ToolTip)) + "';\r\n                                div.appendChild(clone);\r\n                                if(!isFirst){\r\n                                    var remove = GetRemoveValueLink(div.id, sectionIdToFocus);\r\n                                    div.appendChild(remove);\r\n                                }                                     \r\n                                return div;\r\n                            }\r\n                        }\r\n                    }\r\n\r\n                    function RemovePropertySection(id, sectionIdToFocus)\r\n                    {\r\n                        UnregisterPropertyId(id);\r\n                        RemoveSection(id, sectionIdToFocus);\r\n                    }\r\n\r\n                    function RemoveValueSection(id, sectionIdToFocus)\r\n                    {\r\n                        RemoveSection(id, sectionIdToFocus);\r\n                    }\r\n\r\n                    function RemoveSection(id, sectionIdToFocus)\r\n                    {\r\n                        var el = document.getElementById(id);\r\n                        if(el){\r\n                            var parent = el.parentNode;\r\n                            if(parent){\r\n                                parent.removeChild(el);\r\n                                var section = document.getElementById(sectionIdToFocus);\r\n                                var element = getFirstElementChild(section)\r\n                                setFocusToFirstChild(element);\r\n                            }\r\n                        }   \r\n                    }\r\n\r\n                    function ToggleSectionTitle(section, expandedTitle, collapsedTitle){\r\n                        if(section.expanded){\r\n                            section.innerHTML = collapsedTitle;\r\n                            section.expanded = false;\r\n                        } else {\r\n                            section.innerHTML = expandedTitle;\r\n                            section.expanded = true;\r\n                        }\r\n\r\n                        isAdvancedConditionsSectionExpanded = section.expanded;\r\n                    }\r\n\r\n                    function CollectRuleValues()\r\n                    {\r\n                        var serializedIdContainer = document.getElementById('" + serializedRuleIdsHidden.ClientID + "');\r\n                        var propertyIds = document.getElementById('" + propertyIdsHidden.ClientID + "');\r\n                        if(serializedIdContainer && propertyIds){\r\n                            serializedIdContainer.value = '';\r\n                            var ids = propertyIds.value.split(';');\r\n                            for(var i = 0; i < ids.length; i++){\r\n                                var section = document.getElementById(ids[i]);\r\n                                var serializedIds = '';\r\n                                if(section){\r\n                                    // 1st input and 1st dropdown are the managed property: use the input.\r\n                                    var dropDowns = section.getElementsByTagName('select');\r\n                                    var values = section.getElementsByTagName('input');\r\n                                    if(dropDowns && values){\r\n                                        serializedIds += GetFormReference(values[0]) + '|';\r\n                                        serializedIds += GetFormReference(dropDowns[1]) + '|';\r\n                                     \r\n                                        for(var j = 1; j < values.length; j++){\r\n                                            serializedIds += GetFormReference(values[j]) + ';';\r\n                                        }\r\n                                        serializedIds += '||';\r\n                                    }\r\n                                    serializedIdContainer.value += serializedIds;\r\n                                }\r\n                            }\r\n                        }\r\n                        var commonTypesContainer = document.getElementById('" + commonTypesHidden.ClientID + "');\r\n                        var commonTypesSection = document.getElementById('" + commonTypeDropDownSection.ClientID + "');\r\n\r\n                        if(commonTypesContainer && commonTypesSection){\r\n                            var values = '';\r\n                            var dropDowns = commonTypesSection.getElementsByTagName('select');\r\n                            if(dropDowns){\r\n                                for(var i = 0; i < dropDowns.length; i++){\r\n                                    values += dropDowns[i].value + ';';\r\n                                }\r\n                                commonTypesContainer.value = values;\r\n                            }\r\n                        }\r\n                    }\r\n                    \r\n                    function GetFormReference(el)\r\n                    {\r\n                        if(el.name != null && el.name != undefined)\r\n                        {\r\n                            return el.name;\r\n                        }\r\n                        return el.id;\r\n                    }\r\n\r\n                    //\r\n                    // InputFormControl instances are rendered as several table rows that are sibling nodes. We need to\r\n                    // show/hide them, but there's no common parent node we can use to do this. So at page load time,\r\n                    // get an array containing all the elements that make up the control so we can quickly show/hide it.\r\n                    //\r\n                    var optimizeCheckboxControlElements = new Array();\r\n                    var commonTypeDropDownControlElements = new Array();\r\n                    var conditionsSeparatorControlElements = new Array();\r\n                    var advancedConditionsTitleElements = new Array();\r\n                    var advancedConditionsSectionElements = new Array();\r\n                    var openSearchNoPropertyMatchingMessageElement = new Array();\r\n\r\n                    var isAdvancedConditionsSectionExpanded = false;\r\n\r\n                    function InitializeFormControlElementArrays()\r\n                    {\r\n                        var tableRows = document.getElementsByTagName(\"tr\");\r\n                        if(tableRows == null)\r\n                        {\r\n                            return;\r\n                        }\r\n\r\n                        for(var i = 0; i < tableRows.length; ++i)\r\n                        {\r\n                            if(tableRows[i] == null || tableRows[i].id == null)\r\n                            {\r\n                                continue;\r\n                            }\r\n\r\n                            if(tableRows[i].id.indexOf('" + ((Control)(object)optimizeCheckBoxControl).ClientID + "') == 0)\r\n                            {\r\n                                optimizeCheckboxControlElements.push(tableRows[i]);\r\n                            }\r\n                            else if(tableRows[i].id.indexOf('" + ((Control)(object)commonTypeDropDownControl).ClientID + "') == 0)\r\n                            {\r\n                                commonTypeDropDownControlElements.push(tableRows[i]);\r\n                            }\r\n                            else if(tableRows[i].id.indexOf('" + ((Control)(object)conditionsSeparatorControl).ClientID + "') == 0)\r\n                            {\r\n                                conditionsSeparatorControlElements.push(tableRows[i]);\r\n                            }\r\n                            else if(tableRows[i].id.indexOf('" + ((Control)(object)advancedConditionsSection).ClientID + "_') == 0)\r\n                            {\r\n                                advancedConditionsTitleElements.push(tableRows[i]);\r\n                            }\r\n                            else if(tableRows[i].id.indexOf('" + ((Control)(object)advancedConditionsSection).ClientID + "') == 0)\r\n                            {\r\n                                advancedConditionsSectionElements.push(tableRows[i]);\r\n                            }\r\n                        }\r\n\r\n                        var openSearchMessageElement = document.getElementById('" + openSearchNoPropertyMatchingMessage.ClientID + "');\r\n                        if(openSearchMessageElement != null)\r\n                        {\r\n                            openSearchNoPropertyMatchingMessageElement[0] = openSearchMessageElement;\r\n                        }\r\n                    }\r\n\r\n                    _spBodyOnLoadFunctionNames.push('InitializeFormControlElementArrays');\r\n\r\n                    function OnSourceChanged(sourceDropDown, providerDropDown)\r\n                    {\r\n                        if(!sourceDropDown || !providerDropDown)\r\n                        {\r\n                            return;\r\n                        }\r\n\r\n                        var selectedProviderId = providerDropDown.options[sourceDropDown.selectedIndex].value;\r\n                        if(selectedProviderId.toLowerCase() === '" + SearchProvider.OpenSearchProviderId + "'.toLowerCase())\r\n                        {\r\n                            SetElementDisplayStyle(optimizeCheckboxControlElements, 'none');\r\n                            SetElementDisplayStyle(commonTypeDropDownControlElements, 'none');\r\n                            SetElementDisplayStyle(conditionsSeparatorControlElements, 'none');\r\n                            SetElementDisplayStyle(advancedConditionsTitleElements, 'none');\r\n                            SetElementDisplayStyle(advancedConditionsSectionElements, 'none');\r\n                            SetElementDisplayStyle(openSearchNoPropertyMatchingMessageElement, '');\r\n                        }\r\n                        else if(selectedProviderId.toLowerCase() === '" + SearchProvider.RemoteSharePointProviderId + "'.toLowerCase())\r\n                        {\r\n                            SetElementDisplayStyle(optimizeCheckboxControlElements, 'none');\r\n                            SetElementDisplayStyle(commonTypeDropDownControlElements, '');\r\n                            SetElementDisplayStyle(conditionsSeparatorControlElements, '');\r\n                            SetElementDisplayStyle(advancedConditionsTitleElements, '');\r\n                            SetElementDisplayStyle(openSearchNoPropertyMatchingMessageElement, 'none');\r\n\r\n                            if(isAdvancedConditionsSectionExpanded)\r\n                            {\r\n                                SetElementDisplayStyle(advancedConditionsSectionElements, '');\r\n                            }\r\n                        }\r\n                        else\r\n                        {\r\n                            SetElementDisplayStyle(optimizeCheckboxControlElements, '');\r\n                            SetElementDisplayStyle(commonTypeDropDownControlElements, '');\r\n                            SetElementDisplayStyle(conditionsSeparatorControlElements, '');\r\n                            SetElementDisplayStyle(advancedConditionsTitleElements, '');\r\n                            SetElementDisplayStyle(openSearchNoPropertyMatchingMessageElement, 'none');\r\n\r\n                            if(isAdvancedConditionsSectionExpanded)\r\n                            {\r\n                                SetElementDisplayStyle(advancedConditionsSectionElements, '');\r\n                            }\r\n                        }\r\n                    }\r\n\r\n                    function SetElementDisplayStyle(elements, display)\r\n                    {\r\n                        for(var i = 0; i < elements.length; ++i)\r\n                        {\r\n                            if(elements[i] != null)\r\n                            {\r\n                                elements[i].style.display = display;\r\n                            }\r\n                        }\r\n                    }\r\n            ";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "__AddConfigureResultTypeScripts__", text);
	}

	private void SetActionLinks()
	{
		bool visible = false;
		bool visible2 = false;
		if (_PageResultType != null)
		{
			if (!_PageResultType.BuiltIn && _PageAction == ResultTypePageAction.View && _PageResultType.Owner.Level <= _PageLevel)
			{
				visible = true;
			}
			if (_PageAction == ResultTypePageAction.View)
			{
				visible2 = true;
			}
			editResultTypeButton.NavigateUrl = pageUrl + "?action=edit&id=" + _PageResultType.ID + "&" + base.PageLevelParam;
			copyResultTypeButton.NavigateUrl = pageUrl + "?action=new&id=" + _PageResultType.ID + "&" + base.PageLevelParam;
		}
		((Control)(object)editResultTypeButton).Visible = visible;
		((Control)(object)copyResultTypeButton).Visible = visible2;
	}
}
