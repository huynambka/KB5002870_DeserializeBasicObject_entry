using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint;

internal static class SPStoredProceduresTimerService
{
	internal class tvpArrayOfGuids
	{
		private DataTable m_data;

		internal tvpArrayOfGuids(SPSqlCommand cmd, string fieldName)
		{
			m_data = Schema.GetSchema("TimerService").TVPs["tvpArrayOfGuids"].BindToSqlCommand(cmd, fieldName);
		}

		internal void Add(Guid GuidValue)
		{
			m_data.Rows.Add(GuidValue);
		}
	}

	private static Dictionary<string, List<StoredProcedureParameterInfo>> s_procs;

	private static object s_Lock;

	internal static void Ensure()
	{
	}

	static SPStoredProceduresTimerService()
	{
		s_Lock = new object();
		Init("TimerService");
	}

	private static void GetStoredProceduresBatch0(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_AddTimerJobHistory", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebApplicationName", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobTitle", SqlDbType.NVarChar, 255, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerName", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Status", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@StartTime", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@EndTime", SqlDbType.DateTime, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseName", SqlDbType.NVarChar, 128, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ErrorMessage", SqlDbType.NVarChar, 1000, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_CheckDatabaseConsistency", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_DefragmentIndices", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_DeleteOldTimerJobHistoryByRows", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@TargetRowCount", SqlDbType.BigInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetTimerJobHistory", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobStatus", SqlDbType.Int, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@MaximumId", SqlDbType.BigInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MinimumId", SqlDbType.BigInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MaximumRows", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetTimerJobHistoryEx", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobStatus", SqlDbType.Int, 0, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@MaximumId", SqlDbType.BigInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MinimumId", SqlDbType.BigInt, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@MaximumRows", SqlDbType.Int, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@DatabaseName", SqlDbType.NVarChar, 128, output: false, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetTimerJobLastRunTime", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@LastRunTime", SqlDbType.DateTime, 0, output: true, hasDefault: true));
		list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, output: true, hasDefault: true));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_GetVersion", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VersionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.NVarChar, 64, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_SetVersion", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@VersionId", SqlDbType.UniqueIdentifier, 0, output: false, hasDefault: false));
		list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.NVarChar, 64, output: false, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_UpdateDatabaseDefaultOptions", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
	}

	private static void GetStoredProceduresBatch1(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
	{
		List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_UpdateStatistics", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_UpdateStatisticsForProjectServer", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
		list = new List<StoredProcedureParameterInfo>();
		procs.Add("proc_UpdateStatisticsInternal", list);
		list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, output: true, hasDefault: false));
	}

	private static void Init(string database)
	{
		if (s_procs != null)
		{
			return;
		}
		lock (s_Lock)
		{
			if (s_procs == null)
			{
				Dictionary<string, List<StoredProcedureParameterInfo>> procs = new Dictionary<string, List<StoredProcedureParameterInfo>>();
				GetStoredProceduresBatch0(procs);
				GetStoredProceduresBatch1(procs);
				s_procs = procs;
				SPStoredProcedures.Add(database, procs);
			}
		}
	}

	internal static SPSqlCommand proc_AddTimerJobHistory(Guid? ServiceId, Guid? WebApplicationId, string WebApplicationName, Guid? JobId, string JobTitle, Guid? ServerId, string ServerName, int? Status, DateTime? StartTime, DateTime? EndTime, string DatabaseName, string ErrorMessage)
	{
		if (WebApplicationName != null && WebApplicationName.Length > 255)
		{
			throw new ArgumentException("Length of parameter WebApplicationName exceeds specified max for the column");
		}
		if (JobTitle != null && JobTitle.Length > 255)
		{
			throw new ArgumentException("Length of parameter JobTitle exceeds specified max for the column");
		}
		if (ServerName != null && ServerName.Length > 128)
		{
			throw new ArgumentException("Length of parameter ServerName exceeds specified max for the column");
		}
		if (DatabaseName != null && DatabaseName.Length > 128)
		{
			throw new ArgumentException("Length of parameter DatabaseName exceeds specified max for the column");
		}
		if (ErrorMessage != null && ErrorMessage.Length > 1000)
		{
			throw new ArgumentException("Length of parameter ErrorMessage exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_AddTimerJobHistory");
			if (!ServiceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
			}
			if (!WebApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
			}
			if (WebApplicationName == null)
			{
				sPSqlCommand.Parameters.Add("@WebApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebApplicationName", SqlDbType.NVarChar).Value = WebApplicationName;
			}
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (JobTitle == null)
			{
				sPSqlCommand.Parameters.Add("@JobTitle", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobTitle", SqlDbType.NVarChar).Value = JobTitle;
			}
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (ServerName == null)
			{
				sPSqlCommand.Parameters.Add("@ServerName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerName", SqlDbType.NVarChar).Value = ServerName;
			}
			if (!Status.HasValue)
			{
				sPSqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = Status.Value;
			}
			if (!StartTime.HasValue)
			{
				sPSqlCommand.Parameters.Add("@StartTime", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@StartTime", SqlDbType.DateTime).Value = StartTime.Value;
			}
			if (!EndTime.HasValue)
			{
				sPSqlCommand.Parameters.Add("@EndTime", SqlDbType.DateTime).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@EndTime", SqlDbType.DateTime).Value = EndTime.Value;
			}
			if (DatabaseName == null)
			{
				sPSqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar).Value = DatabaseName;
			}
			if (ErrorMessage == null)
			{
				sPSqlCommand.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar).Value = ErrorMessage;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_CheckDatabaseConsistency()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_CheckDatabaseConsistency");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_DefragmentIndices()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_DefragmentIndices");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_DeleteOldTimerJobHistoryByRows(long? TargetRowCount)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_DeleteOldTimerJobHistoryByRows");
			if (!TargetRowCount.HasValue)
			{
				sPSqlCommand.Parameters.Add("@TargetRowCount", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@TargetRowCount", SqlDbType.BigInt).Value = TargetRowCount.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_GetTimerJobHistory(Guid? ServiceId, Guid? WebApplicationId, Guid? ServerId, Guid? JobId, int? JobStatus, long? MaximumId, long? MinimumId, int? MaximumRows)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_GetTimerJobHistory");
			if (!ServiceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
			}
			if (!WebApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
			}
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (JobStatus.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobStatus", SqlDbType.Int).Value = JobStatus.Value;
			}
			if (!MaximumId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MaximumId", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MaximumId", SqlDbType.BigInt).Value = MaximumId.Value;
			}
			if (!MinimumId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MinimumId", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MinimumId", SqlDbType.BigInt).Value = MinimumId.Value;
			}
			if (!MaximumRows.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MaximumRows", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MaximumRows", SqlDbType.Int).Value = MaximumRows.Value;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_GetTimerJobHistoryEx(Guid? ServiceId, Guid? WebApplicationId, Guid? ServerId, Guid? JobId, int? JobStatus, long? MaximumId, long? MinimumId, int? MaximumRows, string DatabaseName)
	{
		if (DatabaseName != null && DatabaseName.Length > 128)
		{
			throw new ArgumentException("Length of parameter DatabaseName exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_GetTimerJobHistoryEx");
			if (!ServiceId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
			}
			if (!WebApplicationId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
			}
			if (!ServerId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
			}
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			if (JobStatus.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobStatus", SqlDbType.Int).Value = JobStatus.Value;
			}
			if (!MaximumId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MaximumId", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MaximumId", SqlDbType.BigInt).Value = MaximumId.Value;
			}
			if (!MinimumId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MinimumId", SqlDbType.BigInt).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MinimumId", SqlDbType.BigInt).Value = MinimumId.Value;
			}
			if (!MaximumRows.HasValue)
			{
				sPSqlCommand.Parameters.Add("@MaximumRows", SqlDbType.Int).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@MaximumRows", SqlDbType.Int).Value = MaximumRows.Value;
			}
			if (DatabaseName != null)
			{
				sPSqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar).Value = DatabaseName;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_GetTimerJobLastRunTime(Guid? JobId, out SqlParameter LastRunTime)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_GetTimerJobLastRunTime");
			if (!JobId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
			}
			LastRunTime = sPSqlCommand.Parameters.Add("@LastRunTime", SqlDbType.DateTime);
			LastRunTime.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_GetVersion(Guid? VersionId, out SqlParameter Version)
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_GetVersion");
			if (!VersionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier).Value = VersionId.Value;
			}
			Version = sPSqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar, 64);
			Version.Direction = ParameterDirection.Output;
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_SetVersion(Guid? VersionId, string Version)
	{
		if (Version != null && Version.Length > 64)
		{
			throw new ArgumentException("Length of parameter Version exceeds specified max for the column");
		}
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_SetVersion");
			if (!VersionId.HasValue)
			{
				sPSqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier).Value = VersionId.Value;
			}
			if (Version == null)
			{
				sPSqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar).Value = DBNull.Value;
			}
			else
			{
				sPSqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar).Value = Version;
			}
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
		return sPSqlCommand;
	}

	internal static SPSqlCommand proc_UpdateDatabaseDefaultOptions()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_UpdateDatabaseDefaultOptions");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_UpdateStatistics()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_UpdateStatistics");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_UpdateStatisticsForProjectServer()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_UpdateStatisticsForProjectServer");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}

	internal static SPSqlCommand proc_UpdateStatisticsInternal()
	{
		SPSqlCommand sPSqlCommand = new SPSqlCommand();
		try
		{
			sPSqlCommand.SetStoredProcedure("dbo.proc_UpdateStatisticsInternal");
			return sPSqlCommand;
		}
		catch
		{
			sPSqlCommand.Dispose();
			throw;
		}
	}
}
