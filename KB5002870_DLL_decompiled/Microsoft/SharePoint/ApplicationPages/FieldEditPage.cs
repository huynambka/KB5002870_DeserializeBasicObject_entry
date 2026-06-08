using System;
using System.Collections;
using System.Collections.Specialized;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class FieldEditPage : FieldCustomizationPage
{
	protected Literal FieldTypeDisplayName;

	protected InputFormControl FriendlyDateTimeRendering;

	protected InputFormSection PushDownSection;

	protected InputFormSection BranchingSettingsSection;

	protected Repeater BranchingChoicesRepeater;

	protected RadioButton RadPushDownYes;

	protected RadioButton FriendlyDateTimeRenderingStandard;

	protected RadioButton FriendlyDateTimeRenderingFriendly;

	protected Button BtnDelete;

	protected EncodedLiteral EditColumn;

	protected EncodedLiteral ChangeColumn;

	private ListItemCollection m_jumpToQuestions;

	private ArrayList m_possibleChoiceJumpTos;

	protected ListItemCollection JumpToQuestions
	{
		get
		{
			if (m_jumpToQuestions == null)
			{
				m_jumpToQuestions = new ListItemCollection();
				m_jumpToQuestions.Add(new ListItem(SPResource.GetString("SurveyBranchNoBranching", new object[0]), string.Empty));
				for (int i = base.Fields.GetIndexForInternalName(base.Field.InternalName) + 1; i < ((SPBaseCollection)base.Fields).Count; i++)
				{
					SPField val = base.Fields[i];
					if (BranchingAllowedTo(val))
					{
						if (val.Title.Length <= 90)
						{
							m_jumpToQuestions.Add(new ListItem(val.Title, val.InternalName));
						}
						else
						{
							m_jumpToQuestions.Add(new ListItem(val.Title.Substring(0, 90) + "...", val.InternalName));
						}
					}
				}
			}
			return m_jumpToQuestions;
		}
	}

	private ArrayList PossibleChoiceJumpTos
	{
		get
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected I4, but got Unknown
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Expected O, but got Unknown
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Expected O, but got Unknown
			if (m_possibleChoiceJumpTos == null)
			{
				m_possibleChoiceJumpTos = new ArrayList();
				SPFieldType type = base.Field.Type;
				switch (type - 6)
				{
				case 0:
				{
					int num = 0;
					SPFieldChoice val2 = (SPFieldChoice)base.Field;
					StringCollection choices = ((SPFieldMultiChoice)val2).Choices;
					StringEnumerator enumerator = choices.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							string current = enumerator.Current;
							m_possibleChoiceJumpTos.Add(new PossibleChoiceJumpTo(JumpToQuestions, current, val2.ChoicesJumpTo[num], num));
							num++;
						}
					}
					finally
					{
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
					}
					m_possibleChoiceJumpTos.Add(new PossibleChoiceJumpTo(JumpToQuestions, SPResource.GetString("Yes", new object[0]), val2.FillinChoiceJumpTo, JumpToFieldType.JumpToFillinChoiceField));
					break;
				}
				case 2:
				{
					SPFieldBoolean val = (SPFieldBoolean)base.Field;
					m_possibleChoiceJumpTos.Add(new PossibleChoiceJumpTo(JumpToQuestions, SPResource.GetString("Yes", new object[0]), val.JumpToYesField, JumpToFieldType.JumpToYesField));
					m_possibleChoiceJumpTos.Add(new PossibleChoiceJumpTo(JumpToQuestions, SPResource.GetString("No", new object[0]), val.JumpToNoField, JumpToFieldType.JumpToNoField));
					break;
				}
				default:
					m_possibleChoiceJumpTos.Add(new PossibleChoiceJumpTo(JumpToQuestions, SPResource.GetString("SurveyBranchAnyResponse", new object[0]), base.Field.JumpToField, JumpToFieldType.JumpToField));
					break;
				}
			}
			return m_possibleChoiceJumpTos;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Invalid comparison between Unknown and I4
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Invalid comparison between Unknown and I4
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected O, but got Unknown
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Invalid comparison between Unknown and I4
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		if (base.Field == null)
		{
			throw new SPException(SPResource.GetString("FieldGone", new object[0]));
		}
		((Control)(object)this).EnsureChildControls();
		if (!((Page)(object)this).IsPostBack)
		{
			BtnOk.Enabled = !((UnsecuredLayoutsPageBase)this).Site.ReadOnly && base.Field.IsInstalledProperly;
			TxtFieldTitle.Text = base.Field.Title;
			SPFieldTypeDefinition val = base.FieldTypes[base.Field.TypeAsString];
			FieldTypeDisplayName.Text = SPHttpUtility.HtmlEncode((val != null) ? val.TypeDisplayName : base.Field.TypeAsString);
			TxtFieldDescription.Text = base.Field.Description;
			if (TxtFieldCustomFormatter != null)
			{
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.FieldNoCodeCustomization))
				{
					TxtFieldCustomFormatter.Text = base.Field.CustomFormatter;
				}
				else
				{
					TxtFieldCustomFormatter.Visible = false;
				}
			}
			RadioButtonRequiredYes.Checked = base.Field.Required;
			RadioButtonRequiredNo.Checked = !base.Field.Required;
			if (base.List == null)
			{
				string defaultGroup = SPResource.GetString("CustomColumnsGroup", new object[0]);
				SPIgnoreCustomFieldTypeErrorsInScope val2 = new SPIgnoreCustomFieldTypeErrorsInScope(((UnsecuredLayoutsPageBase)this).Web.AvailableFields);
				try
				{
					ContentTypePageUtil.FetchFieldGroups((ICollection)((UnsecuredLayoutsPageBase)this).Web.AvailableFields, SelectExistingGroupName, defaultGroup, null);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
				string text = base.Field.Group;
				if (text != null)
				{
					text = text.Trim();
				}
				if (text != null || text.Length > 0)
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
				if (!SPUtility.IsCompatibilityLevel15Up)
				{
					((Literal)(object)ChangeColumn).Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("fldedit_changesitecolumn", new object[0]);
				}
			}
			else
			{
				((Control)(object)GroupSection).Visible = false;
				((Control)(object)PushDownSection).Visible = false;
			}
			if (base.List != null && (int)base.List.BaseType == 4 && (!(base.Field is SPFieldLookup) || !((SPFieldLookup)/*isinst with value type is only supported in some contexts*/).IsDependentLookup))
			{
				((Control)(object)BranchingSettingsSection).Visible = true;
				BranchingChoicesRepeater.DataSource = PossibleChoiceJumpTos;
				BranchingChoicesRepeater.DataBind();
			}
			else
			{
				((Control)(object)BranchingSettingsSection).Visible = false;
			}
			if (((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.IsRightToLeft)
			{
				DropDownListDirection.SelectedValue = base.Field.Direction;
			}
			bool visible = BasicFieldEditPage.CanSetUniquenessOnFieldCore(base.Field);
			((Control)(object)EnforceUniqueValuesProperty).Visible = visible;
			OnLoad_FriendlyDateTime();
		}
		if (base.List != null && (int)base.List.BaseType == 4)
		{
			((Literal)(object)EditColumn).Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("fldedit_editquestion", new object[0]);
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				((Literal)(object)ChangeColumn).Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("fldedit_editquestion", new object[0]);
			}
		}
		BtnDelete.ID = "onetidDeleteItem";
		BtnDelete.Enabled = base.Field.CanBeDeleted;
		BtnDelete.Visible = base.Field.CanBeDeleted;
		if (BtnDelete.Visible)
		{
			if (base.Field.UsedInWebContentTypes)
			{
				BtnDelete.OnClientClick = "if (!DeleteFieldConfirmation(1)) return false;";
			}
			else
			{
				BtnDelete.OnClientClick = "if (!DeleteFieldConfirmation(0)) return false;";
			}
		}
		if (base.Field.ReadOnlyField)
		{
			((Control)(object)RequiredProperty).Visible = false;
			((Control)(object)EnforceUniqueValuesProperty).Visible = false;
		}
		if (base.Field.Sealed)
		{
			((Control)(object)RequiredProperty).Visible = false;
			((Control)(object)EnforceUniqueValuesProperty).Visible = false;
			Customization.Visible = false;
			FieldEditor.Visible = false;
			FieldEditorNewSection.Visible = false;
		}
		if (base.List == null)
		{
			return;
		}
		bool flag = (int)base.List.BaseTemplate != 102;
		if (!flag || !base.List.ContentTypesEnabled)
		{
			return;
		}
		SPContentTypeCollection contentTypes = base.List.ContentTypes;
		bool visible2 = true;
		if (((SPBaseCollection)contentTypes).Count > 1)
		{
			visible2 = false;
			if (((SPBaseCollection)contentTypes).Count == 2)
			{
				SPContentTypeId val3 = contentTypes.BestMatch(SPBuiltInContentTypeId.Folder);
				visible2 = ((SPContentTypeId)(ref val3)).Parent == SPBuiltInContentTypeId.Folder;
			}
		}
		((Control)(object)RequiredProperty).Visible = visible2;
	}

	private void OnLoad_FriendlyDateTime()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Invalid comparison between Unknown and I4
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (base.Field == null || FriendlyDateTimeRendering == null)
		{
			return;
		}
		bool flag = base.Field.InternalName == "Modified" || base.Field.InternalName == "Created";
		((Control)(object)FriendlyDateTimeRendering).Visible = flag;
		if (!flag)
		{
			return;
		}
		SPField field = base.Field;
		SPFieldDateTime val = (SPFieldDateTime)(object)((field is SPFieldDateTime) ? field : null);
		if (val != null)
		{
			if ((int)val.FriendlyDisplayFormat == 2 || (int)val.FriendlyDisplayFormat == 0)
			{
				FriendlyDateTimeRenderingFriendly.Checked = true;
			}
			else
			{
				FriendlyDateTimeRenderingStandard.Checked = true;
			}
		}
	}

	private void updateBranchingSettingsFields()
	{
		for (int i = 0; i < BranchingChoicesRepeater.Items.Count; i++)
		{
			DropDownList dropDownList = (DropDownList)BranchingChoicesRepeater.Items[i].FindControl("JumpToChoiceList");
			PossibleChoiceJumpTo possibleChoiceJumpTo = (PossibleChoiceJumpTo)PossibleChoiceJumpTos[i];
			possibleChoiceJumpTo.SelectedValue = dropDownList.SelectedValue;
			possibleChoiceJumpTo.updateFieldJumpToProperty(base.Field);
		}
	}

	private bool BranchingAllowedTo(SPField spFieldTmp)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		if (!spFieldTmp.Hidden && !spFieldTmp.ReadOnlyField && (int)spFieldTmp.Type != 26)
		{
			return (int)spFieldTmp.Type != 12;
		}
		return false;
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	protected void BtnOk_Click(object sender, EventArgs e)
	{
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Invalid comparison between Unknown and I4
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		string groupName = GetGroupName();
		if (groupName == null)
		{
			NewGroupFieldMissingWarning.Visible = true;
			return;
		}
		base.Field.Title = TxtFieldTitle.Text.Trim();
		string text = TxtFieldDescription.Text.Trim();
		if (!string.IsNullOrEmpty(text) || !string.IsNullOrEmpty(base.Field.Description))
		{
			base.Field.Description = text;
		}
		if (TxtFieldCustomFormatter != null)
		{
			string text2 = TxtFieldCustomFormatter.Text.Trim();
			if (!string.IsNullOrEmpty(text2) || !string.IsNullOrEmpty(base.Field.CustomFormatter))
			{
				base.Field.CustomFormatter = text2;
			}
		}
		if (!base.Field.Sealed)
		{
			base.Field.Required = RadioButtonRequiredYes.Checked;
			SaveEnforceUniqueValues(base.Field);
			base.Field.Group = groupName;
			if (((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.IsRightToLeft)
			{
				base.Field.Direction = DropDownListDirection.SelectedValue;
			}
			if (m_fieldEditor != null)
			{
				m_fieldEditor.OnSaveChange(base.Field, false);
			}
			if (m_propertyCollection != null)
			{
				base.Field.Customization = m_propertyCollection.Xml;
			}
		}
		if (base.List == null && RadPushDownYes.Checked)
		{
			base.Field.PushChangesToLists = true;
		}
		if (base.List != null && (int)base.List.BaseTemplate == 102 && (!(base.Field is SPFieldLookup) || !((SPFieldLookup)/*isinst with value type is only supported in some contexts*/).IsDependentLookup))
		{
			updateBranchingSettingsFields();
		}
		base.Field.Update();
		BtnOk_Click_FriendlyDateTime();
		if (base.List != null && base.List.AllowContentTypes && !base.List.ContentTypesEnabled)
		{
			SPContentType val = base.List.ContentTypes[0];
			SPFieldLink val2 = null;
			try
			{
				val2 = val.FieldLinks[base.Field.InternalName];
			}
			catch (ArgumentException)
			{
			}
			if (val2 != null)
			{
				val2.Required = base.Field.Required;
				val.Update();
			}
		}
		if (base.Field is SPFieldLookup && !((SPFieldLookup)/*isinst with value type is only supported in some contexts*/).IsDependentLookup && m_fieldEditor != null && m_fieldEditor is LookupFieldEditor)
		{
			UpdateDependentLookups();
		}
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			((LayoutsPageBase)this).SendResponseForPopUI();
		}
		else
		{
			Redirect();
		}
	}

	private void BtnOk_Click_FriendlyDateTime()
	{
		if (base.Field == null || FriendlyDateTimeRendering == null || (!(base.Field.InternalName == "Modified") && !(base.Field.InternalName == "Created")))
		{
			return;
		}
		SPField field = base.Field;
		SPFieldDateTime val = (SPFieldDateTime)(object)((field is SPFieldDateTime) ? field : null);
		if (val != null)
		{
			if (FriendlyDateTimeRenderingStandard.Checked)
			{
				val.FriendlyDisplayFormat = (SPDateTimeFieldFriendlyFormatType)1;
			}
			else if (FriendlyDateTimeRenderingFriendly.Checked)
			{
				val.FriendlyDisplayFormat = (SPDateTimeFieldFriendlyFormatType)2;
			}
			((SPField)val).Update();
		}
	}

	private void UpdateDependentLookups()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected O, but got Unknown
		SPField field = base.Field;
		SPFieldLookup val = (SPFieldLookup)(object)((field is SPFieldLookup) ? field : null);
		string[] array = val.GetDependentLookupInternalNames().ToArray();
		NameValueCollection selectedDependentLookupNames = ((LookupFieldEditor)(object)m_fieldEditor).GetSelectedDependentLookupNames();
		foreach (string text in array)
		{
			SPFieldLookup val2 = (SPFieldLookup)((SPField)val).Fields.GetFieldByInternalName(text, false);
			if (val2 == null || !val2.IsDependentLookup)
			{
				continue;
			}
			if (selectedDependentLookupNames.Get(val2.LookupField) == null)
			{
				((SPField)val).Fields.Delete(text);
				continue;
			}
			if (!((SPField)val2).Sealed)
			{
				((SPField)val2).Group = ((SPField)val).Group;
				if (((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.IsRightToLeft)
				{
					((SPField)val2).Direction = ((SPField)val).Direction;
				}
				val2.AllowMultipleValues = val.AllowMultipleValues;
				val2.UnlimitedLengthInDocumentLibrary = val.UnlimitedLengthInDocumentLibrary;
			}
			if (base.List == null && RadPushDownYes.Checked)
			{
				((SPField)val2).PushChangesToLists = true;
			}
			((SPField)val2).Update();
			if (base.List != null && base.List.AllowContentTypes && !base.List.ContentTypesEnabled)
			{
				SPContentType val3 = base.List.ContentTypes[0];
				SPFieldLink val4 = null;
				try
				{
					val4 = val3.FieldLinks[((SPField)val2).InternalName];
				}
				catch (ArgumentException)
				{
				}
				if (val4 != null)
				{
					val4.Required = ((SPField)val2).Required;
					val3.Update();
				}
			}
			selectedDependentLookupNames.Remove(val2.LookupField);
		}
		if (selectedDependentLookupNames.Count == 0)
		{
			return;
		}
		SPField field2 = base.Field;
		SPFieldLookup val5 = (SPFieldLookup)(object)((field2 is SPFieldLookup) ? field2 : null);
		bool bAddToDefaultView = false;
		SPList parentList = ((SPField)val5).ParentList;
		if (parentList != null)
		{
			SPView defaultView = parentList.DefaultView;
			if (defaultView != null)
			{
				SPViewFieldCollection viewFields = defaultView.ViewFields;
				if (viewFields != null && viewFields.Exists(((SPField)val5).InternalName))
				{
					bAddToDefaultView = true;
				}
			}
		}
		CreateDependentLookups((SPFieldLookup)base.Field, selectedDependentLookupNames, bAddToDefaultView, RadPushDownYes.Checked, bAddToAllContentTypes: false);
	}

	private string DeleteDependentLookups(SPFieldLookup spField)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		if (spField == null || spField.IsDependentLookup)
		{
			return null;
		}
		string[] array = spField.GetDependentLookupInternalNames().ToArray();
		foreach (string text in array)
		{
			try
			{
				((SPField)spField).Fields.Delete(text);
			}
			catch (Exception)
			{
				SPField fieldByInternalName = ((SPField)spField).Fields.GetFieldByInternalName(text, false);
				if (fieldByInternalName != null)
				{
					if (flag)
					{
						flag = false;
						stringBuilder.Append(fieldByInternalName.Title);
					}
					else
					{
						stringBuilder.Append("\n" + fieldByInternalName.Title);
					}
				}
			}
		}
		return stringBuilder.ToString();
	}

	protected void BtnDelete_Click(object sender, EventArgs e)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Field");
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		if (base.Field is SPFieldLookup && !((SPFieldLookup)/*isinst with value type is only supported in some contexts*/).IsDependentLookup && m_fieldEditor != null && m_fieldEditor is LookupFieldEditor)
		{
			string text = DeleteDependentLookups((SPFieldLookup)base.Field);
			if (!string.IsNullOrEmpty(text))
			{
				throw new SPException(SPResource.GetString("DependentLookupsNotDeleted", new object[0]) + "\n" + text);
			}
		}
		SPIgnoreCustomFieldTypeErrorsInScope val = new SPIgnoreCustomFieldTypeErrorsInScope(base.Field.Fields);
		try
		{
			if (string.IsNullOrEmpty(value))
			{
				base.Field.Fields.Delete(base.Field.InternalName);
			}
			else
			{
				base.Field.Fields.Delete(value);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		Redirect();
	}
}
