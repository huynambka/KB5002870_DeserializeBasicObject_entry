using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.UserProfiles.Synchronization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EditConnectionFilters : ProfileAdminPage
{
	protected PageLevelError PageLevelError1;

	protected InputFormButtonAtBottom btnOK;

	protected InputFormButtonAtBottom btnCancel;

	protected InputFormRadioButton rbAllApplyUsers;

	protected InputFormRadioButton rbAnyApplyUsers;

	protected InputFormRadioButton rbAllApplyGroups;

	protected InputFormRadioButton rbAnyApplyGroups;

	protected SPGridView gridViewUsers;

	protected SPGridView gridViewGroups;

	private DirectoryServiceConnection m_connection;

	private string m_strUserObjectType;

	private string m_strGroupObjectType;

	private List<FilterSetCondition> m_userFilterSet;

	private List<FilterSetCondition> m_groupFilterSet;

	protected InputFormDropDownList ddNewUserFilterAttribute;

	protected InputFormDropDownList ddNewUserFilterOperator;

	protected InputFormTextBox txtNewUserFilterValue;

	protected InputFormButton btnAddUserFilter;

	protected InputFormDropDownList ddNewGroupFilterAttribute;

	protected InputFormDropDownList ddNewGroupFilterOperator;

	protected InputFormTextBox txtNewGroupFilterValue;

	protected InputFormButton btnAddGroupFilter;

	private List<DSMLAttribute> m_userAttributeList;

	private List<DSMLAttribute> m_groupAttributeList;

	private bool m_fIsUserAttributeNumeric;

	private bool m_fIsGroupAttributeNumeric;

	private string SerializedUserFilterSets
	{
		get
		{
			if (((Control)(object)this).ViewState["UserFilterSets"] == null)
			{
				SerializedUserFilterSets = string.Empty;
			}
			return (string)((Control)(object)this).ViewState["UserFilterSets"];
		}
		set
		{
			((Control)(object)this).ViewState["UserFilterSets"] = value;
		}
	}

	private string SerializedGroupFilterSets
	{
		get
		{
			if (((Control)(object)this).ViewState["GroupFilterSets"] == null)
			{
				SerializedUserFilterSets = string.Empty;
			}
			return (string)((Control)(object)this).ViewState["GroupFilterSets"];
		}
		set
		{
			((Control)(object)this).ViewState["GroupFilterSets"] = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		btnOK.Click += ButtonOK_Click;
		btnCancel.Click += ButtonCancel_Click;
		btnAddUserFilter.Click += ButtonNewUserFilter_Click;
		btnAddGroupFilter.Click += ButtonNewGroupFilter_Click;
		ddNewUserFilterAttribute.SelectedIndexChanged += UserAttributeSelection_Changed;
		ddNewGroupFilterAttribute.SelectedIndexChanged += GroupAttributeSelection_Changed;
		((GridView)(object)gridViewUsers).RowDeleting += RemoveUserFilter_Click;
		((GridView)(object)gridViewGroups).RowDeleting += RemoveGroupFilter_Click;
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "dn");
		if (value == null || value.Trim().Length == 0)
		{
			return;
		}
		using (DS.getRevertedSecurityContextIfUnderWebContext())
		{
			UserProfileConfigManager userProfileConfigManager = new UserProfileConfigManager(ProfileAdminPage.CurrentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
			ConnectionManager connectionManager = userProfileConfigManager.ConnectionManager;
			Connection connection = connectionManager[value];
			m_connection = connection as DirectoryServiceConnection;
			if (m_connection == null)
			{
				return;
			}
			m_strUserObjectType = "user";
			m_strGroupObjectType = "group";
			switch (m_connection.Type)
			{
			default:
				return;
			case ConnectionType.ActiveDirectory:
			case ConnectionType.ActiveDirectoryLogon:
			case ConnectionType.ActiveDirectoryResource:
				m_strUserObjectType = "user";
				m_strGroupObjectType = "group";
				break;
			case ConnectionType.LdapEdirectory:
			case ConnectionType.LdapIBMDirectoryServer:
			case ConnectionType.LdapIPlanet:
				m_strUserObjectType = "inetOrgPerson";
				m_strGroupObjectType = "group";
				break;
			case ConnectionType.BusinessDataCatalog:
				return;
			}
			_MakeSupportedAttributeLists();
			if (!((Control)(object)this).Page.IsPostBack)
			{
				rbAllApplyUsers.Checked = true;
				rbAllApplyGroups.Checked = true;
				_FillFilterSetsInfo();
				_FillConnectionAttributesAndOperators(gridViewUsers);
				_FillConnectionAttributesAndOperators(gridViewGroups);
			}
			else
			{
				m_userFilterSet = FilterSet.DeserializeConditionSets(SerializedUserFilterSets);
				m_groupFilterSet = FilterSet.DeserializeConditionSets(SerializedGroupFilterSets);
			}
			_FillExistingFilterTables();
			m_fIsUserAttributeNumeric = IsSelectedAttributeNumeric(ddNewUserFilterAttribute, m_userAttributeList);
			m_fIsGroupAttributeNumeric = IsSelectedAttributeNumeric(ddNewGroupFilterAttribute, m_groupAttributeList);
			ProcessUserOperatorSelection();
			ProcessGroupOperatorSelection();
		}
		((LayoutsPageBase)this).OnLoad(e);
	}

	private void _MakeSupportedAttributeLists()
	{
		using (DS.getRevertedSecurityContextIfUnderWebContext())
		{
			m_userAttributeList = new List<DSMLAttribute>();
			m_groupAttributeList = new List<DSMLAttribute>();
			if (m_connection != null)
			{
				DSML dSML = m_connection.DSML;
				_MakeSupportedAttributeList(dSML, ref m_userAttributeList, m_strUserObjectType);
				_MakeSupportedAttributeList(dSML, ref m_groupAttributeList, m_strGroupObjectType);
			}
		}
	}

	private void _MakeSupportedAttributeList(DSML dsml, ref List<DSMLAttribute> attributeList, string cdObjectClass)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected I4, but got Unknown
		if (m_connection == null || attributeList == null || dsml == null)
		{
			return;
		}
		attributeList.Clear();
		DSMLObject val = dsml.FindObjectDefinition(cdObjectClass);
		if (val == null || val.AllAttributes.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, bool> allAttribute in val.AllAttributes)
		{
			DSMLAttribute val2 = dsml.FindAttributeDefinitionById(allAttribute.Key);
			if (val2 == null)
			{
				continue;
			}
			try
			{
				DSMLSyntax syntax = val2.Syntax;
				switch ((int)syntax)
				{
				case 0:
				case 1:
				case 3:
				case 4:
				case 5:
				case 6:
				case 7:
				case 8:
				case 9:
				case 10:
				case 11:
					attributeList.Add(val2);
					break;
				case 2:
					break;
				}
			}
			catch (Exception)
			{
				ULS.SendTraceTag(1667642166u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "EditConnectionFilters::_MakeSupportedAttributeList threw Syntax Exception for attribute {0} with Syntax {1} ", val2.Name, val2.SyntaxOID);
			}
		}
	}

	private void _FillFilterSetsInfo()
	{
		if (m_connection == null)
		{
			return;
		}
		using (DS.getRevertedSecurityContextIfUnderWebContext())
		{
			List<FilterSet> exclusionFilters = m_connection.GetExclusionFilters();
			bool flag = true;
			m_userFilterSet = FilterSet.GetConditionSets(exclusionFilters, m_strUserObjectType, ref flag);
			SerializedUserFilterSets = FilterSet.SerializeConditionSets(m_userFilterSet);
			if (flag)
			{
				rbAllApplyUsers.Checked = true;
			}
			else
			{
				rbAnyApplyUsers.Checked = true;
			}
			flag = true;
			m_groupFilterSet = FilterSet.GetConditionSets(exclusionFilters, m_strGroupObjectType, ref flag);
			SerializedGroupFilterSets = FilterSet.SerializeConditionSets(m_groupFilterSet);
			if (flag)
			{
				rbAllApplyGroups.Checked = true;
			}
			else
			{
				rbAnyApplyGroups.Checked = true;
			}
		}
	}

	private void _FillExistingFilterTables()
	{
		using (DS.getRevertedSecurityContextIfUnderWebContext())
		{
			_FillConnectionExclusionFilterInfo(gridViewUsers, m_userFilterSet);
			_FillConnectionExclusionFilterInfo(gridViewGroups, m_groupFilterSet);
			SerializedUserFilterSets = FilterSet.SerializeConditionSets(m_userFilterSet);
			SerializedGroupFilterSets = FilterSet.SerializeConditionSets(m_groupFilterSet);
		}
	}

	private void RegisterJavascript()
	{
		string text = "\r\n\t\tfunction OnUserFilterOperatorChange()\r\n\t\t{\r\n\t\t    ddNewUserFilterOperator = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ddNewUserFilterOperator.ClientID) + "');\r\n\t\t    txtNewUserFilterValue = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(txtNewUserFilterValue.ClientID) + "');\r\n\t\t    if( (ddNewUserFilterOperator.value == 'Is_present') || (ddNewUserFilterOperator.value == 'Is_not_present') \r\n\t\t        || (ddNewUserFilterOperator.value == 'True') || (ddNewUserFilterOperator.value == 'False') )\r\n\t\t    {\r\n\t\t        txtNewUserFilterValue.disabled = true;\r\n\t\t    }\r\n\t\t    else\r\n\t\t    {\r\n\t\t        txtNewUserFilterValue.disabled = false;\r\n\t\t    }\r\n    \t    \r\n\t\t    return true;\r\n\t\t}\r\n\r\n\t\tfunction OnGroupFilterOperatorChange()\r\n\t\t{\r\n\t\t    ddNewGroupFilterOperator = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ddNewGroupFilterOperator.ClientID) + "');\r\n\t\t    txtNewGroupFilterValue = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(txtNewGroupFilterValue.ClientID) + "');\r\n\t\t    if( (ddNewGroupFilterOperator.value == 'Is_present') || (ddNewGroupFilterOperator.value == 'Is_not_present') \r\n\t\t        ||(ddNewGroupFilterOperator.value == 'True') || (ddNewGroupFilterOperator.value == 'False') )\r\n\t\t    {\r\n\t\t        txtNewGroupFilterValue.disabled = true;\r\n\t\t    }\r\n\t\t    else\r\n\t\t    {\r\n\t\t        txtNewGroupFilterValue.disabled = false;\r\n\t\t    }\r\n    \t    \r\n\t\t    return true;\r\n\t\t}\r\n";
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__PageScript__", text);
	}

	protected override void OnPreRender(EventArgs e)
	{
		RegisterJavascript();
		base.OnPreRender(e);
	}

	protected override bool CheckForProfileSynchronizationRunning()
	{
		return true;
	}

	protected override bool CheckForExternalProfileSynchronization()
	{
		return true;
	}

	protected override bool CheckForSyncServiceRunning()
	{
		return true;
	}

	protected override bool CheckForNoILMUsed()
	{
		return true;
	}

	private void ButtonOK_Click(object sender, EventArgs e)
	{
		using (DS.getRevertedSecurityContextIfUnderWebContext())
		{
			if (m_connection != null)
			{
				List<FilterSet> list = new List<FilterSet>();
				FilterSet val = null;
				val = ((!rbAllApplyUsers.Checked) ? FilterSet.GenerateFilterSetforOrConditions(m_userFilterSet, m_strUserObjectType) : FilterSet.GenerateFilterSetforAndConditions(m_userFilterSet, m_strUserObjectType));
				FilterSet val2 = null;
				val2 = ((!rbAllApplyGroups.Checked) ? FilterSet.GenerateFilterSetforOrConditions(m_groupFilterSet, m_strGroupObjectType) : FilterSet.GenerateFilterSetforAndConditions(m_groupFilterSet, m_strGroupObjectType));
				if (FilterSet.IsFilterSetValid(val))
				{
					list.Add(val);
				}
				if (FilterSet.IsFilterSetValid(val2))
				{
					list.Add(val2);
				}
				if (list != null && list.Count > 0)
				{
					m_connection.SetExclusionFilters(list);
				}
			}
		}
		RedirectToManageConnectionsPage();
	}

	private void ButtonCancel_Click(object sender, EventArgs e)
	{
		RedirectToManageConnectionsPage();
	}

	private static void RedirectToManageConnectionsPage()
	{
		string strFileName = "MgrDSServer.aspx?" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", ((SPPersistedObject)ProfileAdminPage.CurrentApplication).Id.ToString());
		SPUtility.Redirect(ResourceFilePath.LayoutsPageUrlWithSubWebAndTenantCheck(strFileName), (SPRedirectFlags)64, HttpContext.Current);
	}

	private void ButtonNewUserFilter_Click(object sender, EventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		using (DS.getRevertedSecurityContextIfUnderWebContext())
		{
			FilterSetCondition val = new FilterSetCondition();
			val.CDAttribute = ddNewUserFilterAttribute.SelectedItem.Text;
			val.filterOperator = _GetOperatorValueFromString(ddNewUserFilterOperator.SelectedValue);
			if ((int)val.filterOperator == 8 || (int)val.filterOperator == 9)
			{
				val.Value = string.Empty;
			}
			else if ((int)val.filterOperator == 16 || (int)val.filterOperator == 17)
			{
				val.Value = FilterSet.GetOperatorString(val.filterOperator);
				val.filterOperator = (ExclusionFilterOperator)0;
			}
			else
			{
				val.Value = txtNewUserFilterValue.Text;
			}
			val.IsNumeric = m_fIsUserAttributeNumeric;
			m_userFilterSet.Add(val);
			_FillExistingFilterTables();
			m_fIsUserAttributeNumeric = false;
		}
	}

	private void ButtonNewGroupFilter_Click(object sender, EventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		using (DS.getRevertedSecurityContextIfUnderWebContext())
		{
			FilterSetCondition val = new FilterSetCondition();
			val.CDAttribute = ddNewGroupFilterAttribute.SelectedItem.Text;
			val.filterOperator = _GetOperatorValueFromString(ddNewGroupFilterOperator.SelectedValue);
			if ((int)val.filterOperator == 8 || (int)val.filterOperator == 9)
			{
				val.Value = string.Empty;
			}
			else if ((int)val.filterOperator == 16 || (int)val.filterOperator == 17)
			{
				val.Value = FilterSet.GetOperatorString(val.filterOperator);
				val.filterOperator = (ExclusionFilterOperator)0;
			}
			else
			{
				val.Value = txtNewGroupFilterValue.Text;
			}
			val.IsNumeric = m_fIsGroupAttributeNumeric;
			m_groupFilterSet.Add(val);
			_FillExistingFilterTables();
			m_fIsGroupAttributeNumeric = false;
		}
	}

	private void RemoveUserFilter_Click(object sender, GridViewDeleteEventArgs e)
	{
		using (DS.getRevertedSecurityContextIfUnderWebContext())
		{
			m_userFilterSet.RemoveAt(e.RowIndex);
			SerializedUserFilterSets = FilterSet.SerializeConditionSets(m_userFilterSet);
			_FillExistingFilterTables();
		}
	}

	private void RemoveGroupFilter_Click(object sender, GridViewDeleteEventArgs e)
	{
		using (DS.getRevertedSecurityContextIfUnderWebContext())
		{
			m_groupFilterSet.RemoveAt(e.RowIndex);
			SerializedGroupFilterSets = FilterSet.SerializeConditionSets(m_groupFilterSet);
			_FillExistingFilterTables();
		}
	}

	private void UserAttributeSelection_Changed(object sender, EventArgs e)
	{
		DSMLAttribute selectedAttribute = GetSelectedAttribute(ddNewUserFilterAttribute, m_userAttributeList);
		_AddOperatorsToDropDown(ddNewUserFilterOperator, selectedAttribute);
		ProcessUserOperatorSelection();
		m_fIsUserAttributeNumeric = IsSelectedAttributeNumeric(ddNewUserFilterAttribute, m_userAttributeList);
	}

	private void ProcessUserOperatorSelection()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		ExclusionFilterOperator val = _GetOperatorValueFromString(ddNewUserFilterOperator.SelectedValue);
		if ((int)val == 8 || (int)val == 9 || (int)val == 16 || (int)val == 17)
		{
			txtNewUserFilterValue.Enabled = false;
		}
		else
		{
			txtNewUserFilterValue.Enabled = true;
		}
	}

	private void GroupAttributeSelection_Changed(object sender, EventArgs e)
	{
		DSMLAttribute selectedAttribute = GetSelectedAttribute(ddNewGroupFilterAttribute, m_groupAttributeList);
		_AddOperatorsToDropDown(ddNewGroupFilterOperator, selectedAttribute);
		ProcessGroupOperatorSelection();
		m_fIsGroupAttributeNumeric = IsSelectedAttributeNumeric(ddNewGroupFilterAttribute, m_groupAttributeList);
	}

	private void ProcessGroupOperatorSelection()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		ExclusionFilterOperator val = _GetOperatorValueFromString(ddNewGroupFilterOperator.SelectedValue);
		if ((int)val == 8 || (int)val == 9)
		{
			txtNewGroupFilterValue.Enabled = false;
		}
		else
		{
			txtNewGroupFilterValue.Enabled = true;
		}
	}

	private static DSMLAttribute GetSelectedAttribute(DropDownList ddAttribute, List<DSMLAttribute> attributeList)
	{
		string text = string.Empty;
		if (ddAttribute.Items.Count > 0)
		{
			text = ddAttribute.SelectedValue;
		}
		foreach (DSMLAttribute attribute in attributeList)
		{
			if (!string.IsNullOrEmpty(text) && text.Equals(attribute.Name, StringComparison.CurrentCulture))
			{
				return attribute;
			}
		}
		return null;
	}

	private static bool IsSelectedAttributeNumeric(DropDownList ddAttribute, List<DSMLAttribute> attributeList)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		DSMLAttribute selectedAttribute = GetSelectedAttribute(ddAttribute, attributeList);
		if (selectedAttribute != null && (int)selectedAttribute.Syntax == 4)
		{
			return true;
		}
		return false;
	}

	private void _FillConnectionExclusionFilterInfo(SPGridView filterGrid, List<FilterSetCondition> filterSetConditions)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if (m_connection == null || filterSetConditions == null)
		{
			return;
		}
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("Attribute", typeof(string));
		dataTable.Columns.Add("Operator", typeof(string));
		dataTable.Columns.Add("Filter", typeof(string));
		foreach (FilterSetCondition filterSetCondition in filterSetConditions)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["Attribute"] = filterSetCondition.CDAttribute;
			dataRow["Operator"] = _GetFilterOperatorString(filterSetCondition.filterOperator);
			dataRow["Filter"] = filterSetCondition.Value;
			dataTable.Rows.Add(dataRow);
		}
		DataView dataSource = new DataView(dataTable);
		((BaseDataBoundControl)(object)filterGrid).DataSource = dataSource;
		((Control)(object)filterGrid).DataBind();
		filterGrid.DataBoundHasBeenRaised = true;
	}

	private void _FillConnectionAttributesAndOperators(SPGridView filterGrid)
	{
		if (filterGrid == gridViewUsers)
		{
			if (m_userAttributeList == null || m_userAttributeList.Count == 0)
			{
				ddNewUserFilterAttribute.Enabled = false;
				ddNewUserFilterOperator.Enabled = false;
				txtNewUserFilterValue.Enabled = false;
				btnAddUserFilter.Enabled = false;
			}
			else
			{
				ddNewUserFilterAttribute.Enabled = true;
				ddNewUserFilterOperator.Enabled = true;
				txtNewUserFilterValue.Enabled = true;
				btnAddUserFilter.Enabled = true;
				_AddAtrributesToDropDown(ddNewUserFilterAttribute, m_userAttributeList);
				DSMLAttribute selectedAttribute = GetSelectedAttribute(ddNewUserFilterAttribute, m_userAttributeList);
				_AddOperatorsToDropDown(ddNewUserFilterOperator, selectedAttribute);
			}
		}
		else if (m_groupAttributeList == null || m_groupAttributeList.Count == 0)
		{
			ddNewGroupFilterAttribute.Enabled = false;
			ddNewGroupFilterOperator.Enabled = false;
			txtNewGroupFilterValue.Enabled = false;
			btnAddGroupFilter.Enabled = false;
		}
		else
		{
			ddNewGroupFilterAttribute.Enabled = true;
			ddNewGroupFilterOperator.Enabled = true;
			txtNewGroupFilterValue.Enabled = true;
			btnAddGroupFilter.Enabled = true;
			_AddAtrributesToDropDown(ddNewGroupFilterAttribute, m_groupAttributeList);
			DSMLAttribute selectedAttribute2 = GetSelectedAttribute(ddNewGroupFilterAttribute, m_groupAttributeList);
			_AddOperatorsToDropDown(ddNewGroupFilterOperator, selectedAttribute2);
		}
	}

	private void _AddAtrributesToDropDown(DropDownList ddAttribute, List<DSMLAttribute> attributeList)
	{
		attributeList.Sort((Comparison<DSMLAttribute>)DSMLAttribute.CompareAttributeNames);
		ddAttribute.Items.Clear();
		if (m_connection == null)
		{
			return;
		}
		foreach (DSMLAttribute attribute in attributeList)
		{
			ListItem item = new ListItem(attribute.Name, attribute.Name);
			ddAttribute.Items.Add(item);
		}
	}

	private static bool _IsDSMLAttributeSupportedByOperator(ExclusionFilterOperator selectedOperator, DSMLSyntax dsmlSyntax)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected I4, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Invalid comparison between Unknown and I4
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Invalid comparison between Unknown and I4
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Invalid comparison between Unknown and I4
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Invalid comparison between Unknown and I4
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Invalid comparison between Unknown and I4
		bool flag = (int)dsmlSyntax == 1 || (int)dsmlSyntax == 0 || (int)dsmlSyntax == 10 || (int)dsmlSyntax == 8 || (int)dsmlSyntax == 7 || (int)dsmlSyntax == 6;
		switch ((int)selectedOperator)
		{
		case 0:
		case 1:
			if (flag || (int)dsmlSyntax == 4 || (int)dsmlSyntax == 4)
			{
				return true;
			}
			break;
		case 2:
		case 3:
		case 4:
		case 5:
		case 6:
		case 7:
			if (flag)
			{
				return true;
			}
			break;
		case 8:
		case 9:
			if (flag || (int)dsmlSyntax == 3 || (int)dsmlSyntax == 4 || (int)dsmlSyntax == 11 || (int)dsmlSyntax == 5 || (int)dsmlSyntax == 9)
			{
				return true;
			}
			break;
		case 16:
		case 17:
			if ((int)dsmlSyntax == 3)
			{
				return true;
			}
			break;
		case 10:
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
			if ((int)dsmlSyntax == 4)
			{
				return true;
			}
			break;
		}
		return false;
	}

	private void _AddOperatorsToDropDown(DropDownList ddOperator, DSMLAttribute selectedAttribute)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (selectedAttribute == null)
		{
			return;
		}
		ddOperator.Items.Clear();
		foreach (ExclusionFilterOperator value in Enum.GetValues(typeof(ExclusionFilterOperator)))
		{
			if (_IsDSMLAttributeSupportedByOperator(value, selectedAttribute.Syntax))
			{
				ddOperator.Items.Add(new ListItem(_GetFilterOperatorString(value), Enum.GetName(typeof(ExclusionFilterOperator), (object)value)));
			}
		}
	}

	private ExclusionFilterOperator _GetOperatorValueFromString(string operatorValue)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		foreach (ExclusionFilterOperator value in Enum.GetValues(typeof(ExclusionFilterOperator)))
		{
			string name = Enum.GetName(typeof(ExclusionFilterOperator), (object)value);
			if (name.Equals(operatorValue))
			{
				return value;
			}
		}
		return (ExclusionFilterOperator)0;
	}

	private string _GetFilterOperatorString(ExclusionFilterOperator operatorType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected I4, but got Unknown
		return (int)operatorType switch
		{
			0 => StringResourceManager.GetString((LocStringId)7995), 
			1 => StringResourceManager.GetString((LocStringId)7996), 
			2 => StringResourceManager.GetString((LocStringId)7997), 
			3 => StringResourceManager.GetString((LocStringId)7998), 
			4 => StringResourceManager.GetString((LocStringId)7999), 
			5 => StringResourceManager.GetString((LocStringId)8000), 
			6 => StringResourceManager.GetString((LocStringId)8001), 
			7 => StringResourceManager.GetString((LocStringId)8002), 
			8 => StringResourceManager.GetString((LocStringId)8003), 
			9 => StringResourceManager.GetString((LocStringId)8004), 
			10 => StringResourceManager.GetString((LocStringId)8005), 
			11 => StringResourceManager.GetString((LocStringId)8006), 
			12 => StringResourceManager.GetString((LocStringId)8007), 
			13 => StringResourceManager.GetString((LocStringId)8008), 
			14 => StringResourceManager.GetString((LocStringId)8009), 
			15 => StringResourceManager.GetString((LocStringId)8010), 
			16 => StringResourceManager.GetString((LocStringId)2916), 
			17 => StringResourceManager.GetString((LocStringId)2917), 
			_ => string.Empty, 
		};
	}
}
