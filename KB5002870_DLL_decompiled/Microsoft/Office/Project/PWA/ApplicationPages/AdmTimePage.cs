using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class AdmTimePage : PJWebPage
{
	private const string _departmentColumn = "Department";

	protected TimesheetLineClassDataSet _ds;

	protected Label idError;

	protected Toolbar idToolbar;

	protected ToolbarButton idbtnInsert;

	protected JSGrid _jsGrid;

	protected HtmlInputHidden _gridChanges;

	private LookupTypeInfo _lookupTableInfo;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.AdmTime;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		idToolbar.PjContext = base.PjContext;
		idbtnInsert.Toolbar = idToolbar;
		idbtnInsert.Image = PJUtility.PWAImagePath("InsertA.gif");
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWAResxFile(new string[1] { "RibbonPage" }), false);
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("ps.core.js"), false, false);
		LoadData();
		_jsGrid.JSControllerClassName = "PJ.AdministrativeTimeGrid";
		JSGrid jsGrid = _jsGrid;
		TimesheetLineClassDataSet.LineClassesDataTable lineClasses = _ds.LineClasses;
		string[] obj = new string[1] { "TS_LINE_CLASS_NAME" };
		bool[] array = new bool[1];
		jsGrid.GridDataSerializer = new GridSerializer((SerializeMode)0, (DataTable)lineClasses, "TS_LINE_CLASS_UID", new FieldOrderCollection((IEnumerable<string>)obj, (IEnumerable<bool>)array), (IEnumerable<GridField>)GetGridFields(_ds.LineClasses), (IEnumerable<GridColumn>)GetGridColumns());
		RegisterPropTypes(_jsGrid.GridDataSerializer);
		_jsGrid.JsInitObject = new Dictionary<string, object>
		{
			{ "PWASitePath", "" },
			{ "WebServiceName", "PWA.ASMX" }
		};
		_jsGrid.GridDataSerializer.AdditionalParams["defaultValues"] = GetDefaultValues();
		AddClientIDReference(_gridChanges);
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_ADMTIME");
		AddClientIDReference(idError);
		LogUserEngagement("AdmTime");
	}

	private void RegisterPropTypes(GridSerializer serializer)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected O, but got Unknown
		LookupTypeInfo val = new LookupTypeInfo("TS_LINE_CLASS_IS_DISABLED", (IEnumerable<LookupTypeItem>)(object)new LookupTypeItem[2]
		{
			new LookupTypeItem((object)false, GetLocalizedString("ADMIN_PROJ_TASK_STATUS_OPEN")),
			new LookupTypeItem((object)true, GetLocalizedString("ADMIN_PROJ_TASK_STATUS_CLOSED"))
		});
		val.LimitToList = true;
		serializer.RegisterPropLookupType(val);
		LookupTypeInfo val2 = new LookupTypeInfo("TS_LINE_CLASS_TYPE", (IEnumerable<LookupTypeItem>)(object)new LookupTypeItem[2]
		{
			new LookupTypeItem((object)1, GetLocalizedString("ADMIN_PROJ_TASK_TYPE_NON_WORK")),
			new LookupTypeItem((object)2, GetLocalizedString("ADMIN_PROJ_TASK_TYPE_NON_PROJECT"))
		});
		val2.LimitToList = true;
		serializer.RegisterPropLookupType(val2);
		LookupTypeInfo val3 = new LookupTypeInfo(ConversionType.YesNo.ToString(), (IEnumerable<LookupTypeItem>)(object)new LookupTypeItem[2]
		{
			new LookupTypeItem((object)false, GetLocalizedString("SHARED_NO")),
			new LookupTypeItem((object)true, GetLocalizedString("SHARED_YES"))
		});
		val3.LimitToList = true;
		serializer.RegisterPropLookupType(val3);
		serializer.RegisterPropLookupType(_lookupTableInfo);
	}

	private Change GetDefaultValues()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected O, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected O, but got Unknown
		Change val = new Change();
		val.ChangeNumber = 0;
		Change val2 = val;
		val2.Updates.Add((Update)new PropUpdate((object)null, "TS_LINE_CLASS_NAME", new Prop(true, true, (object)string.Empty, string.Empty)));
		val2.Updates.Add((Update)new PropUpdate((object)null, "TS_LINE_CLASS_IS_DISABLED", new Prop(true, true, (object)false, GetLocalizedString("ADMIN_PROJ_TASK_STATUS_OPEN"))));
		val2.Updates.Add((Update)new PropUpdate((object)null, "TS_LINE_CLASS_TYPE", new Prop(true, true, (object)1, GetLocalizedString("ADMIN_PROJ_TASK_TYPE_NON_WORK"))));
		val2.Updates.Add((Update)new PropUpdate((object)null, "TS_LINE_CLASS_NEED_APPROVAL", new Prop(true, true, (object)false, GetLocalizedString("SHARED_NO"))));
		val2.Updates.Add((Update)new PropUpdate((object)null, "TS_LINE_CLASS_ALWAYS_DISPLAY", new Prop(true, true, (object)false, GetLocalizedString("SHARED_NO"))));
		val2.Updates.Add((Update)new PropUpdate((object)null, "TS_LINE_CLASS_MULTILINE", new Prop(true, true, (object)false, GetLocalizedString("SHARED_NO"))));
		return val2;
	}

	private IList<GridColumn> GetGridColumns()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected O, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		List<GridColumn> list = new List<GridColumn>();
		GridColumn val = new GridColumn();
		val.FieldKey = "TS_LINE_CLASS_NAME";
		((BaseGridColumn)val).Name = GetLocalizedString("ADMIN_PROJ_GRID_TITLE_CATEGORY");
		val.IsSortable = true;
		val.IsHidable = false;
		((BaseGridColumn)val).Width = 200;
		list.Add(val);
		GridColumn val2 = new GridColumn();
		val2.FieldKey = "TS_LINE_CLASS_IS_DISABLED";
		((BaseGridColumn)val2).Name = GetLocalizedString("ADMIN_PROJ_GRID_TITLE_STATUS");
		val2.IsSortable = true;
		val2.IsHidable = false;
		((BaseGridColumn)val2).Width = 75;
		list.Add(val2);
		GridColumn val3 = new GridColumn();
		val3.FieldKey = "TS_LINE_CLASS_TYPE";
		((BaseGridColumn)val3).Name = GetLocalizedString("ADMIN_PROJ_GRID_TITLE_TYPE");
		val3.IsSortable = true;
		val3.IsHidable = false;
		((BaseGridColumn)val3).Width = 100;
		list.Add(val3);
		GridColumn val4 = new GridColumn();
		val4.FieldKey = "TS_LINE_CLASS_NEED_APPROVAL";
		((BaseGridColumn)val4).Name = GetLocalizedString("ADMIN_PROJ_GRID_TITLE_APPROVE");
		val4.IsSortable = true;
		val4.IsHidable = false;
		list.Add(val4);
		GridColumn val5 = new GridColumn();
		val5.FieldKey = "TS_LINE_CLASS_ALWAYS_DISPLAY";
		((BaseGridColumn)val5).Name = GetLocalizedString("ADMIN_PROJ_GRID_TITLE_DISPLAY");
		val5.IsSortable = true;
		val5.IsHidable = false;
		list.Add(val5);
		GridColumn val6 = new GridColumn();
		val6.FieldKey = "TS_LINE_CLASS_MULTILINE";
		((BaseGridColumn)val6).Name = GetLocalizedString("ADMIN_PROJ_GRID_TITLE_MULTILINE");
		val6.IsSortable = true;
		val6.IsHidable = false;
		list.Add(val6);
		GridColumn val7 = new GridColumn();
		val7.FieldKey = "Department";
		((BaseGridColumn)val7).Name = GetLocalizedString("CUSTFLD_DEPARTMENTCOL");
		val7.IsSortable = true;
		val7.IsHidable = false;
		((BaseGridColumn)val7).Width = 200;
		list.Add(val7);
		return list;
	}

	private IList<GridField> GetGridFields(DataTable table)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected O, but got Unknown
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected O, but got Unknown
		TextConverter tc = new TextConverter(base.PjContext);
		List<GridField> list = new List<GridField>();
		foreach (DataColumn column in table.Columns)
		{
			GridField val = new GridField();
			val.FieldKey = column.ColumnName;
			val.SerializeDataValue = true;
			val.SerializeLocalizedValue = true;
			val.EditMode = (EditMode)3;
			if (val.FieldKey == "Department")
			{
				CustomFieldDataSet customFieldDataSet = base.PjContext.PSI.CustomFieldsWebService.ReadCustomFieldsByMdPropUids(new Guid[1] { CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID }, autoCheckOut: false);
				LookupTableDataSet lookupTableDataSet = base.PjContext.PSI.LookupTableWebService.ReadLookupTablesByUids(new Guid[1] { LookupTables.DEPARTMENTS_LT_UID }, autoCheckOut: false, base.PjContext.PageLCID);
				DataRowCustomFieldDataProvider data = new DataRowCustomFieldDataProvider(customFieldDataSet.CustomFields[0], isEnterprise: true);
				CustomFieldDefinition departmentDefinition = new CustomFieldDefinition(data, new CustomFieldLookupTable(lookupTableDataSet.LookupTables[0], lookupTableDataSet.LookupTableTrees.OfType<LookupTableDataSet.LookupTableTreesRow>()));
				_lookupTableInfo = new LookupTypeInfo("_dept", lookupTableDataSet.LookupTableTrees.OfType<LookupTableDataSet.LookupTableTreesRow>().Select((Func<LookupTableDataSet.LookupTableTreesRow, LookupTypeItem>)((LookupTableDataSet.LookupTableTreesRow dr) => new LookupTypeItem((object)dr.LT_STRUCT_UID, dr.LT_VALUE_FULL))));
				val.Localizer = (ValueLocalizer)((DataRow row, object value) => departmentDefinition.GetLocalizedValue(row, tc));
				val.MultiValue = true;
				val.AssociateWithLookupTypeInfo(_lookupTableInfo);
				if (!_lookupTableInfo.Lookup.Any())
				{
					val.EditMode = (EditMode)0;
				}
			}
			else
			{
				val.PropertyTypeId = GetPropertyTypeId(val.FieldKey);
				val.Localizer = GetLocalizer(val.FieldKey, tc);
			}
			list.Add(val);
		}
		return list;
	}

	private string GetPropertyTypeId(string fieldKey)
	{
		switch (fieldKey)
		{
		case "TS_LINE_CLASS_NAME":
			return ConversionType.String.ToString();
		case "TS_LINE_CLASS_TYPE":
		case "TS_LINE_CLASS_IS_DISABLED":
			return fieldKey;
		case "TS_LINE_CLASS_NEED_APPROVAL":
			return ConversionType.YesNo.ToString();
		default:
			return "CheckBoxBoolean";
		}
	}

	private ValueLocalizer GetLocalizer(string fieldKey, TextConverter tc)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		ValueLocalizer val = null;
		ValueLocalizer val2 = null;
		ValueLocalizer val3 = null;
		switch (fieldKey)
		{
		case "TS_LINE_CLASS_IS_DISABLED":
			if (val == null)
			{
				val = (ValueLocalizer)((DataRow row, object toConvert) => (!(bool)toConvert) ? GetLocalizedString("ADMIN_PROJ_TASK_STATUS_OPEN") : GetLocalizedString("ADMIN_PROJ_TASK_STATUS_CLOSED"));
			}
			return val;
		case "TS_LINE_CLASS_TYPE":
			if (val2 == null)
			{
				val2 = (ValueLocalizer)((DataRow row, object toConvert) => ((byte)toConvert != 1) ? GetLocalizedString("ADMIN_PROJ_TASK_TYPE_NON_PROJECT") : GetLocalizedString("ADMIN_PROJ_TASK_TYPE_NON_WORK"));
			}
			return val2;
		case "TS_LINE_CLASS_NEED_APPROVAL":
			if (val3 == null)
			{
				val3 = (ValueLocalizer)((DataRow row, object toConvert) => (!(bool)toConvert) ? GetLocalizedString("SHARED_NO") : GetLocalizedString("SHARED_YES"));
			}
			return val3;
		default:
			return (ValueLocalizer)((DataRow row, object toConvert) => tc.ToString(ConversionType.String, toConvert));
		}
	}

	protected void LoadData()
	{
		base.PjContext.TryPSITag(914514u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			_ds = psi.AdminWebService.ReadLineClasses(TimesheetEnum.LineClassType.AllNonProject, TimesheetEnum.LineClassState.All);
			DataColumn dataColumn = _ds.LineClasses.Columns["TS_LINE_CLASS_DESC"];
			DataColumn dataColumn2 = _ds.LineClasses.Columns["TS_LINE_CLASS_NAME"];
			object obj = (_ds.LineClasses.Columns["TS_LINE_CLASS_ORGANIZATION"].DefaultValue = "");
			object defaultValue = (dataColumn2.DefaultValue = obj);
			dataColumn.DefaultValue = defaultValue;
			PostProcessData();
		}, delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALPSIERROR"));
		}, () => false);
	}

	protected void PostProcessData()
	{
		_ds.LineClasses.Columns.Add(new DataColumn("TReadOnly", Type.GetType("System.Int32")));
		_ds.LineClasses.Columns.Add(new DataColumn("Department", typeof(IEnumerable<Guid>)));
		for (int i = 0; i < _ds.LineClasses.Count; i++)
		{
			_ds.LineClasses[i]["TReadOnly"] = 1;
		}
		_ds.LineClasses.Columns["TS_LINE_CLASS_IS_DISABLED"].DefaultValue = false;
		_ds.LineClasses.Columns["TS_LINE_CLASS_IS_EDITABLE"].DefaultValue = true;
		_ds.LineClasses.Columns["TS_LINE_CLASS_NEED_APPROVAL"].DefaultValue = false;
		_ds.LineClasses.TS_LINE_CLASS_MULTILINEColumn.DefaultValue = false;
		DePivotDepartments(_ds);
		_ds.AcceptChanges();
	}

	private void DePivotDepartments(TimesheetLineClassDataSet lcDs)
	{
		(from row in lcDs.Departments.OfType<TimesheetLineClassDataSet.DepartmentsRow>()
			group row by row.TS_LINE_CLASS_UID).Apply(delegate(IGrouping<Guid, TimesheetLineClassDataSet.DepartmentsRow> groupRow)
		{
			TimesheetLineClassDataSet.LineClassesRow lineClassesRow = lcDs.LineClasses.FindByTS_LINE_CLASS_UID(groupRow.Key);
			if (lineClassesRow != null)
			{
				List<Guid> curList = new List<Guid>();
				groupRow.Apply(delegate(TimesheetLineClassDataSet.DepartmentsRow deptRow)
				{
					curList.Add(deptRow.TS_LINE_CLASS_DEPARTMENT_UID);
				});
				lineClassesRow["Department"] = curList;
			}
		});
	}

	private IEnumerable<Update> PopulateFromJson(string changesJson)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		return Populate(GridSerializer.GetChangesFromJson<Guid>(changesJson, (IEnumerable<Type>)null, (ObjectBuilderFromSerialized)delegate(string propTypeId, string serializedValue, out object createdObject)
		{
			return ProjectGridSerializerPopulator.TryBuildObjectFromPropTypeIdAndSerializedValue(propTypeId, serializedValue, out createdObject);
		}, (CellPropTypeIdRetriever)((object recordKey, string fieldKey) => ConversionType.String.ToString())));
	}

	private IEnumerable<Update> Populate(IEnumerable<Change> changes)
	{
		Dictionary<int, Change> dictionary = changes.ToDictionary((Change chg) => chg.ChangeNumber);
		if (changes.Count() > dictionary.Count)
		{
			throw new InvalidOperationException("tried to add a change when there was already one with the same key present in the list.");
		}
		return new SortedList<int, Change>(dictionary).Values.GetUpdates();
	}

	private void ProcessUpdates()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Invalid comparison between Unknown and I4
		IEnumerable<Update> enumerable = PopulateFromJson(_gridChanges.Value);
		foreach (Update item in enumerable)
		{
			if ((int)item.Type == 0)
			{
				TimesheetLineClassDataSet.LineClassesRow lineClassesRow = _ds.LineClasses.NewLineClassesRow();
				lineClassesRow.TS_LINE_CLASS_UID = (Guid)item.RecordKey;
				lineClassesRow.TS_LINE_CLASS_ALWAYS_DISPLAY = false;
				lineClassesRow.TS_LINE_CLASS_IS_DISABLED = false;
				lineClassesRow.TS_LINE_CLASS_MULTILINE = false;
				lineClassesRow.SetTS_LINE_CLASS_NAMENull();
				lineClassesRow.TS_LINE_CLASS_NEED_APPROVAL = false;
				lineClassesRow.TS_LINE_CLASS_TYPE = 1;
				_ds.LineClasses.AddLineClassesRow(lineClassesRow);
			}
			else
			{
				if ((int)item.Type != 2)
				{
					continue;
				}
				PropUpdate val = (PropUpdate)(object)((item is PropUpdate) ? item : null);
				TimesheetLineClassDataSet.LineClassesRow lineClass = _ds.LineClasses.FindByTS_LINE_CLASS_UID((Guid)item.RecordKey);
				if (val.FieldKey == "Department")
				{
					PSUtility.DeserializeObjectFromJson<HashSet<Guid>>((string)val.NewProp.DataValue, null, out var deptUids);
					(from row in _ds.Departments.Rows.OfType<TimesheetLineClassDataSet.DepartmentsRow>()
						where row.RowState != DataRowState.Deleted && row.TS_LINE_CLASS_UID == lineClass.TS_LINE_CLASS_UID && !deptUids.Contains(row.TS_LINE_CLASS_DEPARTMENT_UID)
						select row).ToList().Apply(delegate(TimesheetLineClassDataSet.DepartmentsRow row)
					{
						row.Delete();
					});
					HashSet<Guid> existingDepts = (from row in _ds.Departments.Rows.OfType<TimesheetLineClassDataSet.DepartmentsRow>()
						where row.RowState != DataRowState.Deleted && row.TS_LINE_CLASS_UID == lineClass.TS_LINE_CLASS_UID
						select row.TS_LINE_CLASS_DEPARTMENT_UID).ToSet();
					deptUids.Where((Guid deptUid) => !existingDepts.Contains(deptUid)).Apply(delegate(Guid deptUid)
					{
						_ds.Departments.AddDepartmentsRow(lineClass.TS_LINE_CLASS_UID, deptUid);
					});
				}
				else
				{
					lineClass[val.FieldKey] = val.NewProp.DataValue;
				}
			}
		}
		HashSet<Guid> validDepartments = _lookupTableInfo.Lookup.Select((LookupTypeItem val2) => (Guid)val2.Value).ToSet();
		(from row in _ds.Departments.Rows.OfType<TimesheetLineClassDataSet.DepartmentsRow>()
			where row.RowState == DataRowState.Unchanged && !validDepartments.Contains(row.TS_LINE_CLASS_DEPARTMENT_UID)
			select row).Apply(delegate(TimesheetLineClassDataSet.DepartmentsRow row)
		{
			row.Delete();
		});
	}

	protected void OnClickSave(object sender, CommandEventArgs e)
	{
		_ds.LineClasses.Columns.Remove("Department");
		_ds.LineClasses.AcceptChanges();
		ProcessUpdates();
		if (IsValidGridData())
		{
			base.PjContext.TryPSITag(914515u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				string tS_LINE_CLASS_ORGANIZATION = string.Empty;
				foreach (TimesheetLineClassDataSet.LineClassesRow lineClass in _ds.LineClasses)
				{
					if (lineClass.RowState != DataRowState.Added && lineClass.TS_LINE_CLASS_ORGANIZATION != null && lineClass.TS_LINE_CLASS_ORGANIZATION.Length > 0)
					{
						tS_LINE_CLASS_ORGANIZATION = lineClass.TS_LINE_CLASS_ORGANIZATION;
						break;
					}
				}
				foreach (TimesheetLineClassDataSet.LineClassesRow lineClass2 in _ds.LineClasses)
				{
					if (lineClass2.RowState == DataRowState.Added)
					{
						lineClass2.TS_LINE_CLASS_ORGANIZATION = tS_LINE_CLASS_ORGANIZATION;
					}
				}
				TimesheetLineClassDataSet timesheetLineClassDataSet = (TimesheetLineClassDataSet)_ds.GetChanges();
				if (timesheetLineClassDataSet != null)
				{
					psi.AdminWebService.UpdateLineClasses(timesheetLineClassDataSet);
				}
				base.CallbackScript.Add(new RedirectPWAPageAction("Admin/Admin.aspx")
				{
					ExitScript = "g_SkipBeforeUnload = true;"
				});
			}, delegate(PSI psi, PSClientError errors)
			{
				if (errors.HasGeneralErrors)
				{
					AddPageError(GetLocalizedString("ADMIN_LINECLASS_ERROR_SAVE"));
				}
				else if (errors.HasDataSetErrors)
				{
					List<PSErrorInfo[]> errInfoList = new List<PSErrorInfo[]>();
					DataSet errorDataSet = errors.GetErrorDataSet("TimesheetLineClassDataSet", out errInfoList);
					AddPageError(GetLocalizedString("ADMIN_LINECLASS_ERROR_SAVE"));
					foreach (DataRow row in errorDataSet.Tables[0].Rows)
					{
						PSErrorInfo[] array = errInfoList[(int)row["ErrorIndex"]];
						foreach (PSErrorInfo pSErrorInfo in array)
						{
							if (pSErrorInfo.ErrId == PSErrorID.GeneralDuplicatedNames)
							{
								AddPageError(PJUtility.FormatString(GetLocalizedString("ADMIN_LINECLASS_ERROR_DUP"), row["TS_LINE_CLASS_NAME"]));
							}
						}
					}
				}
			}, () => false);
		}
		else
		{
			AddPageError(GetLocalizedString("ADMIN_LINECLASS_ERROR_SAVE"));
		}
	}

	private bool IsValidGridData()
	{
		TimesheetLineClassDataSet.LineClassesDataTable lineClasses = _ds.LineClasses;
		HashSet<string> hashSet = new HashSet<string>();
		for (int i = 0; i < lineClasses.Rows.Count; i++)
		{
			string text = lineClasses.Rows[i]["TS_LINE_CLASS_NAME"].ToString().Trim();
			if (hashSet.Contains(text))
			{
				AddPageError(GetLocalizedString("ADMIN_LINECLASS_ERROR_DUPLICATE_NAME") + text);
				return false;
			}
			hashSet.Add(text);
		}
		return true;
	}
}
