using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.ClientOM;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Server.Infrastructure;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class CustomFieldUtil : PJUserControl
{
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class HtmlCFRow : HtmlTableRow
	{
		private HtmlControl _cfControl;

		private Security.FieldAccessID _accessPerms;

		private HtmlInputCheckBox _beCB;

		private List<HtmlGenericControl> _linkedControls = new List<HtmlGenericControl>();

		public HtmlControl CFControl
		{
			get
			{
				return _cfControl;
			}
			set
			{
				_cfControl = value;
			}
		}

		public bool ExplicitlyDisableCFControl { get; set; }

		public Security.FieldAccessID AccessPerms
		{
			get
			{
				return _accessPerms;
			}
			set
			{
				_accessPerms = value;
			}
		}

		public HtmlInputCheckBox BulkEditCB
		{
			get
			{
				return _beCB;
			}
			set
			{
				_beCB = value;
			}
		}

		public void AddLinkedControl(HtmlGenericControl control)
		{
			_linkedControls.Add(control);
		}

		private void WriteEnableJavaScriptForElement(StringBuilder str, HtmlControl ctrl, bool enableControl)
		{
			str.AppendFormat("\r\n               if ($get('{0}').readOnly)\r\n               {{\r\n                   $get('{0}').readOnly = {1};\r\n               }}\r\n               if ($get('{0}').disabled)\r\n               {{\r\n                   $get('{0}').disabled = {1};\r\n               }}\r\n               ", ctrl.ClientID, enableControl ? "false" : "!bEnable");
		}

		public virtual string WriteEnableJavaScript(bool enableControl)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (AccessPerms == Security.FieldAccessID.ReadWriteAccess && !ExplicitlyDisableCFControl)
			{
				WriteEnableJavaScriptForElement(stringBuilder, CFControl, enableControl);
				if (BulkEditCB != null)
				{
					WriteEnableJavaScriptForElement(stringBuilder, BulkEditCB, enableControl);
				}
				foreach (HtmlGenericControl linkedControl in _linkedControls)
				{
					WriteEnableJavaScriptForElement(stringBuilder, linkedControl, enableControl);
				}
			}
			return stringBuilder.ToString();
		}
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class CFInfo
	{
		protected List<HtmlCFRow> _cfs;

		protected List<HtmlCFRow> _builtInCfs;

		protected SecurityObjectFacDataSet _perms;

		protected Dictionary<Guid, Security.FieldAccessID> _ePerms;

		protected List<Guid> _objectUids;

		protected Security.FieldAccessID _defPerms = Security.FieldAccessID.ReadWriteAccess;

		public IEnumerable<HtmlCFRow> CustomFields => _cfs;

		public IEnumerable<HtmlCFRow> BuiltInCustomFields => _builtInCfs;

		public int CustomFieldCount => _cfs.Count;

		public int BuiltInCustomFieldCount => _builtInCfs.Count;

		public SecurityObjectFacDataSet Perms => _perms;

		public IEnumerable<Guid> ObjectUids => _objectUids;

		public Security.FieldAccessID DefaultPerms
		{
			get
			{
				return _defPerms;
			}
			set
			{
				_defPerms = value;
			}
		}

		public Dictionary<Guid, Security.FieldAccessID> ListedPermissions
		{
			get
			{
				if (_ePerms == null)
				{
					_ePerms = new Dictionary<Guid, Security.FieldAccessID>();
				}
				return _ePerms;
			}
			set
			{
				_ePerms = value;
			}
		}

		public CFInfo()
		{
			_cfs = new List<HtmlCFRow>();
			_builtInCfs = new List<HtmlCFRow>();
		}

		public CFInfo(SecurityObjectFacDataSet perms, Guid? objUid)
			: this()
		{
			_perms = perms;
			_objectUids = ((!objUid.HasValue) ? null : new List<Guid>(new Guid[1] { objUid.Value }));
		}

		public CFInfo(SecurityObjectFacDataSet perms, string[] strGuids)
			: this()
		{
			_perms = perms;
			_objectUids = new List<Guid>();
			foreach (string g in strGuids)
			{
				_objectUids.Add(new Guid(g));
			}
		}

		public CFInfo(List<HtmlCFRow> cfs, List<HtmlCFRow> bcfs)
			: this()
		{
			_cfs.AddRange(cfs);
			_builtInCfs.AddRange(bcfs);
		}

		public void AddCFs(HtmlCFRow cf)
		{
			if (cf != null)
			{
				_cfs.Add(cf);
			}
		}

		public void AddCFs(List<HtmlCFRow> cfs)
		{
			if (cfs != null)
			{
				_cfs.AddRange(cfs);
			}
		}

		public void AddBuiltInCFs(HtmlCFRow cf)
		{
			if (cf != null)
			{
				_builtInCfs.Add(cf);
			}
		}

		public string GetGuidQueryString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < _objectUids.Count; i++)
			{
				stringBuilder.Append(string.Concat((i == 0) ? "" : " OR ", "OBJECT_UID='", _objectUids[i], "'"));
			}
			return stringBuilder.ToString();
		}

		public static Security.FieldAccessID GetMinimalPermissions(Security.FieldAccessID p1, Security.FieldAccessID p2)
		{
			Security.FieldAccessID result = p1;
			switch (p1)
			{
			case Security.FieldAccessID.ReadAccess:
				if (p2 == Security.FieldAccessID.DenyAccess)
				{
					result = p2;
				}
				break;
			case Security.FieldAccessID.ReadWriteAccess:
				result = p2;
				break;
			}
			return result;
		}

		public Security.FieldAccessID GetMinimalPermissions(DataRow[] Rows)
		{
			Security.FieldAccessID fieldAccessID = DefaultPerms;
			if (Rows != null)
			{
				foreach (DataRow dataRow in Rows)
				{
					if (dataRow == null)
					{
						throw new ArgumentException();
					}
					Security.FieldAccessID p = (Security.FieldAccessID)Enum.ToObject(typeof(Security.FieldAccessID), (int)dataRow["WFAC_FIELD_ACCESS"]);
					fieldAccessID = GetMinimalPermissions(fieldAccessID, p);
				}
			}
			return fieldAccessID;
		}

		public Security.FieldAccessID GetFieldPerms(Guid mdPropUid)
		{
			Security.FieldAccessID? fieldAccessID = null;
			if (_ePerms != null && _ePerms.ContainsKey(mdPropUid))
			{
				fieldAccessID = _ePerms[mdPropUid];
			}
			if (_perms != null && _perms.EnterpriseCustomFieldAccess != null)
			{
				fieldAccessID = GetMinimalPermissions(GetMinimalPermissions(_perms.EnterpriseCustomFieldAccess.Select(string.Concat("MD_PROP_UID='", mdPropUid, (ObjectUids != null) ? ("' AND (" + GetGuidQueryString() + ")") : "'"))), fieldAccessID.HasValue ? fieldAccessID.Value : Security.FieldAccessID.ReadWriteAccess);
			}
			if (fieldAccessID.HasValue)
			{
				return fieldAccessID.Value;
			}
			return DefaultPerms;
		}

		public void SetAllPerms(Security.FieldAccessID access)
		{
			_perms.AcceptChanges();
			_perms.EnterpriseCustomFieldAccess.WFAC_FIELD_ACCESSColumn.ReadOnly = false;
			foreach (DataRow row in _perms.EnterpriseCustomFieldAccess.Rows)
			{
				row["WFAC_FIELD_ACCESS"] = (int)access;
			}
		}
	}

	private const int CF_ROW_WIDTH = 380;

	private const int CF_ROW_HEIGHT = 175;

	public static string CF_PARENT_TABLE_PREFIX => "idTableCF_";

	public static string DEPARTMENT_UID_NAME => "DepartmentUid";

	public static CustomField.Type GetCFType(LookupTableDataSet.LookupTablesRow lt)
	{
		return CustomFieldUtility.GetCFType(lt);
	}

	public int FindEntityFromUID(Guid uid)
	{
		if (uid == new Guid(EntityCollection.Entities.TaskEntity.UniqueId))
		{
			return 0;
		}
		if (uid == new Guid(EntityCollection.Entities.ResourceEntity.UniqueId))
		{
			return 1;
		}
		return 2;
	}

	public static LookupTables.MaskSequence GetSequenceFromCFType(CustomField.Type type)
	{
		return CustomFieldUtility.GetSequenceFromCFType(type);
	}

	public static string GetLookupTableRowValue(LookupTableDataSet.LookupTableTreesRow lttr, LookupTables.MaskSequence seq, string currency, PJContext pjContext)
	{
		return GetLookupTableRowValue(lttr, seq, currency, DateFormatType.ShortDateTime, pjContext);
	}

	public static string GetLookupTableRowValue(LookupTableDataSet.LookupTableTreesRow lttr, LookupTables.MaskSequence seq, string currency, DateFormatType dateFormat, PJContext pjContext)
	{
		return CustomFieldUtility.GetLookupTableRowValue(lttr, seq, currency, dateFormat, new TextConverter(pjContext));
	}

	internal static CFInfo BuildResourceBuiltInBERows(CFInfo inf, PJBasePage page, HtmlGenericControl idFieldDiv, CustomFieldDataSet.CustomFieldsRow[] cfRows, ResourceDataSet.ResourceCustomFieldsRow[][] cfsValues, CustomFieldType.BuiltInType[] types, string currency, bool loadLUDefaults, LookupTableDataSet ltDS, char? serverListSeparator, PJContext pjContext)
	{
		if (idFieldDiv == null || idFieldDiv.Controls == null)
		{
			throw new ArgumentException("Invalid idFieldDiv");
		}
		if (cfsValues.Length != types.Length)
		{
			throw new ArgumentException("Length of CF fields and types do not match");
		}
		CFInfo cFInfo = ((inf == null) ? new CFInfo() : inf);
		HtmlTable htmlTable = new HtmlTable();
		htmlTable.CellPadding = 1;
		htmlTable.CellSpacing = 1;
		htmlTable.ID = idFieldDiv.ID + "tbl";
		htmlTable.Attributes.Add("role", "presentation");
		idFieldDiv.Controls.Add(htmlTable);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < cfsValues.Length; i++)
		{
			cFInfo.AddBuiltInCFs(BuildResourceBuiltInCFRowInternal(cfRows[i], cFInfo, page, htmlTable, cfsValues[i], isBulkEdit: true, types[i], currency, loadLUDefaults, ltDS, serverListSeparator, pjContext));
			stringBuilder.Append(((i != 0) ? "," : "") + types[i]);
		}
		string id = stringBuilder.ToString();
		AddApplyChangeHeaderRow(idFieldDiv, id, cfsValues.Length, pjContext);
		return cFInfo;
	}

	internal static CFInfo BuildProjectBuiltInCFRow(CFInfo inf, PJBasePage page, HtmlGenericControl idFieldDiv, DataRow[] cfValues, CustomFieldType.BuiltInType thisBuiltInType, string currency, bool loadLUDefaults, bool forceSingleValue, LookupTableDataSet ltDS, char? serverListSeparator, PJContext pjContext)
	{
		CFInfo cFInfo = ((inf == null) ? new CFInfo() : inf);
		cFInfo.AddBuiltInCFs(BuildBuiltInCFRow(cFInfo, page, idFieldDiv, cfValues, isBulkEdit: false, thisBuiltInType, thisBuiltInType.ToString(), currency, loadLUDefaults, forceSingleValue, ltDS, serverListSeparator, pjContext));
		return cFInfo;
	}

	internal static CFInfo BuildResourceBuiltInCFRow(CustomFieldDataSet.CustomFieldsRow cfRow, CFInfo inf, PJBasePage page, HtmlControl idFieldDiv, DataRow[] cfValues, bool isBulkEdit, CustomFieldType.BuiltInType thisBuiltInType, string currency, bool loadLUDefaults, LookupTableDataSet ltDS, char? serverListSeparator, PJContext pjContext)
	{
		return BuildResourceBuiltInCFRow(cfRow, inf, page, idFieldDiv, cfValues, isBulkEdit, thisBuiltInType, thisBuiltInType.ToString(), currency, loadLUDefaults, ltDS, serverListSeparator, pjContext);
	}

	private static HtmlCFRow BuildResourceBuiltInCFRowInternal(CustomFieldDataSet.CustomFieldsRow cfRow, CFInfo inf, PJBasePage page, HtmlControl idFieldDiv, DataRow[] cfValues, bool isBulkEdit, CustomFieldType.BuiltInType thisBuiltInType, string currency, bool loadLUDefaults, LookupTableDataSet ltDS, char? serverListSeparator, PJContext pjContext)
	{
		return BuildBuiltInCFRow(cfRow, inf, page, idFieldDiv, cfValues, isBulkEdit, thisBuiltInType, thisBuiltInType.ToString(), currency, loadLUDefaults, forceSingleValue: false, ltDS, serverListSeparator, pjContext);
	}

	internal static CFInfo BuildResourceBuiltInCFRow(CustomFieldDataSet.CustomFieldsRow cfRow, CFInfo inf, PJBasePage page, HtmlControl idFieldDiv, DataRow[] cfValues, bool isBulkEdit, CustomFieldType.BuiltInType thisBuiltInType, string fieldId, string currency, bool loadLUDefaults, LookupTableDataSet ltDS, char? serverListSeparator, PJContext pjContext)
	{
		CFInfo cFInfo = ((inf == null) ? new CFInfo() : inf);
		cFInfo.AddBuiltInCFs(BuildBuiltInCFRow(cfRow, cFInfo, page, idFieldDiv, cfValues, isBulkEdit, thisBuiltInType, fieldId, currency, loadLUDefaults, forceSingleValue: false, ltDS, serverListSeparator, pjContext));
		return cFInfo;
	}

	private static HtmlCFRow BuildBuiltInCFRow(CFInfo inf, PJBasePage page, HtmlControl idFieldDiv, DataRow[] cfValues, bool isBulkEdit, CustomFieldType.BuiltInType thisBuiltInType, string thisFieldId, string currency, bool loadLUDefaults, bool forceSingleValue, LookupTableDataSet ltDS, char? serverListSeparator, PJContext pjContext)
	{
		Guid[] array = null;
		array = thisBuiltInType switch
		{
			CustomFieldType.BuiltInType.CostType => new Guid[1] { CustomField.COST_TYPE_MD_PROP_UID }, 
			CustomFieldType.BuiltInType.ResourceDepartments => new Guid[1] { CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID }, 
			CustomFieldType.BuiltInType.ProjectDepartments => new Guid[1] { CustomField.PROJECT_DEPARTMENT_MD_PROP_UID }, 
			CustomFieldType.BuiltInType.TeamMembership => new Guid[1] { CustomField.TEAM_MD_PROP_UID }, 
			CustomFieldType.BuiltInType.State => new Guid[1] { CustomField.PROJECT_STATE_MD_PROP_UID }, 
			_ => new Guid[1] { CustomField.RBS_MD_PROP_UID }, 
		};
		CustomFieldDataSet customFieldDataSet = CFHelpers.GetInstance(pjContext).ReadCustomFieldsByMdPropUids(array);
		CustomFieldDataSet.CustomFieldsRow cf = (CustomFieldDataSet.CustomFieldsRow)customFieldDataSet.CustomFields.Rows[0];
		return BuildBuiltInCFRow(cf, inf, page, idFieldDiv, cfValues, isBulkEdit, thisBuiltInType, thisFieldId, currency, loadLUDefaults, forceSingleValue: false, ltDS, serverListSeparator, pjContext);
	}

	private static HtmlCFRow BuildBuiltInCFRow(CustomFieldDataSet.CustomFieldsRow cf, CFInfo inf, PJBasePage page, HtmlControl idFieldDiv, DataRow[] cfValues, bool isBulkEdit, CustomFieldType.BuiltInType thisBuiltInType, string thisFieldId, string currency, bool loadLUDefaults, bool forceSingleValue, LookupTableDataSet ltDS, char? serverListSeparator, PJContext pjContext)
	{
		Security.FieldAccessID fieldPerms = inf.GetFieldPerms(cf.MD_PROP_UID);
		bool readOnlyState = GetReadOnlyState(thisBuiltInType, pjContext);
		if (fieldPerms == Security.FieldAccessID.DenyAccess)
		{
			return null;
		}
		if (readOnlyState && fieldPerms == Security.FieldAccessID.ReadWriteAccess)
		{
			inf.ListedPermissions.Add(cf.MD_PROP_UID, Security.FieldAccessID.ReadAccess);
		}
		fieldPerms = inf.GetFieldPerms(cf.MD_PROP_UID);
		readOnlyState = fieldPerms == Security.FieldAccessID.ReadAccess;
		if (cf.IsMD_LOOKUP_TABLE_UIDNull())
		{
			cf.MD_LOOKUP_TABLE_UID = Guid.Empty;
		}
		ArrayList arrayList = new ArrayList();
		ArrayList divBtnPairs = new ArrayList();
		HtmlTableRow htmlTableRow = BuildNameRow(cf);
		Hashtable htValues = CreateCfValueHashTable(cfValues);
		HtmlCFRow htmlCFRow = BuildCFInputRow(null, cf, thisFieldId, htValues, arrayList, divBtnPairs, useSecondaryUid: false, readOnlyState, isBulkEdit, currency, loadLUDefaults, forceSingleValue, ltDS, serverListSeparator, (Page)(object)page, pjContext, isDesignMode: false);
		htmlCFRow.AccessPerms = fieldPerms;
		if (isBulkEdit)
		{
			AddApplyChangeCB(htmlTableRow, htmlCFRow, thisFieldId, arrayList, readOnlyState || IsLookupTableNull(cf));
			idFieldDiv.Controls.Add(htmlTableRow);
			idFieldDiv.Controls.Add(htmlCFRow);
		}
		else
		{
			HtmlTable htmlTable = new HtmlTable();
			htmlTable.CellPadding = 1;
			htmlTable.CellSpacing = 1;
			htmlTable.Attributes.Add("role", "presentation");
			htmlTable.Rows.Add(htmlTableRow);
			htmlTable.Rows.Add(htmlCFRow);
			idFieldDiv.Controls.Add(htmlTable);
		}
		AddCFClientIDReferences(page, idFieldDiv, arrayList);
		WriteToggleDiv((Page)(object)page);
		AddLTBtnEvents(divBtnPairs, string.Empty);
		return htmlCFRow;
	}

	private static bool GetReadOnlyState(CustomFieldType.BuiltInType thisBuiltInType, PJContext pjContext)
	{
		if (thisBuiltInType != CustomFieldType.BuiltInType.State)
		{
			return false;
		}
		WebAdminDataSet.WebAdminDataTable webAdminDataTable = CFHelpers.GetInstance(pjContext).AdminReadServerConfigSettings();
		return webAdminDataTable[0].WADMIN_USE_PROJECT_STATE;
	}

	internal static HtmlInputCheckBox AddApplyChangeCB(HtmlTableRow tr1, HtmlTableRow tr2, string id, ArrayList clientIdAl, bool disabled, bool notCF = false)
	{
		HtmlInputCheckBox htmlInputCheckBox = new HtmlInputCheckBox();
		if (notCF)
		{
			htmlInputCheckBox.ID = id;
		}
		else
		{
			htmlInputCheckBox.ID = "idCF_" + id + "BulkEditCB";
		}
		htmlInputCheckBox.Value = "1";
		htmlInputCheckBox.Disabled = disabled;
		htmlInputCheckBox.ClientIDMode = ClientIDMode.Static;
		htmlInputCheckBox.Attributes.Add("aria-label", PJUtility.GetLocalizedString("ADMIN_USERS_BULKEDIT_APPLY_COLUMN_TITLE"));
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		htmlTableCell.Controls.Add(htmlInputCheckBox);
		htmlTableCell.RowSpan = 1;
		htmlTableCell.Align = "Center";
		htmlTableCell.VAlign = "Bottom";
		tr2.Cells.Insert(0, htmlTableCell);
		clientIdAl.Add(htmlInputCheckBox);
		tr1.Cells.Insert(0, GetApplySpacerCell());
		return htmlInputCheckBox;
	}

	private static HtmlTableCell GetApplySpacerCell()
	{
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		HtmlImage htmlImage = new HtmlImage();
		htmlImage.Src = PJUtility.PWAImagePath("blank.gif");
		htmlImage.Attributes.Add("alt", string.Empty);
		htmlImage.Width = 140;
		htmlImage.Height = 1;
		htmlTableCell.Controls.Add(htmlImage);
		return htmlTableCell;
	}

	internal static void AddApplyChangeHeaderRow(HtmlGenericControl div, string id, int _numCFs, PJContext pjContext)
	{
		HtmlTableRow htmlTableRow = new HtmlTableRow();
		htmlTableRow.Cells.Add(GetApplySpacerCell());
		HtmlTableRow htmlTableRow2 = new HtmlTableRow();
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		HtmlTableCell htmlTableCell2 = new HtmlTableCell();
		Label label = new Label();
		htmlTableCell2.RowSpan = 1 + _numCFs * 2;
		htmlTableCell2.Style.Add("padding-" + pjContext.LanguageDirection.right, "4px");
		label.Text = HttpUtility.HtmlEncode(PJUtility.GetLocalizedString("ADMIN_USERS_BULKEDIT_APPLY_COLUMN_TITLE"));
		label.Attributes.Add("nowrap", "");
		htmlTableCell.Controls.Add(label);
		htmlTableCell.Align = "center";
		htmlTableRow2.Cells.Add(htmlTableCell);
		htmlTableRow2.Cells.Add(htmlTableCell2);
		htmlTableRow2.Cells.Add(new HtmlTableCell());
		HtmlTable htmlTable = new HtmlTable();
		htmlTable.CellPadding = 1;
		htmlTable.CellSpacing = 1;
		htmlTable.Attributes.Add("role", "presentation");
		htmlTable.Rows.Insert(0, htmlTableRow);
		htmlTable.Rows.Insert(1, htmlTableRow2);
		div.Controls.AddAt(0, htmlTable);
	}

	internal static CFInfo BuildResourceCustomFieldsTable(CustomFieldDataSet.CustomFieldsRow[] cfRows, CFInfo inf, PJBasePage page, HtmlGenericControl idCustomFieldsFieldsDiv, DataRow[] customFieldVals, bool isBulkEdit, string currency, bool loadLUDefaults, LookupTableDataSet ltDS, char? serverListSeparator, PJContext pjContext)
	{
		if (inf == null)
		{
			inf = new CFInfo();
		}
		inf.AddCFs(BuildCustomFieldsSection(cfRows, inf, page, idCustomFieldsFieldsDiv, customFieldVals, 0, isBulkEdit, useSecondaryUid: false, currency, loadLUDefaults, ltDS, serverListSeparator, pjContext));
		return inf;
	}

	internal static CFInfo BuildResPlanAssnCustomFieldsTable(CustomFieldDataSet.CustomFieldsRow[] resourceCustomFields, CustomFieldDataSet.CustomFieldsRow[] taskCustomFields, CFInfo inf, PJBasePage page, HtmlGenericControl idCustomFieldsFieldsDiv, DataRow[] customFieldVals, string currency, bool loadLUDefaults, LookupTableDataSet ltDS, char? serverListSeparator, PJContext pjContext)
	{
		if (inf == null)
		{
			inf = new CFInfo();
		}
		inf.AddCFs(BuildCustomFieldsSection(resourceCustomFields, inf, page, idCustomFieldsFieldsDiv, customFieldVals, 0, isBulkEdit: false, useSecondaryUid: true, currency, loadLUDefaults, ltDS, serverListSeparator, pjContext));
		inf.AddCFs(BuildCustomFieldsSection(taskCustomFields, inf, page, idCustomFieldsFieldsDiv, customFieldVals, inf.CustomFieldCount, isBulkEdit: false, useSecondaryUid: true, currency, loadLUDefaults, ltDS, serverListSeparator, pjContext));
		return inf;
	}

	private static List<HtmlCFRow> BuildCustomFieldsSection(CustomFieldDataSet.CustomFieldsRow[] cfRows, CFInfo inf, PJBasePage page, HtmlGenericControl idCustomFieldsFieldsDiv, DataRow[] customFieldVals, int startId, bool isBulkEdit, bool useSecondaryUid, string currency, bool loadLUDefaults, LookupTableDataSet ltDS, char? serverListSepartor, PJContext pjContext)
	{
		List<HtmlCFRow> list = new List<HtmlCFRow>();
		ArrayList arrayList = new ArrayList();
		ArrayList divBtnPairs = new ArrayList();
		string text = string.Empty;
		foreach (CustomFieldDataSet.CustomFieldsRow customFieldsRow in cfRows)
		{
			if (CustomField.IsBuiltInCustomField(customFieldsRow.MD_PROP_UID) || !customFieldsRow.IsMD_PROP_FORMULANull())
			{
				continue;
			}
			Security.FieldAccessID fieldPerms = inf.GetFieldPerms(customFieldsRow.MD_PROP_UID);
			if (fieldPerms != Security.FieldAccessID.DenyAccess && fieldPerms != Security.FieldAccessID.NoAccess)
			{
				int num = list.Count + startId;
				HtmlTableRow htmlTableRow = BuildNameRow(customFieldsRow);
				HtmlCFRow htmlCFRow = BuildCFInputRow(null, customFieldsRow, num.ToString(CultureInfo.InvariantCulture), CreateCfValueHashTable(customFieldVals), arrayList, divBtnPairs, useSecondaryUid, fieldPerms == Security.FieldAccessID.ReadAccess, isBulkEdit, currency, loadLUDefaults, forceSingleValue: false, ltDS, serverListSepartor, (Page)(object)page, pjContext, isDesignMode: false);
				if (isBulkEdit)
				{
					htmlCFRow.BulkEditCB = AddApplyChangeCB(htmlTableRow, htmlCFRow, list.Count.ToString(CultureInfo.InvariantCulture), arrayList, disabled: true);
				}
				htmlCFRow.AccessPerms = fieldPerms;
				text = text + ((list.Count != 0) ? "," : "") + num.ToString(CultureInfo.InvariantCulture);
				list.Add(htmlCFRow);
				HtmlTable htmlTable = new HtmlTable();
				htmlTable.CellPadding = 1;
				htmlTable.CellSpacing = 1;
				htmlTable.Attributes.Add("role", "presentation");
				htmlTable.ID = CF_PARENT_TABLE_PREFIX + num.ToString(CultureInfo.InvariantCulture);
				if (!customFieldsRow.IsMD_PROP_DEPARTMENT_UIDNull())
				{
					htmlTable.Attributes.Add(DEPARTMENT_UID_NAME, customFieldsRow.MD_PROP_DEPARTMENT_UID.ToString("D", CultureInfo.InvariantCulture));
				}
				htmlTable.Rows.Add(htmlTableRow);
				htmlTable.Rows.Add(htmlCFRow);
				idCustomFieldsFieldsDiv.Controls.Add(htmlTable);
				page.AddClientIDReference(htmlTable);
			}
		}
		if (isBulkEdit)
		{
			AddApplyChangeHeaderRow(idCustomFieldsFieldsDiv, text, list.Count, pjContext);
		}
		AddCFClientIDReferences(page, idCustomFieldsFieldsDiv, arrayList);
		WriteToggleDiv((Page)(object)page);
		AddLTBtnEvents(divBtnPairs, string.Empty);
		return list;
	}

	internal static Hashtable CreateCfValueHashTable(DataRow[] customFieldVals)
	{
		Hashtable hashtable = new Hashtable();
		if (customFieldVals == null || customFieldVals.Length < 1)
		{
			return hashtable;
		}
		foreach (DataRow dataRow in customFieldVals)
		{
			if (dataRow != null && dataRow.RowState != DataRowState.Deleted)
			{
				string key = dataRow["MD_PROP_UID"].ToString();
				if (!hashtable.ContainsKey(key))
				{
					ArrayList arrayList = new ArrayList();
					arrayList.Add(dataRow);
					hashtable.Add(key, arrayList);
				}
				else
				{
					ArrayList arrayList2 = (ArrayList)hashtable[key];
					arrayList2.Add(dataRow);
					hashtable.Remove(key);
					hashtable.Add(key, arrayList2);
				}
			}
		}
		return hashtable;
	}

	private static HtmlTableRow BuildNameRow(CustomFieldDataSet.CustomFieldsRow cf)
	{
		return BuildNameRowInternal(cf.MD_PROP_NAME.ToString(), !cf.IsMD_PROP_IS_REQUIREDNull() && cf.MD_PROP_IS_REQUIRED);
	}

	internal static HtmlTableRow BuildNameRowInternal(string name, bool isRequired)
	{
		HtmlTableRow htmlTableRow = new HtmlTableRow();
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		htmlTableCell.InnerHtml = HttpUtility.HtmlEncode(name) + ":";
		if (isRequired)
		{
			htmlTableCell.InnerHtml = "<span class=\"ms-formvalidation\">*</span>&nbsp;" + HttpUtility.HtmlEncode(name) + ":";
		}
		htmlTableRow.Cells.Add(htmlTableCell);
		return htmlTableRow;
	}

	internal static HtmlTableRow BuildInputRow(Control ctlParent, string txtVal, string[] rowCtrlIds, string strTitle, string strlUid, ArrayList clientIdAl, ArrayList divBtnPairs, string onclickAttr, Page page, PJContext pjContext)
	{
		HtmlTableRow htmlTableRow = new HtmlTableRow();
		ctlParent?.Controls.Add(htmlTableRow);
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		htmlTableRow.Cells.Add(htmlTableCell);
		HtmlInputText htmlInputText = new HtmlInputText();
		htmlInputText.MaxLength = 255;
		htmlTableCell.Controls.Add(htmlInputText);
		clientIdAl.Add(htmlInputText);
		htmlInputText.ID = rowCtrlIds[1];
		htmlInputText.Name = rowCtrlIds[1];
		htmlInputText.Attributes.Add("GUID", strlUid);
		htmlInputText.Attributes.Add("title", PJUtility.GetLocalizedString(strTitle));
		htmlInputText.ClientIDMode = ClientIDMode.Static;
		htmlInputText.Size = 50;
		htmlInputText.Value = HttpUtility.HtmlEncode(txtVal);
		HtmlButton htmlButton = new HtmlButton();
		htmlButton.ID = rowCtrlIds[2];
		htmlButton.InnerText = PJUtility.GetLocalizedString("ADMIN_ADDMODIFYUSER_BROWSE");
		string value = "return " + onclickAttr + "; return false;";
		htmlButton.Attributes.Add("onclick", value);
		htmlButton.Style.Add("width", "auto");
		htmlTableCell.Controls.Add(htmlButton);
		clientIdAl.Add(htmlButton);
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("DIV");
		htmlGenericControl.ID = htmlButton.ClientID + "DIV";
		htmlGenericControl.Style.Add("display", "none");
		htmlGenericControl.ClientIDMode = ClientIDMode.Static;
		htmlGenericControl.Style.Add("width", 380 + "px");
		htmlGenericControl.Style.Add("height", 175 + "px");
		return htmlTableRow;
	}

	private static bool IsLookupTableNull(CustomFieldDataSet.CustomFieldsRow cf)
	{
		if (!cf.IsMD_LOOKUP_TABLE_UIDNull())
		{
			return cf.MD_LOOKUP_TABLE_UID == Guid.Empty;
		}
		return true;
	}

	internal static string WriteCFEnabler(CFInfo inf, bool enableControl)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (inf != null)
		{
			foreach (HtmlCFRow customField in inf.CustomFields)
			{
				stringBuilder.Append(customField.WriteEnableJavaScript(enableControl));
			}
			foreach (HtmlCFRow builtInCustomField in inf.BuiltInCustomFields)
			{
				stringBuilder.Append(builtInCustomField.WriteEnableJavaScript(enableControl));
			}
		}
		return stringBuilder.ToString();
	}

	internal static string WriteCFEnabler(CFInfo inf)
	{
		return WriteCFEnabler(inf, enableControl: true);
	}

	public static void WriteToggleDiv(Page page)
	{
		TreePickerUtility.RegisterTreePickerCssAndJavaScript(page);
		if (!KillSwitch.FocusResetKillSwitch_IsActivated)
		{
			SPPageContentManager.RegisterClientScriptBlock(page, page.GetType(), "ToggleDivFunction", PJUtility.FormatString("\r\nfunction ToggleDiv(event, divId)\r\n{{\r\n    if(event)\r\n    {{\r\n       selectButton = event.srcElement || event.target;\r\n    }}\r\n    SP.SOD.executeOrDelayUntilEventNotified(\r\n    function() \r\n    {{\r\n        var theDiv = document.getElementById(divId);\r\n        if (!!theDiv)\r\n        {{\r\n            tpfinder[divId].set_visible(!tpfinder[divId].get_visible());\r\n        }}\r\n    }}, (divId + '_Ready'));\r\n}}", PJUtility.PWALibraryPath("projectservertreepicker.js")));
		}
		else
		{
			SPPageContentManager.RegisterClientScriptBlock(page, page.GetType(), "ToggleDivFunction", PJUtility.FormatString("\r\nfunction ToggleDiv(divId)\r\n{{\r\n    SP.SOD.executeOrDelayUntilEventNotified(\r\n    function() \r\n    {{\r\n        var theDiv = document.getElementById(divId);\r\n        if (!!theDiv)\r\n        {{\r\n            tpfinder[divId].set_visible(!tpfinder[divId].get_visible());\r\n        }}\r\n    }}, (divId + '_Ready'));\r\n}}", PJUtility.PWALibraryPath("projectservertreepicker.js")));
		}
	}

	public static void WriteDefaultTreePickerCallback(Page page, Dictionary<string, string> divIdToTextInputIdMap, PJContext pjContext)
	{
		Lazy<char> serverListSeparator = new Lazy<char>(delegate
		{
			char? c = CFHelpers.GetInstance(pjContext).ReadServerListSeparator();
			return c.HasValue ? c.Value : '\0';
		});
		WriteDefaultTreePickerCallback(page, divIdToTextInputIdMap, pjContext, serverListSeparator);
	}

	public static void WriteDefaultTreePickerCallback(Page page, Dictionary<string, string> divIdToTextInputIdMap, PJContext pjContext, Lazy<char> serverListSeparator)
	{
		if (!KillSwitch.FocusResetKillSwitch_IsActivated)
		{
			SPPageContentManager.RegisterClientScriptBlock(page, page.GetType(), "DefaultTreePickerCallback", PJUtility.FormatString("\r\nvar selectButton;\r\nfunction TreePickerCallback(tp, treePickerCancelled, selectedIds, selectedDisplayStrings)\r\n{{\r\n    ULS.AssertJS(ULSCat.msoulscat_PS_ProjectWebAccess, tp != null && ((selectedDisplayStrings == null && selectedIds == null) || selectedDisplayStrings.length == selectedIds.length), \"tp != null && ((selectedDisplayStrings == null && selectedIds == null) || selectedDisplayStrings.length == selectedIds.length)\");\r\n    \r\n    var control = $get(tp.get_ContainerDivId());\r\n    var oTarget = {0};\r\n\r\n    var LTNames = '';\r\n    var LTVals = '';\r\n\r\n    if (!treePickerCancelled)\r\n    {{\r\n        for (var i = 0; i < selectedIds.length; i++)\r\n        {{\r\n            if (i > 0)\r\n            {{\r\n                LTNames += '{1}';\r\n                LTVals += ';';\r\n            }}\r\n            LTNames += selectedDisplayStrings[i];\r\n            LTVals += selectedIds[i];\r\n        }}\r\n\r\n        oTarget.value = LTNames;\r\n        oTarget.setAttribute('LTValue', LTVals);\r\n\r\n        if (oTarget.onchange != null)\r\n        {{\r\n            oTarget.onchange();\r\n        }}\r\n    }}\r\n    if(selectButton)\r\n    {{\r\n        selectButton.focus();\r\n    }}\r\n    // Hide the tree picker (control is the hosting div)\r\n    control.style.display = 'none';\r\n}}", (divIdToTextInputIdMap != null) ? $"$get({new JavaScriptSerializer().Serialize(divIdToTextInputIdMap)}[tp.get_ContainerDivId()])" : "$get(control.parentNode.getAttribute('TargetElement'))", serverListSeparator.Value));
		}
		else
		{
			SPPageContentManager.RegisterClientScriptBlock(page, page.GetType(), "DefaultTreePickerCallback", PJUtility.FormatString("\r\nfunction TreePickerCallback(tp, treePickerCancelled, selectedIds, selectedDisplayStrings)\r\n{{\r\n    ULS.AssertJS(ULSCat.msoulscat_PS_ProjectWebAccess, tp != null && ((selectedDisplayStrings == null && selectedIds == null) || selectedDisplayStrings.length == selectedIds.length), \"tp != null && ((selectedDisplayStrings == null && selectedIds == null) || selectedDisplayStrings.length == selectedIds.length)\");\r\n    \r\n    var control = $get(tp.get_ContainerDivId());\r\n    var oTarget = {0};\r\n\r\n    var LTNames = '';\r\n    var LTVals = '';\r\n\r\n    if (!treePickerCancelled)\r\n    {{\r\n        for (var i = 0; i < selectedIds.length; i++)\r\n        {{\r\n            if (i > 0)\r\n            {{\r\n                LTNames += '{1}';\r\n                LTVals += ';';\r\n            }}\r\n            LTNames += selectedDisplayStrings[i];\r\n            LTVals += selectedIds[i];\r\n        }}\r\n\r\n        oTarget.value = LTNames;\r\n        oTarget.setAttribute('LTValue', LTVals);\r\n\r\n        if (oTarget.onchange != null)\r\n        {{\r\n            oTarget.onchange();\r\n        }}\r\n    }}\r\n\r\n    // Hide the tree picker (control is the hosting div)\r\n    control.style.display = 'none';\r\n}}", (divIdToTextInputIdMap != null) ? $"$get({new JavaScriptSerializer().Serialize(divIdToTextInputIdMap)}[tp.get_ContainerDivId()])" : "$get(control.parentNode.getAttribute('TargetElement'))", serverListSeparator.Value));
		}
	}

	internal static HtmlCFRow BuildCFInputRow(Control ctlParent, CustomFieldDataSet.CustomFieldsRow cf, string cfID, Hashtable htValues, ArrayList clientIdAl, ArrayList divBtnPairs, bool useSecondaryUid, bool fieldReadOnly, bool isBulkEdit, string currency, bool loadDefaultForLU, bool forceSingleValue, LookupTableDataSet ltds, char? serverSeparator, Page page, PJContext pjContext, bool isDesignMode)
	{
		bool bShouldSetDirty = false;
		return BuildCFInputRow(ctlParent, cf, cfID, htValues, clientIdAl, divBtnPairs, useSecondaryUid, fieldReadOnly, isBulkEdit, currency, loadDefaultForLU, forceSingleValue, ltds, serverSeparator, page, pjContext, ref bShouldSetDirty, isDesignMode);
	}

	internal static HtmlCFRow BuildCFInputRow(Control ctlParent, CustomFieldDataSet.CustomFieldsRow cf, string cfID, Hashtable htValues, ArrayList clientIdAl, ArrayList divBtnPairs, bool useSecondaryUid, bool fieldReadOnly, bool isBulkEdit, string currency, bool loadDefaultForLU, bool forceSingleValue, LookupTableDataSet ltds, char? serverSeparator, Page page, PJContext pjContext, ref bool bShouldSetDirty, bool isDesignMode)
	{
		HtmlCFRow htmlCFRow = new HtmlCFRow();
		ctlParent?.Controls.Add(htmlCFRow);
		HtmlTableCell htmlTableCell = new HtmlTableCell();
		htmlCFRow.Cells.Add(htmlTableCell);
		HtmlInputText htmlInputText = new HtmlInputText();
		HtmlSelect htmlSelect = new HtmlSelect();
		TextConverter textConverter = new TextConverter(pjContext);
		htmlInputText.MaxLength = 255;
		string text = (cf.IsMD_PROP_DESCRIPTIONNull() ? string.Empty : cf.MD_PROP_DESCRIPTION);
		CustomField.Type mD_PROP_TYPE_ENUM = (CustomField.Type)cf.MD_PROP_TYPE_ENUM;
		switch (mD_PROP_TYPE_ENUM)
		{
		case CustomField.Type.DATE:
		case CustomField.Type.DURATION:
		case CustomField.Type.COST:
		case CustomField.Type.NUMBER:
		case CustomField.Type.TEXT:
			if (cf.MD_PROP_TYPE_ENUM == 21 && cf.MD_PROP_IS_MULTILINE_TEXT)
			{
				string text2 = PSUtility.NewSequentialUid().ToString(string.Empty, CultureInfo.InvariantCulture);
				HtmlGenericControl htmlGenericControl = new HtmlGenericControl("DIV");
				htmlGenericControl.ID = "idCF_" + cfID + "_" + text2 + "_div";
				htmlGenericControl.Attributes["class"] = "ms-rtestate-field ms-rtefield";
				htmlGenericControl.Style["min-height"] = "84px";
				htmlGenericControl.Style[HtmlTextWriterStyle.Width] = "75%";
				htmlGenericControl.Attributes["title"] = cf.MD_PROP_NAME.ToString();
				htmlGenericControl.Attributes["aria-label"] = text;
				HtmlTextArea htmlTextArea = new HtmlTextArea();
				htmlTextArea.ID = "idCF_" + cfID + "_" + text2;
				htmlTextArea.Style[HtmlTextWriterStyle.Display] = "none";
				htmlTableCell.Style[HtmlTextWriterStyle.Width] = "100%";
				htmlTableCell.Controls.Add(htmlTextArea);
				htmlTableCell.Controls.Add(htmlGenericControl);
				htmlGenericControl.Disabled = true;
				htmlTextArea.Attributes["rteID"] = htmlGenericControl.ClientID;
				clientIdAl.Add(htmlTextArea);
				clientIdAl.Add(htmlGenericControl);
				htmlCFRow.AddLinkedControl(htmlGenericControl);
				ScriptLink.RegisterScriptAfterUI(htmlTableCell.Page, "SP.UI.Rte.js", false);
				ScriptLink.RegisterScriptAfterUI(htmlTableCell.Page, "SP.Runtime.js", false);
				CssRegistration.Register("forms.css");
				htmlTableCell.Page.ClientScript.RegisterStartupScript(typeof(CustomFieldUtil), "idCF_" + cfID + "_" + text2, string.Format(CultureInfo.InvariantCulture, "document.getElementById('{0}').InputFieldId='{1}'; PDP_ProjectField.FixRTE('{0}');\n", new object[2] { htmlGenericControl.ClientID, htmlTextArea.ClientID }), addScriptTags: true);
				htmlTextArea.Attributes.Add("GUID", useSecondaryUid ? cf.MD_PROP_UID_SECONDARY.ToString(null, CultureInfo.InvariantCulture) : cf.MD_PROP_UID.ToString(null, CultureInfo.InvariantCulture));
				htmlTextArea.Disabled = true;
				htmlTextArea.Attributes.Add("title", cf.MD_PROP_NAME.ToString());
				string key2 = (useSecondaryUid ? cf.MD_PROP_UID_SECONDARY.ToString(null, CultureInfo.InvariantCulture) : cf.MD_PROP_UID.ToString(null, CultureInfo.InvariantCulture));
				if (htValues.ContainsKey(key2))
				{
					DataRow dataRow2 = (DataRow)((ArrayList)htValues[key2])[0];
					string innerHtml = (htmlTextArea.InnerText = (dataRow2.IsNull("TEXT_VALUE") ? "" : SafeHtmlWrapper.MakeSafe(textConverter.String.ToString(dataRow2["TEXT_VALUE"]))));
					htmlGenericControl.InnerHtml = innerHtml;
				}
				htmlCFRow.CFControl = htmlTextArea;
				return htmlCFRow;
			}
			htmlTableCell.Controls.Add(htmlInputText);
			clientIdAl.Add(htmlInputText);
			if (cf.MD_PROP_IS_REQUIRED)
			{
				htmlInputText.Attributes.Add("aria-required", "true");
			}
			htmlInputText.ID = "idCF_" + cfID;
			htmlInputText.Name = "idCF_" + cfID;
			htmlInputText.Attributes.Add("READONLY", "true");
			htmlInputText.Attributes.Add("GUID", useSecondaryUid ? cf.MD_PROP_UID_SECONDARY.ToString(null, CultureInfo.InvariantCulture) : cf.MD_PROP_UID.ToString(null, CultureInfo.InvariantCulture));
			htmlInputText.Attributes.Add("title", cf.MD_PROP_NAME.ToString());
			htmlInputText.ClientIDMode = ClientIDMode.Static;
			if (!cf.IsMD_LOOKUP_TABLE_UIDNull())
			{
				text = text + " " + PJUtility.GetLocalizedString("TAB_TO_CHOOSE_LOOKUP_TABLE");
			}
			htmlInputText.Attributes.Add("aria-label", text);
			SetInputBoxSizeForCFType(htmlInputText, mD_PROP_TYPE_ENUM);
			htmlInputText.Value = "";
			htmlCFRow.CFControl = htmlInputText;
			if (isBulkEdit)
			{
				htmlInputText.Attributes.Add("OnChange", "SetBulkEditCBChecked('" + cfID + "', true);");
			}
			if (cf.IsMD_LOOKUP_TABLE_UIDNull() && htValues.Count > 0)
			{
				string key3 = (useSecondaryUid ? cf.MD_PROP_UID_SECONDARY.ToString(null, CultureInfo.InvariantCulture) : cf.MD_PROP_UID.ToString(null, CultureInfo.InvariantCulture));
				if (htValues.ContainsKey(key3))
				{
					DataRow dataRow3 = (DataRow)((ArrayList)htValues[key3])[0];
					switch ((CustomField.Type)cf.MD_PROP_TYPE_ENUM)
					{
					case CustomField.Type.TEXT:
						htmlInputText.Value = (dataRow3.IsNull("TEXT_VALUE") ? "" : textConverter.String.ToString(dataRow3["TEXT_VALUE"]));
						break;
					case CustomField.Type.DATE:
					{
						if (dataRow3.IsNull("DATE_VALUE"))
						{
							htmlInputText.Value = string.Empty;
							break;
						}
						DateTime dateTime = (DateTime)dataRow3["DATE_VALUE"];
						bool valid = true;
						Utilities.ConstrainDateTime(dateTime, ref valid);
						if (valid)
						{
							htmlInputText.Value = textConverter.Date.ToString(dateTime, DateFormatType.SmartShortDateTime);
						}
						else
						{
							htmlInputText.Value = string.Empty;
						}
						break;
					}
					case CustomField.Type.DURATION:
						htmlInputText.Value = (dataRow3.IsNull("DUR_VALUE") ? "" : (dataRow3.IsNull("DUR_FMT") ? textConverter.Duration.ToString(dataRow3["DUR_VALUE"]) : textConverter.Duration.ToString(dataRow3["DUR_VALUE"], (DurationFormatType)int.Parse(dataRow3["DUR_FMT"].ToString(), CultureInfo.InvariantCulture))));
						break;
					case CustomField.Type.COST:
						textConverter.SetCurrency(currency);
						htmlInputText.Value = (dataRow3.IsNull("NUM_VALUE") ? "" : textConverter.Cost.ToString(dataRow3["NUM_VALUE"]));
						break;
					case CustomField.Type.NUMBER:
						htmlInputText.Value = (dataRow3.IsNull("NUM_VALUE") ? "" : textConverter.Number.ToString(dataRow3["NUM_VALUE"]));
						break;
					}
				}
			}
			if (cf.MD_PROP_TYPE_ENUM == 4 && cf.IsMD_LOOKUP_TABLE_UIDNull())
			{
				Literal literal = new Literal();
				literal.Text = "&nbsp;";
				htmlTableCell.Controls.Add(literal);
				DatePickerLink datePickerLink = new DatePickerLink(pjContext);
				datePickerLink.TargetElement = htmlInputText.ID.ToString();
				datePickerLink.TargetAttribute = "value";
				htmlTableCell.Controls.Add(datePickerLink);
				clientIdAl.Add(datePickerLink);
			}
			break;
		case CustomField.Type.FLAG:
		{
			htmlTableCell.Controls.Add(htmlSelect);
			clientIdAl.Add(htmlSelect);
			htmlSelect.ID = "idCF_" + cfID;
			htmlSelect.Name = "idCF_" + cfID;
			htmlSelect.Attributes.Add("GUID", useSecondaryUid ? cf.MD_PROP_UID_SECONDARY.ToString(null, CultureInfo.InvariantCulture) : cf.MD_PROP_UID.ToString(null, CultureInfo.InvariantCulture));
			htmlSelect.Attributes.Add("READONLY", "true");
			htmlSelect.Attributes.Add("title", cf.MD_PROP_NAME.ToString());
			htmlSelect.Attributes.Add("aria-label", text);
			htmlSelect.ClientIDMode = ClientIDMode.Static;
			htmlCFRow.CFControl = htmlSelect;
			if (isBulkEdit)
			{
				htmlSelect.Attributes.Add("OnChange", "SetBulkEditCBChecked('" + cfID + "', true);");
			}
			bool flag = false;
			if (!isDesignMode)
			{
				ListItem listItem = new ListItem();
				listItem.Value = "true";
				listItem.Text = PJUtility.GetLocalizedString("SHARED_YES");
				htmlSelect.Items.Add(listItem);
				ListItem listItem2 = new ListItem();
				listItem2.Value = "false";
				listItem2.Text = PJUtility.GetLocalizedString("SHARED_NO");
				htmlSelect.Items.Add(listItem2);
				htmlSelect.SelectedIndex = 1;
				if (cf.IsMD_LOOKUP_TABLE_UIDNull() && htValues.Count > 0)
				{
					string key = (useSecondaryUid ? cf.MD_PROP_UID_SECONDARY.ToString(null, CultureInfo.InvariantCulture) : cf.MD_PROP_UID.ToString(null, CultureInfo.InvariantCulture));
					if (htValues.ContainsKey(key))
					{
						DataRow dataRow = (DataRow)((ArrayList)htValues[key])[0];
						if (!dataRow.IsNull("FLAG_VALUE"))
						{
							flag = true;
							if ((bool)dataRow["FLAG_VALUE"])
							{
								htmlSelect.SelectedIndex = 0;
							}
						}
					}
				}
			}
			if (!flag && !isDesignMode)
			{
				bShouldSetDirty = true;
			}
			break;
		}
		}
		if (!cf.IsMD_LOOKUP_TABLE_UIDNull())
		{
			HtmlButton htmlButton = new HtmlButton();
			htmlButton.ID = "idCF_Btn_" + cfID;
			htmlButton.InnerText = "...";
			htmlButton.Attributes.Add("title", PJUtility.GetLocalizedString("CUSTFLD_SELECTVALUE_ALT"));
			htmlButton.Attributes.Add("aria-label", PJUtility.GetLocalizedString("CUSTFLD_SELECTVALUE_ALT"));
			htmlButton.Style.Add("width", "auto");
			htmlCFRow.CFControl = htmlButton;
			htmlCFRow.ExplicitlyDisableCFControl = cf.MD_LOOKUP_TABLE_UID == Guid.Empty;
			htmlTableCell.Controls.Add(htmlButton);
			clientIdAl.Add(htmlButton);
			htmlButton.Disabled = true;
			HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("DIV");
			htmlGenericControl2.Attributes.Add("GUID", useSecondaryUid ? cf.MD_PROP_UID_SECONDARY.ToString(null, CultureInfo.InvariantCulture) : cf.MD_PROP_UID.ToString(null, CultureInfo.InvariantCulture));
			htmlGenericControl2.ID = htmlButton.ClientID + "DIV";
			htmlGenericControl2.Style.Add("display", "none");
			htmlGenericControl2.Attributes.Add("Value", "");
			htmlGenericControl2.ClientIDMode = ClientIDMode.Static;
			htmlGenericControl2.Style.Add("width", 380 + "px");
			htmlGenericControl2.Style.Add("height", 175 + "px");
			bool flag2 = ltds != null;
			bool flag3 = false;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			if (htValues.Count == 0 && !cf.IsMD_PROP_DEFAULT_VALUENull() && loadDefaultForLU)
			{
				htValues.Add(cf.MD_PROP_UID.ToString(null, CultureInfo.InvariantCulture), new Guid[1] { cf.MD_PROP_DEFAULT_VALUE });
				flag3 = true;
			}
			string key4 = (useSecondaryUid ? cf.MD_PROP_UID_SECONDARY.ToString(null, CultureInfo.InvariantCulture) : cf.MD_PROP_UID.ToString(null, CultureInfo.InvariantCulture));
			if (htValues.Count > 0 && htValues.ContainsKey(key4))
			{
				List<Tuple<decimal, LookupTableDataSet.LookupTableTreesRow>> list = new List<Tuple<decimal, LookupTableDataSet.LookupTableTreesRow>>();
				IList list2 = (IList)htValues[key4];
				for (int i = 0; i < list2.Count; i++)
				{
					string text4 = ((list2[i] is DataRow) ? ((DataRow)list2[i])["CODE_VALUE"].ToString() : list2[i].ToString());
					if (string.IsNullOrEmpty(text4))
					{
						break;
					}
					CFHelpers instance = CFHelpers.GetInstance(pjContext);
					if (!((int?)serverSeparator).HasValue)
					{
						serverSeparator = instance.ReadServerListSeparator();
					}
					if (!flag2)
					{
						try
						{
							ltds = instance.ReadLookupTablesByUids(new Guid[1] { cf.MD_LOOKUP_TABLE_UID }, pjContext.PageLCID);
						}
						catch
						{
							ltds = new LookupTableDataSet();
							continue;
						}
						flag2 = true;
					}
					LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow = ltds.LookupTableTrees.FindByLT_STRUCT_UID(new Guid(text4));
					if (lookupTableTreesRow != null)
					{
						Tuple<decimal, LookupTableDataSet.LookupTableTreesRow> item = new Tuple<decimal, LookupTableDataSet.LookupTableTreesRow>(lookupTableTreesRow.LT_VALUE_SORT_INDEX, lookupTableTreesRow);
						list.Add(item);
					}
				}
				list.Sort();
				for (int j = 0; j < list.Count; j++)
				{
					LookupTableDataSet.LookupTableTreesRow item2 = list[j].Item2;
					string value = item2.LT_STRUCT_UID.ToString(null, CultureInfo.InvariantCulture);
					if (stringBuilder2.Length > 0)
					{
						stringBuilder2.Append(';');
					}
					stringBuilder2.Append(value);
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(serverSeparator);
						stringBuilder.Append(' ');
					}
					if (cf.MD_PROP_TYPE_ENUM != 21)
					{
						stringBuilder.Append(GetLookupTableRowValue(item2, GetSequenceFromCFType((CustomField.Type)cf.MD_PROP_TYPE_ENUM), currency, pjContext));
					}
					else
					{
						stringBuilder.Append((!item2.IsLT_VALUE_FULLNull()) ? item2.LT_VALUE_FULL : ((!item2.IsLT_VALUE_TEXTNull()) ? item2.LT_VALUE_TEXT : ""));
					}
				}
			}
			IList list3 = new List<Guid>();
			if (htValues != null && htValues.ContainsKey(key4) && htValues[key4] is ArrayList source)
			{
				list3 = (from row in source.OfType<DataRow>()
					where !row.IsNull("CODE_VALUE")
					select row.Field<Guid>("CODE_VALUE").ToString(string.Empty, CultureInfo.InvariantCulture)).ToList();
			}
			RegisterTreePickerScriptForInputRow(cf, currency, page, htmlGenericControl2, flag3 ? ((IList)htValues[key4]) : list3, pjContext);
			if (flag3)
			{
				htValues.Remove(cf.MD_PROP_UID.ToString(null, CultureInfo.InvariantCulture));
			}
			htmlTableCell.Controls.Add(htmlGenericControl2);
			string value2 = stringBuilder.ToString();
			string text5 = stringBuilder2.ToString();
			LTBtnTreeStruct lTBtnTreeStruct = new LTBtnTreeStruct(htmlGenericControl2, htmlButton.ClientID + "IFrame", htmlButton, cf.MD_LOOKUP_TABLE_UID, cf.MD_PROP_MAX_VALUES > 1 && !forceSingleValue, !cf.IsMD_PROP_IS_LEAF_NODE_ONLYNull() && cf.MD_PROP_IS_LEAF_NODE_ONLY, currency, text5);
			divBtnPairs.Add(lTBtnTreeStruct);
			if (!string.IsNullOrEmpty(value2))
			{
				htmlInputText.Value = value2;
			}
			htmlTableCell.Attributes.Add("TargetElement", htmlInputText.ClientID);
			htmlInputText.Attributes.Add("LTValue", text5);
			htmlInputText.Attributes.Add("READONLY", "true");
			clientIdAl.Add(htmlGenericControl2);
			htmlCFRow.AddLinkedControl(htmlGenericControl2);
		}
		return htmlCFRow;
	}

	private static void RegisterTreePickerScriptForInputRow(CustomFieldDataSet.CustomFieldsRow cf, string currency, Page page, HtmlGenericControl ltDiv, IList preselectedValues, PJContext pjContext)
	{
		TreePickerUtility.RegisterTreePickerCssAndJavaScript(page);
		SPPageContentManager.RegisterClientScriptBlock(page, page.GetType(), "CustomFieldUtilTreePickerJSCallbackAndDict", $"var tpfinder = {{}}; var modelfinder = {{}};");
		string text = string.Format("unescape({0})", (!string.IsNullOrEmpty(PJUtility.GetPWASiteUrl(pjContext.HttpContext))) ? ("'" + PJUtility.PJEscape(PJUtility.GetPWASiteUrl(pjContext.HttpContext)) + "'") : "escape(window.pwaRelativeUrl)");
		string text2 = string.Format("new ProjectServer.TreePicker.LookupTableModel('{0}', {1}, '{2}', '{3}', unescape('{4}'), '{5}', '{6}')", "", text, cf.MD_LOOKUP_TABLE_UID, pjContext.PageLCID, PJUtility.PJEscape(currency), DateFormatType.ShortDateTime, "");
		string text3 = "TreePickerCallback";
		SPPageContentManager.RegisterClientScriptBlock(page, page.GetType(), "CFUModel_" + ltDiv.ClientID, string.Format("SP.SOD.executeFunc('inc/pwa/library/ProjectServerTreepicker.js', 'ProjectServer.TreePicker',\r\n                                function LoadTP{3}()\r\n                                {{\r\n                                    if (typeof {4} == 'function' && $get('{0}') != null)\r\n                                    {{\r\n                                        modelfinder['{0}'] = {1};\r\n                                        tpfinder['{0}'] = {2};\r\n                                        PJ.TreePicker.WrapImplementationInApiAndMarkInitComplete(tpfinder['{0}']);\r\n                                        NotifyEventAndExecuteWaitingJobs('{0}_Ready');\r\n                                    }}\r\n                                    else\r\n                                    {{\r\n                                        setTimeout(LoadTP{3}, 300);\r\n                                    }}\r\n                                }}); ", ltDiv.ClientID, text2, TreePickerUtility.GetTreePickerConstructor(cf.MD_PROP_NAME, ltDiv.ClientID, text, $"modelfinder['{ltDiv.ClientID}']", preselectedValues, (!cf.IsMD_PROP_MAX_VALUESNull() && cf.MD_PROP_MAX_VALUES > 1) ? SelectionModel.MultiSelectWithOkCancel : SelectionModel.SingleSelect, (cf.IsMD_PROP_IS_LEAF_NODE_ONLYNull() || !cf.MD_PROP_IS_LEAF_NODE_ONLY) ? SelectionOptions.AllNodes : SelectionOptions.LeafOnly, SearchMode.Enabled, text3, 380, 175, pjContext), cf.MD_PROP_UID.ToString(null, CultureInfo.InvariantCulture).Replace("-", "_"), text3));
		JsApiManager.RegisterApiOfType(ClientApi.TreePicker, page);
	}

	private static void SetInputBoxSizeForCFType(HtmlInputText inputTextControl, CustomField.Type customFieldType)
	{
		if (customFieldType != CustomField.Type.DATE)
		{
			inputTextControl.Size = 50;
		}
	}

	private static void AddCFClientIDReferences(PJBasePage page, HtmlControl idCustomFieldsFieldsDiv, ArrayList cfClientIdAl)
	{
		page.AddClientIDReference(idCustomFieldsFieldsDiv);
		for (int i = 0; i < cfClientIdAl.Count; i++)
		{
			page.AddClientIDReference((Control)cfClientIdAl[i]);
		}
	}

	internal static void AddLTBtnEvents(ArrayList divBtnPairs, string pwaSitePath)
	{
		if (divBtnPairs == null)
		{
			return;
		}
		for (int i = 0; i < divBtnPairs.Count; i++)
		{
			LTBtnTreeStruct lTBtnTreeStruct = (LTBtnTreeStruct)divBtnPairs[i];
			if (!KillSwitch.FocusResetKillSwitch_IsActivated)
			{
				lTBtnTreeStruct.treeBtn.Attributes.Add("onclick", PJUtility.FormatString("ToggleDiv(event,'{0}'); return false;", lTBtnTreeStruct.treeDiv.ClientID));
			}
			else
			{
				lTBtnTreeStruct.treeBtn.Attributes.Add("onclick", PJUtility.FormatString("ToggleDiv('{0}'); return false;", lTBtnTreeStruct.treeDiv.ClientID));
			}
		}
	}

	public static DataRow NewCustomFieldRow(DataTable rds, Guid[] uidVals)
	{
		if (rds == null)
		{
			throw new ArgumentException("input cannot be null");
		}
		if (uidVals != null)
		{
			_ = uidVals[0];
			DataRow dataRow;
			if (rds.GetType() == typeof(ProjectCenterDataSet.ProjectSummaryCustomFieldsDataTable))
			{
				ProjectCenterDataSet.ProjectSummaryCustomFieldsDataTable projectSummaryCustomFieldsDataTable = (ProjectCenterDataSet.ProjectSummaryCustomFieldsDataTable)rds;
				if (projectSummaryCustomFieldsDataTable == null)
				{
					throw new ArgumentException();
				}
				dataRow = projectSummaryCustomFieldsDataTable.NewProjectSummaryCustomFieldsRow();
				dataRow["PROJ_UID"] = uidVals[0];
			}
			else if (rds.GetType() == typeof(ProjectDataSet.ProjectCustomFieldsDataTable))
			{
				ProjectDataSet.ProjectCustomFieldsDataTable projectCustomFieldsDataTable = (ProjectDataSet.ProjectCustomFieldsDataTable)rds;
				if (projectCustomFieldsDataTable == null)
				{
					throw new ArgumentException();
				}
				dataRow = projectCustomFieldsDataTable.NewProjectCustomFieldsRow();
				dataRow["PROJ_UID"] = uidVals[0];
			}
			else if (rds.GetType() == typeof(ResourceDataSet.ResourceCustomFieldsDataTable))
			{
				ResourceDataSet.ResourceCustomFieldsDataTable resourceCustomFieldsDataTable = (ResourceDataSet.ResourceCustomFieldsDataTable)rds;
				if (resourceCustomFieldsDataTable == null)
				{
					throw new ArgumentException();
				}
				dataRow = resourceCustomFieldsDataTable.NewResourceCustomFieldsRow();
				dataRow["RES_UID"] = uidVals[0];
			}
			else if (rds.GetType() == typeof(DriverDataSet.DriverDepartmentsDataTable))
			{
				DriverDataSet.DriverDepartmentsDataTable driverDepartmentsDataTable = (DriverDataSet.DriverDepartmentsDataTable)rds;
				if (driverDepartmentsDataTable == null)
				{
					throw new ArgumentException();
				}
				dataRow = driverDepartmentsDataTable.NewDriverDepartmentsRow();
				dataRow["PROJ_UID"] = uidVals[0];
			}
			else
			{
				ResourcePlanDataSet.PlanAssignmentCustomFieldsDataTable planAssignmentCustomFieldsDataTable = (ResourcePlanDataSet.PlanAssignmentCustomFieldsDataTable)rds;
				if (planAssignmentCustomFieldsDataTable == null)
				{
					throw new ArgumentException();
				}
				dataRow = planAssignmentCustomFieldsDataTable.NewPlanAssignmentCustomFieldsRow();
				dataRow["ASSN_UID"] = uidVals[0];
				dataRow["PROJ_UID"] = uidVals[1];
			}
			return dataRow;
		}
		throw new ArgumentException("input cannot be null or empty");
	}

	internal static string ExtractResourceBuiltInCfValue(CustomFieldDataSet cfds, DataTable dt, ResourceDataSet.ResourceCustomFieldsRow[] cfValues, CustomFieldType.BuiltInType thisBuiltInType, bool isBulkEdit, Guid resUid, bool isBudgetResource, PJServerCallBack cb, string currency, PJContext pjContext)
	{
		string text = thisBuiltInType.ToString();
		Guid mD_PROP_UID = thisBuiltInType switch
		{
			CustomFieldType.BuiltInType.ResourceDepartments => CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID, 
			CustomFieldType.BuiltInType.CostType => CustomField.COST_TYPE_MD_PROP_UID, 
			CustomFieldType.BuiltInType.TeamMembership => CustomField.TEAM_MD_PROP_UID, 
			_ => CustomField.RBS_MD_PROP_UID, 
		};
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = cfds.CustomFields.FindByMD_PROP_UID(mD_PROP_UID);
		if (customFieldsRow.IsMD_LOOKUP_TABLE_UIDNull())
		{
			return 0.ToString(CultureInfo.InvariantCulture);
		}
		if (isBudgetResource && thisBuiltInType == CustomFieldType.BuiltInType.TeamMembership)
		{
			customFieldsRow.MD_PROP_IS_REQUIRED = false;
		}
		bool result;
		bool applyChange = !isBulkEdit || (bool.TryParse(cb.GetInputAsString("CF_APPLY_CHANGE" + text), out result) && result);
		Hashtable htValues = CreateCfValueHashTable(cfValues);
		int num = ExtractSingleCFValue(dt, customFieldsRow, htValues, new Guid[1] { resUid }, applyChange, useSecondaryUid: false, cb.GetInputAsString("CF_VAL_" + text), currency, pjContext);
		if (num != 0)
		{
			return num.ToString(CultureInfo.InvariantCulture) + "," + customFieldsRow.MD_PROP_UID.ToString("D", CultureInfo.InvariantCulture);
		}
		return 0.ToString(CultureInfo.InvariantCulture);
	}

	internal static string ExtractResourceCustomFields(CustomFieldDataSet cfds, DataTable dt, DataRow[] customFieldVals, bool isBulkEdit, Guid resUid, PJServerCallBack cb, string currency, PJContext pjContext)
	{
		return ExtractCustomFields(cfds, GetGuidsAndValuesInPJServerCallBack(cb), dt, customFieldVals, new Guid(EntityCollection.Entities.ResourceEntity.UniqueId), new Guid[1] { resUid }, isBulkEdit, GetApplyStatusForBulkEdit(cb), useSecondaryUid: false, currency, pjContext);
	}

	internal static string ExtractResPlanAssnCustomFields(CustomFieldDataSet cfds, DataTable dt, DataRow[] customFieldVals, Guid assnUid, Guid projUid, PJServerCallBack cb, string currency, PJContext pjContext)
	{
		Dictionary<string, string> guidsAndValuesInPJServerCallBack = GetGuidsAndValuesInPJServerCallBack(cb);
		string text = ExtractCustomFields(cfds, guidsAndValuesInPJServerCallBack, dt, customFieldVals, new Guid(EntityCollection.Entities.ResourceEntity.UniqueId), new Guid[2] { assnUid, projUid }, isBulkEdit: false, new Dictionary<string, bool>(), useSecondaryUid: true, currency, pjContext);
		if (text == 0.ToString(CultureInfo.InvariantCulture))
		{
			return ExtractCustomFields(cfds, guidsAndValuesInPJServerCallBack, dt, customFieldVals, new Guid(EntityCollection.Entities.TaskEntity.UniqueId), new Guid[2] { assnUid, projUid }, isBulkEdit: false, new Dictionary<string, bool>(), useSecondaryUid: true, currency, pjContext);
		}
		return text;
	}

	private static Dictionary<string, string> GetGuidsAndValuesInPJServerCallBack(PJServerCallBack cb)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		for (int i = 0; i < cb.GetInputAsInt("idNumCFs"); i++)
		{
			if (cb.GetInputAsString("CF_MD_PROP_UID_" + i.ToString(CultureInfo.InvariantCulture)) != null)
			{
				dictionary[cb.GetInputAsString("CF_MD_PROP_UID_" + i.ToString(CultureInfo.InvariantCulture))] = cb.GetInputAsString("CF_VAL_" + i.ToString(CultureInfo.InvariantCulture));
			}
		}
		return dictionary;
	}

	private static Dictionary<string, bool> GetApplyStatusForBulkEdit(PJServerCallBack cb)
	{
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		for (int i = 0; i < cb.GetInputAsInt("idNumCFs"); i++)
		{
			if (cb.GetInputAsString("CF_MD_PROP_UID_" + i.ToString(CultureInfo.InvariantCulture)) != null)
			{
				dictionary[cb.GetInputAsString("CF_MD_PROP_UID_" + i.ToString(CultureInfo.InvariantCulture))] = bool.TryParse(cb.GetInputAsString("CF_APPLY_CHANGE" + i.ToString(CultureInfo.InvariantCulture)), out var result) && result;
			}
		}
		return dictionary;
	}

	private static string ExtractCustomFields(CustomFieldDataSet cfds, Dictionary<string, string> data, DataTable dt, DataRow[] customFieldVals, Guid entityUid, Guid[] uidVals, bool isBulkEdit, Dictionary<string, bool> applyCf, bool useSecondaryUid, string currency, PJContext pjContext)
	{
		int num = 0;
		string text = "";
		foreach (string key in data.Keys)
		{
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = null;
			Guid guid = new Guid(key);
			if (useSecondaryUid)
			{
				CustomFieldDataSet.CustomFieldsRow[] array = (CustomFieldDataSet.CustomFieldsRow[])cfds.CustomFields.Select(string.Format("{0} = '{1}' AND {2} = '{3}'", "MD_PROP_UID_SECONDARY", guid, "MD_ENT_TYPE_UID", entityUid));
				if (array.Length > 0)
				{
					customFieldsRow = array[0];
				}
			}
			else
			{
				customFieldsRow = cfds.CustomFields.FindByMD_PROP_UID(guid);
			}
			if (customFieldsRow != null)
			{
				bool applyChange = true;
				if (isBulkEdit)
				{
					applyChange = applyCf[key];
				}
				int num2;
				if ((num2 = ExtractSingleCFValue(dt, customFieldsRow, CreateCfValueHashTable(customFieldVals), uidVals, applyChange, useSecondaryUid, data[key], currency, pjContext)) != 0)
				{
					if (text.Length > 0)
					{
						text += ",";
					}
					object obj = text;
					text = string.Concat(obj, num2.ToString(CultureInfo.InvariantCulture), ',', customFieldsRow.MD_PROP_UID.ToString("D", CultureInfo.InvariantCulture));
				}
				cfds.CustomFields.RemoveCustomFieldsRow(customFieldsRow);
			}
			num++;
		}
		CustomFieldDataSet.CustomFieldsRow[] array2 = (CustomFieldDataSet.CustomFieldsRow[])cfds.CustomFields.Select(string.Format("MD_PROP_IS_REQUIRED = true AND {0} = '{1}'", "MD_ENT_TYPE_UID", entityUid));
		CustomFieldDataSet.CustomFieldsRow[] array3 = array2;
		foreach (CustomFieldDataSet.CustomFieldsRow customFieldsRow2 in array3)
		{
			if (!CustomField.IsBuiltInCustomField(customFieldsRow2.MD_PROP_UID))
			{
				object obj2 = text;
				text = string.Concat(obj2, 11713.ToString(CultureInfo.InvariantCulture), ",", customFieldsRow2.MD_PROP_UID);
			}
		}
		if (text.Length != 0)
		{
			return text;
		}
		return 0.ToString(CultureInfo.InvariantCulture);
	}

	private static int ExtractSingleCFValue(DataTable dt, CustomFieldDataSet.CustomFieldsRow cfDef, Hashtable htValues, Guid[] uidVals, bool applyChange, bool useSecondaryUid, string val, string currency, PJContext pjContext)
	{
		string text = (useSecondaryUid ? cfDef.MD_PROP_UID_SECONDARY.ToString("D", CultureInfo.InvariantCulture) : cfDef.MD_PROP_UID.ToString("D", CultureInfo.InvariantCulture));
		bool flag = false;
		if (text != null && applyChange)
		{
			int num = CheckIsCustomFieldRequired(dt, cfDef, val);
			if (num != 0)
			{
				return num;
			}
			if (cfDef.IsMD_LOOKUP_TABLE_UIDNull())
			{
				DataRow dataRow = null;
				if (htValues.Count > 0 && htValues.ContainsKey(text))
				{
					flag = true;
					dataRow = (DataRow)((ArrayList)htValues[text])[0];
				}
				if (!flag)
				{
					flag = false;
					dataRow = NewCustomFieldRow(dt, uidVals);
					dataRow["MD_PROP_UID"] = (useSecondaryUid ? cfDef.MD_PROP_UID_SECONDARY : cfDef.MD_PROP_UID);
					dataRow["FIELD_TYPE_ENUM"] = cfDef.MD_PROP_TYPE_ENUM;
					dataRow["CUSTOM_FIELD_UID"] = PSUtility.NewSequentialUid();
				}
				if (val != null && val.Trim().Length > 0)
				{
					TextConverter textConverter = new TextConverter(pjContext);
					switch ((CustomField.Type)(byte)dataRow["FIELD_TYPE_ENUM"])
					{
					case CustomField.Type.TEXT:
					{
						if (textConverter.String.TryParse(val, out var result6))
						{
							if (dataRow.IsNull("TEXT_VALUE") || (string)dataRow["TEXT_VALUE"] != result6)
							{
								dataRow["TEXT_VALUE"] = result6;
							}
							break;
						}
						return -1;
					}
					case CustomField.Type.NUMBER:
					{
						if (textConverter.Number.TryParse(val, out var result4))
						{
							decimal num3;
							try
							{
								num3 = (decimal)result4;
							}
							catch (ArithmeticException)
							{
								return 79;
							}
							if (num3 < ValidationConst.MinProjectCost || num3 > ValidationConst.MaxProjectCost)
							{
								return 79;
							}
							if (dataRow.IsNull("NUM_VALUE") || (decimal)dataRow["NUM_VALUE"] != (decimal)result4)
							{
								dataRow["NUM_VALUE"] = (decimal)result4;
							}
							break;
						}
						return 79;
					}
					case CustomField.Type.COST:
					{
						textConverter.SetCurrency(currency);
						if (textConverter.Cost.TryParse(val, out var result2))
						{
							decimal num2;
							try
							{
								num2 = (decimal)result2;
							}
							catch (ArithmeticException)
							{
								return 79;
							}
							if (num2 < ValidationConst.MinProjectCost || num2 > ValidationConst.MaxProjectCost)
							{
								return 70;
							}
							if (dataRow.IsNull("NUM_VALUE") || (decimal)dataRow["NUM_VALUE"] != (decimal)result2)
							{
								dataRow["NUM_VALUE"] = (decimal)result2;
							}
							break;
						}
						return 70;
					}
					case CustomField.Type.DURATION:
					{
						if (textConverter.Duration.TryParse(val, out var result3, out var _, out var type))
						{
							if ((double)result3 < -1.0 * ValidationConst.MaxProjectDuration || (double)result3 > ValidationConst.MaxProjectDuration)
							{
								return 72;
							}
							if (dataRow.IsNull("DUR_VALUE") || (int)dataRow["DUR_VALUE"] != result3 || dataRow.IsNull("DUR_FMT") || (byte)dataRow["DUR_FMT"] != (byte)type)
							{
								dataRow["DUR_VALUE"] = result3;
								dataRow["DUR_FMT"] = (byte)type;
							}
							break;
						}
						return 72;
					}
					case CustomField.Type.DATE:
					{
						if (textConverter.Date.TryParse(val, MissingTimeAction.None, out var result5))
						{
							if (result5 < ValidationConst.MinProjectDate || result5 > ValidationConst.MaxProjectDate)
							{
								return 69;
							}
							if (dataRow.IsNull("DATE_VALUE") || (DateTime)dataRow["DATE_VALUE"] != result5)
							{
								dataRow["DATE_VALUE"] = result5;
							}
							break;
						}
						return 69;
					}
					case CustomField.Type.FLAG:
					{
						if (bool.TryParse(val.ToLower(Thread.CurrentThread.CurrentCulture), out var result))
						{
							if (dataRow.IsNull("FLAG_VALUE") || (bool)dataRow["FLAG_VALUE"] != result)
							{
								dataRow["FLAG_VALUE"] = result;
							}
						}
						else if (dataRow.IsNull("FLAG_VALUE") || (bool)dataRow["FLAG_VALUE"] != !val.Equals("0"))
						{
							dataRow["FLAG_VALUE"] = !val.Equals("0");
						}
						break;
					}
					}
					if (!flag)
					{
						dt.Rows.Add(dataRow);
					}
				}
				else if (flag)
				{
					dataRow.Delete();
				}
			}
			else
			{
				string[] array = ((val == null) ? new string[0] : val.Split(';'));
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				ArrayList arrayList3 = (ArrayList)htValues[text];
				if (htValues.Count > 0 && arrayList3 != null)
				{
					for (int i = 0; i < arrayList3.Count; i++)
					{
						DataRow dataRow2 = (DataRow)arrayList3[i];
						if (!((IList)array).Contains((object)dataRow2["CODE_VALUE"].ToString()))
						{
							arrayList.Add(dataRow2["CODE_VALUE"].ToString());
							dataRow2.Delete();
						}
						else
						{
							arrayList2.Add(dataRow2["CODE_VALUE"].ToString());
						}
					}
				}
				if (val != null && val.Trim().Length > 0)
				{
					LookupTableDataSet lookupTableDataSet = null;
					for (int j = 0; j < array.Length; j++)
					{
						if (string.IsNullOrEmpty(array[j]) || arrayList2.Contains(array[j]) || arrayList.Contains(array[j]))
						{
							continue;
						}
						Guid guid = new Guid(array[j]);
						try
						{
							if (lookupTableDataSet == null)
							{
								lookupTableDataSet = CFHelpers.GetInstance(pjContext).ReadLookupTablesByUids(new Guid[1] { cfDef.MD_LOOKUP_TABLE_UID }, pjContext.PageLCID);
							}
							LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow = lookupTableDataSet.LookupTableTrees.FindByLT_STRUCT_UID(guid);
							if (lookupTableTreesRow == null)
							{
								continue;
							}
						}
						catch (SoapException)
						{
							continue;
						}
						DataRow dataRow3 = NewCustomFieldRow(dt, uidVals);
						dataRow3["MD_PROP_UID"] = (useSecondaryUid ? cfDef.MD_PROP_UID_SECONDARY : cfDef.MD_PROP_UID);
						dataRow3["FIELD_TYPE_ENUM"] = cfDef.MD_PROP_TYPE_ENUM;
						dataRow3["CUSTOM_FIELD_UID"] = PSUtility.NewSequentialUid();
						dataRow3["CODE_VALUE"] = guid;
						dt.Rows.Add(dataRow3);
					}
				}
			}
		}
		return 0;
	}

	private static int CheckIsCustomFieldRequired(DataTable cfValues, CustomFieldDataSet.CustomFieldsRow cfDef, string cfValue)
	{
		if (cfDef.IsMD_PROP_IS_REQUIREDNull() || !cfDef.MD_PROP_IS_REQUIRED)
		{
			return 0;
		}
		if (!string.IsNullOrEmpty(cfValue))
		{
			return 0;
		}
		if (!cfDef.IsMD_PROP_DEPARTMENT_UIDNull() && !DepartmentExistsInResourceCFs(cfValues, cfDef.MD_PROP_DEPARTMENT_UID))
		{
			return 0;
		}
		return 11713;
	}

	private static bool DepartmentExistsInResourceCFs(DataTable cfValues, Guid departmentUid)
	{
		foreach (DataRow row in cfValues.Rows)
		{
			if ((Guid)row["MD_PROP_UID"] == CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID && (Guid)row["CODE_VALUE"] == departmentUid)
			{
				return true;
			}
		}
		return false;
	}
}
