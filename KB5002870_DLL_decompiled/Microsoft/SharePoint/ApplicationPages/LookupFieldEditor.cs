using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class LookupFieldEditor : UserControl, IFieldEditor
{
	protected Label LabelLookupFieldTargetListTitle;

	protected Label LabelLookupFieldTargetField;

	protected DropDownList DdlLookupFieldTargetList;

	protected DropDownList DdlLookupFieldTargetField;

	protected CheckBox cbxAllowMultiValue;

	protected HtmlGenericControl SpanDocLibWarning;

	protected HtmlGenericControl SpanLengthWarning;

	protected CheckBox cbxUnlimitedLengthInDocLib;

	protected CheckBoxList CbxlDependentLookupFields;

	private SPFieldLookup fldLookup;

	protected InputFormControl ifcLabelDependentLookupFields;

	public LookupRelationshipsEditor LookupRelationshipsEditor;

	private static ArrayList countRelatedLookups = new ArrayList();

	public bool DisplayAsNewSection => false;

	protected Guid OwnerListId => SPRequestParameterUtility.TryGetValue<Guid?>(base.Request, "List") ?? Guid.Empty;

	private SPList DropdownSelectedLookupList
	{
		get
		{
			SPList result = null;
			if (DdlLookupFieldTargetList.SelectedIndex >= 0)
			{
				Guid guid = new Guid(DdlLookupFieldTargetList.SelectedValue);
				result = SPContext.Current.Web.Lists[guid];
			}
			return result;
		}
	}

	internal bool CreateBusinessDataLookupFieldInstead
	{
		get
		{
			bool result = false;
			SPList dropdownSelectedLookupList = DropdownSelectedLookupList;
			if (dropdownSelectedLookupList.HasExternalDataSource)
			{
				result = true;
			}
			return result;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		LookupRelationshipsEditor = (LookupRelationshipsEditor)LoadControl("LookupRelationshipsEditor.ascx");
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		StringBuilder stringBuilder = new StringBuilder();
		if (countRelatedLookups.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < countRelatedLookups.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(',');
			}
			stringBuilder.Append('\'');
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode((string)countRelatedLookups[i]));
			stringBuilder.Append('\'');
		}
		SPPageContentManager.RegisterArrayDeclaration(Page, "g_CtRelatedLookupFieldName", stringBuilder.ToString());
	}

	public void InitializeWithField(SPField field)
	{
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected O, but got Unknown
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Invalid comparison between Unknown and I4
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Invalid comparison between Unknown and I4
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Invalid comparison between Unknown and I4
		fldLookup = (SPFieldLookup)(object)((field is SPFieldLookup) ? field : null);
		DdlLookupFieldTargetField.Attributes["onchange"] = "javascript:DisableDependentCountRelatedLookup()";
		string text = "var cbx = document.getElementById('" + cbxAllowMultiValue.ClientID + "');if (cbx != null) ChangeRIAndUniquenessDependingOnMultiVal(cbx.checked);";
		if (!Page.IsPostBack)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			SPList val = null;
			if (field == null)
			{
				DdlLookupFieldTargetList.Visible = true;
				((Control)(object)ifcLabelDependentLookupFields).Visible = true;
				PopulateTargetLists();
				if (DdlLookupFieldTargetList.SelectedIndex >= 0)
				{
					val = ((!(DdlLookupFieldTargetList.SelectedValue == "UserInfo")) ? DropdownSelectedLookupList : contextWeb.SiteUserInfoList);
					PopulateShowFieldDropDown(DdlLookupFieldTargetField, val, OwnerListId, "Title");
					PopulateShowFieldDropDown(CbxlDependentLookupFields, val, OwnerListId, "");
					cbxAllowMultiValue.Checked = false;
					cbxAllowMultiValue.Attributes["onclick"] = "UpdateDocLibWarning(); " + text;
					cbxUnlimitedLengthInDocLib.Checked = false;
				}
			}
			else
			{
				LabelLookupFieldTargetListTitle.Visible = true;
				SPFieldLookup val2 = (SPFieldLookup)field;
				string lookupList = val2.LookupList;
				string text2 = val2.LookupField;
				SPList val3 = null;
				if (val2 != null)
				{
					val3 = GetLookupList(SPControl.GetContextWeb(Context), val2.LookupList, val2.LookupWebId);
				}
				if (val3 != null)
				{
					SPField fieldByInternalName = val3.Fields.GetFieldByInternalName(text2, false);
					if (fieldByInternalName != null)
					{
						text2 = fieldByInternalName.Title;
					}
				}
				val = val3;
				if (val == null)
				{
					LabelLookupFieldTargetListTitle.Text = SPHttpUtility.HtmlEncode(lookupList);
					LabelLookupFieldTargetListTitle.Visible = false;
					LabelLookupFieldTargetField.Text = SPHttpUtility.HtmlEncode(text2);
					LabelLookupFieldTargetField.Visible = true;
					DdlLookupFieldTargetField.Visible = false;
					((Control)(object)ifcLabelDependentLookupFields).Visible = false;
					cbxAllowMultiValue.Enabled = false;
					cbxUnlimitedLengthInDocLib.Enabled = false;
				}
				else
				{
					LabelLookupFieldTargetListTitle.Text = SPHttpUtility.HtmlEncode(val.Title);
					if (!val2.IsDependentLookup)
					{
						PopulateShowFieldDropDown(DdlLookupFieldTargetField, val, OwnerListId, val2.LookupField);
						PopulateShowFieldDropDown(CbxlDependentLookupFields, val, OwnerListId, null);
						SetSelectedDependentLookups(GetDependentLookupShowFields(val2));
						cbxAllowMultiValue.Enabled = !val2.CountRelated;
					}
					else
					{
						LabelLookupFieldTargetField.Text = SPHttpUtility.HtmlEncode(text2);
						LabelLookupFieldTargetField.Visible = true;
						DdlLookupFieldTargetField.Visible = false;
						((Control)(object)ifcLabelDependentLookupFields).Visible = false;
						cbxAllowMultiValue.Visible = false;
						cbxUnlimitedLengthInDocLib.Visible = false;
					}
				}
				cbxAllowMultiValue.Checked = val2.AllowMultipleValues;
				cbxUnlimitedLengthInDocLib.Checked = val2.UnlimitedLengthInDocumentLibrary;
				if (val2.CountRelated)
				{
					((Control)(object)ifcLabelDependentLookupFields).Visible = false;
					cbxAllowMultiValue.Enabled = false;
					cbxUnlimitedLengthInDocLib.Enabled = false;
				}
			}
			bool flag = val != null && val.HasExternalDataSource;
			LookupRelationshipsEditor.IsHidden = flag;
			if (cbxAllowMultiValue.Visible)
			{
				cbxAllowMultiValue.Visible = !flag;
			}
			if (SPContext.Current.List != null)
			{
				SpanDocLibWarning.Visible = (int)SPContext.Current.List.BaseType == 1;
				SpanLengthWarning.Visible = (int)SPContext.Current.List.BaseType == 1;
				cbxUnlimitedLengthInDocLib.Visible = (int)SPContext.Current.List.BaseType == 1;
			}
			DisableDependentLookupCheckBoxes();
		}
		LookupRelationshipsEditor.InitializeWithField(fldLookup, cbxAllowMultiValue.ClientID, bTargetListChanged: false);
	}

	internal static SPList GetLookupList(SPWeb web, string strLookupList, Guid? lookupWebId)
	{
		SPList result = null;
		if (string.IsNullOrEmpty(strLookupList))
		{
			return null;
		}
		if (strLookupList == "UserInfo")
		{
			result = web.SiteUserInfoList;
		}
		else
		{
			Guid empty = Guid.Empty;
			try
			{
				empty = new Guid(strLookupList);
				if (lookupWebId.HasValue && web.ID != lookupWebId.Value)
				{
					SPWeb val = null;
					try
					{
						val = web.Site.OpenWeb(lookupWebId.Value);
						result = val.Lists[empty];
					}
					catch (FileNotFoundException)
					{
					}
					finally
					{
						if (val != null)
						{
							val.Close();
						}
					}
				}
				else
				{
					result = web.Lists[empty];
				}
			}
			catch (FormatException)
			{
			}
			catch (SPException)
			{
			}
		}
		return result;
	}

	protected void RITargetList_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		if (LookupRelationshipsEditor != null && !LookupRelationshipsEditor.IsHidden)
		{
			bool bIsNewField;
			string strLookupList;
			if (DdlLookupFieldTargetList != null && !string.IsNullOrEmpty(DdlLookupFieldTargetList.SelectedValue))
			{
				bIsNewField = true;
				strLookupList = DdlLookupFieldTargetList.SelectedValue;
			}
			else
			{
				bIsNewField = false;
				strLookupList = null;
			}
			e.IsValid = LookupRelationshipsEditor.DoesUserHaveRequiredPermissionsOnTargetList(strLookupList, bIsNewField);
		}
		else
		{
			e.IsValid = true;
		}
	}

	protected void DdlLookupFieldTargetList_Changed(object sender, EventArgs e)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		Guid guid = new Guid(DdlLookupFieldTargetList.SelectedValue);
		SPList val = contextWeb.Lists[guid];
		PopulateShowFieldDropDown(DdlLookupFieldTargetField, val, OwnerListId, null);
		PopulateShowFieldDropDown(CbxlDependentLookupFields, val, OwnerListId, "");
		DisableDependentLookupCheckBoxes();
		bool flag = val != null && val.HasExternalDataSource;
		cbxAllowMultiValue.Visible = !flag;
		LookupRelationshipsEditor.IsHidden = flag;
		LookupRelationshipsEditor.InitializeWithField(fldLookup, cbxAllowMultiValue.ClientID, bTargetListChanged: true);
		Page.SetFocus(DdlLookupFieldTargetList);
	}

	protected void DdlLookupFieldTargetField_Changed(object sender, EventArgs e)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		string selectedValue = DdlLookupFieldTargetList.SelectedValue;
		Guid empty = Guid.Empty;
		SPList val = null;
		if (string.IsNullOrEmpty(selectedValue))
		{
			val = GetLookupList(contextWeb, selectedValue, null);
		}
		else
		{
			empty = new Guid(selectedValue);
			val = contextWeb.Lists[empty];
		}
		if (val != null)
		{
			SPField fieldByInternalName = val.Fields.GetFieldByInternalName(DdlLookupFieldTargetField.SelectedValue, false);
			SPFieldLookup val2 = (SPFieldLookup)(object)((fieldByInternalName is SPFieldLookup) ? fieldByInternalName : null);
			cbxAllowMultiValue.Enabled = val2 == null;
			cbxUnlimitedLengthInDocLib.Enabled = val2 == null;
		}
		else
		{
			cbxAllowMultiValue.Enabled = false;
			cbxUnlimitedLengthInDocLib.Enabled = false;
		}
	}

	private void PopulateTargetLists()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		foreach (SPList item in (SPBaseCollection)contextWeb.Lists)
		{
			SPList val = item;
			if (!val.Hidden && !string.IsNullOrEmpty(val.Title))
			{
				ListItem listItem = new ListItem();
				listItem.Value = val.ID.ToString("B");
				listItem.Text = val.Title;
				DdlLookupFieldTargetList.Items.Add(listItem);
			}
		}
	}

	private void ConfigureBusinessDataLookupField(SPBusinessDataField bdfld)
	{
		SPList dropdownSelectedLookupList = DropdownSelectedLookupList;
		SPListDataSource dataSource = dropdownSelectedLookupList.DataSource;
		if (dataSource == null)
		{
			return;
		}
		bdfld.SystemInstanceName = dataSource.LobSystemInstanceName;
		bdfld.EntityName = dataSource.EntityName;
		bdfld.EntityNamespace = dataSource.EntityNamespace;
		bdfld.BdcFieldName = DdlLookupFieldTargetField.SelectedValue;
		NameValueCollection selectedDependentLookupNames = GetSelectedDependentLookupNames();
		ArrayList arrayList = new ArrayList();
		foreach (string key in selectedDependentLookupNames.Keys)
		{
			arrayList.Add(key);
		}
		bdfld.SetSecondaryFieldsNames((string[])arrayList.ToArray(typeof(string)));
		bdfld.HasActions = true;
	}

	public void OnSaveChange(SPField field, bool bNewField)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		SPFieldLookup val = (SPFieldLookup)(object)((field is SPFieldLookup) ? field : null);
		if (val == null)
		{
			SPBusinessDataField bdfld = (SPBusinessDataField)field;
			ConfigureBusinessDataLookupField(bdfld);
			return;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		if (bNewField)
		{
			val.LookupList = DdlLookupFieldTargetList.SelectedValue;
			if (field.Fields == null || field.Fields.List == null || field.Fields.Web.ID != contextWeb.ID)
			{
				val.LookupWebId = contextWeb.ID;
			}
			if (!string.IsNullOrEmpty(DdlLookupFieldTargetField.SelectedValue))
			{
				val.LookupField = DdlLookupFieldTargetField.SelectedValue;
			}
		}
		else if (!string.IsNullOrEmpty(DdlLookupFieldTargetField.SelectedValue))
		{
			val.LookupField = DdlLookupFieldTargetField.SelectedValue;
		}
		val.AllowMultipleValues = cbxAllowMultiValue.Checked;
		val.UnlimitedLengthInDocumentLibrary = cbxUnlimitedLengthInDocLib.Checked;
		if (!string.IsNullOrEmpty(val.LookupList) && !string.IsNullOrEmpty(val.LookupField) && val.LookupWebId == contextWeb.ID && SPUtility.IsGuid(val.LookupList))
		{
			Guid guid = new Guid(val.LookupList);
			SPList listById = contextWeb.Lists.GetListById(guid, false);
			if (listById == null)
			{
				throw new SPException(SPResource.GetString("LookupListDeleted", new object[0]));
			}
			SPField fieldByInternalName = listById.Fields.GetFieldByInternalName(val.LookupField);
			val.CountRelated = ShouldBeCountRelated(fieldByInternalName, OwnerListId);
			if (val.CountRelated)
			{
				val.AllowMultipleValues = false;
			}
		}
		else
		{
			val.CountRelated = false;
		}
		LookupRelationshipsEditor.OnSaveChange(val);
	}

	internal static void PopulateShowFieldDropDown(ListControl showField, SPList lookupTolist, Guid OwnerListId, string strSelectedField)
	{
		PopulateShowFieldDropDown(showField, lookupTolist, OwnerListId, strSelectedField, null);
	}

	internal static void PopulateShowFieldDropDown(ListControl showField, SPList lookupToList, Guid ownerListId, string strSelectedField, string[] excludedShowFields)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Invalid comparison between Unknown and I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Invalid comparison between Unknown and I4
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Invalid comparison between Unknown and I4
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Invalid comparison between Unknown and I4
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Invalid comparison between Unknown and I4
		showField.Items.Clear();
		foreach (SPField item in (SPBaseCollection)lookupToList.Fields)
		{
			SPField val = item;
			if (val.Hidden || (excludedShowFields != null && Array.IndexOf(excludedShowFields, val.InternalName) >= 0))
			{
				continue;
			}
			if (lookupToList.HasExternalDataSource)
			{
				if (!val.InternalName.StartsWith("bdil", StringComparison.Ordinal) && val.InternalName != "BdcIdentity")
				{
					AddFieldToDropDown(showField, val, strSelectedField, null);
				}
			}
			else if ((int)val.Type == 5 || (int)val.Type == 2 || (int)val.Type == 9 || (int)val.Type == 4 || ((int)val.Type == 12 && ((SPFieldComputed)val).EnableLookup) || ((int)val.Type == 17 && (int)((SPFieldCalculated)val).OutputType == 2))
			{
				AddFieldToDropDown(showField, val, strSelectedField, null);
			}
			else if (ShouldBeCountRelated(val, ownerListId) && (!(val is SPFieldLookup) || string.IsNullOrEmpty(((SPFieldLookup)((val is SPFieldLookup) ? val : null)).PrimaryFieldId)) && !(showField is CheckBoxList))
			{
				AddFieldToDropDown(showField, val, strSelectedField, SPResource.GetString("LookupCountRelatedTag", new object[0]));
				countRelatedLookups.Add(val.InternalName);
			}
		}
	}

	internal static bool ShouldBeCountRelated(SPField field, Guid ownerListId)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		bool result = false;
		if (field != null && (int)field.Type == 7 && !((SPFieldLookup)((field is SPFieldLookup) ? field : null)).IsDependentLookup && ownerListId != Guid.Empty)
		{
			SPFieldLookup val = (SPFieldLookup)field;
			string lookupList = val.LookupList;
			Guid guid = ((field.Fields.List != null) ? field.Fields.List.ID : Guid.Empty);
			if (SPUtility.IsGuid(lookupList))
			{
				Guid guid2 = new Guid(lookupList);
				result = (guid != ownerListId || guid == Guid.Empty) && guid2 == ownerListId && !val.CountRelated && !val.AllowMultipleValues;
			}
		}
		return result;
	}

	internal static void AddFieldToDropDown(ListControl showField, SPField field, string strSelectedField, string extraText)
	{
		ListItem listItem = new ListItem();
		listItem.Text = field.Title + " " + field.AuthoringInfo + " ";
		if (!string.IsNullOrEmpty(extraText))
		{
			listItem.Text += extraText;
		}
		listItem.Text = listItem.Text.Trim();
		if (showField is CheckBoxList)
		{
			listItem.Text = SPHttpUtility.HtmlEncode(listItem.Text);
		}
		listItem.Value = field.InternalName;
		if (field.InternalName == strSelectedField)
		{
			listItem.Selected = true;
		}
		showField.Items.Add(listItem);
	}

	internal static List<string> GetDependentLookupShowFields(SPFieldLookup primaryLookupField)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		if (primaryLookupField == null || primaryLookupField.IsDependentLookup)
		{
			throw new ArgumentNullException();
		}
		List<string> list = new List<string>();
		foreach (SPField item in (SPBaseCollection)((SPField)primaryLookupField).Fields)
		{
			SPField val = item;
			SPFieldLookup val2 = (SPFieldLookup)(object)((val is SPFieldLookup) ? val : null);
			if (val2 != null && val2.IsDependentLookup && SPUtility.IsGuid(val2.PrimaryFieldId) && new Guid(val2.PrimaryFieldId) == ((SPField)primaryLookupField).Id)
			{
				list.Add(val2.LookupField);
			}
		}
		return list;
	}

	private void SetSelectedDependentLookups(List<string> showFieldNames)
	{
		if (showFieldNames == null || showFieldNames.Count == 0)
		{
			return;
		}
		foreach (ListItem item in CbxlDependentLookupFields.Items)
		{
			if (showFieldNames.Contains(item.Value))
			{
				item.Selected = true;
			}
		}
	}

	internal NameValueCollection GetSelectedDependentLookupNames()
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		foreach (ListItem item in CbxlDependentLookupFields.Items)
		{
			if (item.Selected)
			{
				nameValueCollection.Add(item.Value, item.Text);
			}
		}
		return nameValueCollection;
	}

	private void DisableDependentLookupCheckBoxes()
	{
		if (DdlLookupFieldTargetField == null || DdlLookupFieldTargetField.Items.Count <= 0)
		{
			return;
		}
		int selectedIndex = DdlLookupFieldTargetField.SelectedIndex;
		string value = DdlLookupFieldTargetField.Items[selectedIndex].Value;
		if (value == null)
		{
			value = DdlLookupFieldTargetField.Items[0].Value;
		}
		if (countRelatedLookups.Contains(value))
		{
			if (CbxlDependentLookupFields.Visible)
			{
				CbxlDependentLookupFields.Enabled = false;
			}
			if (cbxAllowMultiValue.Visible)
			{
				cbxAllowMultiValue.Enabled = false;
			}
			if (cbxUnlimitedLengthInDocLib.Visible)
			{
				cbxUnlimitedLengthInDocLib.Enabled = false;
			}
		}
		else
		{
			if (CbxlDependentLookupFields.Visible)
			{
				CbxlDependentLookupFields.Enabled = true;
			}
			if (cbxAllowMultiValue.Visible)
			{
				cbxAllowMultiValue.Enabled = true;
			}
			if (cbxUnlimitedLengthInDocLib.Visible)
			{
				cbxUnlimitedLengthInDocLib.Enabled = true;
			}
		}
	}
}
