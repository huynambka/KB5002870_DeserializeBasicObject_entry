using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class P12Deserializer
{
	private const string DummyLTStructTypeColName = "DummyLTStructType";

	private const string DummyLTStructTypeParamName = "@DummyLTStructType";

	private Guid _projGuid;

	private string _projName;

	private WinProjTraceContext _wpTraceContext;

	private DateTime _saveTime;

	private int _revRank;

	private int _modRevCounter;

	private MemoryStream _data;

	private BinaryReader _reader;

	private int _dataSize;

	private bool _isNew;

	private WinProjDal _winProjDal;

	private Dictionary<Guid, Dictionary<short, Dictionary<Property, object>>> _baselines = new Dictionary<Guid, Dictionary<short, Dictionary<Property, object>>>();

	private IWinProjSaveProcessor _saveProcessor;

	private WinProjSecurity _winProjSecurity;

	private Guid _sessionGuid;

	private Guid _checkOutByResUid;

	private string _sessionDescription;

	private bool _overwriteProject;

	private Dictionary<Guid, object> _projectsAllowed;

	private Guid _jobGuid;

	private Microsoft.Office.Project.Server.Library.Project.ProjectType _projectType;

	private Guid _projectOwnerGuid;

	private IWinProjProjectData _winProjProjectData;

	private string _winprojBuildNumber;

	private static List<string> baselinesColumnsToSkip = new List<string>
	{
		"PROJ_UID", "RES_UID", "TASK_UID", "ASSN_UID", "RB_BASE_NUM", "AB_BASE_NUM", "TB_BASE_NUM", "AB_BASE_CONTOUR_DATA", "TB_BASE_CONTOUR_DATA", "RB_BASE_CONTOUR_DATA",
		"TB_BASE_DUR_FMT", "TB_BASE_DUR_TXT", "TB_BASE_START_TXT", "TB_BASE_FINISH_TXT", "TB_BASE_FIXED_COST_ACCRUAL"
	};

	internal bool OverwriteProject
	{
		get
		{
			return _overwriteProject;
		}
		set
		{
			_overwriteProject = value;
		}
	}

	internal P12Deserializer(WinProjTraceContext wpTraceContext, Guid projGuid, string projName, bool isEGlobal, DateTime saveTime, int revRank, int modRevCounter, MemoryStream data, bool isNew, WinProjDal winProjDal, IWinProjSaveProcessor saveProcessor, Guid jobGuid, WinProjSecurity winProjSecurity, Guid sessionGuid, Guid checkOutByResUid, string sessionDescription, Microsoft.Office.Project.Server.Library.Project.ProjectType projectType, Guid projectOwnerGuid, BinaryReader reader, IWinProjProjectData winProjProjectData, string winprojBuildNumber)
	{
		_wpTraceContext = wpTraceContext;
		_projGuid = projGuid;
		_projName = projName;
		_saveTime = saveTime;
		_revRank = revRank;
		_modRevCounter = modRevCounter;
		_data = data;
		_reader = reader;
		_isNew = isNew;
		_winProjDal = winProjDal;
		_saveProcessor = saveProcessor;
		_winProjSecurity = winProjSecurity;
		_sessionGuid = sessionGuid;
		_checkOutByResUid = checkOutByResUid;
		_sessionDescription = sessionDescription;
		_jobGuid = jobGuid;
		_projectType = projectType;
		_projectOwnerGuid = projectOwnerGuid;
		_winProjProjectData = winProjProjectData;
		_winprojBuildNumber = winprojBuildNumber;
		if (_winProjSecurity == null)
		{
			_winProjSecurity = new WinProjSecurity(wpTraceContext);
		}
		_dataSize = (int)_data.Length;
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959799602u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Stream datasize = " + _dataSize));
		}
		Metadata.initialize(wpTraceContext.Context);
		_saveProcessor.NewBatch(winProjDal.Store);
	}

	internal P12StreamHeader ReadStreamHeader()
	{
		return P12StreamHeader.ReadFrom(_wpTraceContext, _data, _reader);
	}

	internal P12ContainerHeader ReadContainerHeader()
	{
		if (_reader.BaseStream.Position >= _dataSize)
		{
			throw new WinProjException(_wpTraceContext, "reader position is beyond the data size to read container header", PSErrorID.ActiveCacheInvalidDataFormat, "reader position is beyond the data size to read container header");
		}
		return P12ContainerHeader.ReadFrom(_wpTraceContext, _reader, _winProjProjectData);
	}

	internal void PreReadContainerData(P12ContainerHeader cntrHeader)
	{
		FlushDBChangesBatch();
		if (cntrHeader.HasCustomData)
		{
			ProcessCustomFieldValuesContainer(cntrHeader);
		}
		else if (cntrHeader.HasNewData)
		{
			OnProcessContainerNewDataBegin(cntrHeader);
		}
		else if (cntrHeader.HasUpdatedData)
		{
			OnProcessContainerUpdatedDataBegin(cntrHeader);
		}
		else if (cntrHeader.HasDeletedData)
		{
			OnProcessContainerDeletedDataBegin(cntrHeader);
		}
	}

	internal void PostReadContainerData(P12ContainerHeader cntrHeader)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PostReadContainerData - " + cntrHeader.ContainerID, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			FlushDBChangesBatch();
			if (!cntrHeader.HasCustomData)
			{
				if (cntrHeader.HasNewData)
				{
					OnProcessContainerNewDataEnd(cntrHeader);
				}
				else if (cntrHeader.HasUpdatedData)
				{
					OnProcessContainerUpdatedDataEnd(cntrHeader);
				}
				else if (cntrHeader.HasDeletedData)
				{
					OnProcessContainerDeletedDataEnd(cntrHeader);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void PreReadRow(P12ContainerHeader cntrHeader)
	{
	}

	internal void PostReadRow(P12ContainerHeader cntrHeader, Row row)
	{
		ContainerInfo containerInfo = cntrHeader.ContainerInfo;
		if (ContainerID.CustomField != containerInfo.ContainerID && IsNull(row.Guid))
		{
			throw new WinProjException(_wpTraceContext, "Row without a guid for container " + cntrHeader.ContainerID, PSErrorID.ActiveCacheInvalidDataFormat, "Row without a guid for container " + cntrHeader.ContainerID);
		}
		switch (containerInfo.ContainerID)
		{
		case ContainerID.CustomField:
		{
			row.SetRowType(Row.RowType.New);
			Column column4 = row.GetColumn("MD_PROP_ID");
			if (column4 == null)
			{
				throw new WinProjException(_wpTraceContext, "Custom field definition without pid?", PSErrorID.ActiveCacheInvalidDataFormat, "Custom field definition without pid?");
			}
			if (column4.IsNull)
			{
				throw new WinProjException(_wpTraceContext, "Custom field definition with null pid?", PSErrorID.ActiveCacheInvalidDataFormat, "Custom field definition with null pid?");
			}
			row.Guid = CustomFields.ConvertMdPropIdToMdPropUId((int)column4.Value);
			Column column5 = row.GetColumn("MD_PROP_ID_SECONDARY");
			Column column6 = row.GetColumn("MD_PROP_UID_SECONDARY");
			if (column5 == null)
			{
				column5 = new Column("MD_PROP_ID_SECONDARY", "@MD_PROP_ID_SECONDARY", DbType.Int32, "int", DBNull.Value);
				row.AddColumn(column5);
			}
			if (column6 == null)
			{
				column6 = new Column("MD_PROP_UID_SECONDARY", "@MD_PROP_UID_SECONDARY", DbType.Guid, "uniqueidentifier", DBNull.Value);
				row.AddColumn(column6);
			}
			if (column5.IsNull || -1 == (int)column5.Value)
			{
				int num = -1;
				int pid = (int)column4.Value;
				if (CustomFields.IsResourceLocalCustomField(pid))
				{
					num = CustomFields.GetAssignmentCustomFieldIdForResourceLocalField(pid);
				}
				else if (CustomFields.IsTaskLocalCustomField(pid))
				{
					num = CustomFields.GetAssignmentCustomFieldIdForTaskLocalField(pid);
				}
				if (-1 != num)
				{
					column5.Value = num;
				}
				else
				{
					column5.Value = DBNull.Value;
				}
			}
			if (!column5.IsNull)
			{
				column6.Value = CustomFields.ConvertMdPropIdToMdPropUId((int)column5.Value);
			}
			if (IsNullColumn(row.GetColumn("MD_ENT_TYPE_UID")))
			{
				throw new WinProjException(_wpTraceContext, PSErrorID.CustomFieldInvalidEntityUID.ToString() + " for custom field " + row.Guid, PSErrorID.CustomFieldInvalidEntityUID);
			}
			if (IsNullColumn(row.GetColumn("MD_PROP_NAME")))
			{
				throw new WinProjException(_wpTraceContext, PSErrorID.CustomFieldInvalidName.ToString() + " for custom field " + row.Guid, PSErrorID.CustomFieldInvalidName);
			}
			if (IsNullColumn(row.GetColumn("MD_PROP_TYPE_ENUM")))
			{
				throw new WinProjException(_wpTraceContext, PSErrorID.CustomFieldInvalidPropertyType.ToString() + " for custom field " + row.Guid, PSErrorID.CustomFieldInvalidPropertyType);
			}
			if (!IsNullColumn(row.GetColumn("MD_LOOKUP_TABLE_UID")) && 17 == (byte)row.GetColumn("MD_PROP_TYPE_ENUM").Value)
			{
				if (_wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959799603u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage("Ignoring lookup table type for flag custom field: " + row.Guid));
				}
				row.GetColumn("MD_LOOKUP_TABLE_UID").Value = DBNull.Value;
			}
			break;
		}
		case ContainerID.LookupTableMask:
			row.SetRowType(Row.RowType.New);
			if (IsNullColumn(row.GetColumn("LT_MASK_STRUCT_LEVEL")))
			{
				throw new WinProjException(_wpTraceContext, PSErrorID.LookupTableMaskLevelMustBeOneOrMore.ToString() + " for lookup table " + row.Guid, PSErrorID.LookupTableMaskLevelMustBeOneOrMore);
			}
			if (IsNullColumn(row.GetColumn("LT_MASK_STRUCT_LENGTH")))
			{
				throw new WinProjException(_wpTraceContext, PSErrorID.LookupTableMaskSequenceLengthInvalid.ToString() + " for lookup table " + row.Guid, PSErrorID.LookupTableMaskSequenceLengthInvalid);
			}
			break;
		case ContainerID.LookupTable:
			row.SetRowType(Row.RowType.New);
			break;
		case ContainerID.LookupTableStructure:
			row.RemoveColumn("DummyLTStructType");
			FixupLookupTableFullValue(row);
			if (Row.RowType.Deleted != row.GetRowType() && IsNullColumn(row.GetColumn("LT_UID")))
			{
				string message = PSErrorID.LookupTableItemInvalidLookupTable.ToString() + " for lookup table value " + row.Guid;
				string traceMessage = _wpTraceContext.GetTraceMessage(message);
				_wpTraceContext.Context.Error.SendTraceTag(4780361u, _wpTraceContext.TraceCategory, ULSTraceLevel.Medium, traceMessage);
			}
			break;
		case ContainerID.Resource:
			FixupResourceType(row);
			if (Row.RowType.Updated == row.GetRowType() && row.HasColumn("RES_CONTOUR_DATA"))
			{
				row.AddColumn(new Column("RES_TD_MOD_DATE", "@RES_TD_MOD_DATE", DbType.DateTime, "datetime", _saveTime));
				row.AddColumn(new Column("RES_TD_MOD_COUNTER", "@RES_TD_MOD_COUNTER", DbType.Int32, "int", _modRevCounter));
			}
			row.RemoveColumn("RES_DEF_ASSN_OWNER_NAME");
			if (Row.RowType.Deleted != row.GetRowType() && IsNullColumn(row.GetColumn("RES_OPTINDX")))
			{
				throw new WinProjException(_wpTraceContext, "RES_OPTINDX not specified for resource " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "RES_OPTINDX not specified for resource " + row.Guid);
			}
			if (Row.RowType.Deleted != row.GetRowType() && IsNullColumn(row.GetColumn("RES_WINPROJ_UNIQUE_ID")))
			{
				throw new WinProjException(_wpTraceContext, "RES_WINPROJ_UNIQUE_ID not specified for resource " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "RES_WINPROJ_UNIQUE_ID not specified for resource " + row.Guid);
			}
			break;
		case ContainerID.Link:
			if (Row.RowType.Deleted != row.GetRowType() && IsNullColumn(row.GetColumn("LINK_PRED_UID")))
			{
				throw new WinProjException(_wpTraceContext, "LINK_PRED_UID not specified for link " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "LINK_PRED_UID not specified for link " + row.Guid);
			}
			if (Row.RowType.Deleted != row.GetRowType() && IsNullColumn(row.GetColumn("LINK_SUCC_UID")))
			{
				throw new WinProjException(_wpTraceContext, "LINK_SUCC_UID not specified for link " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "LINK_SUCC_UID not specified for link " + row.Guid);
			}
			break;
		case ContainerID.Task:
			FixupTaskType(row);
			if (Row.RowType.Updated == row.GetRowType() && row.HasColumn("TASK_CONTOUR_DATA"))
			{
				row.AddColumn(new Column("TASK_TD_MOD_DATE", "@TASK_TD_MOD_DATE", DbType.DateTime, "datetime", _saveTime));
				row.AddColumn(new Column("TASK_TD_MOD_COUNTER", "@TASK_TD_MOD_COUNTER", DbType.Int32, "int", _modRevCounter));
			}
			if (Row.RowType.Updated == row.GetRowType() || row.GetRowType() == Row.RowType.New)
			{
				EnsureCanAccessOtherProject(containerInfo, row);
			}
			if (Row.RowType.Deleted != row.GetRowType() && IsNullColumn(row.GetColumn("TASK_OPTINDX")))
			{
				throw new WinProjException(_wpTraceContext, "TASK_OPTINDX not specified for task " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "TASK_OPTINDX not specified for task " + row.Guid);
			}
			if (Row.RowType.Deleted != row.GetRowType() && IsNullColumn(row.GetColumn("TASK_WINPROJ_UNIQUE_ID")))
			{
				throw new WinProjException(_wpTraceContext, "TASK_WINPROJ_UNIQUE_ID not specified for task " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "TASK_WINPROJ_UNIQUE_ID not specified for task " + row.Guid);
			}
			break;
		case ContainerID.Assignment:
			if (Row.RowType.Updated == row.GetRowType() && row.HasColumn("ASSN_CONTOUR_DATA"))
			{
				row.AddColumn(new Column("ASSN_TD_MOD_DATE", "@ASSN_TD_MOD_DATE", DbType.DateTime, "datetime", _saveTime));
				row.AddColumn(new Column("ASSN_TD_MOD_COUNTER", "@ASSN_TD_MOD_COUNTER", DbType.Int32, "int", _modRevCounter));
			}
			row.RemoveColumn("ASSN_OWNER_NAME");
			row.RemoveColumn("ASSN_STATUS_MANAGER_NAME");
			if (Row.RowType.Deleted != row.GetRowType() && IsNullColumn(row.GetColumn("RES_UID")))
			{
				throw new WinProjException(_wpTraceContext, "RES_UID not specified for assignment " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "RES_UID not specified for assignment " + row.Guid);
			}
			if (Row.RowType.Deleted != row.GetRowType() && IsNullColumn(row.GetColumn("TASK_UID")))
			{
				throw new WinProjException(_wpTraceContext, "TASK_UID not specified for assignment " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "TASK_UID not specified for assignment " + row.Guid);
			}
			if (Row.RowType.Deleted != row.GetRowType())
			{
				Column column2 = row.GetColumn("RES_UID");
				Guid g = (Guid)column2.Value;
				if (Microsoft.Office.Project.Server.Library.Resource.WinProjScratchResource.Equals(g))
				{
					throw new WinProjException(_wpTraceContext, "Scratchpad dummy resource specified for assignment " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "Scratchpad dummy resource specified for assignment " + row.Guid);
				}
				if (Microsoft.Office.Project.Server.Library.Resource.WinProjUnknownResource.Equals(g))
				{
					throw new WinProjException(_wpTraceContext, "Unknown dummy resource specified for assignment " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "Unknown dummy resource specified for assignment " + row.Guid);
				}
			}
			if (Row.RowType.Deleted != row.GetRowType())
			{
				Column column3 = row.GetColumn("TASK_UID");
				Guid g2 = (Guid)column3.Value;
				if (Microsoft.Office.Project.Server.Library.Task.WinProjScratchTask.Equals(g2))
				{
					throw new WinProjException(_wpTraceContext, "Scratchpad dummy task specified for assignment " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "Scratchpad dummy task specified for assignment " + row.Guid);
				}
				if (Microsoft.Office.Project.Server.Library.Task.WinProjUnknownTask.Equals(g2))
				{
					throw new WinProjException(_wpTraceContext, "Unknown dummy task specified for assignment " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "Unknown dummy task specified for assignment " + row.Guid);
				}
				if (Microsoft.Office.Project.Server.Library.Task.WinProjUnassignedTask.Equals(g2))
				{
					throw new WinProjException(_wpTraceContext, "Unassigned dummy task specified for assignment " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "Unassigned dummy task specified for assignment " + row.Guid);
				}
			}
			break;
		case ContainerID.Project:
			row.RemoveColumn("PROJ_NAME");
			row.RemoveColumn("PROJ_TYPE");
			row.RemoveColumn("WRES_UID");
			break;
		case ContainerID.EditDB:
		case ContainerID.Map:
		case ContainerID.UDM:
		case ContainerID.VBA:
		case ContainerID.Table:
		case ContainerID.View:
		case ContainerID.Filter:
		case ContainerID.Report:
		case ContainerID.Group:
		case ContainerID.Commandbar:
		case ContainerID.Drawing:
			if (row.GetRowType() == Row.RowType.New)
			{
				Column col4 = new Column("MD_ENT_TYPE_UID", "@MD_ENT_TYPE_UID", DbType.Guid, "uniqueidentifier", containerInfo.EntityTypeGuid);
				row.AddColumn(col4);
			}
			break;
		case ContainerID.EnterpriseCalendar:
		{
			Column col3 = new Column("CAL_CURRENT_REV_COUNTER", "@CAL_CURRENT_REV_COUNTER", DbType.Int32, "int", 1);
			row.AddColumn(col3);
			col3 = new Column("REV_NEXT_SEED", "@REV_NEXT_SEED", DbType.Int32, "int", 2);
			row.AddColumn(col3);
			break;
		}
		case ContainerID.Sprint:
			if (WinProj.TaskBoardSupportEnabled(_wpTraceContext.Context))
			{
				Column col2 = new Column("CNTR_TYPE_UID", "@CNTR_TYPE_UID", DbType.Guid, "uniqueidentifier", WinProjConsts.SprintEntityTypeGuid);
				row.AddColumn(col2);
				col2 = new Column("CNTR_TYPE_NAME", "@CNTR_TYPE_NAME", DbType.String, "nvarchar(255)", EntityCollection.Entities.SprintEntity.Name);
				row.AddColumn(col2);
			}
			break;
		case ContainerID.BoardColumn:
			if (WinProj.TaskBoardSupportEnabled(_winProjDal.Dal.Context))
			{
				Column col = new Column("CNTR_TYPE_UID", "@CNTR_TYPE_UID", DbType.Guid, "uniqueidentifier", WinProjConsts.BoardColumnEntityTypeGuid);
				row.AddColumn(col);
				col = new Column("CNTR_TYPE_NAME", "@CNTR_TYPE_NAME", DbType.String, "nvarchar(255)", EntityCollection.Entities.BoardColumnEntity.Name);
				row.AddColumn(col);
			}
			break;
		case ContainerID.EnterpriseResource:
		case ContainerID.EnterpriseAssignment:
			break;
		}
	}

	internal void PreProcess(bool isFirstPacket, bool isLastPacket)
	{
	}

	internal void PostProcess(bool isFirstPacket, bool isLastPacket)
	{
		_saveProcessor.FlushChanges(_projName, _winProjDal.Store, _checkOutByResUid, _sessionGuid, _sessionDescription, _jobGuid, _projectType, _saveTime, _revRank, _modRevCounter, _overwriteProject, _isNew, _projectOwnerGuid);
	}

	internal Row ReadNextRow(P12ContainerHeader cntrHeader, Dictionary<int, Guid> listItemMappings)
	{
		if (cntrHeader.HasDeletedData)
		{
			return ReadContainerDeletedData(cntrHeader);
		}
		Row.RowType rowType = ((!cntrHeader.HasNewData) ? Row.RowType.Updated : Row.RowType.New);
		if (ContainerID.Project == cntrHeader.ContainerID)
		{
			rowType = Row.RowType.Updated;
		}
		int containerEndOffset = cntrHeader.ContainerEndOffset;
		if (_reader.BaseStream.Position >= containerEndOffset)
		{
			throw new WinProjException(_wpTraceContext, string.Concat("Not enough data to read next row of type ", rowType, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Not enough data to read next row of type ", rowType, " for container ", cntrHeader.ContainerID));
		}
		if (_reader.BaseStream.Position > containerEndOffset - 4)
		{
			throw new WinProjException(_wpTraceContext, string.Concat("Not enough data to read the size of next row of type ", rowType, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Not enough data to read the size of next row of type ", rowType, " for container ", cntrHeader.ContainerID));
		}
		int num = _reader.ReadInt32();
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959799604u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Read row intrinsic data size " + num));
		}
		if (num <= 0)
		{
			throw new WinProjException(_wpTraceContext, string.Concat("Negative intrinsic data size for row of type ", rowType, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Negative intrinsic data size for row of type ", rowType, " for container ", cntrHeader.ContainerID));
		}
		int num2 = (int)_reader.BaseStream.Position + (num - 4);
		if (num2 > containerEndOffset)
		{
			throw new WinProjException(_wpTraceContext, string.Concat("Not enough data in stream to read intrinsic data size ", num, " for row of type ", rowType, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Not enough data in stream to read intrinsic data size ", num, " for row of type ", rowType, " for container ", cntrHeader.ContainerID));
		}
		return ReadRowIntrinsicData(cntrHeader, rowType, num2, listItemMappings);
	}

	internal void ProcessCustomFieldValuesContainerData(P12ContainerHeader cntrHeader, CustomFieldValues cfValues)
	{
		int containerEndOffset = cntrHeader.ContainerEndOffset;
		while (_data.Position < containerEndOffset)
		{
			cfValues.BeginRow();
			ReadNextCustomFieldValuesRow(cntrHeader, containerEndOffset, cfValues);
			cfValues.EndRow();
			if (_wpTraceContext.Context.Error.HasErrors)
			{
				return;
			}
		}
		FlushDBChangesBatch();
	}

	private Row ReadContainerDeletedData(P12ContainerHeader cntrHeader)
	{
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959799605u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Processing deleted data for container " + cntrHeader.ContainerID));
		}
		byte[] propValue = _reader.ReadBytes(cntrHeader.ContainerDataSize);
		Row row = new Row(_wpTraceContext, cntrHeader.ContainerID, _projGuid, Row.RowType.Deleted, _winProjDal, _saveTime, _modRevCounter, _projGuid);
		Column col = new Column("UIDS", "@UIDS", DbType.Binary, "image", propValue);
		row.AddColumn(col);
		return row;
	}

	private void OnProcessContainerNewDataBegin(P12ContainerHeader cntrHeader)
	{
		if (cntrHeader.HasCustomData)
		{
			ProcessCustomFieldValuesContainer(cntrHeader);
		}
	}

	private void OnProcessContainerNewDataEnd(P12ContainerHeader cntrHeader)
	{
		if (!cntrHeader.HasCustomData)
		{
			switch (cntrHeader.ContainerID)
			{
			case ContainerID.Task:
			case ContainerID.Resource:
			case ContainerID.Assignment:
				ProcessBaselines(cntrHeader.ContainerID);
				_baselines.Clear();
				break;
			}
		}
	}

	private void OnProcessContainerUpdatedDataBegin(P12ContainerHeader cntrHeader)
	{
		if (cntrHeader.HasCustomData)
		{
			ProcessCustomFieldValuesContainer(cntrHeader);
		}
	}

	private void OnProcessContainerUpdatedDataEnd(P12ContainerHeader cntrHeader)
	{
		if (!cntrHeader.HasCustomData)
		{
			switch (cntrHeader.ContainerID)
			{
			case ContainerID.Task:
			case ContainerID.Resource:
			case ContainerID.Assignment:
				ProcessBaselines(cntrHeader.ContainerID);
				_baselines.Clear();
				break;
			}
		}
	}

	private void OnProcessContainerDeletedDataBegin(P12ContainerHeader cntrHeader)
	{
	}

	private void OnProcessContainerDeletedDataEnd(P12ContainerHeader cntrHeader)
	{
	}

	private Row ReadRowIntrinsicData(P12ContainerHeader cntrHeader, Row.RowType rowType, int intrinsicDataEndOffset, Dictionary<int, Guid> listItemMappings)
	{
		Row row = ReadIntrinsicFixedProps(cntrHeader, rowType, intrinsicDataEndOffset);
		if (cntrHeader.HasBoolPids)
		{
			ReadIntrinsicBoolProps(cntrHeader, intrinsicDataEndOffset, row);
		}
		ReadIntrinsicNullValuedProps(cntrHeader, rowType, intrinsicDataEndOffset, row, listItemMappings);
		ReadIntrinsicNonNullProps(cntrHeader, intrinsicDataEndOffset, row, listItemMappings);
		if (cntrHeader.HasContinuationRow)
		{
			row.SetRowType(Row.RowType.Updated);
			cntrHeader.HasContinuationRow = false;
		}
		return row;
	}

	private Row ReadIntrinsicFixedProps(P12ContainerHeader cntrHeader, Row.RowType rowType, int intrinsicDataEndOffset)
	{
		ContainerInfo containerInfo = cntrHeader.ContainerInfo;
		if (_reader.BaseStream.Position > intrinsicDataEndOffset - 4)
		{
			throw new WinProjException(_wpTraceContext, string.Concat("Not enough data to read fixed property values size for row of type ", rowType, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Not enough data to read fixed property values size for row of type ", rowType, " for container ", containerInfo.ContainerID));
		}
		int num = _reader.ReadInt32();
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959799607u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Read fixedPropValuesSize = " + num));
		}
		if (20 > num)
		{
			throw new WinProjException(_wpTraceContext, string.Concat("fixed property values size ", num, " is less than the minimum for row of type ", rowType, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("fixed property values size ", num, " is less than the minimum for row of type ", rowType, " for container ", containerInfo.ContainerID));
		}
		int num2 = (int)_reader.BaseStream.Position + (num - 4);
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959799608u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("fixedPropValuesEndOffset = " + num2));
		}
		if (num2 > intrinsicDataEndOffset)
		{
			throw new WinProjException(_wpTraceContext, string.Concat("fixed property values size ", num, " exceeds intrinsic row size for row of type ", rowType, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("fixed property values size ", num, " exceeds intrinsic row size for row of type ", rowType, " for container ", containerInfo.ContainerID));
		}
		int[] fixedPids = cntrHeader.FixedPids;
		if (fixedPids == null || 0 >= fixedPids.Length)
		{
			throw new WinProjException(_wpTraceContext, string.Concat("null or negative number of fixed property values for intrinsic row of type ", rowType, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("null or negative number of fixed property values for intrinsic row of type ", rowType, " for container ", containerInfo.ContainerID));
		}
		Row row = new Row(_wpTraceContext, containerInfo.ContainerID, Guid.Empty, rowType, _winProjDal, _saveTime, _modRevCounter, _projGuid);
		for (int i = 0; i < fixedPids.Length; i++)
		{
			int num3 = fixedPids[i];
			if (!_winProjProjectData.IsValidProperty(_winProjDal.Dal, containerInfo.ContainerID, num3))
			{
				if (_wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(862939236u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Invalid fixed pid ", num3, " (", num3.ToString("X"), ") for row ", row.Guid, " for container ", containerInfo.ContainerID)));
				}
				_wpTraceContext.Context.Error.SendTraceTag(862939237u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Skipping invalid fixed pid ", num3, " (", num3.ToString("X"), ") for row ", row.Guid, " for container ", containerInfo.ContainerID)));
				SkipPropertyValue(cntrHeader, num3, num2, isCustomField: false, row);
				continue;
			}
			Property property = containerInfo.GetProperty(num3);
			if (property == null)
			{
				throw new WinProjException(_wpTraceContext, "Unable to find defnition of fixed pid " + num3 + " (" + num3.ToString("X") + ") for container " + containerInfo.ContainerID, PSErrorID.ActiveCacheInvalidDataFormat, "Unable to find defnition of fixed pid " + num3 + " (" + num3.ToString("X") + ") for container " + containerInfo.ContainerID);
			}
			object obj = ReadPropertyValue(property, num2, row, cntrHeader);
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				string message = "prop = " + property;
				_wpTraceContext.Context.Error.SendTraceTag(959799609u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(message));
			}
			if (containerInfo.GuidPid == num3)
			{
				row.Guid = (Guid)obj;
				continue;
			}
			if (_winProjProjectData.IsLoadOnlyProperty(_winProjDal.Dal, containerInfo.ContainerID, num3))
			{
				if (_wpTraceContext.ShouldTraceVerboseEx)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959799649u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Skipping Load Only fixed property: " + property));
				}
				continue;
			}
			if (WinProjPropertyValue.NeedsSpecialHandling(num3, _winProjDal.Dal, containerInfo))
			{
				WinProjPropertyValue.FromWinProj(_wpTraceContext, num3, obj, row, containerInfo, null);
				continue;
			}
			if (IsNull(obj))
			{
				obj = Metadata.GetColDefaultValue(property);
			}
			if (!IsNull(obj) || Metadata.IsNullable(property))
			{
				Column col = new Column(property.DatabaseColumnName, property.ParameterName, Metadata.GetDbType(property), Metadata.GetColType(property), obj);
				row.AddColumn(col);
			}
			else if (_wpTraceContext.ShouldTraceUnexpected)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959799650u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage("Skipping non nullable null valued property: " + property));
			}
		}
		return row;
	}

	private void ReadIntrinsicBoolProps(P12ContainerHeader cntrHeader, int intrinsicDataEndOffset, Row row)
	{
		ContainerInfo containerInfo = cntrHeader.ContainerInfo;
		int[] boolPids = cntrHeader.BoolPids;
		int byteCountForBoolValues = WinProjUtility.GetByteCountForBoolValues(boolPids);
		if (0 >= byteCountForBoolValues)
		{
			return;
		}
		if (_reader.BaseStream.Position > intrinsicDataEndOffset - byteCountForBoolValues)
		{
			throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the intrinsic bool property values for entity ", row.Guid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the intrinsic bool property values for entity ", row.Guid, " for container ", containerInfo.ContainerID));
		}
		byte[] array = _reader.ReadBytes(byteCountForBoolValues);
		byte b = 128;
		for (int i = 0; i < boolPids.Length; i++)
		{
			int num = i / 8;
			b = (byte)((i % 8 != 0) ? ((byte)(b >> 1)) : 128);
			int num2 = boolPids[i];
			bool flag = b == (b & array[num]);
			if (!_winProjProjectData.IsValidProperty(_winProjDal.Dal, containerInfo.ContainerID, num2))
			{
				if (_wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959799652u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage("Invalid bool pid " + num2 + " (" + num2.ToString("X") + ") for container " + containerInfo.ContainerID));
				}
				continue;
			}
			Property property = containerInfo.GetProperty(num2);
			if (property == null)
			{
				if (_wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959799653u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage("Unable to find\tinfo for\tbool pid " + num2 + " (" + num2.ToString("X") + ") for container " + containerInfo.ContainerID));
				}
				continue;
			}
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				string message = "prop = " + property;
				_wpTraceContext.Context.Error.SendTraceTag(959799654u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(message));
			}
			if (WinProjPropertyValue.NeedsSpecialHandling(num2, _winProjDal.Dal, containerInfo))
			{
				WinProjPropertyValue.FromWinProj(_wpTraceContext, num2, flag, row, containerInfo, null);
			}
			else if (_winProjProjectData.IsLoadOnlyProperty(_winProjDal.Dal, containerInfo.ContainerID, num2))
			{
				if (_wpTraceContext.ShouldTraceVerboseEx)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959799655u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Skipping Load Only bool property: " + property));
				}
			}
			else if (!IsNull(flag) || Metadata.IsNullable(property))
			{
				Column col = new Column(property.DatabaseColumnName, property.ParameterName, Metadata.GetDbType(property), Metadata.GetColType(property), flag);
				row.AddColumn(col);
			}
			else if (_wpTraceContext.ShouldTraceUnexpected)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959799656u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage("Skipping non nullable null valued property: " + property));
			}
		}
	}

	private void ReadIntrinsicNullValuedProps(P12ContainerHeader cntrHeader, Row.RowType rowType, int intrinsicDataEndOffset, Row row, Dictionary<int, Guid> listItemMappings)
	{
		ContainerInfo containerInfo = cntrHeader.ContainerInfo;
		if (_reader.BaseStream.Position > intrinsicDataEndOffset - 2)
		{
			throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the intrinsic null property count for row ", row.Guid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the intrinsic null property count for row ", row.Guid, " for container ", containerInfo.ContainerID));
		}
		ushort num = _reader.ReadUInt16();
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959799657u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Read null pid count = " + num));
		}
		if (0 > num)
		{
			throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: null property count is negative for row ", row.Guid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: null property count is negative for row ", row.Guid, " for container ", containerInfo.ContainerID));
		}
		for (int i = 0; i < num; i++)
		{
			if (_reader.BaseStream.Position > intrinsicDataEndOffset - 2)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the intrinsic null property pid #", i + 1, " for row ", row.Guid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the intrinsic null property pid #", i + 1, " for row ", row.Guid, " for container ", containerInfo.ContainerID));
			}
			ushort num2 = _reader.ReadUInt16();
			int num3 = num2 | containerInfo.PIDMask;
			if ((num3 == 255852692 && ContainerID.Assignment == containerInfo.ContainerID) || (num3 == 255853088 && (ContainerID.Assignment == containerInfo.ContainerID || ContainerID.EnterpriseAssignment == containerInfo.ContainerID)) || (num3 == 255853211 && (ContainerID.Assignment == containerInfo.ContainerID || ContainerID.EnterpriseAssignment == containerInfo.ContainerID)))
			{
				continue;
			}
			if (!_winProjProjectData.IsValidProperty(_winProjDal.Dal, containerInfo.ContainerID, num3))
			{
				if (_wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959799658u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage("Invalid null pid " + num3 + " (" + num3.ToString("X") + ") for container " + containerInfo.ContainerID));
				}
				continue;
			}
			Property property = containerInfo.GetProperty(num3);
			if (property == null)
			{
				if (_wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959799659u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage("Unable to find\tinfo for\tnull pid " + num3 + " (" + num3.ToString("X") + ") for container " + containerInfo.ContainerID));
				}
				continue;
			}
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959799660u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Found null valued property: " + property));
			}
			if (ContainerID.LookupTableStructure == containerInfo.ContainerID && 373293077 == num3)
			{
				continue;
			}
			if (_winProjProjectData.IsBaselineProperty(_winProjDal.Dal, containerInfo.ContainerID, num3))
			{
				property = GetPrototypeBaselineProperty(containerInfo.ContainerID, property);
				AddBaselineProperty(containerInfo, row, property, num3, DBNull.Value);
				continue;
			}
			if (WinProjPropertyValue.NeedsSpecialHandling(num3, _winProjDal.Dal, containerInfo))
			{
				WinProjPropertyValue.FromWinProj(_wpTraceContext, num3, DBNull.Value, row, containerInfo, listItemMappings);
				continue;
			}
			object obj = Metadata.GetColDefaultValue(property);
			if (obj == null)
			{
				obj = DBNull.Value;
			}
			if (_winProjProjectData.IsLoadOnlyProperty(_winProjDal.Dal, containerInfo.ContainerID, num3))
			{
				if (_wpTraceContext.ShouldTraceHigh)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959799661u, _wpTraceContext.TraceCategory, ULSTraceLevel.High, _wpTraceContext.GetTraceMessage("Skipping null-valued property marked for load but not save: " + property));
				}
			}
			else if (!IsNull(obj) || Metadata.IsNullable(property))
			{
				Column col = new Column(property.DatabaseColumnName, property.ParameterName, Metadata.GetDbType(property), Metadata.GetColType(property), obj);
				row.AddColumn(col);
			}
			else if (_wpTraceContext.ShouldTraceHigh)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959799662u, _wpTraceContext.TraceCategory, ULSTraceLevel.High, _wpTraceContext.GetTraceMessage("Skipping null-valued property marked for load but not save: " + property));
			}
		}
	}

	private void ReadIntrinsicNonNullProps(P12ContainerHeader cntrHeader, int intrinsicDataEndOffset, Row row, Dictionary<int, Guid> listItemMappings)
	{
		ContainerInfo containerInfo = cntrHeader.ContainerInfo;
		while (_reader.BaseStream.Position < intrinsicDataEndOffset)
		{
			if (_reader.BaseStream.Position > intrinsicDataEndOffset - 2)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the next intrinsic property pid for row ", row.Guid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the next intrinsic property pid for row ", row.Guid, " for container ", containerInfo.ContainerID));
			}
			ushort num = _reader.ReadUInt16();
			int num2 = num | containerInfo.PIDMask;
			if (ContainerID.EnterpriseAssignment == containerInfo.ContainerID && 255853181 == num2)
			{
				Property property = containerInfo.GetProperty(num2);
				ReadPropertyValue(property, intrinsicDataEndOffset, row, cntrHeader);
				if (_wpTraceContext.ShouldTraceVerboseEx)
				{
					string message = "Discarding ent assn prop = " + property;
					_wpTraceContext.Context.Error.SendTraceTag(959799663u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(message));
				}
				continue;
			}
			if (255852692 == num2 && ContainerID.Assignment == containerInfo.ContainerID)
			{
				Property property2 = containerInfo.GetProperty(num2);
				ReadPropertyValue(property2, intrinsicDataEndOffset, row, cntrHeader);
				if (_wpTraceContext.ShouldTraceVerboseEx)
				{
					string message2 = "Discarding assn prop = " + property2;
					_wpTraceContext.Context.Error.SendTraceTag(959799664u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(message2));
				}
				continue;
			}
			if (255853088 == num2 && (ContainerID.Assignment == containerInfo.ContainerID || ContainerID.EnterpriseAssignment == containerInfo.ContainerID))
			{
				Property property3 = containerInfo.GetProperty(num2);
				ReadPropertyValue(property3, intrinsicDataEndOffset, row, cntrHeader);
				if (_wpTraceContext.ShouldTraceVerboseEx)
				{
					string message3 = "Discarding assn prop = " + property3;
					_wpTraceContext.Context.Error.SendTraceTag(959799665u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(message3));
				}
				continue;
			}
			if (!_winProjProjectData.IsValidProperty(_winProjDal.Dal, containerInfo.ContainerID, num2))
			{
				if (_wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959799666u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Invalid non-null pid ", num2, " (", num2.ToString("X"), ") for row ", row.Guid, " for container ", containerInfo.ContainerID)));
				}
				_wpTraceContext.Context.Error.SendTraceTag(959799667u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Skipping invalid non-null pid ", num2, " (", num2.ToString("X"), ") for row ", row.Guid, " for container ", containerInfo.ContainerID)));
				SkipPropertyValue(cntrHeader, num2, intrinsicDataEndOffset, isCustomField: false, row);
				continue;
			}
			Property property4 = containerInfo.GetProperty(num2);
			if (property4 == null)
			{
				if (_wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959799668u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Unable to find info for non-null pid ", num2, " (", num2.ToString("X"), ") for row ", row.Guid, " for container ", containerInfo.ContainerID)));
				}
				_wpTraceContext.Context.Error.SendTraceTag(959799669u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Skipping unknown non-null pid ", num2, " (", num2.ToString("X"), ") for row ", row.Guid, " for container ", containerInfo.ContainerID)));
				SkipPropertyValue(cntrHeader, num2, intrinsicDataEndOffset, isCustomField: false, row);
				continue;
			}
			if (ContainerID.LookupTableStructure == containerInfo.ContainerID && 373293077 == num2)
			{
				ReadLookupTableStructureType(cntrHeader, intrinsicDataEndOffset, row);
				continue;
			}
			if (ContainerID.LookupTableStructure == containerInfo.ContainerID && 373293078 == num2)
			{
				ReadLookupTableStructureValue(cntrHeader, intrinsicDataEndOffset, row);
				continue;
			}
			bool flag = _winProjProjectData.IsBaselineProperty(_winProjDal.Dal, containerInfo.ContainerID, num2);
			if (flag)
			{
				property4 = GetPrototypeBaselineProperty(containerInfo.ContainerID, property4);
			}
			object obj = ReadPropertyValue(property4, intrinsicDataEndOffset, row, cntrHeader);
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				string message4 = "prop = " + property4;
				_wpTraceContext.Context.Error.SendTraceTag(959799670u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(message4));
			}
			if (flag)
			{
				AddBaselineProperty(containerInfo, row, property4, num2, obj);
				continue;
			}
			if (WinProjPropertyValue.NeedsSpecialHandling(num2, _winProjDal.Dal, containerInfo))
			{
				WinProjPropertyValue.FromWinProj(_wpTraceContext, num2, obj, row, containerInfo, listItemMappings);
				continue;
			}
			if (IsNull(obj))
			{
				obj = Metadata.GetColDefaultValue(property4);
			}
			if (num2 == 37753812 && !Project.IsProjectInVisibilityMode(_wpTraceContext.Context, _projGuid))
			{
				continue;
			}
			if (_winProjProjectData.IsLoadOnlyProperty(_winProjDal.Dal, containerInfo.ContainerID, num2))
			{
				if (_wpTraceContext.ShouldTraceVerboseEx)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959799671u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Skipping Load Only non-null valued property: " + property4));
				}
			}
			else if (!IsNull(obj) || Metadata.IsNullable(property4))
			{
				if (cntrHeader.HasContinuationPid && cntrHeader.HasContinuationRow)
				{
					AppendDataToColumn(containerInfo, _projGuid, row.Guid, property4, obj, _winProjDal.Store);
					cntrHeader.HasContinuationPid = false;
				}
				else
				{
					Column col = new Column(property4.DatabaseColumnName, property4.ParameterName, Metadata.GetDbType(property4), Metadata.GetColType(property4), obj);
					row.AddColumn(col);
				}
			}
			else if (_wpTraceContext.ShouldTraceUnexpected)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959799672u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Skipping non nullable null valued property: ", property4, " for row ", row.Guid, " for container ", containerInfo.ContainerID)));
			}
		}
	}

	private void SkipPropertyValue(P12ContainerHeader cntrHeader, int pid, int endOffset, bool isCustomField, Row row)
	{
		if (_wpTraceContext.ShouldTraceUnexpected)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959799673u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("skipping unknown pid: ", pid, " for row ", row.Guid, " for container ", cntrHeader.ContainerID)));
		}
		int num = 0;
		if (cntrHeader.HasPidVarType(pid))
		{
			VarEnum pidVarType = cntrHeader.GetPidVarType(pid);
			if (isCustomField && WinProjUtility.GetVarType(CustomField.LocalType.Duration) == pidVarType)
			{
				num = 5;
			}
			else if (isCustomField && VarEnum.VT_CLSID == pidVarType)
			{
				if (_reader.BaseStream.Position > endOffset - 2)
				{
					throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the number of values for custom property ", pid.ToString("X"), " for row ", row.Guid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the number of values for custom property ", pid.ToString("X"), " for row ", row.Guid, " for container ", cntrHeader.ContainerID));
				}
				short num2 = _reader.ReadInt16();
				if (_wpTraceContext.ShouldTraceVerboseEx)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959799674u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Read numValues = " + num2));
				}
				if (0 >= num2)
				{
					throw new WinProjException(_wpTraceContext, $"Data\tformat error: number of values {num2} for custom property {pid} is not positive for row {row.Guid.ToString(string.Empty, CultureInfo.InvariantCulture)} for container {cntrHeader.ContainerID}", PSErrorID.ActiveCacheInvalidDataFormat, $"Data\tformat error: number of values {num2} for custom property {pid} is not positive for row {row.Guid.ToString(string.Empty, CultureInfo.InvariantCulture)} for container {cntrHeader.ContainerID}");
				}
				num = num2 * WinProjUtility.GetSizeForVarType(pidVarType);
			}
			else if (WinProjUtility.IsValidFixedSizeVarType(pidVarType))
			{
				num = WinProjUtility.GetSizeForVarType(pidVarType);
				if (int.MaxValue == num)
				{
					num = 0;
				}
				else if (_wpTraceContext.ShouldTraceVerboseEx)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959799856u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("unknown pid: " + pid + "), fixed length = " + num));
				}
			}
		}
		if (num == 0)
		{
			if (_reader.BaseStream.Position > endOffset - 4)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the\tvalue\tsize for unknown pid\t", pid, " for row ", row.Guid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the\tvalue\tsize for unknown pid\t", pid, " for row ", row.Guid, " for container ", cntrHeader.ContainerID));
			}
			num = _reader.ReadInt32();
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959799857u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("unknown pid: " + pid + "), variable length = " + num));
			}
			if (int.MaxValue < num)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: value size ", num, " is larger than int.MaxValue for unknown pid ", pid, " for row ", row.Guid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: value size ", num, " is larger than int.MaxValue for unknown pid ", pid, " for row ", row.Guid, " for container ", cntrHeader.ContainerID));
			}
		}
		if (num != 0)
		{
			if (0 > num)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data format error: value size ", num, " is non-positive for unkown pid ", pid, " for row ", row.Guid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data format error: value size ", num, " is non-positive for unkown pid ", pid, " for row ", row.Guid, " for container ", cntrHeader.ContainerID));
			}
			if (_reader.BaseStream.Position > endOffset - num)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data format error: Insufficient stream size to read the value of size ", num, " for unknown pid ", pid, " for row ", row.Guid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data format error: Insufficient stream size to read the value of size ", num, " for unknown pid ", pid, " for row ", row.Guid, " for container ", cntrHeader.ContainerID));
			}
			_reader.ReadBytes(num);
		}
	}

	private object ReadPropertyValue(Property prop, int endOffset, Row row, P12ContainerHeader cntrHeader)
	{
		DbType serializedDbType = Metadata.GetSerializedDbType(prop);
		object obj = null;
		switch (serializedDbType)
		{
		case DbType.Boolean:
			throw new WinProjException(_wpTraceContext, string.Concat("Received boolean property: ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Received boolean property: ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID));
		case DbType.Byte:
			if (_reader.BaseStream.Position > endOffset - 2)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data format error: Insufficient stream size to read the two byte property value for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data format error: Insufficient stream size to read the two byte property value for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID));
			}
			return (byte)_reader.ReadInt16();
		case DbType.DateTime:
		{
			if (_reader.BaseStream.Position > endOffset - 4)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data format error: Insufficient stream size to read the datetime (uint) property value for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data format error: Insufficient stream size to read the datetime (uint) property value for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID));
			}
			uint num3 = _reader.ReadUInt32();
			if (-1 == (int)num3)
			{
				if (_wpTraceContext.ShouldTraceVerboseEx)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959799858u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Got datetime value of 0xffffffff. Setting to null"));
				}
				return DBNull.Value;
			}
			return WinProjUtility.GetDateTime(num3);
		}
		case DbType.Decimal:
		{
			if (_reader.BaseStream.Position > endOffset - 8)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data format error: Insufficient stream size to read the decimal property value for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data format error: Insufficient stream size to read the decimal property value for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID));
			}
			double num2 = _reader.ReadDouble();
			if (!double.IsNaN(num2))
			{
				return System.Convert.ToDecimal(num2);
			}
			if (_wpTraceContext.ShouldTraceUnexpected)
			{
				_wpTraceContext.Context.Error.SendTraceTag(1635087209u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("NaN value found for decimal property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID)));
			}
			return DBNull.Value;
		}
		case DbType.Guid:
			if (_reader.BaseStream.Position > endOffset - 16)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data format error: Insufficient stream size to read the guid property value for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data format error: Insufficient stream size to read the guid property value for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID));
			}
			return new Guid(_reader.ReadBytes(16));
		case DbType.Int16:
			if (2 != prop.Size && 4 != prop.Size)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data format error: prop size is neither 2 nor 4 for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data format error: prop size is neither 2 nor 4 for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID));
			}
			if (_reader.BaseStream.Position > endOffset - prop.Size)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data format error: Insufficient stream size to read the int16 property value for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data format error: Insufficient stream size to read the int16 property value for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID));
			}
			if (2 == prop.Size)
			{
				return _reader.ReadInt16();
			}
			return (short)_reader.ReadInt32();
		case DbType.Int32:
			if (2 != prop.Size && 4 != prop.Size)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data format error: prop size is neither 2 nor 4 for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data format error: prop size is neither 2 nor 4 for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID));
			}
			if (_reader.BaseStream.Position > endOffset - prop.Size)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data format error: Insufficient\tstream size to read the int32 property value for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data format error: Insufficient\tstream size to read the int32 property value for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID));
			}
			if (2 == prop.Size)
			{
				return (int)_reader.ReadInt16();
			}
			return _reader.ReadInt32();
		case DbType.AnsiString:
		case DbType.Binary:
		case DbType.String:
		case DbType.AnsiStringFixedLength:
		case DbType.StringFixedLength:
		{
			if (_reader.BaseStream.Position > endOffset - 4)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data format error: Insufficient stream size to read the value size for property\t", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data format error: Insufficient stream size to read the value size for property\t", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID));
			}
			int num = _reader.ReadInt32();
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959799860u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(string.Concat("prop: ", prop, "), variable length = ", num)));
			}
			if (int.MaxValue < num)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data format error: value size is larger than int.MaxValue for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data format error: value size is larger than int.MaxValue for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID));
			}
			if (num == 0)
			{
				if (serializedDbType == DbType.Binary)
				{
					return DBNull.Value;
				}
				return "";
			}
			if (0 >= num)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data format error: value size is non-positive for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data format error: value size is non-positive for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID));
			}
			if (_reader.BaseStream.Position > endOffset - num)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data format error: Insufficient stream size to read the value for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data format error: Insufficient stream size to read the value for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID));
			}
			byte[] array = _reader.ReadBytes(num);
			if (serializedDbType == DbType.Binary)
			{
				return array;
			}
			return Encoding.Unicode.GetString(array);
		}
		default:
			throw new WinProjException(_wpTraceContext, string.Concat("Unable to get value for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Unable to get value for property ", prop, " for row ", row.Guid, " for container ", cntrHeader.ContainerID));
		}
	}

	private void ProcessCustomFieldValuesContainer(P12ContainerHeader cntrHeader)
	{
		_data.Seek(cntrHeader.ContainerStartOffset, SeekOrigin.Begin);
		byte[] cntrBytes = _reader.ReadBytes(cntrHeader.ContainerSize);
		FlushDBChangesBatch();
		_saveProcessor.ProcessCustomFieldValuesContainer(_projGuid, _projName, _winProjDal.Store, _checkOutByResUid, _sessionGuid, _sessionDescription, _jobGuid, _projectType, _saveTime, _revRank, _modRevCounter, _overwriteProject, _isNew, _projectOwnerGuid, cntrBytes, _winProjProjectData.DataFormatVersion, _winprojBuildNumber);
		_data.Seek(cntrHeader.ContainerEndOffset, SeekOrigin.Begin);
		FlushDBChangesBatch();
	}

	private void ReadNextCustomFieldValuesRow(P12ContainerHeader cntrHeader, int cntrDataEndOffset, CustomFieldValues cfValues)
	{
		if (_reader.BaseStream.Position > cntrDataEndOffset - 4)
		{
			_wpTraceContext.Context.Error.AddGeneralErrorTag(880436071u, ULSCat.msoulscat_PS_ActiveCacheSave, "Not enough space to read next custom field value row size for container " + cntrHeader.ContainerID, PSErrorID.ActiveCacheInvalidDataFormat, "Not enough space to read next custom field value row size for container " + cntrHeader.ContainerID);
			return;
		}
		int num = _reader.ReadInt32();
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959799861u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Read rowsize = " + num));
		}
		int rowEndOffset = (int)_reader.BaseStream.Position + (num - 4);
		ReadCustomFixedProps(cntrHeader, rowEndOffset, cfValues);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		ReadCustomGraphicalIndicators(cntrHeader, rowEndOffset, cfValues, dictionary);
		if (!cntrHeader.HasContinuationRow)
		{
			Dictionary<CustomFieldMetadata, object> customFieldValues = new Dictionary<CustomFieldMetadata, object>();
			ReadCustomBoolProps(cntrHeader, rowEndOffset, cfValues, ref customFieldValues);
			ReadCustomNullProps(cntrHeader, rowEndOffset, cfValues, ref customFieldValues);
			foreach (KeyValuePair<CustomFieldMetadata, object> item in customFieldValues)
			{
				if (!_isNew || item.Value != null)
				{
					object graphicalIndicator = DBNull.Value;
					if (dictionary.ContainsKey(item.Key.Pid))
					{
						graphicalIndicator = dictionary[item.Key.Pid];
					}
					List<SProcCommand> batchItems = cfValues.AddCFValue(item.Key, item.Value, graphicalIndicator);
					AddToBatch(batchItems, isTransactional: true);
				}
			}
		}
		ReadCustomNonNullProps(cntrHeader, rowEndOffset, cfValues, dictionary);
		cntrHeader.HasContinuationRow = false;
	}

	private void ReadCustomGraphicalIndicators(P12ContainerHeader cntrHeader, int rowEndOffset, CustomFieldValues cfValues, Dictionary<int, int> graphicalIndicators)
	{
		ContainerInfo containerInfo = cntrHeader.ContainerInfo;
		if (_reader.BaseStream.Position > rowEndOffset - 4)
		{
			throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the graphical indicator property count for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the graphical indicator property count for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID));
		}
		uint num = _reader.ReadUInt32();
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959799862u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Read graphical indicator custom pid count = " + num));
		}
		if (0 > num)
		{
			throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: graphical indicator custom pid count ", num, " is negative for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: graphical indicator custom pid count ", num, " is negative for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID));
		}
		if (num == 0)
		{
			return;
		}
		int customPIDMask = cntrHeader.ContainerInfo.CustomPIDMask;
		for (int i = 0; i < num; i++)
		{
			if (_reader.BaseStream.Position > rowEndOffset - 6)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the graphical indicator custom pid #", i + 1, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the graphical indicator custom pid #", i + 1, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID));
			}
			int num2 = customPIDMask | _reader.ReadUInt16();
			if (ContainerID.Project == cntrHeader.ContainerID)
			{
				num2 = WinProjUtility.GetProjectNormalizedEnterpriseCustomField(num2);
			}
			int value = _reader.ReadInt32();
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				string message = "Read graphical indicator custom field " + num2;
				_wpTraceContext.Context.Error.SendTraceTag(959799863u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(message));
			}
			graphicalIndicators.Add(num2, value);
		}
	}

	private void ReadCustomFixedProps(P12ContainerHeader cntrHeader, int rowEndOffset, CustomFieldValues cfValues)
	{
		ContainerInfo containerInfo = cntrHeader.ContainerInfo;
		if (_reader.BaseStream.Position > rowEndOffset - 4)
		{
			throw new WinProjException(_wpTraceContext, "Insufficient stream size to read size of fixed values block for custom field row for container " + containerInfo.ContainerID, PSErrorID.ActiveCacheInvalidDataFormat, "Insufficient stream size to read size of fixed values block for custom field row for container " + containerInfo.ContainerID);
		}
		int num = _reader.ReadInt32();
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959799864u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Read fixedPropValuesSize = " + num));
		}
		int num2 = (int)_reader.BaseStream.Position + (num - 4);
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959799865u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("fixedPropValuesEndOffset = " + num2));
		}
		if (num2 > rowEndOffset)
		{
			throw new WinProjException(_wpTraceContext, "Insufficient stream size to read fixed values block of size " + num + " for custom field row for container " + containerInfo.ContainerID, PSErrorID.ActiveCacheInvalidDataFormat, "Insufficient stream size to read fixed values block of size " + num + " for custom field row for container " + containerInfo.ContainerID);
		}
		int[] fixedPids = cntrHeader.FixedPids;
		if (fixedPids == null || 0 >= fixedPids.Length)
		{
			throw new WinProjException(_wpTraceContext, "No fixed pids specified for custom field container " + containerInfo.ContainerID, PSErrorID.ActiveCacheInvalidDataFormat, "No fixed pids specified for custom field container " + containerInfo.ContainerID);
		}
		Row row = new Row(_wpTraceContext, containerInfo.ContainerID, Guid.Empty, Row.RowType.Updated, _winProjDal, _saveTime, _modRevCounter, _projGuid);
		for (int i = 0; i < fixedPids.Length; i++)
		{
			int num3 = fixedPids[i];
			Property property = containerInfo.GetProperty(num3);
			if (property == null)
			{
				if (_wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959799905u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage("Unable to find info for cf row fixed pid " + num3 + " (" + num3.ToString("X") + ") for container " + containerInfo.ContainerID));
				}
				throw new WinProjException(_wpTraceContext, "Unable to find\tinfo for\tcf row fixed pid " + num3 + " (" + num3.ToString("X") + ") for container " + containerInfo.ContainerID, PSErrorID.ActiveCacheInvalidDataFormat, "Unable to find info for cf row fixed pid " + num3 + " (" + num3.ToString("X") + ") for container " + containerInfo.ContainerID);
			}
			object val = ReadPropertyValue(property, num2, row, cntrHeader);
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				string message = "prop = " + property;
				_wpTraceContext.Context.Error.SendTraceTag(959799906u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(message));
			}
			cfValues.AddFixedPropertyValue(property, val);
		}
	}

	private void ReadCustomBoolProps(P12ContainerHeader cntrHeader, int rowEndOffset, CustomFieldValues cfValues, ref Dictionary<CustomFieldMetadata, object> customFieldValues)
	{
		ContainerInfo containerInfo = cntrHeader.ContainerInfo;
		if (_reader.BaseStream.Position > rowEndOffset - 2)
		{
			throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the bool custom property count for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the bool custom property count for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID));
		}
		ushort num = _reader.ReadUInt16();
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959799907u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Read custom bool pid count = " + num));
		}
		if (0 > num)
		{
			throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: custom bool pid count ", num, " is negative for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: custom bool pid count ", num, " is negative for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID));
		}
		if (num == 0)
		{
			return;
		}
		int[] array = new int[num];
		int customPIDMask = cntrHeader.ContainerInfo.CustomPIDMask;
		for (int i = 0; i < num; i++)
		{
			if (_reader.BaseStream.Position > rowEndOffset - 2)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the custom bool pid #", i + 1, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the custom bool pid #", i + 1, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID));
			}
			ushort num2 = _reader.ReadUInt16();
			array[i] = customPIDMask | num2;
			if (ContainerID.Project == cntrHeader.ContainerID)
			{
				array[i] = WinProjUtility.GetProjectNormalizedEnterpriseCustomField(array[i]);
			}
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959799908u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Read bool pid: " + array[i]));
			}
		}
		int byteCountForBoolValues = WinProjUtility.GetByteCountForBoolValues(array);
		if (0 >= byteCountForBoolValues)
		{
			return;
		}
		if (_reader.BaseStream.Position > rowEndOffset - byteCountForBoolValues)
		{
			throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the custom bool property values block of size ", byteCountForBoolValues, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the custom bool property values block of size ", byteCountForBoolValues, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID));
		}
		byte[] array2 = _reader.ReadBytes(byteCountForBoolValues);
		byte b = 128;
		for (int j = 0; j < array.Length; j++)
		{
			int num3 = j / 8;
			b = (byte)((j % 8 != 0) ? ((byte)(b >> 1)) : 128);
			int num4 = array[j];
			bool flag = b == (b & array2[num3]);
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				string message = "Read custom field " + num4;
				_wpTraceContext.Context.Error.SendTraceTag(959799910u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(message));
			}
			if (!cntrHeader.HasCustomFieldGuid(num4))
			{
				if (!CustomFields.IsTrueEnterpriseCustomField(num4))
				{
					cntrHeader.AddCustomFieldGuid(num4, CustomFields.ConvertMdPropIdToMdPropUId(num4));
				}
				else if (_wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959799911u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage("winproj did not provide guid for bool custom field " + num4 + " for container " + containerInfo.ContainerID));
				}
			}
			if (!cntrHeader.HasPidVarType(num4))
			{
				if (CustomFields.IsTrueEnterpriseCustomField(num4) && _wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959799912u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage("Found winproj bool custom field " + num4 + " with no var type in the header for container " + containerInfo.ContainerID));
				}
				cntrHeader.AddPidVarType(num4, VarEnum.VT_BOOL);
			}
			bool flag2 = true;
			bool flag3 = true;
			bool flag4 = true;
			CustomFieldMetadata customFieldMetadata = cfValues.GetCFMetadata(num4);
			if (customFieldMetadata == null)
			{
				flag2 = false;
			}
			else
			{
				if (CustomField.LocalType.Flag != customFieldMetadata.PropertyType)
				{
					flag3 = false;
				}
				if (cntrHeader.HasCustomFieldGuid(num4) && !cntrHeader.GetCustomFieldGuid(num4).Equals(customFieldMetadata.Guid))
				{
					flag4 = false;
				}
			}
			if (!flag2 || !flag4 || !flag3)
			{
				if (!WinProjUtility.IsGlobalCustomField(containerInfo.ContainerID, num4))
				{
					if (!flag2 && _wpTraceContext.ShouldTraceUnexpected)
					{
						_wpTraceContext.Context.Error.SendTraceTag(959799913u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Unknown local bool custom field pid ", num4, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID)));
					}
					if (flag2 && !flag3 && _wpTraceContext.ShouldTraceUnexpected)
					{
						_wpTraceContext.Context.Error.SendTraceTag(959799914u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Mismatched type for winproj bool local custom field pid ", num4, " server type ", customFieldMetadata.PropertyType, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID)));
					}
					if (flag2 && !flag4 && _wpTraceContext.ShouldTraceUnexpected)
					{
						_wpTraceContext.Context.Error.SendTraceTag(959799915u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Mismatched guids for winproj bool local custom field pid ", num4, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID)));
					}
				}
				Guid guid = PSUtility.NewSequentialUid();
				customFieldMetadata = new CustomFieldMetadata(guid, num4, CustomField.LocalType.Flag, 1, Guid.Empty, containerInfo.ContainerID, WinProjUtility.IsGlobalCustomField(containerInfo.ContainerID, num4), isWorkflowControlled: false, isMultilineText: false);
			}
			if (!customFieldMetadata.IsHiddenFromWinproj)
			{
				customFieldValues[customFieldMetadata] = flag;
			}
		}
	}

	private void ReadCustomNullProps(P12ContainerHeader cntrHeader, int rowEndOffset, CustomFieldValues cfValues, ref Dictionary<CustomFieldMetadata, object> customFieldValues)
	{
		ContainerInfo containerInfo = cntrHeader.ContainerInfo;
		if (_reader.BaseStream.Position > rowEndOffset - 2)
		{
			throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the null custom property count for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the null custom property count for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID));
		}
		ushort num = _reader.ReadUInt16();
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959799916u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Read null custom pid count = " + num));
		}
		if (0 > num)
		{
			throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: null custom pid count ", num, " is negative for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: null custom pid count ", num, " is negative for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID));
		}
		if (num == 0)
		{
			return;
		}
		int customPIDMask = cntrHeader.ContainerInfo.CustomPIDMask;
		for (int i = 0; i < num; i++)
		{
			if (_reader.BaseStream.Position > rowEndOffset - 2)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the null custom pid #", i + 1, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the null custom pid #", i + 1, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID));
			}
			int num2 = customPIDMask | _reader.ReadUInt16();
			if (ContainerID.Project == cntrHeader.ContainerID)
			{
				num2 = WinProjUtility.GetProjectNormalizedEnterpriseCustomField(num2);
			}
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				string message = "Read custom field " + num2;
				_wpTraceContext.Context.Error.SendTraceTag(959799917u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(message));
			}
			if (!cntrHeader.HasCustomFieldGuid(num2))
			{
				if (CustomFields.IsTrueEnterpriseCustomField(num2))
				{
					if (_wpTraceContext.ShouldTraceUnexpected)
					{
						_wpTraceContext.Context.Error.SendTraceTag(959799918u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("winproj did not provide guid for null custom field ", num2, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID)));
					}
				}
				else
				{
					cntrHeader.AddCustomFieldGuid(num2, CustomFields.ConvertMdPropIdToMdPropUId(num2));
				}
			}
			if (CustomFields.IsTrueEnterpriseCustomField(num2) && !cntrHeader.HasPidVarType(num2) && _wpTraceContext.ShouldTraceUnexpected)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959799919u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Found winproj null custom field ", num2, " with no var type in the header for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID)));
			}
			bool flag = true;
			bool flag2 = true;
			bool flag3 = true;
			CustomFieldMetadata cFMetadata = cfValues.GetCFMetadata(num2);
			if (cFMetadata == null)
			{
				flag = false;
			}
			else
			{
				if (!cntrHeader.HasPidVarType(num2) || cntrHeader.GetPidVarType(num2) != cFMetadata.VarType)
				{
					flag2 = false;
				}
				if (!cntrHeader.HasCustomFieldGuid(num2) || !cntrHeader.GetCustomFieldGuid(num2).Equals(cFMetadata.Guid))
				{
					flag3 = false;
				}
			}
			if (!flag || !flag3 || !flag2)
			{
				if (!WinProjUtility.IsGlobalCustomField(containerInfo.ContainerID, num2))
				{
					if (!flag && _wpTraceContext.ShouldTraceUnexpected)
					{
						_wpTraceContext.Context.Error.SendTraceTag(959799920u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Unknown local null custom field pid ", num2, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID)));
					}
					if (flag && !flag2 && !cFMetadata.IsHiddenFromWinproj)
					{
						VarEnum varEnum = ((!cntrHeader.HasPidVarType(num2)) ? VarEnum.VT_NULL : cntrHeader.GetPidVarType(num2));
						if (_wpTraceContext.ShouldTraceUnexpected)
						{
							_wpTraceContext.Context.Error.SendTraceTag(959799921u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Mismatched type for winproj null local custom field pid ", num2, " server type ", cFMetadata.PropertyType, "(", cFMetadata.VarType, ") client type ", varEnum, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID)));
						}
					}
					if (flag && !flag3 && _wpTraceContext.ShouldTraceUnexpected)
					{
						_wpTraceContext.Context.Error.SendTraceTag(959799922u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Mismatched guids for winproj null local custom field pid ", num2, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID)));
					}
				}
				if (_wpTraceContext.ShouldTraceHigh)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959799923u, _wpTraceContext.TraceCategory, ULSTraceLevel.High, _wpTraceContext.GetTraceMessage(string.Concat("Ignoring value deletion for winproj null custom field ", num2, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID)) + (flag ? (" IsHiddenFromWinproj=" + cFMetadata.IsHiddenFromWinproj) : ""));
				}
			}
			else if (!cFMetadata.IsHiddenFromWinproj)
			{
				customFieldValues[cFMetadata] = null;
			}
		}
	}

	private void ReadCustomNonNullProps(P12ContainerHeader cntrHeader, int rowEndOffset, CustomFieldValues cfValues, Dictionary<int, int> graphicalIndicators)
	{
		ContainerInfo containerInfo = cntrHeader.ContainerInfo;
		int customPIDMask = cntrHeader.ContainerInfo.CustomPIDMask;
		while (_reader.BaseStream.Position < rowEndOffset)
		{
			if (_reader.BaseStream.Position > rowEndOffset - 2)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the next non null custom property id for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the next non null custom property id for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID));
			}
			ushort num = _reader.ReadUInt16();
			int num2 = customPIDMask | num;
			if (ContainerID.Project == cntrHeader.ContainerID)
			{
				num2 = WinProjUtility.GetProjectNormalizedEnterpriseCustomField(num2);
			}
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959799924u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Read pid = " + num2));
			}
			if (!cntrHeader.HasCustomFieldGuid(num2))
			{
				if (CustomFields.IsTrueEnterpriseCustomField(num2))
				{
					if (_wpTraceContext.ShouldTraceUnexpected)
					{
						_wpTraceContext.Context.Error.SendTraceTag(959799925u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("winproj did not provide guid for non-null custom field ", num2, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID)));
					}
				}
				else
				{
					cntrHeader.AddCustomFieldGuid(num2, CustomFields.ConvertMdPropIdToMdPropUId(num2));
				}
			}
			if (!cntrHeader.HasPidVarType(num2))
			{
				if (_wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959799926u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("skipping custom field row because winproj did not provide var type for non-null custom field ", num2, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID)));
				}
				_reader.BaseStream.Seek(rowEndOffset, SeekOrigin.Begin);
				break;
			}
			VarEnum pidVarType = cntrHeader.GetPidVarType(num2);
			bool flag = true;
			bool flag2 = true;
			bool flag3 = true;
			CustomFieldMetadata customFieldMetadata = cfValues.GetCFMetadata(num2);
			if (customFieldMetadata == null)
			{
				flag = false;
			}
			else
			{
				if (pidVarType != customFieldMetadata.VarType)
				{
					flag2 = false;
				}
				if (!cntrHeader.HasCustomFieldGuid(num2) || !cntrHeader.GetCustomFieldGuid(num2).Equals(customFieldMetadata.Guid))
				{
					flag3 = false;
				}
			}
			if (!flag || !flag3 || !flag2)
			{
				if (!WinProjUtility.IsGlobalCustomField(containerInfo.ContainerID, num2))
				{
					if (!flag && _wpTraceContext.ShouldTraceUnexpected)
					{
						_wpTraceContext.Context.Error.SendTraceTag(959799927u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Unknown local non-null custom field pid ", num2, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID)));
					}
					if (flag && !flag2 && _wpTraceContext.ShouldTraceUnexpected)
					{
						_wpTraceContext.Context.Error.SendTraceTag(959799928u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Mismatched var type for winproj non-null local custom field pid ", num2, " server type ", customFieldMetadata.PropertyType, ", server varType = ", customFieldMetadata.VarType, ", winproj type = ", pidVarType, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID)));
					}
					if (flag && !flag3 && _wpTraceContext.ShouldTraceUnexpected)
					{
						_wpTraceContext.Context.Error.SendTraceTag(959799929u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Mismatched guids for winproj non-null local custom field pid ", num2, " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID)));
					}
				}
				Guid guid = PSUtility.NewSequentialUid();
				CustomField.LocalType customFieldType = WinProjUtility.GetCustomFieldType(pidVarType);
				Guid ltGuid = Guid.Empty;
				int maxValues = 1;
				if (VarEnum.VT_CLSID == pidVarType)
				{
					ltGuid = PSUtility.NewSequentialUid();
					maxValues = 250;
				}
				customFieldMetadata = new CustomFieldMetadata(guid, num2, customFieldType, maxValues, ltGuid, containerInfo.ContainerID, WinProjUtility.IsGlobalCustomField(containerInfo.ContainerID, num2), isWorkflowControlled: false, isMultilineText: false);
			}
			int num3 = WinProjUtility.GetSizeForVarType(pidVarType);
			if (int.MaxValue == num3)
			{
				if (VarEnum.VT_USERDEFINED == pidVarType)
				{
					num3 = 5;
				}
				else
				{
					if (_reader.BaseStream.Position > rowEndOffset - 4)
					{
						throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the non null custom property value size for pid ", num2.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the non null custom property value size for pid ", num2.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID));
					}
					num3 = _reader.ReadInt32();
					if (_wpTraceContext.ShouldTraceVerboseEx)
					{
						_wpTraceContext.Context.Error.SendTraceTag(959799930u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Read valsize = " + num3));
					}
					if (0 > num3)
					{
						throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: valSize ", num3, " is non positive for pid ", num2.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: valSize ", num3, " is non positive for pid ", num2.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID));
					}
				}
			}
			object graphicalIndicator = DBNull.Value;
			if (graphicalIndicators.ContainsKey(num2))
			{
				graphicalIndicator = graphicalIndicators[num2];
			}
			if (customFieldMetadata.HasLookupTable)
			{
				if (_reader.BaseStream.Position > rowEndOffset - 2)
				{
					throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the number of values for custom property", num2.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread the number of values for custom property", num2.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID));
				}
				short num4 = _reader.ReadInt16();
				if (_wpTraceContext.ShouldTraceVerboseEx)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959800112u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Read numValues = " + num4));
				}
				if (0 >= num4)
				{
					throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: number of values ", num4, " for custom property ", num2.ToString("X"), " is not positive for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: number of values ", num4, " for custom property ", num2.ToString("X"), " is not positive for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID));
				}
				object[] array = new object[num4];
				for (int i = 0; i < num4; i++)
				{
					object obj = ReadPropertyValue(customFieldMetadata, rowEndOffset, 16, cfValues, cntrHeader);
					if (_wpTraceContext.ShouldTraceVerboseEx)
					{
						string message = "pid " + num2;
						_wpTraceContext.Context.Error.SendTraceTag(959800113u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(message));
					}
					array[i] = obj;
				}
				if (1 < num4 && 1 >= customFieldMetadata.MaxValues)
				{
					if (!WinProjUtility.IsGlobalCustomField(containerInfo.ContainerID, num2))
					{
						throw new WinProjException(_wpTraceContext, string.Concat("Got multiple values for non null local custom field ", num2.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Got multiple values for non null local custom field ", num2.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID));
					}
					if (_wpTraceContext.ShouldTraceHigh)
					{
						_wpTraceContext.Context.Error.SendTraceTag(880436073u, _wpTraceContext.TraceCategory, ULSTraceLevel.High, _wpTraceContext.GetTraceMessage(string.Concat("ignoring multiple values for non null global custom field ", num2.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", containerInfo.ContainerID)));
					}
					array = new object[1] { array[0] };
				}
				if (!customFieldMetadata.IsHiddenFromWinproj)
				{
					List<SProcCommand> batchItems = cfValues.AddCFValue(customFieldMetadata, array, graphicalIndicator);
					AddToBatch(batchItems, isTransactional: true);
				}
				else if (_wpTraceContext.ShouldTraceVerboseEx)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959800114u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("PAM prevents writing value for pid " + num2));
				}
			}
			else
			{
				object obj2 = null;
				if (0 < num3)
				{
					obj2 = ReadPropertyValue(customFieldMetadata, rowEndOffset, num3, cfValues, cntrHeader);
				}
				if (_wpTraceContext.ShouldTraceVerboseEx)
				{
					string message2 = "pid " + num2;
					_wpTraceContext.Context.Error.SendTraceTag(959800115u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(message2));
				}
				if (customFieldMetadata.PropertyType == CustomField.LocalType.Date && !Validate.CheckDate((DateTime)obj2))
				{
					obj2 = null;
				}
				if (obj2 == DBNull.Value)
				{
					obj2 = null;
				}
				if (!customFieldMetadata.IsHiddenFromWinproj)
				{
					List<SProcCommand> batchItems2 = cfValues.AddCFValue(customFieldMetadata, obj2, graphicalIndicator);
					AddToBatch(batchItems2, isTransactional: true);
				}
				else if (_wpTraceContext.ShouldTraceVerboseEx)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959800116u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("PAM prevents writing value for pid " + num2));
				}
			}
		}
	}

	private object ReadPropertyValue(CustomFieldMetadata cfmd, int endOffset, int valSize, CustomFieldValues cfValues, P12ContainerHeader cntrHeader)
	{
		object obj = null;
		if (cfmd.HasLookupTable)
		{
			if (_reader.BaseStream.Position > endOffset - 16)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread lt custom property value for pid ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread lt custom property value for pid ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID));
			}
			if (valSize != 16)
			{
				if (_wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959800117u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Got invalid value size ", valSize, " for lookup table property: ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID)));
				}
				throw new WinProjException(_wpTraceContext, string.Concat("Got invalid value size ", valSize, " for lookup table property: ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Got invalid value size ", valSize, " for lookup table property: ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID));
			}
			byte[] b = _reader.ReadBytes(16);
			return new Guid(b);
		}
		switch (cfmd.PropertyType)
		{
		case CustomField.LocalType.Cost:
		case CustomField.LocalType.Number:
		{
			if (_reader.BaseStream.Position > endOffset - 8)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread type double custom property value for pid ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread type double custom property value for pid ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID));
			}
			if (valSize != 8)
			{
				if (_wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959800118u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Got invalid value size ", valSize, " for cost/number property: ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID)));
				}
				throw new WinProjException(_wpTraceContext, string.Concat("Got invalid value size ", valSize, " for cost/number type property: ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Got invalid value size ", valSize, " for cost/number type property: ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID));
			}
			double num2 = _reader.ReadDouble();
			if (!double.IsNaN(num2))
			{
				return System.Convert.ToDecimal(num2);
			}
			if (_wpTraceContext.ShouldTraceUnexpected)
			{
				_wpTraceContext.Context.Error.SendTraceTag(1635087210u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("NaN value found for cost/number type property: ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID)));
			}
			return DBNull.Value;
		}
		case CustomField.LocalType.Date:
		case CustomField.LocalType.FinishDate:
		case CustomField.LocalType.StartDate:
		{
			if (_reader.BaseStream.Position > endOffset - 4)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread date type custom property value for pid ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread date type custom property value for pid ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID));
			}
			if (valSize != 4)
			{
				if (_wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959800119u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Got invalid value size ", valSize, " for date type property: ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID)));
				}
				throw new WinProjException(_wpTraceContext, string.Concat("Got invalid value size ", valSize, " for date type property: ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Got invalid value size ", valSize, " for date type property: ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID));
			}
			int winProjDateTime = _reader.ReadInt32();
			return WinProjUtility.GetDateTime((uint)winProjDateTime);
		}
		case CustomField.LocalType.Duration:
		{
			if (_reader.BaseStream.Position > endOffset - 5)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread five byte duration type custom property value for pid ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread five byte duration type custom property value for pid ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID));
			}
			if (valSize != 5)
			{
				if (_wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959800120u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Got invalid value size ", valSize, " for duration type property: ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID)));
				}
				throw new WinProjException(_wpTraceContext, string.Concat("Got invalid value size ", valSize, " for duration type property: ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Got invalid value size ", valSize, " for duration type property: ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID));
			}
			int durValue = _reader.ReadInt32();
			byte durFormat = _reader.ReadByte();
			return new DurationValue(durValue, durFormat);
		}
		case CustomField.LocalType.Flag:
		{
			if (_reader.BaseStream.Position > endOffset - 2)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread flag type custom property value for pid ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread flag type custom property value for pid ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID));
			}
			if (valSize != 2)
			{
				_wpTraceContext.Context.Error.SendTraceTag(2213984u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("Got invalid value size ", valSize, " for date type property: ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID)));
				throw new WinProjException(_wpTraceContext, string.Concat("Got invalid value size ", valSize, " for flag type property: ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Got invalid value size ", valSize, " for flag type property: ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID));
			}
			ushort num = _reader.ReadUInt16();
			return num != 0;
		}
		case CustomField.LocalType.Text:
		{
			if (_reader.BaseStream.Position > endOffset - valSize)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread text type custom property valueof size ", valSize, " for pid ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: Insufficient\tstream size\tto\tread text type custom property valueof size ", valSize, " for pid ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID));
			}
			byte[] bytes = _reader.ReadBytes(valSize);
			return Encoding.Unicode.GetString(bytes);
		}
		default:
			throw new WinProjException(_wpTraceContext, string.Concat("Data\tformat error: unsupported custom field value type: ", cfmd.PropertyType, " for pid ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data\tformat error: unsupported custom field value type: ", cfmd.PropertyType, " for pid ", cfmd.Pid.ToString("X"), " for row ", cfValues.EntityGuid, " for container ", cntrHeader.ContainerID));
		}
	}

	private void ReadLookupTableStructureType(P12ContainerHeader cntrHeader, int endOffset, Row row)
	{
		if (_reader.BaseStream.Position > endOffset - 2)
		{
			throw new Exception("Data format error: Insufficient stream size to read lookup table structure value type ");
		}
		short num = _reader.ReadInt16();
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800161u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Read valueType = " + num));
		}
		Column col = new Column("DummyLTStructType", "@DummyLTStructType", DbType.Int16, "smallint", num);
		row.AddColumn(col);
	}

	private void ReadLookupTableStructureValue(P12ContainerHeader cntrHeader, int endOffset, Row row)
	{
		if (!row.HasColumn("DummyLTStructType"))
		{
			throw new WinProjException(_wpTraceContext, "Data format error: lt struct value found, but no type specified for row " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "Data format error: lt struct value found, but no type specified for row " + row.Guid);
		}
		Column column2 = row.GetColumn("DummyLTStructType");
		short num = (short)column2.Value;
		if (_reader.BaseStream.Position > endOffset - 4)
		{
			throw new WinProjException(_wpTraceContext, "Data format error: Insufficient stream size to read lookup table value size for row " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "Data format error: Insufficient stream size to read lookup table value size for row " + row.Guid);
		}
		int num2 = _reader.ReadInt32();
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800162u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("read valSize = " + num2 + " (" + num2.ToString("X") + ")"));
		}
		int num3 = num2;
		object propValue = null;
		string text2;
		string paramName;
		DbType dbType;
		string dbTypeStr;
		if (21 == num)
		{
			if (0 > num2)
			{
				throw new WinProjException(_wpTraceContext, "Data format error: lookup table string value size " + num2 + " is negative for row " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "Data format error: lookup table string value size " + num2 + " is negative for row " + row.Guid);
			}
			if (num2 != 0)
			{
				if (_reader.BaseStream.Position > endOffset - num2)
				{
					throw new WinProjException(_wpTraceContext, "Data\tformat error: Insufficient\tstream size\tto\tread lookup table string value of size " + num2 + " for row " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "Data\tformat error: Insufficient\tstream size\tto\tread lookup table string value of size " + num2 + " for row " + row.Guid);
				}
				byte[] bytes = _reader.ReadBytes(num2);
				string text = Encoding.Unicode.GetString(bytes);
				if (text != null)
				{
					propValue = text;
					int length = text.Length;
					for (int i = 0; i < length; i++)
					{
						if (text[i] == '\0')
						{
							propValue = text.Substring(0, i);
							break;
						}
					}
				}
			}
			text2 = "LT_VALUE_TEXT";
			paramName = "@" + text2;
			dbType = DbType.String;
			dbTypeStr = "NAME";
		}
		else if (9 == num || 15 == num)
		{
			num3 = 8;
			if (_reader.BaseStream.Position > endOffset - 8)
			{
				throw new WinProjException(_wpTraceContext, "Data format error: Insufficient stream size to read lookup table number value for row " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "Data format error: Insufficient stream size to read lookup table number value for row " + row.Guid);
			}
			if (num3 > num2)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data format error: mismatched value size for lookup table number value for row ", row.Guid, ", expected: ", num3, ", actual: ", num2), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data format error: mismatched value size for lookup table number value for row ", row.Guid, ", expected: ", num3, ", actual: ", num2));
			}
			double num4 = _reader.ReadDouble();
			if (!double.IsNaN(num4))
			{
				propValue = System.Convert.ToDecimal(num4);
			}
			else
			{
				if (_wpTraceContext.ShouldTraceUnexpected)
				{
					_wpTraceContext.Context.Error.SendTraceTag(1635087211u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage("NaN value found for lookup table number value for row " + row.Guid));
				}
				propValue = System.Convert.ToDecimal(0);
			}
			text2 = "LT_VALUE_NUM";
			paramName = "@" + text2;
			dbType = DbType.Decimal;
			dbTypeStr = "decimal(25,6)";
		}
		else if (4 == num || 4 == num || 27 == num)
		{
			num3 = 4;
			if (_reader.BaseStream.Position > endOffset - 4)
			{
				throw new WinProjException(_wpTraceContext, "Data format error: Insufficient stream size to read lookup table date value for row " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "Data format error: Insufficient stream size to read lookup table date value for row " + row.Guid);
			}
			if (num3 > num2)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data format error: mismatched value size for lookup table date value for row ", row.Guid, ", expected: ", num3, ", actual: ", num2), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data format error: mismatched value size for lookup table date value for row ", row.Guid, ", expected: ", num3, ", actual: ", num2));
			}
			int winProjDateTime = _reader.ReadInt32();
			propValue = WinProjUtility.GetDateTime((uint)winProjDateTime);
			text2 = "LT_VALUE_DATE";
			paramName = "@" + text2;
			dbType = DbType.DateTime;
			dbTypeStr = "datetime";
		}
		else
		{
			if (6 != num)
			{
				throw new WinProjException(_wpTraceContext, "Unknown value type for lookup table value: " + num + " for row " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "Unknown value type for lookup table value: " + num + " for row " + row.Guid);
			}
			num3 = 6;
			if (_reader.BaseStream.Position > endOffset - 6)
			{
				throw new WinProjException(_wpTraceContext, "Data format error: Insufficient stream size to read lookup table duration value for row " + row.Guid, PSErrorID.ActiveCacheInvalidDataFormat, "Data format error: Insufficient stream size to read lookup table duration value for row " + row.Guid);
			}
			if (num3 > num2)
			{
				throw new WinProjException(_wpTraceContext, string.Concat("Data format error: mismatched value size for lookup table duration value for row ", row.Guid, ", expected: ", num3, ", actual: ", num2), PSErrorID.ActiveCacheInvalidDataFormat, string.Concat("Data format error: mismatched value size for lookup table duration value for row ", row.Guid, ", expected: ", num3, ", actual: ", num2));
			}
			propValue = _reader.ReadInt32();
			byte b = (byte)_reader.ReadInt16();
			Column col = new Column("LT_VALUE_DUR_FMT", "@LT_VALUE_DUR_FMT", DbType.Byte, "tinyint", b);
			row.AddColumn(col);
			text2 = "LT_VALUE_DUR";
			paramName = "@" + text2;
			dbType = DbType.Int32;
			dbTypeStr = "int";
		}
		row.AddColumn(new Column(text2, paramName, dbType, dbTypeStr, propValue));
		if (num3 < num2)
		{
			_wpTraceContext.Context.Error.SendTraceTag(846031204u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("ignoring bytes for mismatched value size for lookup table value of type ", (PropertyType)num, " for row ", row.Guid, ", expected: ", num3, ", actual: ", num2)));
			_reader.ReadBytes(num2 - num3);
		}
	}

	private void AddToBatch(SProcCommand batchItem, bool isTransactional)
	{
		_saveProcessor.AddItem(batchItem, isTransactional);
	}

	private void AddToBatch(List<SProcCommand> batchItems, bool isTransactional)
	{
		foreach (SProcCommand batchItem in batchItems)
		{
			AddToBatch(batchItem, isTransactional);
		}
	}

	private void FlushDBChangesBatch()
	{
		_saveProcessor.NewBatch(_winProjDal.Store);
	}

	private void AddBaselineProperty(ContainerInfo cntrInfo, Row row, Property protoProp, int pid, object propval)
	{
		short baselineNumber = _winProjProjectData.GetBaselineNumber(_winProjDal.Dal, cntrInfo.ContainerID, pid);
		Dictionary<Property, object> baselineData = GetBaselineData(cntrInfo.ContainerID, row.Guid, baselineNumber);
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			string message = "Baseline: " + baselineNumber + ", pid: " + pid;
			_wpTraceContext.Context.Error.SendTraceTag(959800167u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(message));
		}
		if (baselineData.ContainsKey(protoProp))
		{
			string message2 = "Duplicate key found. Baseline: " + baselineNumber + ", pid: " + pid;
			_wpTraceContext.Context.Error.SendTraceTag(946303544u, _wpTraceContext.TraceCategory, ULSTraceLevel.Monitorable, _wpTraceContext.GetTraceMessage(message2));
		}
		else
		{
			baselineData.Add(protoProp, propval);
		}
	}

	private Dictionary<Property, object> GetBaselineData(ContainerID cntrId, Guid entityGuid, short baselineNum)
	{
		Dictionary<short, Dictionary<Property, object>> dictionary = null;
		if (_baselines.ContainsKey(entityGuid))
		{
			dictionary = _baselines[entityGuid];
		}
		else
		{
			dictionary = new Dictionary<short, Dictionary<Property, object>>();
			_baselines.Add(entityGuid, dictionary);
		}
		Dictionary<Property, object> dictionary2 = null;
		if (dictionary.ContainsKey(baselineNum))
		{
			dictionary2 = dictionary[baselineNum];
		}
		else
		{
			dictionary2 = new Dictionary<Property, object>();
			dictionary.Add(baselineNum, dictionary2);
		}
		return dictionary2;
	}

	private Property GetPrototypeBaselineProperty(ContainerID cntrId, Property prop)
	{
		return _winProjProjectData.GetPrototypeBaselineProperty(_winProjDal.Dal, cntrId, prop.WinprojPid);
	}

	private void ProcessBaselines(ContainerID cntrId)
	{
		if (_baselines == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		Dictionary<Guid, Dictionary<int, DataRow>> serverBaselines = ReadBaseline(cntrId, _projGuid);
		foreach (Guid key in _baselines.Keys)
		{
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959800168u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(string.Concat("Processing baseline for ", cntrId, ": ", key)));
			}
			Dictionary<short, Dictionary<Property, object>> dictionary = _baselines[key];
			if (dictionary == null)
			{
				continue;
			}
			foreach (short key2 in dictionary.Keys)
			{
				if (_wpTraceContext.ShouldTraceVerboseEx)
				{
					_wpTraceContext.Context.Error.SendTraceTag(959800169u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Processing baseline " + key2));
				}
				Dictionary<Property, object> dictionary2 = dictionary[key2];
				if (dictionary2 == null || 0 >= dictionary2.Count)
				{
					continue;
				}
				string guidColName = Metadata.GetContainerInfo(cntrId).GuidColName;
				string baselineNumberColumnName = Metadata.GetBaselineNumberColumnName(cntrId);
				if (1 == dictionary2.Count && ContainsContourDataOnly(cntrId, dictionary2) && !HasNonNullContourValues(cntrId, dictionary2))
				{
					if (_wpTraceContext.ShouldTraceVerboseEx)
					{
						_wpTraceContext.Context.Error.SendTraceTag(1599327u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(string.Concat("Skipping baseline ", key2, " for ", key, " of type ", cntrId, " as there is only contour data pid")));
					}
				}
				else if (CanDeleteBaseline(cntrId, key, key2, dictionary2, serverBaselines))
				{
					DeleteBaseline(cntrId, guidColName, key, baselineNumberColumnName, key2);
					if (_wpTraceContext.ShouldTraceVerboseEx)
					{
						_wpTraceContext.Context.Error.SendTraceTag(1599328u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Deleting baseline " + key2 + " for " + key));
					}
					num2++;
				}
				else
				{
					if (_wpTraceContext.ShouldTraceVerboseEx)
					{
						_wpTraceContext.Context.Error.SendTraceTag(959800172u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Creating or updating baseline " + key2 + " for " + key));
					}
					List<SProcCommand.Parameter> paramList = CreateBaselineParamList(guidColName, key, baselineNumberColumnName, key2, dictionary2);
					CreateOrUpdateBaseline(Metadata.GetCreateOrUpdateBaselineSPName(cntrId), paramList);
					num++;
				}
			}
		}
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800173u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Baselines updated: " + num + ", deleted: " + num2 + " for container " + cntrId));
		}
		_baselines.Clear();
	}

	private bool ContainsContourDataOnly(ContainerID cntrId, Dictionary<Property, object> baseline)
	{
		using (Dictionary<Property, object>.KeyCollection.Enumerator enumerator = baseline.Keys.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				Property current = enumerator.Current;
				return cntrId switch
				{
					ContainerID.Task => current.WinprojPid >= 188744834 && current.WinprojPid <= 188744844, 
					ContainerID.Resource => current.WinprojPid >= 205521637 && current.WinprojPid <= 205521647, 
					ContainerID.Assignment => current.WinprojPid >= 255853197 && current.WinprojPid <= 255853207, 
					_ => throw new WinProjException(_wpTraceContext, "Unknown container id for baseline: " + cntrId, PSErrorID.ActiveCacheInvalidDataFormat, "Unknown container id for baseline: " + cntrId), 
				};
			}
		}
		return false;
	}

	private bool HasNonNullContourValues(ContainerID cntrId, Dictionary<Property, object> baseline)
	{
		if (ContainerID.Task != cntrId && ContainerID.Resource != cntrId && ContainerID.Assignment != cntrId)
		{
			return false;
		}
		foreach (Property key in baseline.Keys)
		{
			if ((188744834 == key.WinprojPid || 205521637 == key.WinprojPid || 255853197 == key.WinprojPid) && !WinProjUtility.IsNullValue(key, baseline[key]))
			{
				return true;
			}
		}
		return false;
	}

	private bool CanDeleteBaseline(ContainerID cntrId, Guid entityGuid, int baselineNum, Dictionary<Property, object> baseline, Dictionary<Guid, Dictionary<int, DataRow>> serverBaselines)
	{
		HashSet<string> hashSet = new HashSet<string>();
		if (!IsNullBaselineValues(cntrId, entityGuid, baseline, hashSet) || HasNonNullContourValues(cntrId, baseline))
		{
			return false;
		}
		HashSet<string> nonNullServerBaselineValues = GetNonNullServerBaselineValues(cntrId, entityGuid, baselineNum, serverBaselines);
		if (!nonNullServerBaselineValues.Any())
		{
			return true;
		}
		foreach (string item in nonNullServerBaselineValues)
		{
			if (!hashSet.Contains(item))
			{
				return false;
			}
		}
		return true;
	}

	private HashSet<string> GetNonNullServerBaselineValues(ContainerID cntrId, Guid entityGuid, int baselineNum, Dictionary<Guid, Dictionary<int, DataRow>> ServerBaselines)
	{
		HashSet<string> hashSet = new HashSet<string>();
		if (ServerBaselines.ContainsKey(entityGuid) && ServerBaselines[entityGuid].ContainsKey(baselineNum))
		{
			DataRow dataRow = ServerBaselines[entityGuid][baselineNum];
			Dictionary<string, column> dictionary = cntrId switch
			{
				ContainerID.Task => TaskBaselineColumns.ColumnList, 
				ContainerID.Assignment => AssignmentBaselineColumns.ColumnList, 
				_ => ResourceBaselineColumns.ColumnList, 
			};
			try
			{
				foreach (KeyValuePair<string, column> item in dictionary)
				{
					if (!baselinesColumnsToSkip.Contains(item.Key) && DBNull.Value != dataRow[item.Key] && DBNull.Value != item.Value.defaultValue())
					{
						bool flag = false;
						if (dataRow[item.Key].GetType().Name switch
						{
							"Decimal" => ((decimal)dataRow[item.Key] == (decimal)item.Value.defaultValue() || dataRow[item.Key].Equals(WinProjConsts.BAD_WORK) || dataRow[item.Key].Equals(WinProjConsts.BAD_COST)) ? 1 : 0, 
							"Int32" => ((int)dataRow[item.Key] == (int)item.Value.defaultValue()) ? 1 : 0, 
							"Int16" => ((short)dataRow[item.Key] == (int)item.Value.defaultValue()) ? 1 : 0, 
							"DateTime" => (((DateTime)dataRow[item.Key]).Ticks == (int)item.Value.defaultValue()) ? 1 : 0, 
							_ => throw new WinProjException(_wpTraceContext, PSErrorID.GeneralInvalidOperation.ToString(), PSErrorID.GeneralInvalidOperation), 
						} == 0)
						{
							hashSet.Add(item.Key);
						}
					}
				}
			}
			catch (InvalidCastException ex)
			{
				_wpTraceContext.Context.Error.SendTraceTag(1599329u, _wpTraceContext.TraceCategory, ULSTraceLevel.Monitorable, _wpTraceContext.GetTraceMessage(ex.ToString()));
				ULS.FlushTrace();
				throw;
			}
		}
		return hashSet;
	}

	private bool IsNullBaselineValues(ContainerID cntrId, Guid entityGuid, Dictionary<Property, object> baseline, HashSet<string> baselineNullValues)
	{
		foreach (Property key in baseline.Keys)
		{
			object obj = baseline[key];
			if (ContainerID.Task == cntrId && (188743859 == key.WinprojPid || 188744853 == key.WinprojPid))
			{
				continue;
			}
			if (WinProjUtility.IsNullValue(key, obj))
			{
				baselineNullValues.Add(key.DatabaseColumnName);
				continue;
			}
			object obj2 = 0;
			obj2 = Metadata.GetColDefaultValue(key);
			if (obj2 == DBNull.Value)
			{
				obj2 = 0;
			}
			if (obj.Equals(obj2))
			{
				obj = DBNull.Value;
				baselineNullValues.Add(key.DatabaseColumnName);
				continue;
			}
			if (obj.Equals(WinProjConsts.BAD_WORK) || obj.Equals(WinProjConsts.BAD_COST) || obj.Equals(WinProjConsts.NA_VALUE))
			{
				obj = DBNull.Value;
				baselineNullValues.Add(key.DatabaseColumnName);
				continue;
			}
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				string text = string.Concat("Non-null baseline for ", entityGuid, " of type ", cntrId, " due to property: ", key);
				_wpTraceContext.Context.Error.SendTraceTag(879845987u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(string.Concat(text, ", default: ", (Metadata.GetColDefaultValue(key) == null) ? "null" : Metadata.GetColDefaultValue(key).ToString(), ", null check: ", WinProjUtility.IsNullValue(key, obj), ", default check: ", obj.Equals(Metadata.GetColDefaultValue(key)), ", value type: ", obj.GetType(), ", default type: ", (Metadata.GetColDefaultValue(key) == null) ? "null" : Metadata.GetColDefaultValue(key).GetType().ToString())));
			}
			return false;
		}
		return true;
	}

	private Dictionary<Guid, Dictionary<int, DataRow>> ReadBaseline(ContainerID cntrId, Guid projGuid)
	{
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(1599330u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("ReadBaseline for Project=" + projGuid));
		}
		string columnName;
		string columnName2;
		switch (cntrId)
		{
		case ContainerID.Task:
			columnName = "TASK_UID";
			columnName2 = "TB_BASE_NUM";
			break;
		case ContainerID.Assignment:
			columnName = "ASSN_UID";
			columnName2 = "AB_BASE_NUM";
			break;
		case ContainerID.Resource:
			columnName = "RES_UID";
			columnName2 = "RB_BASE_NUM";
			break;
		default:
			throw new WinProjException(_wpTraceContext, PSErrorID.GeneralInvalidOperation.ToString(), PSErrorID.GeneralInvalidOperation);
		}
		DataSet dataSet = _winProjDal.ReadBaselineForProject(projGuid, 0, cntrId == ContainerID.Resource, cntrId == ContainerID.Task, cntrId == ContainerID.Assignment, getDeletions: false, 11);
		DataTable dataTable = dataSet.Tables[0];
		Dictionary<Guid, Dictionary<int, DataRow>> dictionary = new Dictionary<Guid, Dictionary<int, DataRow>>();
		for (int i = 0; i < dataTable.Rows.Count; i++)
		{
			Guid key = (Guid)dataTable.Rows[i][columnName];
			int key2 = (short)dataTable.Rows[i][columnName2];
			if (!dictionary.ContainsKey(key))
			{
				dictionary.Add(key, new Dictionary<int, DataRow>());
			}
			dictionary[key].Add(key2, dataTable.Rows[i]);
		}
		return dictionary;
	}

	private void DeleteBaseline(ContainerID cntrId, string guidColName, Guid entityGuid, string baselineNumColName, short baselineNum)
	{
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800174u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Deleting baseline " + baselineNum + " for " + entityGuid));
		}
		string deleteBaselineSPName = Metadata.GetDeleteBaselineSPName(cntrId);
		List<SProcCommand.Parameter> list = new List<SProcCommand.Parameter>(5);
		SProcCommand.Parameter item = new SProcCommand.Parameter("@PROJ_UID", _projGuid, DbType.Guid);
		list.Add(item);
		SProcCommand.Parameter item2 = new SProcCommand.Parameter("@" + guidColName, entityGuid, DbType.Guid);
		list.Add(item2);
		SProcCommand.Parameter item3 = new SProcCommand.Parameter("@" + baselineNumColName, baselineNum, DbType.Int16);
		list.Add(item3);
		SProcCommand.Parameter item4 = new SProcCommand.Parameter("@DELETED_DATE", _saveTime, DbType.DateTime);
		list.Add(item4);
		SProcCommand.Parameter item5 = new SProcCommand.Parameter("@DELETED_REV_COUNTER", _modRevCounter, DbType.Int32);
		list.Add(item5);
		AddToBatch(new SProcCommand(deleteBaselineSPName, list), isTransactional: true);
	}

	private List<SProcCommand.Parameter> CreateBaselineParamList(string guidColName, Guid entityGuid, string baselineNumColName, short baselineNum, Dictionary<Property, object> baseline)
	{
		List<SProcCommand.Parameter> list = new List<SProcCommand.Parameter>(baseline.Count + 5);
		SProcCommand.Parameter item = new SProcCommand.Parameter("@PROJ_UID", _projGuid, DbType.Guid);
		list.Add(item);
		SProcCommand.Parameter item2 = new SProcCommand.Parameter("@" + guidColName, entityGuid, DbType.Guid);
		list.Add(item2);
		SProcCommand.Parameter item3 = new SProcCommand.Parameter("@" + baselineNumColName, baselineNum, DbType.Int16);
		list.Add(item3);
		SProcCommand.Parameter item4 = new SProcCommand.Parameter("@MOD_DATE", _saveTime, DbType.DateTime);
		list.Add(item4);
		SProcCommand.Parameter item5 = new SProcCommand.Parameter("@MOD_REV_COUNTER", _modRevCounter, DbType.Int32);
		list.Add(item5);
		foreach (Property key in baseline.Keys)
		{
			object obj = baseline[key];
			if (obj == null)
			{
				obj = DBNull.Value;
			}
			SProcCommand.Parameter item6 = new SProcCommand.Parameter(key.ParameterName, obj, Metadata.GetDbType(key));
			SProcCommand.Parameter item7 = new SProcCommand.Parameter("@HAS_" + key.ParameterName.Substring(1), true, DbType.Boolean);
			list.Add(item6);
			list.Add(item7);
		}
		return list;
	}

	private void CreateOrUpdateBaseline(string spName, List<SProcCommand.Parameter> paramList)
	{
		AddToBatch(new SProcCommand(spName, paramList), isTransactional: true);
	}

	private void GetProjectsUserCanAccess()
	{
		if (_projectsAllowed != null)
		{
			return;
		}
		Guid[] allProjectsResCanAccess = _winProjSecurity.SecurityWorker.GetAllProjectsResCanAccess(PSSecurityCategoryPermission.OpenProject, null);
		if (allProjectsResCanAccess == null || 0 >= allProjectsResCanAccess.Length)
		{
			_projectsAllowed = new Dictionary<Guid, object>();
			return;
		}
		_projectsAllowed = new Dictionary<Guid, object>(allProjectsResCanAccess.Length);
		if (_wpTraceContext.ShouldTraceVerboseEx)
		{
			_wpTraceContext.Context.Error.SendTraceTag(959800175u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Allowed Projects: "));
		}
		for (int i = 0; i < allProjectsResCanAccess.Length; i++)
		{
			_projectsAllowed.Add(allProjectsResCanAccess[i], null);
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959800176u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage(i + ": " + allProjectsResCanAccess[i]));
			}
		}
	}

	private void EnsureCanAccessOtherProject(ContainerInfo cntrInfo, Row row)
	{
		if (!row.HasColumn("TASK_EXT_PROJ_UID"))
		{
			return;
		}
		Column column2 = row.GetColumn("TASK_EXT_PROJ_UID");
		if (column2.IsNull)
		{
			return;
		}
		GetProjectsUserCanAccess();
		if (!_projectsAllowed.ContainsKey((Guid)column2.Value))
		{
			if (_wpTraceContext.ShouldTraceVerboseEx)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959800177u, _wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, _wpTraceContext.GetTraceMessage("Removing external project link with no access: " + column2.Value));
			}
			column2.Value = DBNull.Value;
			Column column3 = null;
			if (row.HasColumn("TASK_EXT_TASK_UID"))
			{
				column3 = row.GetColumn("TASK_EXT_TASK_UID");
			}
			else
			{
				Property property = cntrInfo.GetProperty(188744848);
				column3 = new Column(property.DatabaseColumnName, property.ParameterName, Metadata.GetDbType(property), Metadata.GetColType(property), DBNull.Value);
				row.AddColumn(column3);
			}
			column3.Value = DBNull.Value;
		}
	}

	internal void ProcessRow(Row row)
	{
		_saveProcessor.AddRow(row, transactional: false);
	}

	private static bool IsNull(object val)
	{
		if (val != null)
		{
			return DBNull.Value == val;
		}
		return true;
	}

	private static bool IsNullColumn(Column col)
	{
		if (col != null && !IsNull(col.Value) && (DbType.Guid != col.DbType || !Guid.Empty.Equals(col.Value)))
		{
			if (DbType.String == col.DbType || DbType.StringFixedLength == col.DbType || col.DbType == DbType.AnsiString || DbType.AnsiStringFixedLength == col.DbType)
			{
				return 0 >= ((string)col.Value).Length;
			}
			return false;
		}
		return true;
	}

	private void AppendDataToColumn(ContainerInfo cntrInfo, Guid projGuid, Guid rowGuid, Property prop, object data, DataStoreEnum store)
	{
		bool flag = data is string;
		string primaryTableName = Metadata.GetPrimaryTableName(cntrInfo.ContainerID);
		string guidColName = cntrInfo.GuidColName;
		string databaseColumnName = prop.DatabaseColumnName;
		List<SProcCommand.Parameter> list = new List<SProcCommand.Parameter>();
		list.Add(new SProcCommand.Parameter("@PROJ_UID", projGuid, DbType.Guid));
		list.Add(new SProcCommand.Parameter("@ROW_UID", rowGuid, DbType.Guid));
		list.Add(new SProcCommand.Parameter("@ROW_UID_COLUMN_NAME", guidColName, DbType.String));
		list.Add(new SProcCommand.Parameter("@TABLE_NAME", primaryTableName, DbType.String));
		if (flag)
		{
			list.Add(new SProcCommand.Parameter("@NTEXT_COLUMN_NAME", databaseColumnName, DbType.String));
			list.Add(new SProcCommand.Parameter("@NTEXT_DATA", data, DbType.String));
		}
		else
		{
			list.Add(new SProcCommand.Parameter("@IMAGE_COLUMN_NAME", databaseColumnName, DbType.String));
			list.Add(new SProcCommand.Parameter("@BINARY_DATA", data, DbType.Binary));
		}
		string spName = "MSP_WINPROJ_APPEND_BINARY_DATA";
		if (flag)
		{
			spName = "MSP_WINPROJ_APPEND_NTEXT_DATA";
		}
		AddToBatch(new SProcCommand(spName, list), isTransactional: true);
		FlushDBChangesBatch();
	}

	private static void FixupResourceType(Row row)
	{
		if (Row.RowType.Deleted != row.GetRowType())
		{
			Guid guid = row.Guid;
			decimal num = (decimal)row.GetColumn("RES_OPTINDX").Value;
			if (Microsoft.Office.Project.Server.Library.Resource.WinProjScratchResource == guid)
			{
				SetResourceType(row, Microsoft.Office.Project.Server.Library.Resource.Type.WinProjScratchpadResource);
			}
			else if (Microsoft.Office.Project.Server.Library.Resource.WinProjUnassignedResource == guid)
			{
				SetResourceType(row, Microsoft.Office.Project.Server.Library.Resource.Type.WinProjUnassignedResource);
			}
			else if (Microsoft.Office.Project.Server.Library.Resource.WinProjUnknownResource == guid)
			{
				SetResourceType(row, Microsoft.Office.Project.Server.Library.Resource.Type.WinProjUnknownResource);
			}
			else if (1m == num)
			{
				SetResourceType(row, Microsoft.Office.Project.Server.Library.Resource.Type.WinProjSummaryResource);
			}
		}
	}

	private static void SetResourceType(Row row, Microsoft.Office.Project.Server.Library.Resource.Type resType)
	{
		if (Row.RowType.Deleted != row.GetRowType())
		{
			Column column2 = row.GetColumn("RES_TYPE");
			if (column2 == null)
			{
				Property property = EntityCollection.Entities.ResourceEntity.GetProperty(205521194);
				column2 = new Column(property.DatabaseColumnName, property.ParameterName, Metadata.GetDbType(property), Metadata.GetColType(property), DBNull.Value);
				row.AddColumn(column2);
			}
			column2.Value = (short)resType;
		}
	}

	private static void FixupTaskType(Row row)
	{
		if (Row.RowType.Deleted != row.GetRowType())
		{
			Guid guid = row.Guid;
			if (Microsoft.Office.Project.Server.Library.Task.WinProjScratchTask == guid)
			{
				SetTaskType(row, 1000);
			}
			else if (Microsoft.Office.Project.Server.Library.Task.WinProjUnassignedTask == guid)
			{
				SetTaskType(row, 1000);
			}
			else if (Microsoft.Office.Project.Server.Library.Task.WinProjUnknownTask == guid)
			{
				SetTaskType(row, 1000);
			}
		}
	}

	private static void SetTaskType(Row row, short taskType)
	{
		if (Row.RowType.Deleted != row.GetRowType())
		{
			Column column2 = row.GetColumn("TASK_TYPE");
			if (column2 == null)
			{
				Property property = EntityCollection.Entities.TaskEntity.GetProperty(188743808);
				column2 = new Column(property.DatabaseColumnName, property.ParameterName, Metadata.GetDbType(property), Metadata.GetColType(property), DBNull.Value);
				row.AddColumn(column2);
			}
			column2.Value = taskType;
		}
	}

	private static void FixupLookupTableFullValue(Row row)
	{
		if (Row.RowType.Deleted != row.GetRowType())
		{
			object obj = null;
			if (!IsNullColumn(row.GetColumn("LT_VALUE_DATE")))
			{
				obj = row.GetColumn("LT_VALUE_DATE").Value;
			}
			else if (!IsNullColumn(row.GetColumn("LT_VALUE_DUR")))
			{
				obj = row.GetColumn("LT_VALUE_DUR").Value;
			}
			else if (!IsNullColumn(row.GetColumn("LT_VALUE_NUM")))
			{
				obj = row.GetColumn("LT_VALUE_NUM").Value;
			}
			else if (!IsNullColumn(row.GetColumn("LT_VALUE_TEXT")))
			{
				obj = row.GetColumn("LT_VALUE_TEXT").Value;
			}
			row.RemoveColumn("LT_VALUE_FULL");
			Column column2 = new Column("LT_VALUE_FULL", "@LT_VALUE_FULL", DbType.String, "NAME", DBNull.Value);
			if (obj != null)
			{
				column2.Value = obj.ToString();
				row.AddColumn(column2);
			}
		}
	}
}
