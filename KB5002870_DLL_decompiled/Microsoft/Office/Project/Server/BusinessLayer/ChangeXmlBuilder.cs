using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

public class ChangeXmlBuilder
{
	internal class CustomFieldInfo
	{
		public CustomField.Type Type { get; set; }

		public Guid Id { get; set; }

		public Guid? SecondaryId { get; set; }

		public string Name { get; set; }

		public bool IsLookup { get; set; }

		public bool IsMultiValue { get; set; }

		private CustomFieldInfo()
		{
		}

		public static CustomFieldInfo CreateFromData(StatusingDataSet data, Guid projectId, Guid fieldId)
		{
			DataRow dataRow = data.LocalCustomFieldMetadata.OfType<StatusingDataSet.LocalCustomFieldMetadataRow>().FirstOrDefault((StatusingDataSet.LocalCustomFieldMetadataRow r) => !r.IsMD_PROP_UID_SECONDARYNull() && r.PROJ_UID == projectId && r.MD_PROP_UID_SECONDARY == fieldId);
			if (dataRow == null)
			{
				dataRow = data.EnterpriseCustomFieldMetadata.OfType<StatusingDataSet.EnterpriseCustomFieldMetadataRow>().FirstOrDefault((StatusingDataSet.EnterpriseCustomFieldMetadataRow r) => !r.IsMD_PROP_UID_SECONDARYNull() && r.MD_PROP_UID_SECONDARY == fieldId);
			}
			if (dataRow != null)
			{
				CustomFieldInfo customFieldInfo = new CustomFieldInfo();
				customFieldInfo.Type = (CustomField.Type)(byte)dataRow["MD_PROP_TYPE_ENUM"];
				customFieldInfo.Id = (Guid)dataRow["MD_PROP_UID"];
				customFieldInfo.SecondaryId = (Guid?)((dataRow["MD_PROP_UID_SECONDARY"] != DBNull.Value) ? dataRow["MD_PROP_UID_SECONDARY"] : null);
				customFieldInfo.Name = (string)dataRow["MD_PROP_NAME"];
				customFieldInfo.IsLookup = !dataRow.IsNull("MD_LOOKUP_TABLE_UID");
				customFieldInfo.IsMultiValue = !dataRow.IsNull("MD_PROP_MAX_VALUES") && (int)dataRow["MD_PROP_MAX_VALUES"] > 1;
				return customFieldInfo;
			}
			return null;
		}
	}

	private const string _changesName = "Changes";

	private const string _projName = "Proj";

	private const string _idName = "ID";

	private const string _assnName = "Assn";

	private const string _resIdName = "ResID";

	private const string _changeName = "Change";

	private const string _periodChangeName = "PeriodChange";

	private const string _pidName = "PID";

	private const string _startName = "Start";

	private const string _endName = "End";

	private const string _taskName = "Task";

	private const string _simpleCustomFieldName = "SimpleCustomFieldChange";

	private const string _changeTypeName = "CustomFieldType";

	private const string _customFieldGuidName = "CustomFieldGuid";

	private const string _customFieldNameName = "CustomFieldName";

	private const string _costName = "Cost";

	private const string _dateName = "Date";

	private const string _finishDateName = "FinishDate";

	private const string _durationName = "Duration";

	private const string _flagName = "Flag";

	private const string _numberName = "Number";

	private const string _textName = "Text";

	private const string _lookupCustomFieldName = "LookupTableCustomFieldChange";

	private const string _isMultiValueName = "IsMultiValued";

	private const string _lookupValueName = "LookupTableValue";

	private const string _guidName = "Guid";

	private StatusingDataSet _data;

	private bool _isCurrentUser;

	private DateTime? _start;

	private DateTime? _end;

	private XDocument _document;

	private XElement _root;

	private Dictionary<string, uint> _assnPidMap;

	private Dictionary<string, uint> _taskPidMap;

	private Dictionary<Guid, XElement> _projectElements = new Dictionary<Guid, XElement>();

	public string Xml => _document.ToString(SaveOptions.DisableFormatting);

	public StatusingDataSet Data => _data;

	public bool HasChanges => _root.HasElements;

	public ChangeXmlBuilder(StatusingDataSet data, bool isCurrentUser, DateTime? start, DateTime? end)
	{
		_data = data;
		_isCurrentUser = isCurrentUser;
		_start = start;
		_end = end;
		_assnPidMap = new Dictionary<string, uint>();
		FillAssignmentsRowMap();
		_taskPidMap = new Dictionary<string, uint>();
		FillTasksRowMap();
		_root = new XElement("Changes");
		_document = new XDocument(_root);
		_projectElements = new Dictionary<Guid, XElement>();
		_data.Assignments.ColumnChanging += Assignments_ColumnChanging;
		_data.Assignments.AssignmentsRowDeleting += Assignments_AssignmentsRowDeleting;
		_data.AssnCustomFields.TableNewRow += AssnCustomFields_TableNewRow;
		_data.AssnCustomFields.AssnCustomFieldsRowDeleting += AssnCustomFields_AssnCustomFieldsRowDeleting;
		_data.AssnCustomFields.ColumnChanging += AssnCustomFields_ColumnChanging;
		_data.Tasks.ColumnChanging += Tasks_ColumnChanging;
		_data.Tasks.TasksRowDeleting += Tasks_TasksRowDeleting;
	}

	public void Reset(bool accept)
	{
		_projectElements.Clear();
		_root.RemoveAll();
		if (accept)
		{
			_data.AcceptChanges();
		}
		else
		{
			_data.RejectChanges();
		}
	}

	private void FillAssignmentsRowMap()
	{
		_assnPidMap.Add(_data.Assignments.ASSN_ACT_FINISHColumn.ColumnName, 251658257u);
		_assnPidMap.Add(_data.Assignments.ASSN_ACT_OVT_WORKColumn.ColumnName, 251658251u);
		_assnPidMap.Add(_data.Assignments.ASSN_ACT_STARTColumn.ColumnName, 251658256u);
		_assnPidMap.Add(_data.Assignments.ASSN_ACT_WORKColumn.ColumnName, 251658250u);
		_assnPidMap.Add(_data.Assignments.ASSN_FINISH_DATEColumn.ColumnName, 251658253u);
		_assnPidMap.Add(_data.Assignments.ASSN_IS_CONFIRMEDColumn.ColumnName, 251658295u);
		_assnPidMap.Add(_data.Assignments.ASSN_OVT_WORKColumn.ColumnName, 251658247u);
		_assnPidMap.Add(_data.Assignments.ASSN_PCT_WORK_COMPLETEColumn.ColumnName, 251658274u);
		_assnPidMap.Add(_data.Assignments.ASSN_REG_WORKColumn.ColumnName, 251658282u);
		_assnPidMap.Add(_data.Assignments.ASSN_REM_OVT_WORKColumn.ColumnName, 251658249u);
		_assnPidMap.Add(_data.Assignments.ASSN_REM_WORKColumn.ColumnName, 251658248u);
		_assnPidMap.Add(_data.Assignments.ASSN_START_DATEColumn.ColumnName, 251658252u);
		_assnPidMap.Add(_data.Assignments.ASSN_WORKColumn.ColumnName, 251658246u);
		_assnPidMap.Add(_data.Assignments.WASSN_COMMENTSColumn.ColumnName, 251658287u);
	}

	private void FillTasksRowMap()
	{
		_taskPidMap.Add(_data.Tasks.TASK_ACT_WORKColumn.ColumnName, 184549384u);
		_taskPidMap.Add(_data.Tasks.TASK_DEADLINEColumn.ColumnName, 184549394u);
		_taskPidMap.Add(_data.Tasks.TASK_DURColumn.ColumnName, 184549405u);
		_taskPidMap.Add(_data.Tasks.TASK_FINISH_DATEColumn.ColumnName, 184549387u);
		_taskPidMap.Add(_data.Tasks.TASK_NAMEColumn.ColumnName, 184549403u);
		_taskPidMap.Add(_data.Tasks.TASK_OVT_WORKColumn.ColumnName, 184549381u);
		_taskPidMap.Add(_data.Tasks.TASK_PCT_COMPColumn.ColumnName, 184549410u);
		_taskPidMap.Add(_data.Tasks.TASK_PCT_WORK_COMPColumn.ColumnName, 184549411u);
		_taskPidMap.Add(_data.Tasks.TASK_PHY_PCT_COMPColumn.ColumnName, 184549412u);
		_taskPidMap.Add(_data.Tasks.TASK_REG_WORKColumn.ColumnName, 184549415u);
		_taskPidMap.Add(_data.Tasks.TASK_REM_DURColumn.ColumnName, 184549407u);
		_taskPidMap.Add(_data.Tasks.TASK_REM_OVT_WORKColumn.ColumnName, 184549383u);
		_taskPidMap.Add(_data.Tasks.TASK_REM_WORKColumn.ColumnName, 184549382u);
		_taskPidMap.Add(_data.Tasks.TASK_RESUME_DATEColumn.ColumnName, 184549389u);
		_taskPidMap.Add(_data.Tasks.TASK_START_DATEColumn.ColumnName, 184549386u);
		_taskPidMap.Add(_data.Tasks.TASK_WORKColumn.ColumnName, 184549380u);
	}

	private XElement GetProject(Guid projectId)
	{
		if (!_projectElements.TryGetValue(projectId, out var value))
		{
			value = new XElement("Proj", new XAttribute("ID", projectId));
			_root.Add(value);
			_projectElements.Add(projectId, value);
		}
		return value;
	}

	private static XElement GetAssignment(XElement proj, StatusingDataSet.AssignmentsRow assnRow)
	{
		return proj.Elements("Assn").FirstOrDefault((XElement elem) => elem.Attributes("ID").Any((XAttribute attr) => (Guid)attr == assnRow.ASSN_UID));
	}

	private XElement AddAssignment(XElement proj, StatusingDataSet.AssignmentsRow assnRow)
	{
		XElement xElement = new XElement("Assn", new XAttribute("ID", assnRow.ASSN_UID));
		if (!_isCurrentUser)
		{
			xElement.Add(new XAttribute("ResID", assnRow.RES_UID));
		}
		proj.Add(xElement);
		return xElement;
	}

	private static IEnumerable<XElement> GetAssnPidElements(XElement assn, uint pid)
	{
		return from elem in assn.Elements()
			where elem.Attributes("PID").Any((XAttribute attr) => (uint)attr == pid)
			select elem;
	}

	private static XElement AddAssnChange(XElement assn, uint pid, object value)
	{
		XElement xElement = new XElement("Change", new XAttribute("PID", pid), value);
		assn.Add(xElement);
		return xElement;
	}

	private XElement AddAssnPeriodChange(XElement assn, uint pid, object value)
	{
		XElement xElement = new XElement("PeriodChange", new XAttribute("PID", pid), new XAttribute("Start", _start.Value), new XAttribute("End", _end.Value), value);
		assn.Add(xElement);
		return xElement;
	}

	private void Assignments_ColumnChanging(object sender, DataColumnChangeEventArgs e)
	{
		if (!_assnPidMap.ContainsKey(e.Column.ColumnName))
		{
			return;
		}
		StatusingDataSet.AssignmentsRow assignmentsRow = (StatusingDataSet.AssignmentsRow)e.Row;
		if (assignmentsRow.RowState != DataRowState.Detached)
		{
			uint num = _assnPidMap[e.Column.ColumnName];
			XElement project = GetProject(assignmentsRow.PROJ_UID);
			XElement xElement = GetAssignment(project, assignmentsRow);
			if (xElement == null)
			{
				xElement = AddAssignment(project, assignmentsRow);
			}
			else
			{
				GetAssnPidElements(xElement, num).Remove();
			}
			if (_start.HasValue && _end.HasValue && (251658250 == num || 251658251 == num))
			{
				AddAssnPeriodChange(xElement, num, e.ProposedValue);
			}
			else
			{
				AddAssnChange(xElement, num, e.ProposedValue);
			}
		}
	}

	private void Assignments_AssignmentsRowDeleting(object sender, StatusingDataSet.AssignmentsRowChangeEvent e)
	{
		XElement project = GetProject(e.Row.PROJ_UID);
		GetAssignment(project, e.Row)?.Remove();
	}

	private static XElement GetAssnSimpleCustomFieldChange(XElement assn, Guid mdPropUid)
	{
		return assn.Elements("SimpleCustomFieldChange").FirstOrDefault((XElement elem) => elem.Attributes("CustomFieldGuid").Any((XAttribute attr) => (Guid)attr == mdPropUid));
	}

	private static XElement AddAssnSimpleCustomFieldChange(XElement assn, CustomFieldInfo field, object value)
	{
		string fieldChangeType = GetFieldChangeType(field.Type);
		XElement xElement = new XElement("SimpleCustomFieldChange", new XAttribute("CustomFieldType", fieldChangeType), new XAttribute("CustomFieldGuid", field.SecondaryId.HasValue ? field.SecondaryId.Value : field.Id), new XAttribute("CustomFieldName", field.Name), value);
		assn.Add(xElement);
		return xElement;
	}

	private static XElement GetAssnLookupTableCustomFieldChange(XElement assn, Guid mdPropUid)
	{
		return assn.Elements("LookupTableCustomFieldChange").FirstOrDefault((XElement elem) => elem.Attributes("CustomFieldGuid").Any((XAttribute attr) => (Guid)attr == mdPropUid));
	}

	private static XElement AddAssnLookupTableCustomFieldChange(XElement assn, CustomFieldInfo field, StatusingDataSet.AssnCustomFieldsRow valueRow)
	{
		XElement xElement = GetAssnLookupTableCustomFieldChange(assn, valueRow.MD_PROP_UID);
		if (xElement == null)
		{
			xElement = new XElement("LookupTableCustomFieldChange", new XAttribute("IsMultiValued", field.IsMultiValue ? "1" : "0"), new XAttribute("CustomFieldType", GetFieldChangeType(field.Type)), new XAttribute("CustomFieldGuid", field.SecondaryId.HasValue ? field.SecondaryId.Value : field.Id), new XAttribute("CustomFieldName", field.Name));
			assn.Add(xElement);
		}
		return xElement;
	}

	private static XElement AddAssnLookupTableValue(XElement lookup, Guid code)
	{
		XElement xElement = new XElement("LookupTableValue", new XAttribute("Guid", code));
		lookup.Add(xElement);
		return xElement;
	}

	private IEnumerable<XElement> GetOtherAssnLookupValues(StatusingDataSet.AssignmentsRow assnRow, StatusingDataSet.AssnCustomFieldsRow valueRow)
	{
		return from r in _data.AssnCustomFields.OfType<StatusingDataSet.AssnCustomFieldsRow>()
			where r.RowState != DataRowState.Deleted && r.PROJ_UID == assnRow.PROJ_UID && r.ASSN_UID == assnRow.ASSN_UID && r.MD_PROP_UID == valueRow.MD_PROP_UID && !r.IsCODE_VALUENull() && (valueRow.IsCODE_VALUENull() || r.CODE_VALUE != valueRow.CODE_VALUE)
			select new XElement("LookupTableValue", new XAttribute("Guid", r.CODE_VALUE));
	}

	private void AssnCustomFields_TableNewRow(object sender, DataTableNewRowEventArgs e)
	{
		StatusingDataSet.AssnCustomFieldsRow assnCustomFieldsRow = (StatusingDataSet.AssnCustomFieldsRow)e.Row;
		StatusingDataSet.AssignmentsRow assignmentsRow = _data.Assignments.FindByASSN_UID(assnCustomFieldsRow.ASSN_UID);
		CustomFieldInfo customFieldInfo = CustomFieldInfo.CreateFromData(_data, assignmentsRow.PROJ_UID, assnCustomFieldsRow.MD_PROP_UID);
		XElement project = GetProject(assignmentsRow.PROJ_UID);
		XElement xElement = GetAssignment(project, assignmentsRow);
		if (xElement == null)
		{
			xElement = AddAssignment(project, assignmentsRow);
		}
		else
		{
			GetAssnSimpleCustomFieldChange(xElement, assnCustomFieldsRow.MD_PROP_UID)?.Remove();
			if (!customFieldInfo.IsMultiValue)
			{
				GetAssnLookupTableCustomFieldChange(xElement, assnCustomFieldsRow.MD_PROP_UID)?.Remove();
			}
		}
		if (customFieldInfo.IsLookup)
		{
			XElement lookup = AddAssnLookupTableCustomFieldChange(xElement, customFieldInfo, assnCustomFieldsRow);
			AddAssnLookupTableValue(lookup, assnCustomFieldsRow.CODE_VALUE);
		}
		else
		{
			AddAssnSimpleCustomFieldChange(xElement, customFieldInfo, GetSimpleFieldValue(assnCustomFieldsRow, customFieldInfo));
		}
	}

	private void AssnCustomFields_AssnCustomFieldsRowDeleting(object sender, StatusingDataSet.AssnCustomFieldsRowChangeEvent e)
	{
		StatusingDataSet.AssnCustomFieldsRow valueRow = e.Row;
		StatusingDataSet.AssignmentsRow assignmentsRow = _data.Assignments.FindByASSN_UID(valueRow.ASSN_UID);
		CustomFieldInfo customFieldInfo = CustomFieldInfo.CreateFromData(_data, assignmentsRow.PROJ_UID, valueRow.MD_PROP_UID);
		XElement project = GetProject(assignmentsRow.PROJ_UID);
		XElement assignment = GetAssignment(project, assignmentsRow);
		if (assignment == null)
		{
			if (customFieldInfo.IsMultiValue)
			{
				IEnumerable<XElement> otherAssnLookupValues = GetOtherAssnLookupValues(assignmentsRow, valueRow);
				if (otherAssnLookupValues.Any())
				{
					assignment = AddAssignment(project, assignmentsRow);
					XElement xElement = AddAssnLookupTableCustomFieldChange(assignment, customFieldInfo, valueRow);
					xElement.Add(otherAssnLookupValues);
				}
			}
		}
		else if (customFieldInfo.IsLookup)
		{
			XElement assnLookupTableCustomFieldChange = GetAssnLookupTableCustomFieldChange(assignment, valueRow.MD_PROP_UID);
			(from elem in assnLookupTableCustomFieldChange.Elements("LookupTableValue")
				where elem.Attributes("Guid").Any((XAttribute attr) => (Guid)attr == valueRow.CODE_VALUE)
				select elem).Remove();
			if (!assnLookupTableCustomFieldChange.Elements("LookupTableValue").Any())
			{
				assnLookupTableCustomFieldChange.Remove();
			}
		}
		else
		{
			GetAssnSimpleCustomFieldChange(assignment, valueRow.MD_PROP_UID)?.Remove();
		}
	}

	private void AssnCustomFields_ColumnChanging(object sender, DataColumnChangeEventArgs e)
	{
		StatusingDataSet.AssnCustomFieldsRow assnCustomFieldsRow = (StatusingDataSet.AssnCustomFieldsRow)e.Row;
		StatusingDataSet.AssignmentsRow assignmentsRow = _data.Assignments.FindByASSN_UID(assnCustomFieldsRow.ASSN_UID);
		CustomFieldInfo customFieldInfo = CustomFieldInfo.CreateFromData(_data, assignmentsRow.PROJ_UID, assnCustomFieldsRow.MD_PROP_UID);
		if (e.Column.ColumnName != GetFieldValueColumnName(customFieldInfo))
		{
			return;
		}
		XElement project = GetProject(assignmentsRow.PROJ_UID);
		XElement xElement = GetAssignment(project, assignmentsRow);
		if (xElement == null)
		{
			xElement = AddAssignment(project, assignmentsRow);
		}
		else
		{
			GetAssnSimpleCustomFieldChange(xElement, assnCustomFieldsRow.MD_PROP_UID)?.Remove();
			if (!customFieldInfo.IsMultiValue)
			{
				GetAssnLookupTableCustomFieldChange(xElement, assnCustomFieldsRow.MD_PROP_UID)?.Remove();
			}
		}
		if (customFieldInfo.IsLookup)
		{
			XElement xElement2 = GetAssnLookupTableCustomFieldChange(xElement, assnCustomFieldsRow.MD_PROP_UID);
			if (xElement2 == null)
			{
				xElement2 = AddAssnLookupTableCustomFieldChange(xElement, customFieldInfo, assnCustomFieldsRow);
			}
			else
			{
				xElement2.Elements().Remove();
			}
			xElement2.Add(GetOtherAssnLookupValues(assignmentsRow, assnCustomFieldsRow));
			AddAssnLookupTableValue(xElement2, (Guid)e.ProposedValue);
		}
		else
		{
			AddAssnSimpleCustomFieldChange(xElement, customFieldInfo, e.ProposedValue);
		}
	}

	private static string GetFieldChangeType(CustomField.Type type)
	{
		string result = null;
		switch (type)
		{
		case CustomField.Type.COST:
			result = "Cost";
			break;
		case CustomField.Type.DATE:
			result = "Date";
			break;
		case CustomField.Type.DURATION:
			result = "Duration";
			break;
		case CustomField.Type.FINISHDATE:
			result = "FinishDate";
			break;
		case CustomField.Type.FLAG:
			result = "Flag";
			break;
		case CustomField.Type.NUMBER:
			result = "Number";
			break;
		case CustomField.Type.TEXT:
			result = "Text";
			break;
		}
		return result;
	}

	private static object GetSimpleFieldValue(StatusingDataSet.AssnCustomFieldsRow valueRow, CustomFieldInfo field)
	{
		string fieldValueColumnName = GetFieldValueColumnName(field);
		if (!valueRow.IsNull(fieldValueColumnName))
		{
			return valueRow[fieldValueColumnName];
		}
		return null;
	}

	private static string GetFieldValueColumnName(CustomFieldInfo field)
	{
		string text = null;
		if (field.IsLookup)
		{
			return "CODE_VALUE";
		}
		return field.Type switch
		{
			CustomField.Type.DATE => "DATE_VALUE", 
			CustomField.Type.DURATION => "DUR_VALUE", 
			CustomField.Type.FINISHDATE => "DATE_VALUE", 
			CustomField.Type.FLAG => "FLAG_VALUE", 
			CustomField.Type.NUMBER => "NUM_VALUE", 
			CustomField.Type.TEXT => "TEXT_VALUE", 
			_ => throw new NotImplementedException(), 
		};
	}

	private static XElement GetTask(XElement proj, StatusingDataSet.TasksRow taskRow)
	{
		return proj.Elements("Task").FirstOrDefault((XElement elem) => elem.Attributes("ID").Any((XAttribute attr) => (Guid)attr == taskRow.TASK_UID));
	}

	private static XElement AddTask(XElement proj, StatusingDataSet.TasksRow taskRow)
	{
		XElement xElement = new XElement("Task", new XAttribute("ID", taskRow.TASK_UID));
		proj.Add(xElement);
		return xElement;
	}

	private static IEnumerable<XElement> GetTaskPidElements(XElement task, uint pid)
	{
		return from elem in task.Elements()
			where elem.Attributes("PID").Any((XAttribute attr) => (uint)attr == pid)
			select elem;
	}

	private static void AddTaskChange(XElement task, uint pid, object value)
	{
		task.Add(new XElement("Change", new XAttribute("PID", pid), value));
	}

	private void Tasks_ColumnChanging(object sender, DataColumnChangeEventArgs e)
	{
		if (!_taskPidMap.ContainsKey(e.Column.ColumnName))
		{
			return;
		}
		StatusingDataSet.TasksRow tasksRow = (StatusingDataSet.TasksRow)e.Row;
		if (tasksRow.RowState != DataRowState.Detached)
		{
			uint pid = _taskPidMap[e.Column.ColumnName];
			XElement project = GetProject(tasksRow.PROJ_UID);
			XElement xElement = GetTask(project, tasksRow);
			if (xElement == null)
			{
				xElement = AddTask(project, tasksRow);
			}
			else
			{
				GetTaskPidElements(xElement, pid).Remove();
			}
			AddTaskChange(xElement, pid, e.ProposedValue);
		}
	}

	private void Tasks_TasksRowDeleting(object sender, StatusingDataSet.TasksRowChangeEvent e)
	{
		XElement project = GetProject(e.Row.PROJ_UID);
		GetTask(project, e.Row)?.Remove();
	}
}
