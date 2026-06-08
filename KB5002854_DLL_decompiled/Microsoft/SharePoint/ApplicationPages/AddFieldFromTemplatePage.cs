using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AddFieldFromTemplatePage : WebAdminPageBase
{
	protected Repeater AvailableTemplates;

	protected GroupedItemPicker Picker;

	protected Control AddToAllContentTypesRow;

	protected CheckBox CheckAddToAllContentTypes;

	protected CheckBox CheckAddToDefaultView;

	private SPList m_list;

	protected SPList CurrentList
	{
		get
		{
			if (m_list == null)
			{
				Guid value = SPRequestParameterUtility.GetValue<Guid?>(((Page)(object)this).Request, "List").Value;
				m_list = ((UnsecuredLayoutsPageBase)this).Web.Lists[value];
			}
			return m_list;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		((SPSecurableObject)CurrentList).CheckPermissions((SPBasePermissions)2048);
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)CurrentList;
		if (!((Control)(object)this).Page.IsPostBack)
		{
			((Control)(object)this).ViewState["Version"] = CurrentList.Version;
			PopulateData();
		}
	}

	protected void PopulateData()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between I4 and Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		string text = SPResource.GetString("AllColumnsGroup", new object[0]);
		SPList currentList = CurrentList;
		bool flag = false;
		if (1 == (int)currentList.BaseType)
		{
			flag = true;
		}
		StringBuilder stringBuilder = new StringBuilder(255);
		SPFieldCollection availableFields = ((UnsecuredLayoutsPageBase)this).Web.AvailableFields;
		SPFieldCollection fields = CurrentList.Fields;
		foreach (SPField item in (SPBaseCollection)availableFields)
		{
			SPField val = item;
			if (!ContentTypePageUtil.CanBeAdded(val))
			{
				continue;
			}
			bool flag2 = false;
			foreach (SPField item2 in (SPBaseCollection)fields)
			{
				SPField val2 = item2;
				if (val2.Id == val.Id)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				Picker.AddItem(val.Id.ToString(), val.Title, ContentTypePageUtil.GetPickerAllGroupDescription(val), text);
				Picker.AddItem(val.Id.ToString(), val.Title, ContentTypePageUtil.GetPickerAllGroupDescription(val), val.Group);
				if (flag && (int)val.Type == 0 && !val.FieldTypeDefinition.AllowBaseTypeRendering)
				{
					stringBuilder.Append("g_WarningForDocLib['");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(val.Id.ToString()));
					stringBuilder.Append("']=1;\n");
				}
				if (!currentList.EnableVersioning && val is SPFieldMultiLineText && ((SPFieldMultiLineText)((val is SPFieldMultiLineText) ? val : null)).AppendOnly)
				{
					stringBuilder.Append("g_WarningForAppendOnly['");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(val.Id.ToString()));
					stringBuilder.Append("']=1;\n");
				}
			}
		}
		if (stringBuilder.Length > 0)
		{
			string text2 = stringBuilder.ToString();
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(AddFieldFromTemplatePage), "fieldWarningArray_js", text2);
		}
		Picker.Comparer = new ChoiceComparerWithDefaultGroup(text, allowDuplicates: true);
		if (!currentList.ContentTypesEnabled)
		{
			AddToAllContentTypesRow.Visible = false;
		}
	}

	protected void Update(object o, EventArgs e)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Invalid comparison between Unknown and I4
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Invalid comparison between Unknown and I4
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected O, but got Unknown
		if (CurrentList.Version != (int)((Control)(object)this).ViewState["Version"])
		{
			ContentTypePageUtil.RedirectOnSaveConflict();
		}
		List<SPField> list = new List<SPField>();
		SPFieldCollection availableFields = ((UnsecuredLayoutsPageBase)this).Web.AvailableFields;
		Dictionary<Guid, bool> dictAdd = new Dictionary<Guid, bool>();
		foreach (string selectedId in Picker.SelectedIds)
		{
			Guid guid = new Guid(selectedId);
			if ((int)availableFields[guid].Type == 17)
			{
				list.Add(availableFields[guid]);
			}
		}
		foreach (string selectedId2 in Picker.SelectedIds)
		{
			Guid guid2 = new Guid(selectedId2);
			if ((int)availableFields[guid2].Type == 17)
			{
				continue;
			}
			SPField val = availableFields[guid2];
			bool? allowDeletion = val.AllowDeletion;
			try
			{
				val.AllowDeletion = true;
			}
			catch
			{
			}
			ProvisionFieldOnList(val, val.FieldRefIds != null && val.FieldRefIds.Count > 0, dictAdd);
			if (val.AllowDeletion != allowDeletion)
			{
				val.AllowDeletion = allowDeletion;
			}
			if (val == null || !(val is SPFieldLookup) || ((SPFieldLookup)((val is SPFieldLookup) ? val : null)).IsDependentLookup)
			{
				continue;
			}
			string[] array = ((SPFieldLookup)((val is SPFieldLookup) ? val : null)).GetDependentLookupInternalNames().ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				SPFieldLookup val2 = (SPFieldLookup)availableFields.GetFieldByInternalName(array[i], false);
				if (val2 != null)
				{
					ProvisionFieldOnList((SPField)(object)val2, ((SPField)val2).FieldRefIds != null && ((SPField)val2).FieldRefIds.Count > 0, dictAdd);
				}
			}
		}
		foreach (SPField item in list)
		{
			ProvisionFieldOnList(item, bRecurAllowed: true, dictAdd);
		}
		SPUtility.Redirect("listedit.aspx?List=" + CurrentList.ID.ToString(), (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	private void ProvisionFieldOnList(SPField fld, bool bRecurAllowed, Dictionary<Guid, bool> dictAdd)
	{
		ProvisionFieldOnListCore(fld, bRecurAllowed, CheckAddToDefaultView.Checked, dictAdd);
	}

	private void ProvisionFieldOnListCore(SPField fld, bool bRecurAllowed, bool bAddToDefaultView, Dictionary<Guid, bool> dictAdd)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		SPAddFieldOptions val = ((!CurrentList.ContentTypesEnabled) ? ((SPAddFieldOptions)1) : ((!CheckAddToAllContentTypes.Checked) ? ((SPAddFieldOptions)2) : ((SPAddFieldOptions)4)));
		val = (SPAddFieldOptions)(val | 8);
		CurrentList.ProvisionField(fld, val, bRecurAllowed, bAddToDefaultView, dictAdd);
	}
}
