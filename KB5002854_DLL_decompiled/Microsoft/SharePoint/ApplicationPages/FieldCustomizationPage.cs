using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public abstract class FieldCustomizationPage : WebAdminPageBase
{
	protected TextBox TxtFieldTitle;

	protected TextBox TxtFieldDescription;

	protected TextBox TxtFieldCustomFormatter;

	protected RadioButton RadioButtonRequiredYes;

	protected RadioButton RadioButtonRequiredNo;

	protected DropDownList DropDownListDirection;

	protected CheckBox CheckboxAddToAllContentTypes;

	protected Button BtnOk;

	protected PlaceHolder Customization;

	protected PlaceHolder FieldEditor;

	protected PlaceHolder FieldEditorNewSection;

	protected Literal PageDescriptionForSurvey;

	protected Literal PageDescriptionForWebField;

	protected InputFormControl RequiredProperty;

	protected InputFormControl EnforceUniqueValuesProperty;

	protected InputFormControl DirectionSection;

	protected InputFormRequiredFieldValidator FieldTitleValidator;

	protected FormattedStringWithListType PageDescriptionForListField;

	protected InputFormSection NameAndType;

	protected InputFormControl ColumnName;

	protected InputFormControl TypeOfColumn;

	protected InputFormSection OptionalSettings;

	protected Literal OptionalSettingsDescription;

	protected InputFormControl ColumnDescription;

	protected EncodedLiteral DuplicateColumnName;

	protected RepeatedControls FieldTypeSelectionControls;

	protected ListFieldIterator CustomPropertyIterator;

	protected SPSimpleItem m_propertyCollection;

	protected IFieldEditor m_fieldEditor;

	protected InputFormSection GroupSection;

	protected Control NewGroupFieldMissingWarning;

	protected RadioButton RadExistingGroup;

	protected RadioButton RadNewGroup;

	protected HtmlSelect SelectExistingGroupName;

	protected TextBox TxtNewGroupName;

	private SPList m_list;

	private SPFieldCollection m_fields;

	private SPField m_field;

	private bool m_bFieldIsSet;

	private string m_preSelectedFieldType;

	private SPFieldTypeDefinitionCollection m_fieldTypes;

	private SPContentType m_ct;

	private bool m_bCtFetched;

	protected SPList List
	{
		get
		{
			if (m_list == null)
			{
				Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)(object)this).Request, "List");
				if (guid.HasValue)
				{
					m_list = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetList(guid.Value, true);
				}
			}
			return m_list;
		}
	}

	protected SPFieldCollection Fields
	{
		get
		{
			if (m_fields == null)
			{
				if (List == null)
				{
					m_fields = ((UnsecuredLayoutsPageBase)this).Web.Fields;
				}
				else
				{
					m_fields = List.Fields;
				}
			}
			return m_fields;
		}
	}

	protected SPField Field
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected O, but got Unknown
			if (!m_bFieldIsSet && m_field == null)
			{
				SPIgnoreCustomFieldTypeErrorsInScope val = new SPIgnoreCustomFieldTypeErrorsInScope(Fields);
				try
				{
					m_field = GetFieldFromQueryString(((Page)(object)this).Request, Fields);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				m_bFieldIsSet = true;
			}
			return m_field;
		}
	}

	private string PreSelectedFieldType
	{
		get
		{
			if (m_preSelectedFieldType == null)
			{
				if (Field != null)
				{
					m_preSelectedFieldType = Field.TypeAsString;
					if (m_preSelectedFieldType == "LookupMulti")
					{
						m_preSelectedFieldType = "Lookup";
					}
					else if (m_preSelectedFieldType == "UserMulti")
					{
						m_preSelectedFieldType = "User";
					}
				}
				else
				{
					m_preSelectedFieldType = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "FieldTypeParam");
					if (m_preSelectedFieldType == null)
					{
						m_preSelectedFieldType = string.Empty;
					}
				}
			}
			return m_preSelectedFieldType;
		}
	}

	protected SPFieldTypeDefinitionCollection FieldTypes
	{
		get
		{
			if (m_fieldTypes == null)
			{
				m_fieldTypes = ((UnsecuredLayoutsPageBase)this).Web.FieldTypeDefinitionCollection;
			}
			return m_fieldTypes;
		}
	}

	protected bool FieldIsIndexed
	{
		get
		{
			if (((Control)(object)this).ViewState["FieldIsIndexed"] == null)
			{
				return false;
			}
			return (bool)((Control)(object)this).ViewState["FieldIsIndexed"];
		}
		set
		{
			((Control)(object)this).ViewState["FieldIsIndexed"] = value;
		}
	}

	public override string PageToRedirectOnCancel
	{
		get
		{
			string text = SPUtility.ContextLayoutsFolder + "/" + GetRedirectUrlRelativeToLayoutsPage();
			return ((UnsecuredLayoutsPageBase)this).Web.GetServerRelativeUrlFromUrl(text);
		}
	}

	protected SPContentType ContentType
	{
		get
		{
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			if (!m_bCtFetched)
			{
				m_bCtFetched = true;
				string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "ctype");
				if (value != null && value.Length > 0)
				{
					SPContentTypeId val = default(SPContentTypeId);
					((SPContentTypeId)(ref val))._002Ector(value);
					m_ct = ((UnsecuredLayoutsPageBase)this).Web.ContentTypes[val];
				}
			}
			return m_ct;
		}
	}

	protected override SPBasePermissions RightsRequired
	{
		get
		{
			if (List != null)
			{
				return (SPBasePermissions)2048;
			}
			return (SPBasePermissions)262144;
		}
	}

	internal static SPField GetFieldFromQueryString(HttpRequest request, SPFieldCollection fields)
	{
		string value = SPRequestParameterUtility.GetValue<string>(request, "Field");
		SPField val = null;
		Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(request, "FieldId");
		if (guid.HasValue)
		{
			val = fields.GetFieldById(guid.Value, true);
		}
		if (val == null && !string.IsNullOrEmpty(value))
		{
			val = fields.GetField(value, false);
		}
		return val;
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		if (List != null)
		{
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)List;
		}
		((Control)(object)this).EnsureChildControls();
		if (!((Page)(object)this).IsPostBack)
		{
			FieldIsIndexed = Field != null && Field.Indexed;
		}
		((Page)(object)this).MaintainScrollPositionOnPostBack = true;
		if (List != null)
		{
			string text = "_ListSchemaVersion_" + List.ID.ToString("B");
			string text2 = List.Version.ToString(CultureInfo.InvariantCulture);
			if (!((Control)(object)this).Page.IsPostBack)
			{
				SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, text, text2);
			}
			else
			{
				string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, text, (SPRequestParameterSource)1);
				if (string.IsNullOrEmpty(value))
				{
					SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, text, text2);
				}
				else if (value != text2)
				{
					throw new SPException(SPResource.GetString("ListSchemaChangedDuringOperation", new object[0]));
				}
			}
		}
		if (!((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.IsRightToLeft && DirectionSection != null)
		{
			((Control)(object)DirectionSection).Visible = false;
		}
		if (m_fieldEditor != null)
		{
			m_fieldEditor.InitializeWithField(Field);
		}
		if (!FieldIsIndexed)
		{
			string text3 = "\r\nfunction ConfirmAutoIndexingForRIAndUniqueness()\r\n{\r\n    var cbRI = document.getElementById('cbEnforceReferentialIntegrity');\r\n    var bRIChecked = cbRI != null && cbRI.checked;\r\n    var radUniqueness = document.getElementById('onetidEnforceUniqueValuesTrue');\r\n    var bUniquenessChecked = radUniqueness != null && radUniqueness.checked;\r\n    var L_autoIndexForRI = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("LookupRelationshipsAutoIndex", new object[0])) + "';\r\n    var L_autoIndexForUQ = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("EnforceUniqueValuesAutoIndex", new object[0])) + "';\r\n    var L_autoIndexForRIandUQ = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("LookupRelationshipsAndEnforceUniqueValuesAutoIndex", new object[0])) + "';\r\n    var L_confirmText = '';\r\n    \r\n    if (bRIChecked || bUniquenessChecked)\r\n    {\r\n        if (bRIChecked && bUniquenessChecked) L_confirmText = L_autoIndexForRIandUQ;\r\n        else if (bRIChecked) L_confirmText = L_autoIndexForRI;\r\n        else L_confirmText = L_autoIndexForUQ;\r\n        return confirm(L_confirmText);\r\n    }\r\n    else \r\n    {\r\n        return true;\r\n    }\r\n}\r\n";
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "FieldCustomizationPage", text3);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (Field == null || ((UnsecuredLayoutsPageBase)this).Web.UICulture.LCID == CultureInfo.CurrentUICulture.LCID)
		{
			StringBuilder stringBuilder = new StringBuilder(255);
			bool flag = true;
			SPFieldCollection val = ((List == null) ? ((UnsecuredLayoutsPageBase)this).Web.AvailableFields : List.Fields);
			SPField field = Field;
			SPFieldLookup val2 = (SPFieldLookup)(object)((field is SPFieldLookup) ? field : null);
			string[] array = null;
			ArrayList arrayList = null;
			if (val2 != null && !val2.IsDependentLookup)
			{
				arrayList = new ArrayList();
				array = val2.GetDependentLookupInternalNames().ToArray();
				for (int i = 0; i < array.Length; i++)
				{
					SPField fieldByInternalName = val.GetFieldByInternalName(array[i], false);
					if (fieldByInternalName != null)
					{
						arrayList.Add(fieldByInternalName.Title);
					}
				}
			}
			for (int j = 0; j < ((SPBaseCollection)val).Count; j++)
			{
				if ((Field == null || !(val[j].Title == Field.Title)) && !val[j].Hidden && !(val[j].Group == "_Hidden") && !(val[j].InternalName == "LinkTitle") && !(val[j].InternalName == "LinkTitleNoMenu") && (arrayList == null || !arrayList.Contains(val[j].Title)))
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append(',');
					}
					stringBuilder.Append('\'');
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(val[j].TitleResource.GetValueForUICulture(((UnsecuredLayoutsPageBase)this).Web.UICulture)));
					stringBuilder.Append('\'');
				}
			}
			SPPageContentManager.RegisterArrayDeclaration((Page)(object)this, "g_FieldName", stringBuilder.ToString());
		}
		else
		{
			SPPageContentManager.RegisterArrayDeclaration((Page)(object)this, "g_FieldName", string.Empty);
		}
		SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), "FieldNameLengh", "var g_FieldNameMaxLength = " + TxtFieldTitle.MaxLength + ";");
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "okButtonClicked", "false");
	}

	protected override void CreateChildControls()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Expected O, but got Unknown
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Expected O, but got Unknown
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Expected O, but got Unknown
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Expected O, but got Unknown
		((UnsecuredLayoutsPageBase)this).CreateChildControls();
		if (List == null)
		{
			PageDescriptionForWebField.Visible = true;
			((Control)(object)PageDescriptionForListField).Visible = false;
			PageDescriptionForSurvey.Visible = false;
		}
		else
		{
			if ((int)List.BaseType != 4)
			{
				((Control)(object)PageDescriptionForListField).Visible = true;
				PageDescriptionForSurvey.Visible = false;
			}
			else
			{
				((Control)(object)PageDescriptionForListField).Visible = false;
				PageDescriptionForSurvey.Visible = true;
				((Control)(object)ColumnDescription).Visible = false;
				NameAndType.Title = ((UnsecuredLayoutsPageBase)this).GetResourceString("fldedit_questionandtype", new object[0]);
				NameAndType.Description = ((UnsecuredLayoutsPageBase)this).GetResourceString("fldedit_typeyouranswer", new object[0]);
				ColumnName.LabelText = ((UnsecuredLayoutsPageBase)this).GetResourceString("fldedit_question2", new object[0]);
				TxtFieldTitle.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("fldedit_question2", new object[0]);
				TypeOfColumn.LabelText = ((UnsecuredLayoutsPageBase)this).GetResourceString("fldedit_answertoquestion", new object[0]);
				OptionalSettings.Title = ((UnsecuredLayoutsPageBase)this).GetResourceString("fldedit_optionalsetforquestion", new object[0]);
				OptionalSettingsDescription.Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("fldedit_specifydetanswer", new object[0]);
				RequiredProperty.LabelText = ((UnsecuredLayoutsPageBase)this).GetResourceString("fldedit_surv_requireresp", new object[0]);
				((Literal)(object)DuplicateColumnName).Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("fldedit_L_alert16_Text", new object[0]);
				TxtFieldTitle.TextMode = TextBoxMode.MultiLine;
				TxtFieldTitle.Rows = 5;
			}
			PageDescriptionForWebField.Visible = false;
		}
		TxtFieldTitle.ID = "idColName";
		((BaseValidator)(object)FieldTitleValidator).ControlToValidate = TxtFieldTitle.ID;
		TxtFieldDescription.ID = "idDesc";
		RadioButtonRequiredYes.ID = "onetidRequiredTrue";
		RadioButtonRequiredNo.ID = "onetidRequiredFalse";
		BtnOk.ID = "onetidSaveItem";
		BtnOk.OnClientClick = "document.getElementById('okButtonClicked').value='true';";
		if ((Field != null && Field.Sealed) || string.IsNullOrEmpty(PreSelectedFieldType))
		{
			return;
		}
		SPFieldTypeDefinition val = FieldTypes[PreSelectedFieldType];
		if (val == null)
		{
			return;
		}
		string fieldEditorUserControl = val.FieldEditorUserControl;
		if (!string.IsNullOrEmpty(fieldEditorUserControl))
		{
			Control control = ((Control)(object)this).Page.LoadControl(fieldEditorUserControl);
			if (((IFieldEditor)control).DisplayAsNewSection)
			{
				FieldEditorNewSection.Controls.Add(control);
			}
			else
			{
				FieldEditor.Controls.Add(control);
			}
			if (control is LookupFieldEditor lookupFieldEditor)
			{
				FieldEditorNewSection.Controls.Add(lookupFieldEditor.LookupRelationshipsEditor);
			}
			m_fieldEditor = (IFieldEditor)(object)((control is IFieldEditor) ? control : null);
		}
		string propertySchema = val.PropertySchema;
		if (!string.IsNullOrEmpty(propertySchema))
		{
			SPFieldCollection val2 = new SPFieldCollection(((UnsecuredLayoutsPageBase)this).Web, propertySchema);
			if (Field == null)
			{
				object[] array = new object[((SPBaseCollection)val2).Count];
				m_propertyCollection = new SPSimpleItem(val2, array);
			}
			else
			{
				m_propertyCollection = new SPSimpleItem(val2, Field.Customization);
			}
			SPContext context = SPContext.GetContext(((Control)(object)this).Context, (SPItem)(object)m_propertyCollection, ((UnsecuredLayoutsPageBase)this).Web);
			ListFieldIterator val3 = new ListFieldIterator();
			((FormComponent)val3).ItemContext = context;
			if (Field == null)
			{
				((FormComponent)val3).ControlMode = (SPControlMode)3;
			}
			else
			{
				((FormComponent)val3).ControlMode = (SPControlMode)2;
			}
			((TemplateBasedControl)val3).TemplateName = "PropertyIterator";
			Customization.Controls.Add((Control)(object)val3);
		}
	}

	internal void SaveEnforceUniqueValues(SPField spField)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (!((Control)(object)EnforceUniqueValuesProperty).Visible)
		{
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "EnforceUniqueValues", (SPRequestParameterSource)1);
		bool flag = !string.IsNullOrEmpty(value) && SPUtility.StsCompareStrings(value, "TRUE");
		if (flag)
		{
			if (List != null && List.ReadSecurity == 2)
			{
				throw new SPException(SPResource.GetString("EnforceUniqueValuesDisallowedOnListWithReadYourOwnSet", new object[0]));
			}
			if (!spField.Indexed)
			{
				if (List != null)
				{
					BasicFieldEditPage.ThrowIfTooManyFieldsIndexed(List);
				}
				spField.Indexed = true;
			}
		}
		spField.EnforceUniqueValues = flag;
	}

	protected bool GetEnforceUniqueValuesInternal()
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (Field == null)
			{
				return false;
			}
			return Field.EnforceUniqueValues;
		}
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "EnforceUniqueValues", (SPRequestParameterSource)1);
		if (!string.IsNullOrEmpty(value))
		{
			return SPUtility.StsCompareStrings(value, "TRUE");
		}
		return false;
	}

	protected bool ShouldShowEnforceUniqueValuesValidationMessage(out string validationMessage)
	{
		return BasicFieldEditPage.ShouldShowEnforceUniqueValuesValidationWarningCore(List, out validationMessage);
	}

	private string GetRedirectUrlRelativeToLayoutsPage()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (List == null)
		{
			if (ContentType == null)
			{
				return "mngfield.aspx";
			}
			return "ManageContentType.aspx?" + SPHttpUtility.UrlKeyValueEncode("ctype", ((object)ContentType.Id/*cast due to .constrained prefix*/).ToString());
		}
		string text = (((int)List.BaseType != 4) ? "listedit.aspx" : "survedit.aspx");
		return text + "?List=" + SPHttpUtility.UrlKeyValueEncode(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "List"));
	}

	protected void Redirect()
	{
		SPUtility.Redirect(GetRedirectUrlRelativeToLayoutsPage(), (SPRedirectFlags)21, ((Control)(object)this).Context);
	}

	protected string GetGroupName()
	{
		if (List == null)
		{
			string text = ((!RadExistingGroup.Checked) ? TxtNewGroupName.Text : SelectExistingGroupName.Value);
			text = ((text != null) ? text.Trim() : string.Empty);
			if (text.Length == 0 || text.Length > 128)
			{
				return null;
			}
			return text;
		}
		return string.Empty;
	}

	protected void CreateDependentLookups(SPFieldLookup spPrimaryField, NameValueCollection htSelectedItems, bool bAddToDefaultView, bool bPushChangesToLists, bool bAddToAllContentTypes)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected O, but got Unknown
		if (spPrimaryField == null || htSelectedItems == null)
		{
			throw new ArgumentNullException();
		}
		if (spPrimaryField.IsDependentLookup)
		{
			throw new SPException(SPResource.GetString("InvalidPrimaryLookup", new object[0]));
		}
		SPAddFieldOptions val = (SPAddFieldOptions)0;
		if (List != null)
		{
			bool flag = (int)List.BaseTemplate != 102;
			val = ((!flag) ? ((SPAddFieldOptions)2) : ((!List.ContentTypesEnabled) ? ((SPAddFieldOptions)1) : ((!bAddToAllContentTypes) ? ((SPAddFieldOptions)2) : ((SPAddFieldOptions)4))));
		}
		string[] allKeys = htSelectedItems.AllKeys;
		foreach (string text in allKeys)
		{
			string text2 = htSelectedItems.Get(text);
			if (!string.IsNullOrEmpty(text2))
			{
				text2 = SPHttpUtility.HtmlDecode(text2, true);
			}
			string text3 = ((SPField)spPrimaryField).Title + ((UnsecuredLayoutsPageBase)this).GetResourceString("fldedit_dependentcolumns_nameprefix", new object[0]) + text2;
			if (text3.Length > TxtFieldTitle.MaxLength)
			{
				text3 = text3.Substring(0, TxtFieldTitle.MaxLength);
			}
			SPFieldLookup val2 = (SPFieldLookup)Fields.CreateNewField("Lookup", text3);
			if (val2 == null)
			{
				throw new SPException(SPResource.GetString("CannotCreateFieldOfGivenType", new object[1] { "Lookup" }));
			}
			val2.LookupList = spPrimaryField.LookupList;
			val2.LookupWebId = spPrimaryField.LookupWebId;
			val2.LookupField = text;
			val2.PrimaryFieldId = ((SPField)spPrimaryField).Id.ToString();
			((SPField)val2).ReadOnlyField = true;
			val2.AllowMultipleValues = spPrimaryField.AllowMultipleValues;
			val2.UnlimitedLengthInDocumentLibrary = spPrimaryField.UnlimitedLengthInDocumentLibrary;
			if (((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.IsRightToLeft)
			{
				((SPField)val2).Direction = ((SPField)spPrimaryField).Direction;
			}
			if (List == null)
			{
				((SPField)val2).Group = ((SPField)spPrimaryField).Group;
				string text4 = ((SPField)spPrimaryField).Fields.Add((SPField)(object)val2);
				if (ContentType != null)
				{
					ContentType.FieldLinks.Add(new SPFieldLink(((SPField)spPrimaryField).Fields.GetFieldByInternalName(text4)));
					ContentType.Update(bPushChangesToLists);
				}
			}
			else
			{
				((SPField)spPrimaryField).Fields.AddFieldAsXml(((SPField)val2).SchemaXml, bAddToDefaultView, val);
			}
		}
	}
}
