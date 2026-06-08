using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class UserFieldEditor : UserControl, IFieldEditor
{
	private const string UserFieldDefaultShowField = "ImnName";

	protected DropDownList DdlUserFieldTargetField;

	protected RadioButton RadMultiSelectionYes;

	protected RadioButton RadMultiSelectionNo;

	protected RadioButton RadSelectionPeopleOnly;

	protected RadioButton RadSelectionPeopleAndGroups;

	protected HtmlInputRadioButton RadChooseFromAllPeopleGroups;

	protected HtmlInputRadioButton RadChooseFromGroup;

	protected ExpandableDropDownList DdlGroup;

	protected PlaceHolder PanelNonSystemField;

	protected HtmlGenericControl SpanDocLibWarning;

	private bool m_multiSelection;

	private static string[] ExcludedShowFields = new string[5] { "LinkTitleNoMenu", "_CopySource", "EditUser", "_UIVersionString", "ContentType" };

	private static string[] SystemUserFields = new string[3] { "Author", "Editor", "CheckoutUser" };

	public bool DisplayAsNewSection => false;

	protected bool AllowMultiSelection => m_multiSelection;

	private bool IsSystemUserField(SPField field)
	{
		if (field == null)
		{
			return false;
		}
		if (Array.IndexOf(SystemUserFields, field.InternalName) >= 0)
		{
			return true;
		}
		return false;
	}

	public void InitializeWithField(SPField field)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Invalid comparison between Unknown and I4
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Invalid comparison between Unknown and I4
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Expected O, but got Unknown
		if (base.IsPostBack)
		{
			return;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		string text = "SetUniqueness_" + RadMultiSelectionYes.ClientID;
		string text2 = "function " + text + "() {\r\n                                  var cbx = document.getElementById('" + RadMultiSelectionYes.ClientID + "');\r\n                                  if (cbx != null) { DisableUniquenessIfMultiSelection(cbx.checked); }\r\n                              }\r\n                              _spBodyOnLoadFunctionNames.push('" + text + "');";
		SPFieldUserSelectionMode val;
		int num;
		if (field == null)
		{
			LookupFieldEditor.PopulateShowFieldDropDown(DdlUserFieldTargetField, contextWeb.SiteUserInfoList, Guid.Empty, "ImnName", ExcludedShowFields);
			val = (SPFieldUserSelectionMode)0;
			num = 0;
			m_multiSelection = false;
		}
		else
		{
			SPFieldUser val2 = (SPFieldUser)field;
			LookupFieldEditor.PopulateShowFieldDropDown(DdlUserFieldTargetField, contextWeb.SiteUserInfoList, Guid.Empty, string.IsNullOrEmpty(((SPFieldLookup)val2).LookupField) ? "ImnName" : ((SPFieldLookup)val2).LookupField, ExcludedShowFields);
			val = val2.SelectionMode;
			num = val2.SelectionGroup;
			m_multiSelection = ((SPFieldLookup)val2).AllowMultipleValues;
			SPPageContentManager.RegisterStartupScript(Page, GetType(), "SetUniqueness", text2);
		}
		PanelNonSystemField.Visible = !IsSystemUserField(field);
		if (!IsSystemUserField(field))
		{
			RadSelectionPeopleAndGroups.Checked = (int)val == 1;
			RadSelectionPeopleOnly.Checked = !RadSelectionPeopleAndGroups.Checked;
			SPGroupCollection siteGroups = contextWeb.SiteGroups;
			RadMultiSelectionYes.Checked = m_multiSelection;
			RadMultiSelectionNo.Checked = !m_multiSelection;
			bool flag = false;
			List<int> list = PeopleGroupPageBase.ParseAssociateGroupsFromString(contextWeb.AllProperties["vti_associategroups"] as string);
			Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
			foreach (int item in list)
			{
				dictionary[item] = true;
			}
			foreach (SPGroup item2 in (SPBaseCollection)siteGroups)
			{
				SPGroup val3 = item2;
				ListItem listItem = new ListItem();
				listItem.Text = ((SPPrincipal)val3).Name;
				listItem.Value = ((SPMember)val3).ID.ToString(CultureInfo.InvariantCulture);
				if (((SPMember)val3).ID == num)
				{
					DdlGroup.SelectedValue = ((SPMember)val3).ID.ToString(CultureInfo.InvariantCulture);
					flag = true;
				}
				DdlGroup.Items.Add(listItem);
				if (dictionary.ContainsKey(((SPMember)val3).ID) || ((SPMember)val3).ID == num)
				{
					listItem = new ListItem();
					listItem.Text = ((SPPrincipal)val3).Name;
					listItem.Value = ((SPMember)val3).ID.ToString(CultureInfo.InvariantCulture);
					DdlGroup.SubsetItems.Add(listItem);
				}
			}
			if (!flag)
			{
				num = 0;
			}
			if (((SPBaseCollection)siteGroups).Count == 0)
			{
				num = 0;
				ListItem listItem2 = new ListItem();
				listItem2.Text = SPResource.GetString("DropDownListNoneValue", new object[0]);
				listItem2.Value = "0";
				DdlGroup.Items.Add(listItem2);
				RadChooseFromGroup.Disabled = true;
			}
			if (num == 0)
			{
				RadChooseFromAllPeopleGroups.Checked = true;
				RadChooseFromGroup.Checked = false;
				((WebControl)(object)DdlGroup).Enabled = false;
			}
			else
			{
				RadChooseFromAllPeopleGroups.Checked = false;
				RadChooseFromGroup.Checked = true;
			}
		}
		if (SPContext.Current.List != null)
		{
			SpanDocLibWarning.Visible = (int)SPContext.Current.List.BaseType == 1;
		}
	}

	public void OnSaveChange(SPField field, bool bNewField)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPFieldUser val = (SPFieldUser)field;
		if (!string.IsNullOrEmpty(DdlUserFieldTargetField.SelectedValue))
		{
			((SPFieldLookup)val).LookupField = DdlUserFieldTargetField.SelectedValue;
		}
		if (!IsSystemUserField(field))
		{
			if (RadSelectionPeopleAndGroups.Checked)
			{
				val.SelectionMode = (SPFieldUserSelectionMode)1;
			}
			else
			{
				val.SelectionMode = (SPFieldUserSelectionMode)0;
			}
			if (RadChooseFromAllPeopleGroups.Checked)
			{
				val.SelectionGroup = 0;
			}
			else
			{
				val.SelectionGroup = int.Parse(DdlGroup.SelectedValue);
			}
			((SPFieldLookup)val).AllowMultipleValues = RadMultiSelectionYes.Checked;
		}
	}
}
