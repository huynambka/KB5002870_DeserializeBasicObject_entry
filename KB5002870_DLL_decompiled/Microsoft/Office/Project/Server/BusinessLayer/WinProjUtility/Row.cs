using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

[Serializable]
internal class Row
{
	internal enum RowType
	{
		New,
		Updated,
		Deleted
	}

	private Guid _guid;

	private Dictionary<string, Column> _columns;

	private ContainerID _cntrID;

	private RowType _rowType;

	[NonSerialized]
	private WinProjDal _winProjDal;

	private DateTime _lastSavedTime;

	private int _modRevCounter;

	private Guid _projectGuid;

	[NonSerialized]
	private WinProjTraceContext _wpTraceContext;

	internal Guid Guid
	{
		get
		{
			return _guid;
		}
		set
		{
			_guid = value;
		}
	}

	internal ContainerID ContainerID
	{
		get
		{
			return _cntrID;
		}
		set
		{
			_cntrID = value;
		}
	}

	internal Row(WinProjTraceContext wpTraceContext, ContainerID cntrID, Guid guid, RowType rowType, WinProjDal winProjDal, DateTime lastSavedTime, int modRevCounter, Guid projectGuid)
	{
		_wpTraceContext = wpTraceContext;
		_cntrID = cntrID;
		_guid = guid;
		_rowType = rowType;
		_winProjDal = winProjDal;
		_lastSavedTime = lastSavedTime;
		_modRevCounter = modRevCounter;
		_columns = new Dictionary<string, Column>();
		_projectGuid = projectGuid;
	}

	public void SetContext(WinProjTraceContext wpTraceContext, WinProjDal winProjDal)
	{
		_wpTraceContext = wpTraceContext;
		_winProjDal = winProjDal;
	}

	public void AddDataRowToTable(DataTable table, int trackingMode)
	{
		DataRow dataRow = table.NewRow();
		ContainerInfo containerInfo = Metadata.GetContainerInfo(_cntrID);
		dataRow[containerInfo.GuidColName] = _guid;
		dataRow["CREATED_DATE"] = _lastSavedTime;
		dataRow["CREATED_REV_COUNTER"] = _modRevCounter;
		dataRow["MOD_DATE"] = _lastSavedTime;
		dataRow["MOD_REV_COUNTER"] = _modRevCounter;
		dataRow["PROJ_UID"] = _projectGuid;
		if (_cntrID == ContainerID.Assignment)
		{
			dataRow["ASSN_TD_MOD_DATE"] = _lastSavedTime;
			dataRow["ASSN_TD_MOD_COUNTER"] = _modRevCounter;
			dataRow["WASSN_UPDATE_TRACKING_MODE"] = trackingMode;
			dataRow["WASSN_CURRENT_TRACKING_MODE"] = trackingMode;
		}
		else if (_cntrID == ContainerID.Task)
		{
			dataRow["TASK_TD_MOD_DATE"] = _lastSavedTime;
			dataRow["TASK_TD_MOD_COUNTER"] = _modRevCounter;
			dataRow["TASK_PUBLISHED_UID"] = _guid;
		}
		foreach (KeyValuePair<string, Column> column in _columns)
		{
			dataRow[column.Key] = column.Value.Value;
		}
		foreach (DataColumn column2 in table.Columns)
		{
			if (dataRow.IsNull(column2))
			{
				if (column2.DefaultValue != DBNull.Value)
				{
					dataRow[column2] = column2.DefaultValue;
				}
				else if (!column2.AllowDBNull && column2.DataType == typeof(Guid))
				{
					dataRow[column2] = Guid.Empty;
				}
			}
		}
		table.Rows.Add(dataRow);
	}

	internal void AddColumn(Column col)
	{
		_columns[col.ColumnName] = col;
	}

	internal void RemoveColumn(Column col)
	{
		_columns.Remove(col.ColumnName);
	}

	internal void RemoveColumn(string colName)
	{
		_columns.Remove(colName);
	}

	internal Column GetColumn(string colName)
	{
		if (!HasColumn(colName))
		{
			return null;
		}
		return _columns[colName];
	}

	internal bool HasColumn(string colName)
	{
		return _columns.ContainsKey(colName);
	}

	internal RowType GetRowType()
	{
		return _rowType;
	}

	internal void SetRowType(RowType rowType)
	{
		_rowType = rowType;
	}

	internal SProcCommand Process()
	{
		return _cntrID switch
		{
			ContainerID.Calendar => ProcessCalendarRow(), 
			ContainerID.Project => ProcessProjectRow(), 
			ContainerID.Resource => ProcessResourceRow(), 
			ContainerID.Task => ProcessTaskRow(), 
			ContainerID.Assignment => ProcessAssignmentRow(), 
			ContainerID.EnterpriseAssignment => ProcessEnterpriseAssignmentRow(), 
			ContainerID.EnterpriseCalendar => ProcessEnterpriseCalendarRow(), 
			ContainerID.Link => ProcessLinkRow(), 
			ContainerID.LookupTableStructure => ProcessLookupTableStructureRow(), 
			ContainerID.EditDB => ProcessFrontEndRow(ContainerID.EditDB), 
			ContainerID.Map => ProcessFrontEndRow(ContainerID.Map), 
			ContainerID.UDM => ProcessFrontEndRow(ContainerID.UDM), 
			ContainerID.VBA => ProcessFrontEndRow(ContainerID.VBA), 
			ContainerID.Table => ProcessFrontEndRow(ContainerID.Table), 
			ContainerID.View => ProcessFrontEndRow(ContainerID.View), 
			ContainerID.Filter => ProcessFrontEndRow(ContainerID.Filter), 
			ContainerID.Report => ProcessFrontEndRow(ContainerID.Report), 
			ContainerID.Group => ProcessFrontEndRow(ContainerID.Group), 
			ContainerID.Commandbar => ProcessFrontEndRow(ContainerID.Commandbar), 
			ContainerID.CustomField => ProcessCustomFieldRow(), 
			ContainerID.LookupTable => ProcessLookupTableRow(), 
			ContainerID.LookupTableMask => ProcessLookupTableMaskRow(), 
			ContainerID.Drawing => ProcessFrontEndRow(ContainerID.Drawing), 
			_ => throw new Exception("Cannot process row for unknown container " + _cntrID), 
		};
	}

	private List<SProcCommand.Parameter> CreateNewParamList(ICollection columns)
	{
		List<SProcCommand.Parameter> list = new List<SProcCommand.Parameter>();
		ContainerInfo containerInfo = Metadata.GetContainerInfo(_cntrID);
		list.Add(new SProcCommand.Parameter(containerInfo.GuidParamName, _guid, DbType.Guid));
		list.Add(new SProcCommand.Parameter("@CREATED_DATE", _lastSavedTime, DbType.DateTime));
		list.Add(new SProcCommand.Parameter("@CREATED_REV_COUNTER", _modRevCounter, DbType.Int32));
		list.Add(new SProcCommand.Parameter("@MOD_DATE", _lastSavedTime, DbType.DateTime));
		list.Add(new SProcCommand.Parameter("@MOD_REV_COUNTER", _modRevCounter, DbType.Int32));
		foreach (Column column in columns)
		{
			list.Add(new SProcCommand.Parameter(column.ParamName, column.Value, column.DbType));
		}
		return list;
	}

	private List<SProcCommand.Parameter> CreateUpdatedParamList(ICollection columns, StringBuilder updateStr, bool addProjectGuid)
	{
		List<SProcCommand.Parameter> list = new List<SProcCommand.Parameter>();
		ContainerInfo containerInfo = Metadata.GetContainerInfo(_cntrID);
		list.Add(new SProcCommand.Parameter(containerInfo.GuidParamName, _guid, DbType.Guid));
		if (addProjectGuid)
		{
			ContainerInfo containerInfo2 = Metadata.GetContainerInfo(ContainerID.Project);
			list.Add(new SProcCommand.Parameter(containerInfo2.GuidParamName, _projectGuid, DbType.Guid));
		}
		list.Add(new SProcCommand.Parameter("@MOD_DATE", _lastSavedTime, DbType.DateTime));
		list.Add(new SProcCommand.Parameter("@MOD_REV_COUNTER", _modRevCounter, DbType.Int32));
		updateStr.Append("MOD_DATE");
		updateStr.Append(" = ");
		updateStr.Append("@MOD_DATE");
		updateStr.Append(", ");
		updateStr.Append("MOD_REV_COUNTER");
		updateStr.Append(" = ");
		updateStr.Append("@MOD_REV_COUNTER");
		foreach (Column column in columns)
		{
			list.Add(new SProcCommand.Parameter(column.ParamName, column.Value, column.DbType));
			updateStr.Append(", ");
			updateStr.Append(column.ColumnName);
			updateStr.Append(" = ");
			updateStr.Append(column.ParamName);
		}
		return list;
	}

	private SProcCommand ProcessNewRow(ICollection columns, string spName, bool addProjectGuid)
	{
		List<SProcCommand.Parameter> list = CreateNewParamList(columns);
		if (addProjectGuid)
		{
			ContainerInfo containerInfo = Metadata.GetContainerInfo(ContainerID.Project);
			list.Add(new SProcCommand.Parameter(containerInfo.GuidParamName, _projectGuid, DbType.Guid));
		}
		return new SProcCommand(spName, list);
	}

	private SProcCommand ProcessUpdatedRow(ICollection columns, string updateCmdPrefix, string updateCmdSuffix, bool addProjectGuid)
	{
		StringBuilder stringBuilder = new StringBuilder(updateCmdPrefix);
		List<SProcCommand.Parameter> list = CreateUpdatedParamList(columns, stringBuilder, addProjectGuid);
		stringBuilder.Append(updateCmdSuffix);
		list.Insert(0, new SProcCommand.Parameter("@stmt", stringBuilder.ToString(), DbType.String));
		return new SProcCommand("sp_executesql", list);
	}

	private SProcCommand ProcessDeletedRow(string deleteSPName, ContainerID cntrId)
	{
		List<SProcCommand.Parameter> list = new List<SProcCommand.Parameter>();
		ContainerInfo containerInfo = Metadata.GetContainerInfo(_cntrID);
		ContainerInfo containerInfo2 = Metadata.GetContainerInfo(ContainerID.Project);
		Column column2 = _columns["UIDS"];
		list.Add(new SProcCommand.Parameter(column2.ParamName, column2.Value, DbType.Binary));
		list.Add(new SProcCommand.Parameter(containerInfo2.GuidParamName, _projectGuid, DbType.Guid));
		list.Add(new SProcCommand.Parameter("@DELETED_DATE", _lastSavedTime, DbType.DateTime));
		list.Add(new SProcCommand.Parameter("@DELETED_REV_COUNTER", _modRevCounter, DbType.Int32));
		if (containerInfo is FrontEndContainerInfo)
		{
			list.Add(new SProcCommand.Parameter("@MD_ENT_TYPE_UID", containerInfo.EntityTypeGuid, DbType.Guid));
		}
		return new SProcCommand(deleteSPName, list);
	}

	private SProcCommand ProcessFrontEndRow(ContainerID cntrId)
	{
		return _rowType switch
		{
			RowType.New => ProcessNewRow(_columns.Values, "MSP_WINPROJ_CREATE_PROJECT_FRONT_END", addProjectGuid: true), 
			RowType.Updated => ProcessUpdatedRow(_columns.Values, _winProjDal.SQL_UpdatePrefix("MSP_PROJECT_FRONT_END"), " WHERE PFE_UID = @PFE_UID AND PROJ_UID = @PROJ_UID", addProjectGuid: true), 
			RowType.Deleted => ProcessDeletedRow("MSP_WINPROJ_DELETE_PROJECT_FRONT_ENDS", cntrId), 
			_ => throw new Exception("Unknown row type"), 
		};
	}

	private SProcCommand ProcessCalendarRow()
	{
		return _rowType switch
		{
			RowType.New => ProcessNewRow(_columns.Values, "MSP_WINPROJ_CREATE_PROJECT_CALENDAR", addProjectGuid: true), 
			RowType.Updated => ProcessUpdatedRow(_columns.Values, _winProjDal.SQL_UpdatePrefix("MSP_PROJECT_CALENDARS"), " WHERE CAL_UID = @CAL_UID AND PROJ_UID = @PROJ_UID", addProjectGuid: true), 
			RowType.Deleted => ProcessDeletedRow("MSP_WINPROJ_DELETE_PROJECT_CALENDARS", ContainerID.Calendar), 
			_ => throw new Exception("Unknown row type"), 
		};
	}

	private SProcCommand ProcessEnterpriseCalendarRow()
	{
		switch (_rowType)
		{
		case RowType.New:
		{
			Column column2 = GetColumn("CAL_IS_BASE_CAL");
			if (column2 == null || !(bool)column2.Value)
			{
				if (_wpTraceContext.ShouldTraceVerbose)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959800181u, _wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, _wpTraceContext.GetTraceMessage("Ignoring non-base calendar"));
				}
				return null;
			}
			_columns.Remove("CAL_IS_ENTERPRISE_CAL");
			_columns.Remove("CAL_ENT_UID");
			return ProcessNewRow(_columns.Values, "MSP_WINPROJ_CREATE_ENTERPRISE_BASE_CALENDAR", addProjectGuid: false);
		}
		case RowType.Updated:
			throw new Exception("Cannot update enterprise calendars");
		case RowType.Deleted:
			throw new Exception("Cannot delete enterprise calendars");
		default:
			throw new Exception("Unknown row type");
		}
	}

	private SProcCommand ProcessProjectRow()
	{
		return _rowType switch
		{
			RowType.New => ProcessNewProjectRow(), 
			RowType.Updated => ProcessUpdatedProjectRow(), 
			RowType.Deleted => throw new Exception("Cannot delete project using the project data format"), 
			_ => throw new Exception("Unknown row type"), 
		};
	}

	private SProcCommand ProcessNewProjectRow()
	{
		return ProcessNewRow(_columns.Values, "MSP_WINPROJ_CREATE_PROJECT", addProjectGuid: false);
	}

	private SProcCommand ProcessUpdatedProjectRow()
	{
		return ProcessUpdatedRow(_columns.Values, _winProjDal.SQL_UpdatePrefix("MSP_PROJECTS"), " WHERE PROJ_UID = @PROJ_UID", addProjectGuid: false);
	}

	private SProcCommand ProcessResourceRow()
	{
		return _rowType switch
		{
			RowType.New => ProcessNewRow(_columns.Values, "MSP_WINPROJ_CREATE_PROJECT_RESOURCE", addProjectGuid: true), 
			RowType.Updated => ProcessUpdatedRow(_columns.Values, _winProjDal.SQL_UpdatePrefix("MSP_PROJECT_RESOURCES"), " WHERE RES_UID = @RES_UID AND PROJ_UID = @PROJ_UID", addProjectGuid: true), 
			RowType.Deleted => ProcessDeletedRow("MSP_WINPROJ_DELETE_PROJECT_RESOURCES", ContainerID.Resource), 
			_ => throw new Exception("Unknown row type"), 
		};
	}

	private SProcCommand ProcessTaskRow()
	{
		return _rowType switch
		{
			RowType.New => ProcessNewRow(_columns.Values, "MSP_WINPROJ_CREATE_TASK", addProjectGuid: true), 
			RowType.Updated => ProcessUpdatedRow(_columns.Values, _winProjDal.SQL_UpdatePrefix("MSP_TASKS"), " WHERE TASK_UID = @TASK_UID AND PROJ_UID = @PROJ_UID", addProjectGuid: true), 
			RowType.Deleted => ProcessDeletedRow("MSP_WINPROJ_DELETE_TASKS", ContainerID.Task), 
			_ => throw new Exception("Unknown row type"), 
		};
	}

	private SProcCommand ProcessAssignmentRow()
	{
		return _rowType switch
		{
			RowType.New => ProcessNewRow(_columns.Values, "MSP_WINPROJ_CREATE_ASSIGNMENT", addProjectGuid: true), 
			RowType.Updated => ProcessUpdatedRow(_columns.Values, _winProjDal.SQL_UpdatePrefix("MSP_ASSIGNMENTS"), " ,WASSN_MGR_UPDATED = 1 WHERE ASSN_UID = @ASSN_UID AND PROJ_UID = @PROJ_UID", addProjectGuid: true), 
			RowType.Deleted => ProcessDeletedRow("MSP_WINPROJ_DELETE_ASSIGNMENTS", ContainerID.Assignment), 
			_ => throw new Exception("Unknown row type"), 
		};
	}

	private static SProcCommand ProcessEnterpriseAssignmentRow()
	{
		throw new Exception("Cannot save or delete SRA");
	}

	private SProcCommand ProcessLinkRow()
	{
		return _rowType switch
		{
			RowType.New => ProcessNewRow(_columns.Values, "MSP_WINPROJ_CREATE_LINK", addProjectGuid: true), 
			RowType.Updated => ProcessUpdatedRow(_columns.Values, _winProjDal.SQL_UpdatePrefix("MSP_LINKS"), " WHERE LINK_UID = @LINK_UID AND PROJ_UID = @PROJ_UID", addProjectGuid: true), 
			RowType.Deleted => ProcessDeletedRow("MSP_WINPROJ_DELETE_LINKS", ContainerID.Link), 
			_ => throw new Exception("Unknown row type"), 
		};
	}

	private SProcCommand ProcessCustomFieldRow()
	{
		return _rowType switch
		{
			RowType.New => ProcessNewRow(_columns.Values, "MSP_WINPROJ_CREATE_OR_UPDATE_LOCAL_CUSTOM_FIELD", addProjectGuid: true), 
			RowType.Updated => throw new Exception("Cannot update local custom fields"), 
			RowType.Deleted => throw new Exception("Cannot delete local custom fields"), 
			_ => throw new Exception("Unknown row type"), 
		};
	}

	private SProcCommand ProcessLookupTableRow()
	{
		return _rowType switch
		{
			RowType.New => ProcessNewRow(_columns.Values, "MSP_WINPROJ_CREATE_OR_UPDATE_PROJECT_LOOKUP_TABLE", addProjectGuid: true), 
			RowType.Updated => throw new Exception("Cannot update local lookup table"), 
			RowType.Deleted => throw new Exception("Cannot delete local lookup table"), 
			_ => throw new Exception("Unknown row type"), 
		};
	}

	private SProcCommand ProcessLookupTableStructureRow()
	{
		return _rowType switch
		{
			RowType.New => ProcessNewRow(_columns.Values, "MSP_WINPROJ_CREATE_PROJECT_LOOKUP_TABLE_STRUCTURE", addProjectGuid: true), 
			RowType.Updated => ProcessUpdatedRow(_columns.Values, _winProjDal.SQL_UpdatePrefix("MSP_PROJECT_LOOKUP_TABLE_STRUCTURES"), " WHERE LT_STRUCT_UID = @LT_STRUCT_UID AND PROJ_UID = @PROJ_UID", addProjectGuid: true), 
			RowType.Deleted => ProcessDeletedRow("MSP_WINPROJ_DELETE_PROJECT_LOOKUP_TABLE_STRUCTURES", ContainerID.LookupTableStructure), 
			_ => throw new Exception("Unknown row type"), 
		};
	}

	private SProcCommand ProcessLookupTableMaskRow()
	{
		return _rowType switch
		{
			RowType.New => ProcessNewRow(_columns.Values, "MSP_WINPROJ_CREATE_OR_UPDATE_PROJECT_LOOKUP_TABLE_MASK", addProjectGuid: true), 
			RowType.Updated => throw new Exception("Cannot update local lookup table mask"), 
			RowType.Deleted => throw new Exception("Cannot delete local lookup table mask"), 
			_ => throw new Exception("Unknown row type"), 
		};
	}
}
