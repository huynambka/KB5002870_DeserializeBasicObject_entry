using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class PwaSettings : PJServerCallBack
{
	private struct PsField
	{
		public PSDataType Type;

		public string ID;

		public bool IsMultiline;

		public bool IsLookupTable;

		public bool AllowMultipleValuesInLookupTable;
	}

	private enum MappingTableColumn
	{
		SPColumnName,
		SPColumnType,
		PSFieldName,
		PSFieldType
	}

	private SPList _list;

	private List<SPField> _spFields;

	private Dictionary<string, PsField> _psFields;

	private Dictionary<string, string> _psIdToName;

	private Dictionary<string, string> _mappings;

	private Dictionary<string, string> _epts;

	private HyperLink _createECFLink;

	private HyperLink _createEPTLink;

	private Table _mapTable;

	private DropDownList _listEpts;

	private string _projectNameField;

	public PwaSettings(PwaSettingsPage page)
	{
		_createECFLink = page.CreateECFLink;
		_mapTable = page.MapTable;
		Initialize();
	}

	public PwaSettings(PwaSettingsDlg dlg)
	{
		_createECFLink = dlg.CreateECFLink;
		_createEPTLink = dlg.CreateEPTLink;
		_mapTable = dlg.MapTable;
		_listEpts = dlg.ListEpts;
		Initialize();
		FillEpts();
	}

	private void Initialize()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		_list = SPContext.Current.List;
		if (_list == null)
		{
			CultureInfo locale = SPContext.Current.Web.Locale;
			throw new SPException(SPResource.GetString(locale, "MissingRequiredQueryString", new object[1] { "List" }));
		}
		if (!CheckPermissions())
		{
			PJUtility.HandleFailedPwaAuth();
			return;
		}
		FillSPColumns();
		FillPSFields();
		LoadMappings();
		BuildMappingTable();
	}

	public void Page_Load()
	{
		_createECFLink.NavigateUrl = SPHttpUtility.UrlPathEncode(base.PjContext.GetPWAPageUrl("Admin/CustomizeFields.aspx"), true);
	}

	public void Dlg_Load()
	{
		_createECFLink.NavigateUrl = SPHttpUtility.UrlPathEncode(base.PjContext.GetPWAPageUrl("Admin/CustomizeFields.aspx"), true);
		_createEPTLink.NavigateUrl = SPHttpUtility.UrlPathEncode(base.PjContext.GetPWAPageUrl("Admin/EnterpriseProjectTypes.aspx"), true);
		BuildEptDropDown();
	}

	public bool CheckPermissions()
	{
		return base.PjContext.Security.AccessCheckGlobal(PSSecurityGlobalPermission.NewProject);
	}

	public CreateProjectFromListItemResultInfo CreateProjectFromListItem(Guid webId, Guid listId, int itemId, Guid eptId)
	{
		ProjectUsageLogging.ProjectUsageLogTag(6051664u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, PJContext.Current, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Project, "Ideation", listId, "EPTUID", eptId);
		return base.PjContext.TryPSITag(0u, new StackFrame(0, fNeedFileInfo: true), (PSI psi) => psi.PWAWebService.CreateProjectFromListItem(webId, listId, itemId, eptId));
	}

	private void BuildEptDropDown()
	{
		_listEpts.Items.Clear();
		foreach (string key in _epts.Keys)
		{
			_listEpts.Items.Add(key);
		}
	}

	private void FillEpts()
	{
		_epts = new Dictionary<string, string>();
		WorkflowDataSet workflowDataSet = base.PjContext.PSI.WorkflowWebService.ReadAvailableEnterpriseProjectTypes();
		WorkflowDataSet.EnterpriseProjectTypeDataTable enterpriseProjectType = workflowDataSet.EnterpriseProjectType;
		foreach (WorkflowDataSet.EnterpriseProjectTypeRow row in enterpriseProjectType.Rows)
		{
			_epts.Add(row.ENTERPRISE_PROJECT_TYPE_NAME, row.ENTERPRISE_PROJECT_TYPE_UID.ToString(string.Empty, CultureInfo.InvariantCulture));
		}
	}

	public Guid GetSelectedEptGuid()
	{
		string selectedValue = _listEpts.SelectedValue;
		string g = _epts[selectedValue];
		return new Guid(g);
	}

	private void FillSPColumns()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Invalid comparison between Unknown and I4
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Invalid comparison between Unknown and I4
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between Unknown and I4
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Invalid comparison between Unknown and I4
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Invalid comparison between Unknown and I4
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Invalid comparison between Unknown and I4
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Invalid comparison between Unknown and I4
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Invalid comparison between Unknown and I4
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Invalid comparison between Unknown and I4
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Invalid comparison between Unknown and I4
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Invalid comparison between Unknown and I4
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Invalid comparison between Unknown and I4
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Invalid comparison between Unknown and I4
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Invalid comparison between Unknown and I4
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Invalid comparison between Unknown and I4
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Invalid comparison between Unknown and I4
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Invalid comparison between Unknown and I4
		SPFieldCollection fields = _list.Fields;
		_spFields = new List<SPField>();
		foreach (SPField item in (SPBaseCollection)fields)
		{
			SPField val = item;
			SPFieldLookup val2 = (SPFieldLookup)(object)((val is SPFieldLookup) ? val : null);
			bool flag = val2 != null && val2.CountRelated;
			bool flag2 = val2 != null && val2.IsDependentLookup && val2.LookupList != "Docs";
			SPFieldType type = val.Type;
			if ((int)type != 29 && (int)type != 19 && (int)type != 12 && (int)type != 5 && (int)type != 22 && (int)type != 24 && (int)type != 18 && (int)type != 16 && (int)type != 0 && (int)type != 33 && (int)type != 23 && (int)type != 26 && (int)type != 21 && (int)type != 27 && (int)type != 13 && (int)type != 30 && (int)type != 25 && (int)type != 28 && (val.Reorderable || flag || (val.ReadOnlyField && (int)val.Type == 20) || (flag2 && !val.Hidden) || _list.HasExternalDataSource) && val.ShowInListSettings != false)
			{
				_spFields.Add(val);
			}
		}
	}

	private void FillPSFields()
	{
		_psFields = new Dictionary<string, PsField>();
		_psIdToName = new Dictionary<string, string>();
		ProjectDataSet projectDataSet = new ProjectDataSet();
		PsField value = default(PsField);
		string text = (_projectNameField = PJUtility.GetLocalizedString("WORKFLOW_DESIGNER_PROPERTY_PROJ_NAME"));
		value.ID = projectDataSet.Project.PROJ_NAMEColumn.ColumnName;
		value.Type = PSDataType.STRING;
		_psFields.Add(text, value);
		_psIdToName.Add(value.ID, text);
		value = default(PsField);
		text = PJUtility.GetLocalizedString("OPTIMIZER_SHARED_DESCRIPTION_LABEL");
		value.ID = projectDataSet.Project.WPROJ_DESCRIPTIONColumn.ColumnName;
		value.Type = PSDataType.STRING;
		value.IsMultiline = true;
		_psFields.Add(text, value);
		_psIdToName.Add(value.ID, text);
		value = default(PsField);
		text = PJUtility.GetLocalizedString("WORKFLOW_DESIGNER_PROPERTY_PROJ_INFO_START_DATE");
		value.ID = projectDataSet.Project.PROJ_INFO_START_DATEColumn.ColumnName;
		value.Type = PSDataType.DATE;
		_psFields.Add(text, value);
		_psIdToName.Add(value.ID, text);
		value = default(PsField);
		text = PJUtility.GetLocalizedString("WORKFLOW_DESIGNER_PROPERTY_PROJECT_OWNER_ID");
		value.ID = projectDataSet.Project.ProjectOwnerIDColumn.ColumnName;
		value.Type = PSDataType.GUID;
		_psFields.Add(text, value);
		_psIdToName.Add(value.ID, text);
		CustomFieldDataSet customFieldDataSet = base.PjContext.PSI.CustomFieldsWebService.ReadCustomFields("", autoCheckOut: false);
		foreach (CustomFieldDataSet.CustomFieldsRow row in customFieldDataSet.CustomFields.Rows)
		{
			if (!row.IsMD_PROP_FORMULANull())
			{
				continue;
			}
			Guid g = new Guid(EntityCollection.Entities.ProjectEntity.UniqueId);
			if (!row.MD_ENT_TYPE_UID.Equals(g))
			{
				continue;
			}
			value = default(PsField);
			if (!row.IsMD_LOOKUP_TABLE_UIDNull() && row.MD_LOOKUP_TABLE_UID != Guid.Empty)
			{
				value.IsLookupTable = true;
				if (!row.IsMD_PROP_MAX_VALUESNull() && row.MD_PROP_MAX_VALUES > 1)
				{
					value.AllowMultipleValuesInLookupTable = true;
				}
			}
			text = row.MD_PROP_NAME;
			value.ID = row.MD_PROP_UID.ToString(string.Empty, CultureInfo.InvariantCulture);
			value.Type = (PSDataType)row.MD_PROP_TYPE_ENUM;
			value.IsMultiline = !row.IsMD_PROP_IS_MULTILINE_TEXTNull() && row.MD_PROP_IS_MULTILINE_TEXT;
			_psFields.Add(text, value);
			_psIdToName.Add(value.ID, text);
		}
	}

	private void BuildMappingTable()
	{
		for (int i = 0; i < _spFields.Count; i++)
		{
			SPField val = _spFields[i];
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
			TableCell tableCell2 = new TableCell();
			TableCell tableCell3 = new TableCell();
			tableCell.Text = val.Title;
			tableCell2.Text = val.TypeDisplayName;
			tableCell2.Wrap = false;
			DropDownList dropDownList = new DropDownList();
			dropDownList.Items.Add(string.Empty);
			AddFilteredPSNames(dropDownList, val);
			tableCell3.Controls.Add(dropDownList);
			dropDownList.Width = Unit.Percentage(100.0);
			dropDownList.Style["min-width"] = "150px";
			tableRow.Cells.Add(tableCell);
			tableRow.Cells.Add(tableCell2);
			tableRow.Cells.Add(tableCell3);
			_mapTable.Rows.Add(tableRow);
			string previousMappedPSName = GetPreviousMappedPSName(val.InternalName);
			if (!string.IsNullOrEmpty(previousMappedPSName))
			{
				dropDownList.SelectedValue = previousMappedPSName;
			}
			else if (val.Title.Equals("Title"))
			{
				dropDownList.SelectedValue = _projectNameField;
			}
		}
	}

	private void AddFilteredPSNames(DropDownList fields, SPField field)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected I4, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		List<PSDataType> list = new List<PSDataType>();
		bool flag = false;
		bool flag2 = false;
		SPFieldType type = field.Type;
		switch (type - 1)
		{
		default:
			return;
		case 0:
		case 8:
			list.Add(PSDataType.NUMBER);
			break;
		case 1:
		case 5:
		case 10:
		case 13:
		case 16:
		case 24:
			list.Add(PSDataType.STRING);
			break;
		case 14:
			list.Add(PSDataType.STRING);
			flag2 = true;
			break;
		case 6:
		{
			list.Add(PSDataType.STRING);
			SPFieldLookup val = (SPFieldLookup)field;
			flag2 = val.AllowMultipleValues;
			try
			{
				if (string.IsNullOrEmpty(val.LookupList) || string.IsNullOrEmpty(val.LookupField))
				{
					break;
				}
				if (SPContext.Current.Web.ID == val.LookupWebId)
				{
					SPWeb web = SPContext.Current.Web;
					AddToOkayTypes(web, list, val);
					break;
				}
				SPWeb val2 = SPContext.Current.Site.AllWebs[val.LookupWebId];
				try
				{
					AddToOkayTypes(val2, list, val);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(6927633u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex);
				throw;
			}
			break;
		}
		case 19:
			list.Add(PSDataType.STRING);
			list.Add(PSDataType.GUID);
			break;
		case 2:
			list.Add(PSDataType.STRING);
			flag = true;
			break;
		case 3:
			list.Add(PSDataType.DATE);
			break;
		case 7:
			list.Add(PSDataType.YESNO);
			break;
		case 9:
			list.Add(PSDataType.COST);
			break;
		case 4:
		case 11:
		case 12:
		case 15:
		case 17:
		case 18:
		case 20:
		case 21:
		case 22:
		case 23:
			return;
		}
		foreach (string key in _psFields.Keys)
		{
			PsField psField = _psFields[key];
			if (list.Contains(psField.Type) && (!flag || flag == psField.IsMultiline) && (!flag2 || (psField.IsLookupTable && psField.AllowMultipleValuesInLookupTable) || (!psField.IsLookupTable && psField.Type == PSDataType.STRING)))
			{
				fields.Items.Add(key);
			}
		}
	}

	private static void AddToOkayTypes(SPWeb targetSite, List<PSDataType> okTypes, SPFieldLookup fl)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		if (targetSite == null)
		{
			throw new ArgumentNullException("targetSite");
		}
		if (okTypes == null)
		{
			throw new ArgumentNullException("okTypes");
		}
		if (fl == null)
		{
			throw new ArgumentNullException("fl");
		}
		SPList val = targetSite.Lists[new Guid(fl.LookupList)];
		SPField fieldByInternalName = val.Fields.GetFieldByInternalName(fl.LookupField);
		if ((int)fieldByInternalName.Type == 1 || (int)fieldByInternalName.Type == 9)
		{
			okTypes.Add(PSDataType.NUMBER);
		}
		else if ((int)fieldByInternalName.Type == 4)
		{
			okTypes.Add(PSDataType.DATE);
		}
	}

	private string GetPreviousMappedPSName(string spInternalName)
	{
		if (!_mappings.ContainsKey(spInternalName))
		{
			return string.Empty;
		}
		string key = _mappings[spInternalName];
		if (_psIdToName.ContainsKey(key))
		{
			return _psIdToName[key];
		}
		return string.Empty;
	}

	private void LoadMappings()
	{
		_mappings = new Dictionary<string, string>();
		if (!_list.RootFolder.Properties.ContainsKey("ProjectFieldMappings"))
		{
			return;
		}
		string s = (string)_list.RootFolder.Properties["ProjectFieldMappings"];
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(new StringReader(s)))
		{
			xmlDocument.Load(reader);
		}
		if (xmlDocument.FirstChild == null)
		{
			return;
		}
		XmlNode firstChild = xmlDocument.FirstChild;
		if (!firstChild.HasChildNodes)
		{
			return;
		}
		for (int i = 0; i < firstChild.ChildNodes.Count; i++)
		{
			if (firstChild.ChildNodes[i].Attributes.Count >= 2)
			{
				_mappings.Add(firstChild.ChildNodes[i].Attributes[0].InnerText, firstChild.ChildNodes[i].Attributes[1].InnerText);
			}
		}
	}

	public string GetInvalidMappings()
	{
		StringBuilder stringBuilder = new StringBuilder();
		List<string> list = new List<string>();
		for (int i = 1; i < _mapTable.Rows.Count; i++)
		{
			TableRow tableRow = _mapTable.Rows[i];
			string value = ((DropDownList)tableRow.Cells[2].Controls[0]).SelectedItem.Value;
			if (!string.IsNullOrEmpty(value) && list.Contains(value))
			{
				stringBuilder.AppendFormat("{0} - {1}, {2} - {3}, ", _mapTable.Rows[list.IndexOf(value) + 1].Cells[0].Text, value, tableRow.Cells[0].Text, value);
			}
			list.Add(value);
		}
		return stringBuilder.ToString();
	}

	public string GetSPFieldMappedToPSField(string psFieldId)
	{
		for (int i = 1; i < _mapTable.Rows.Count; i++)
		{
			TableRow tableRow = _mapTable.Rows[i];
			string value = ((DropDownList)tableRow.Cells[2].Controls[0]).SelectedItem.Value;
			if (!string.IsNullOrEmpty(value))
			{
				string iD = _psFields[value].ID;
				if (iD.Equals(psFieldId))
				{
					return _spFields[i - 1].InternalName;
				}
			}
		}
		return string.Empty;
	}

	public void SaveMappings()
	{
		using (StringWriter stringWriter = new StringWriter())
		{
			using XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			xmlTextWriter.WriteStartElement("Mapping");
			for (int i = 1; i < _mapTable.Rows.Count; i++)
			{
				TableRow tableRow = _mapTable.Rows[i];
				string value = ((DropDownList)tableRow.Cells[2].Controls[0]).SelectedItem.Value;
				if (!string.IsNullOrEmpty(value))
				{
					string internalName = _spFields[i - 1].InternalName;
					string iD = _psFields[value].ID;
					xmlTextWriter.WriteStartElement("Field");
					xmlTextWriter.WriteAttributeString("SP", internalName);
					xmlTextWriter.WriteAttributeString("PS", iD);
					xmlTextWriter.WriteEndElement();
				}
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Flush();
			xmlTextWriter.Close();
			stringWriter.Flush();
			if (_list.RootFolder.Properties.ContainsKey("ProjectFieldMappings"))
			{
				_list.RootFolder.Properties["ProjectFieldMappings"] = stringWriter.ToString();
			}
			else
			{
				_list.RootFolder.Properties.Add("ProjectFieldMappings", stringWriter.ToString());
			}
		}
		_list.RootFolder.Update();
	}
}
