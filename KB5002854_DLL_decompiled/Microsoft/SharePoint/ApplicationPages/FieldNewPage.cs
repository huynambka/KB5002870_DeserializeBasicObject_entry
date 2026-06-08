using System;
using System.Collections;
using System.Collections.Specialized;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class FieldNewPage : FieldCustomizationPage
{
	private RadioButton[] m_radioButtonCollection;

	protected CheckBox CheckboxAddToDefView;

	protected new CheckBox CheckboxAddToAllContentTypes;

	protected Control AddToContentTypeSection;

	protected Control PushDownSection;

	protected InputFormSection BranchingSettingsSection;

	protected RadioButton RadPushDownYes;

	protected PlaceHolder FieldTypeMissingWarning;

	protected PlaceHolder FieldTypeWarningForDocLibSupport;

	protected Control CustomizationSection;

	protected Literal CreateNewColumn;

	protected Literal AddColumn;

	protected Literal FldNewPageName;

	protected Button BtnAddMore;

	private string m_preSelectedFieldType;

	private string m_selectedFieldType;

	private SPFieldTypeDefinition m_SelectedFieldTypeDefinition;

	private string PreSelectedFieldType
	{
		get
		{
			if (m_preSelectedFieldType == null)
			{
				m_preSelectedFieldType = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "FieldTypeParam");
				if (m_preSelectedFieldType == null)
				{
					m_preSelectedFieldType = string.Empty;
				}
			}
			return m_preSelectedFieldType;
		}
	}

	private string SelectedFieldType
	{
		get
		{
			if (m_selectedFieldType == null)
			{
				((Control)(object)this).EnsureChildControls();
				for (int i = 0; i < ((SPBaseCollection)base.FieldTypes).Count; i++)
				{
					if (m_radioButtonCollection[i] != null && m_radioButtonCollection[i].Checked)
					{
						m_selectedFieldType = base.FieldTypes[i].TypeName;
						break;
					}
				}
			}
			return m_selectedFieldType;
		}
	}

	private SPFieldTypeDefinition SelectedFieldTypeDefinition
	{
		get
		{
			if (m_SelectedFieldTypeDefinition == null)
			{
				((Control)(object)this).EnsureChildControls();
				for (int i = 0; i < ((SPBaseCollection)base.FieldTypes).Count; i++)
				{
					if (m_radioButtonCollection[i] != null && m_radioButtonCollection[i].Checked)
					{
						m_SelectedFieldTypeDefinition = base.FieldTypes[i];
						break;
					}
				}
			}
			return m_SelectedFieldTypeDefinition;
		}
	}

	private bool CreateBusinessDataLookupFieldInstead
	{
		get
		{
			bool result = false;
			LookupFieldEditor lookupFieldEditor = m_fieldEditor as LookupFieldEditor;
			if (SelectedFieldType == "Lookup" && lookupFieldEditor != null)
			{
				result = lookupFieldEditor.CreateBusinessDataLookupFieldInstead;
			}
			return result;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Invalid comparison between Unknown and I4
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Invalid comparison between Unknown and I4
		base.OnLoad(e);
		((Control)(object)this).EnsureChildControls();
		if (!((Page)(object)this).IsPostBack)
		{
			if (base.List == null)
			{
				string defaultGroup = SPResource.GetString("CustomColumnsGroup", new object[0]);
				ContentTypePageUtil.FetchFieldGroups((ICollection)((UnsecuredLayoutsPageBase)this).Web.AvailableFields, SelectExistingGroupName, defaultGroup, null);
				string text = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "GroupNameParam");
				if (text != null)
				{
					text = text.Trim();
				}
				if (!string.IsNullOrEmpty(text))
				{
					ListItem listItem = SelectExistingGroupName.Items.FindByValue(text);
					if (listItem != null)
					{
						SelectExistingGroupName.Value = text;
					}
					else
					{
						RadNewGroup.Checked = true;
						TxtNewGroupName.Text = text;
					}
				}
				if (base.ContentType == null)
				{
					PushDownSection.Visible = false;
				}
				else
				{
					RadioButtonRequiredYes.Enabled = false;
					RadioButtonRequiredNo.Enabled = false;
				}
				if (!SPUtility.IsCompatibilityLevel15Up)
				{
					AddColumn.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("fldedit_addsitecolumn", new object[0]);
				}
			}
			else
			{
				((Control)(object)GroupSection).Visible = false;
				PushDownSection.Visible = false;
			}
			if (!BasicFieldEditPage.CanSetUniquenessOnNewFieldCore(((UnsecuredLayoutsPageBase)this).Web, SelectedFieldType))
			{
				((Control)(object)EnforceUniqueValuesProperty).Visible = false;
			}
			TxtFieldTitle.Text = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "DisplayNameParam");
			TxtFieldDescription.Text = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "DescriptionParam");
			if (TxtFieldCustomFormatter != null)
			{
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.FieldNoCodeCustomization))
				{
					TxtFieldCustomFormatter.Text = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "CustomFormatterParam");
				}
				else
				{
					TxtFieldCustomFormatter.Visible = false;
				}
			}
			if (string.IsNullOrEmpty(PreSelectedFieldType))
			{
				((Control)(object)this).Page.SetFocus(TxtFieldTitle);
			}
			NewGroupFieldMissingWarning.Visible = false;
			FieldTypeMissingWarning.Visible = false;
			if (base.List != null && (int)base.List.BaseType == 1 && SelectedFieldType != null && !Enum.IsDefined(typeof(SPFieldType), SelectedFieldType) && !SelectedFieldTypeDefinition.AllowBaseTypeRendering)
			{
				FieldTypeWarningForDocLibSupport.Visible = true;
			}
			else
			{
				FieldTypeWarningForDocLibSupport.Visible = false;
			}
			if (base.List != null && (int)base.List.BaseType == 4)
			{
				((Control)(object)BranchingSettingsSection).Visible = true;
			}
			else
			{
				((Control)(object)BranchingSettingsSection).Visible = false;
			}
		}
		SPFeatureActivationManager.ProvisionFieldsAndContentTypes(((Control)(object)this).Context);
	}

	protected override void CreateChildControls()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Invalid comparison between Unknown and I4
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Invalid comparison between Unknown and I4
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Invalid comparison between Unknown and I4
		base.CreateChildControls();
		CheckboxAddToDefView.ID = "onetidIOAddToDefView";
		CheckboxAddToAllContentTypes.ID = "onetidAddToAllContentTypes";
		if (base.List != null && (int)base.List.BaseType == 4)
		{
			CreateNewColumn.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("fldedit_createnewquestion", new object[0]));
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				AddColumn.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("fldedit_addquestion", new object[0]));
			}
			BtnOk.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("multipages_finishbutton_text", new object[0]);
			FldNewPageName.Text = "qstnew.aspx";
			BtnAddMore.Visible = true;
		}
		else
		{
			BtnAddMore.Visible = false;
		}
		m_radioButtonCollection = new RadioButton[((SPBaseCollection)base.FieldTypes).Count];
		for (int i = 0; i < ((SPBaseCollection)base.FieldTypes).Count; i++)
		{
			if (!base.FieldTypes[i].UserCreatable)
			{
				continue;
			}
			if (base.List == null)
			{
				if (!base.FieldTypes[i].ShowOnColumnTemplateCreate)
				{
					continue;
				}
			}
			else if ((int)base.List.BaseType == 0)
			{
				if (!base.FieldTypes[i].ShowOnListCreate)
				{
					continue;
				}
			}
			else if ((int)base.List.BaseType == 1)
			{
				if (!base.FieldTypes[i].ShowOnDocumentLibraryCreate)
				{
					continue;
				}
			}
			else if ((int)base.List.BaseType == 4 && !base.FieldTypes[i].ShowOnSurveyCreate)
			{
				continue;
			}
			if (!(base.FieldTypes[i].TypeName == "MultiChoice"))
			{
				RadioButton radioButton = new RadioButton();
				radioButton.ID = "L_onetidType" + base.FieldTypes[i].TypeName;
				radioButton.Text = SPHttpUtility.NoEncode(base.FieldTypes[i].TypeShortDescription);
				radioButton.ToolTip = radioButton.Text;
				radioButton.CssClass = "ms-authoringcontrols";
				radioButton.GroupName = "type";
				if (base.FieldTypes[i].TypeName == PreSelectedFieldType)
				{
					radioButton.Checked = true;
					((Control)(object)this).Page.SetFocus(radioButton);
				}
				StringBuilder stringBuilder = new StringBuilder(255);
				stringBuilder.Append("return UpdatePage('");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(base.FieldTypes[i].TypeName));
				if (ShouldUseNewFieldPage(base.FieldTypes[i].TypeName))
				{
					stringBuilder.Append("', true)");
				}
				else
				{
					stringBuilder.Append("', false)");
				}
				radioButton.Attributes["onclick"] = stringBuilder.ToString();
				((Control)(object)FieldTypeSelectionControls).Controls.Add(radioButton);
				m_radioButtonCollection[i] = radioButton;
			}
		}
		if (base.List == null)
		{
			CheckboxAddToDefView.Visible = false;
			CheckboxAddToAllContentTypes.Visible = false;
			return;
		}
		if ((int)base.List.BaseType == 4)
		{
			CheckboxAddToDefView.Visible = false;
		}
		else
		{
			Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)(object)this).Request, "AddToView");
			if (base.List.DefaultView == null || (guid.HasValue && base.List.DefaultView.ID.Equals(guid.Value)))
			{
				CheckboxAddToDefView.Visible = false;
			}
			else
			{
				CheckboxAddToDefView.Visible = true;
				if (guid.HasValue)
				{
					CheckboxAddToDefView.Checked = false;
				}
			}
		}
		if (base.List.ContentTypesEnabled)
		{
			CheckboxAddToAllContentTypes.Visible = true;
		}
		else
		{
			CheckboxAddToAllContentTypes.Visible = false;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		CustomizationSection.Visible = Customization.HasControls();
	}

	protected void BtnOk_Click(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsValid && Save())
		{
			if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
			{
				((LayoutsPageBase)this).SendResponseForPopUI();
			}
			else
			{
				Redirect();
			}
		}
	}

	protected void BtnAddMore_Click(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsValid && Save())
		{
			string text = "qstNew.aspx?List=" + SPHttpUtility.UrlKeyValueEncode(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "List"));
			SPUtility.Redirect(text, (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
	}

	private bool Save()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Invalid comparison between Unknown and I4
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected O, but got Unknown
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Invalid comparison between Unknown and I4
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		if (string.IsNullOrEmpty(SelectedFieldType))
		{
			FieldTypeMissingWarning.Visible = true;
			return false;
		}
		string groupName = GetGroupName();
		if (groupName == null)
		{
			NewGroupFieldMissingWarning.Visible = true;
			return false;
		}
		string text = TxtFieldTitle.Text.Trim();
		string text2 = SelectedFieldType;
		if (CreateBusinessDataLookupFieldInstead)
		{
			text2 = "BusinessData";
		}
		SPField val = base.Fields.CreateNewField(text2, text);
		if (val == null)
		{
			throw new SPException(SPResource.GetString("CannotCreateFieldOfGivenType", new object[1] { SelectedFieldType }));
		}
		string text3 = TxtFieldDescription.Text.Trim();
		if (!string.IsNullOrEmpty(text3))
		{
			val.Description = text3;
		}
		if (TxtFieldCustomFormatter != null)
		{
			string text4 = TxtFieldCustomFormatter.Text.Trim();
			if (!string.IsNullOrEmpty(text4))
			{
				val.CustomFormatter = text4;
			}
		}
		val.Required = RadioButtonRequiredYes.Checked;
		SaveEnforceUniqueValues(val);
		if (((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.IsRightToLeft)
		{
			val.Direction = DropDownListDirection.SelectedValue;
		}
		if (m_fieldEditor != null)
		{
			m_fieldEditor.OnSaveChange(val, true);
		}
		if (m_propertyCollection != null)
		{
			val.Customization = m_propertyCollection.Xml;
		}
		SPAddFieldOptions val2 = (SPAddFieldOptions)0;
		string text5;
		if (base.List == null)
		{
			val.Group = groupName;
			text5 = base.Fields.Add(val);
			if (base.ContentType != null)
			{
				base.ContentType.FieldLinks.Add(new SPFieldLink(base.Fields.GetFieldByInternalName(text5)));
				base.ContentType.Update(RadPushDownYes.Checked);
			}
		}
		else
		{
			bool flag = (int)base.List.BaseTemplate != 102;
			val2 = ((!flag) ? ((SPAddFieldOptions)2) : ((!base.List.ContentTypesEnabled) ? ((SPAddFieldOptions)1) : ((!CheckboxAddToAllContentTypes.Checked) ? ((SPAddFieldOptions)2) : ((SPAddFieldOptions)4))));
			text5 = base.Fields.AddFieldAsXml(val.SchemaXmlWithResourceTokens, CheckboxAddToDefView.Checked, val2);
		}
		val = base.Fields.GetFieldByInternalName(text5, false);
		if (val != null && (int)SPField.GetFieldType(text2) == 7 && m_fieldEditor != null && m_fieldEditor is LookupFieldEditor)
		{
			NameValueCollection selectedDependentLookupNames = ((LookupFieldEditor)(object)m_fieldEditor).GetSelectedDependentLookupNames();
			if (selectedDependentLookupNames.Count > 0)
			{
				CreateDependentLookups((SPFieldLookup)(object)((val is SPFieldLookup) ? val : null), selectedDependentLookupNames, CheckboxAddToDefView.Checked, RadPushDownYes.Checked, CheckboxAddToAllContentTypes.Checked);
			}
		}
		return true;
	}

	private bool ShouldUseNewFieldPage(string strSelectedFieldType)
	{
		if (!Enum.IsDefined(typeof(SPFieldType), strSelectedFieldType))
		{
			return true;
		}
		if (!string.IsNullOrEmpty(base.FieldTypes[strSelectedFieldType].FieldEditorUserControl))
		{
			return true;
		}
		return false;
	}
}
