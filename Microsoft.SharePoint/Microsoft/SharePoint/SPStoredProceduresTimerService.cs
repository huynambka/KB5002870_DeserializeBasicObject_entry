using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint
{
	// Token: 0x02000173 RID: 371
	internal static class SPStoredProceduresTimerService
	{
		// Token: 0x060016A0 RID: 5792 RVA: 0x001899B3 File Offset: 0x00187BB3
		internal static void Ensure()
		{
		}

		// Token: 0x060016A1 RID: 5793 RVA: 0x001899B5 File Offset: 0x00187BB5
		static SPStoredProceduresTimerService()
		{
			SPStoredProceduresTimerService.Init("TimerService");
		}

		// Token: 0x060016A2 RID: 5794 RVA: 0x001899CC File Offset: 0x00187BCC
		private static void GetStoredProceduresBatch0(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_AddTimerJobHistory", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WebApplicationName", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobTitle", SqlDbType.NVarChar, 255, false, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ServerName", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@Status", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@StartTime", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@EndTime", SqlDbType.DateTime, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseName", SqlDbType.NVarChar, 128, false, false));
			list.Add(new StoredProcedureParameterInfo("@ErrorMessage", SqlDbType.NVarChar, 1000, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_CheckDatabaseConsistency", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_DefragmentIndices", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_DeleteOldTimerJobHistoryByRows", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@TargetRowCount", SqlDbType.BigInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetTimerJobHistory", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobStatus", SqlDbType.Int, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@MaximumId", SqlDbType.BigInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@MinimumId", SqlDbType.BigInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@MaximumRows", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetTimerJobHistoryEx", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@ServiceId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@WebApplicationId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@ServerId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@JobStatus", SqlDbType.Int, 0, false, true));
			list.Add(new StoredProcedureParameterInfo("@MaximumId", SqlDbType.BigInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@MinimumId", SqlDbType.BigInt, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@MaximumRows", SqlDbType.Int, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@DatabaseName", SqlDbType.NVarChar, 128, false, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetTimerJobLastRunTime", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@JobId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@LastRunTime", SqlDbType.DateTime, 0, true, true));
			list.Add(new StoredProcedureParameterInfo("@RequestGuid", SqlDbType.UniqueIdentifier, 0, true, true));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_GetVersion", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@VersionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.NVarChar, 64, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_SetVersion", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list.Add(new StoredProcedureParameterInfo("@VersionId", SqlDbType.UniqueIdentifier, 0, false, false));
			list.Add(new StoredProcedureParameterInfo("@Version", SqlDbType.NVarChar, 64, false, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_UpdateDatabaseDefaultOptions", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
		}

		// Token: 0x060016A3 RID: 5795 RVA: 0x00189EC0 File Offset: 0x001880C0
		private static void GetStoredProceduresBatch1(Dictionary<string, List<StoredProcedureParameterInfo>> procs)
		{
			List<StoredProcedureParameterInfo> list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_UpdateStatistics", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_UpdateStatisticsForProjectServer", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
			list = new List<StoredProcedureParameterInfo>();
			procs.Add("proc_UpdateStatisticsInternal", list);
			list.Add(new StoredProcedureParameterInfo("@RETURN_VALUE", SqlDbType.Int, 0, true, false));
		}

		// Token: 0x060016A4 RID: 5796 RVA: 0x00189F40 File Offset: 0x00188140
		private static void Init(string database)
		{
			if (SPStoredProceduresTimerService.s_procs == null)
			{
				lock (SPStoredProceduresTimerService.s_Lock)
				{
					if (SPStoredProceduresTimerService.s_procs == null)
					{
						Dictionary<string, List<StoredProcedureParameterInfo>> dictionary = new Dictionary<string, List<StoredProcedureParameterInfo>>();
						SPStoredProceduresTimerService.GetStoredProceduresBatch0(dictionary);
						SPStoredProceduresTimerService.GetStoredProceduresBatch1(dictionary);
						SPStoredProceduresTimerService.s_procs = dictionary;
						SPStoredProcedures.Add(database, dictionary);
					}
				}
			}
		}

		// Token: 0x060016A5 RID: 5797 RVA: 0x00189FA8 File Offset: 0x001881A8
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
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AddTimerJobHistory");
				if (ServiceId == null)
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
				}
				if (WebApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
				}
				if (WebApplicationName == null)
				{
					spsqlCommand.Parameters.Add("@WebApplicationName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebApplicationName", SqlDbType.NVarChar).Value = WebApplicationName;
				}
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (JobTitle == null)
				{
					spsqlCommand.Parameters.Add("@JobTitle", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobTitle", SqlDbType.NVarChar).Value = JobTitle;
				}
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
				if (ServerName == null)
				{
					spsqlCommand.Parameters.Add("@ServerName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerName", SqlDbType.NVarChar).Value = ServerName;
				}
				if (Status == null)
				{
					spsqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Status", SqlDbType.Int).Value = Status.Value;
				}
				if (StartTime == null)
				{
					spsqlCommand.Parameters.Add("@StartTime", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@StartTime", SqlDbType.DateTime).Value = StartTime.Value;
				}
				if (EndTime == null)
				{
					spsqlCommand.Parameters.Add("@EndTime", SqlDbType.DateTime).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@EndTime", SqlDbType.DateTime).Value = EndTime.Value;
				}
				if (DatabaseName == null)
				{
					spsqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar).Value = DatabaseName;
				}
				if (ErrorMessage == null)
				{
					spsqlCommand.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar).Value = ErrorMessage;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x0018A3A4 File Offset: 0x001885A4
		internal static SPSqlCommand proc_CheckDatabaseConsistency()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_CheckDatabaseConsistency");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016A7 RID: 5799 RVA: 0x0018A3E0 File Offset: 0x001885E0
		internal static SPSqlCommand proc_DefragmentIndices()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_DefragmentIndices");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x0018A41C File Offset: 0x0018861C
		internal static SPSqlCommand proc_DeleteOldTimerJobHistoryByRows(long? TargetRowCount)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_DeleteOldTimerJobHistoryByRows");
				if (TargetRowCount == null)
				{
					spsqlCommand.Parameters.Add("@TargetRowCount", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@TargetRowCount", SqlDbType.BigInt).Value = TargetRowCount.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x0018A4A0 File Offset: 0x001886A0
		internal static SPSqlCommand proc_GetTimerJobHistory(Guid? ServiceId, Guid? WebApplicationId, Guid? ServerId, Guid? JobId, int? JobStatus, long? MaximumId, long? MinimumId, int? MaximumRows)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_GetTimerJobHistory");
				if (ServiceId == null)
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
				}
				if (WebApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
				}
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (JobStatus != null)
				{
					spsqlCommand.Parameters.Add("@JobStatus", SqlDbType.Int).Value = JobStatus.Value;
				}
				if (MaximumId == null)
				{
					spsqlCommand.Parameters.Add("@MaximumId", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MaximumId", SqlDbType.BigInt).Value = MaximumId.Value;
				}
				if (MinimumId == null)
				{
					spsqlCommand.Parameters.Add("@MinimumId", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MinimumId", SqlDbType.BigInt).Value = MinimumId.Value;
				}
				if (MaximumRows == null)
				{
					spsqlCommand.Parameters.Add("@MaximumRows", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MaximumRows", SqlDbType.Int).Value = MaximumRows.Value;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x0018A714 File Offset: 0x00188914
		internal static SPSqlCommand proc_GetTimerJobHistoryEx(Guid? ServiceId, Guid? WebApplicationId, Guid? ServerId, Guid? JobId, int? JobStatus, long? MaximumId, long? MinimumId, int? MaximumRows, string DatabaseName)
		{
			if (DatabaseName != null && DatabaseName.Length > 128)
			{
				throw new ArgumentException("Length of parameter DatabaseName exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_GetTimerJobHistoryEx");
				if (ServiceId == null)
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServiceId", SqlDbType.UniqueIdentifier).Value = ServiceId.Value;
				}
				if (WebApplicationId == null)
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@WebApplicationId", SqlDbType.UniqueIdentifier).Value = WebApplicationId.Value;
				}
				if (ServerId == null)
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@ServerId", SqlDbType.UniqueIdentifier).Value = ServerId.Value;
				}
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				if (JobStatus != null)
				{
					spsqlCommand.Parameters.Add("@JobStatus", SqlDbType.Int).Value = JobStatus.Value;
				}
				if (MaximumId == null)
				{
					spsqlCommand.Parameters.Add("@MaximumId", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MaximumId", SqlDbType.BigInt).Value = MaximumId.Value;
				}
				if (MinimumId == null)
				{
					spsqlCommand.Parameters.Add("@MinimumId", SqlDbType.BigInt).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MinimumId", SqlDbType.BigInt).Value = MinimumId.Value;
				}
				if (MaximumRows == null)
				{
					spsqlCommand.Parameters.Add("@MaximumRows", SqlDbType.Int).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@MaximumRows", SqlDbType.Int).Value = MaximumRows.Value;
				}
				if (DatabaseName != null)
				{
					spsqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar).Value = DatabaseName;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x0018A9C0 File Offset: 0x00188BC0
		internal static SPSqlCommand proc_GetTimerJobLastRunTime(Guid? JobId, out SqlParameter LastRunTime)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_GetTimerJobLastRunTime");
				if (JobId == null)
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier).Value = JobId.Value;
				}
				LastRunTime = spsqlCommand.Parameters.Add("@LastRunTime", SqlDbType.DateTime);
				LastRunTime.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x0018AA60 File Offset: 0x00188C60
		internal static SPSqlCommand proc_GetVersion(Guid? VersionId, out SqlParameter Version)
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_GetVersion");
				if (VersionId == null)
				{
					spsqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier).Value = VersionId.Value;
				}
				Version = spsqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar, 64);
				Version.Direction = ParameterDirection.Output;
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016AD RID: 5805 RVA: 0x0018AB04 File Offset: 0x00188D04
		internal static SPSqlCommand proc_SetVersion(Guid? VersionId, string Version)
		{
			if (Version != null && Version.Length > 64)
			{
				throw new ArgumentException("Length of parameter Version exceeds specified max for the column");
			}
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_SetVersion");
				if (VersionId == null)
				{
					spsqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@VersionId", SqlDbType.UniqueIdentifier).Value = VersionId.Value;
				}
				if (Version == null)
				{
					spsqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar).Value = DBNull.Value;
				}
				else
				{
					spsqlCommand.Parameters.Add("@Version", SqlDbType.NVarChar).Value = Version;
				}
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016AE RID: 5806 RVA: 0x0018ABDC File Offset: 0x00188DDC
		internal static SPSqlCommand proc_UpdateDatabaseDefaultOptions()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_UpdateDatabaseDefaultOptions");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016AF RID: 5807 RVA: 0x0018AC18 File Offset: 0x00188E18
		internal static SPSqlCommand proc_UpdateStatistics()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_UpdateStatistics");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016B0 RID: 5808 RVA: 0x0018AC54 File Offset: 0x00188E54
		internal static SPSqlCommand proc_UpdateStatisticsForProjectServer()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_UpdateStatisticsForProjectServer");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x060016B1 RID: 5809 RVA: 0x0018AC90 File Offset: 0x00188E90
		internal static SPSqlCommand proc_UpdateStatisticsInternal()
		{
			SPSqlCommand spsqlCommand = new SPSqlCommand();
			try
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_UpdateStatisticsInternal");
			}
			catch
			{
				spsqlCommand.Dispose();
				throw;
			}
			return spsqlCommand;
		}

		// Token: 0x04000AB6 RID: 2742
		private static Dictionary<string, List<StoredProcedureParameterInfo>> s_procs;

		// Token: 0x04000AB7 RID: 2743
		private static object s_Lock = new object();

		// Token: 0x02000174 RID: 372
		internal class tvpArrayOfGuids
		{
			// Token: 0x060016B2 RID: 5810 RVA: 0x0018ACCC File Offset: 0x00188ECC
			internal tvpArrayOfGuids(SPSqlCommand cmd, string fieldName)
			{
				this.m_data = Schema.GetSchema("TimerService").TVPs["tvpArrayOfGuids"].BindToSqlCommand(cmd, fieldName);
			}

			// Token: 0x060016B3 RID: 5811 RVA: 0x0018AD00 File Offset: 0x00188F00
			internal void Add(Guid GuidValue)
			{
				this.m_data.Rows.Add(new object[] { GuidValue });
			}

			// Token: 0x04000AB8 RID: 2744
			private DataTable m_data;
		}
	}
}
