using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class ChunkSerializer
{
	private SProcCommandBatch _dbChangesBatch;

	private WinProjTraceContext _wpTraceContext;

	private WinProjDal _winProjDal;

	private Guid _projGuid;

	private List<Row> _rowsToUpdateViaTVP = new List<Row>();

	private List<ProjectDalBase.BackendContainerDataUdtRecord> backendBinaryRecords = new List<ProjectDalBase.BackendContainerDataUdtRecord>();

	internal ChunkSerializer(WinProjTraceContext wpTraceContext, DataStoreEnum store, Guid projGuid)
	{
		_wpTraceContext = wpTraceContext;
		_winProjDal = WinProjUtility.GetWinProjDal(wpTraceContext, store);
		_projGuid = projGuid;
		_dbChangesBatch = new SProcCommandBatch(wpTraceContext.Context, _winProjDal);
	}

	internal void ProcessRow(Row row)
	{
		row.SetContext(_wpTraceContext, _winProjDal);
		if (row.GetRowType() == Row.RowType.New && (row.ContainerID == ContainerID.Assignment || row.ContainerID == ContainerID.Link || row.ContainerID == ContainerID.Task))
		{
			_rowsToUpdateViaTVP.Add(row);
			return;
		}
		if (WinProj.TaskBoardSupportEnabled(_wpTraceContext.Context) && WinProj.IsBackendBinaryContainer(row.ContainerID))
		{
			if (row.GetRowType() == Row.RowType.New)
			{
				_rowsToUpdateViaTVP.Add(row);
				return;
			}
			ULS.SendTraceTag(24421315u, ULSCat.msoulscat_PS_ActiveCacheSave, ULSTraceLevel.High, "Received unsupported row type {1} for backend binary container {0}", row.Guid, row.GetRowType());
			return;
		}
		SProcCommand sProcCommand = row.Process();
		if (sProcCommand != null)
		{
			if (Row.RowType.Deleted == row.GetRowType())
			{
				FlushDBChangesBatch();
				ProcessSPCommand(sProcCommand, isTransactional: false);
				FlushDBChangesBatch();
			}
			else
			{
				ProcessSPCommand(sProcCommand, Row.RowType.New == row.GetRowType());
			}
		}
	}

	internal void ProcessSPCommand(SProcCommand batchItem, bool isTransactional)
	{
		if (!_winProjDal.CheckForCustomFieldChange(batchItem))
		{
			_dbChangesBatch.AddItem(batchItem, isTransactional);
		}
	}

	private DataTable GetDataTableFromContainer(ProjectServiceDataSet dataSet, ContainerID container)
	{
		return container switch
		{
			ContainerID.Assignment => dataSet.MSP_ASSIGNMENTS, 
			ContainerID.Task => dataSet.MSP_TASKS, 
			ContainerID.Link => dataSet.MSP_LINKS, 
			_ => throw new WinProjException(_wpTraceContext, "invalid container specified for TVP", PSErrorID.ActiveCacheInvalidDataFormat, "invalid container specified for TVP"), 
		};
	}

	internal void FlushTVPChanges()
	{
		FlushDBChangesBatch();
		if (_rowsToUpdateViaTVP.Count > 0)
		{
			using ProjectServiceDataSet projectServiceDataSet = new ProjectServiceDataSet();
			int projectTrackingMode = _winProjDal.GetProjectTrackingMode(_projGuid);
			List<Row> list = new List<Row>();
			foreach (Row item in _rowsToUpdateViaTVP)
			{
				if (WinProj.TaskBoardSupportEnabled(_wpTraceContext.Context) && WinProj.IsBackendBinaryContainer(item.ContainerID))
				{
					list.Add(item);
				}
				else
				{
					item.AddDataRowToTable(GetDataTableFromContainer(projectServiceDataSet, item.ContainerID), projectTrackingMode);
				}
			}
			if (list.Count > 0)
			{
				ULS.SendTraceTag(24421316u, ULSCat.msoulscat_PS_ActiveCacheSave, ULSTraceLevel.Medium, "Received {0} rows of backend binary containers", list.Count);
			}
			if (projectServiceDataSet.MSP_ASSIGNMENTS.Rows.Count > 0)
			{
				_winProjDal.Dal.Working.Assignment.UpdateAssignment(projectServiceDataSet.MSP_ASSIGNMENTS);
			}
			if (projectServiceDataSet.MSP_TASKS.Rows.Count > 0)
			{
				_winProjDal.Dal.Working.Task.UpdateTask(projectServiceDataSet.MSP_TASKS);
			}
			if (projectServiceDataSet.MSP_LINKS.Rows.Count > 0)
			{
				_winProjDal.Dal.Working.Project.UpdateLink(projectServiceDataSet.MSP_LINKS);
			}
			if (WinProj.TaskBoardSupportEnabled(_wpTraceContext.Context) && list.Count > 0)
			{
				_winProjDal.Dal.Working.Project.UpdateBackendContainerRecords(_projGuid, convertToUdtRecord(list));
			}
			projectServiceDataSet.Clear();
		}
		_winProjDal.FlushCustomFieldValuesChanges();
	}

	private IEnumerable<ProjectDalBase.BackendContainerDataUdtRecord> convertToUdtRecord(List<Row> newBackendCntrRowsToUpdate)
	{
		ULS.SendTraceTag(24421317u, ULSCat.msoulscat_PS_ActiveCacheSave, ULSTraceLevel.Medium, "Convert {0} backend binary container rows of type new to Udt record", newBackendCntrRowsToUpdate.Count);
		ProjectDalBase.BackendContainerDataUdtRecord udtRecord = new ProjectDalBase.BackendContainerDataUdtRecord();
		foreach (Row backendCntrRow in newBackendCntrRowsToUpdate)
		{
			udtRecord.PROJ_UID = _projGuid;
			udtRecord.CONTAINER_UID = backendCntrRow.Guid;
			udtRecord.CNTR_TYPE_UID = Guid.Parse(backendCntrRow.GetColumn("CNTR_TYPE_UID").Value.ToString());
			udtRecord.CNTR_TYPE_NAME = backendCntrRow.GetColumn("CNTR_TYPE_NAME").Value.ToString();
			udtRecord.BINARY_DATA = (byte[])backendCntrRow.GetColumn("BINARY_DATA").Value;
			if (backendCntrRow.GetRowType() == Row.RowType.New)
			{
				udtRecord.CREATED_DATE = DateTime.UtcNow;
			}
			udtRecord.MOD_DATE = DateTime.UtcNow;
			yield return udtRecord;
		}
	}

	internal void FlushDBChangesBatch()
	{
		_dbChangesBatch.ProcessRequest();
	}
}
