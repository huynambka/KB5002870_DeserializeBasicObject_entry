using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.ServiceModel;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Diagnostics.ULSEventTemplates;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.ConversionServices;

internal static class Log
{
	internal static class Level
	{
		internal static ULSTraceLevel Verbose = ULSTraceLevel.Verbose;

		internal static ULSTraceLevel Info = ULSTraceLevel.Medium;

		internal static ULSTraceLevel Warning = ULSTraceLevel.Monitorable;

		internal static ULSTraceLevel Error = ULSTraceLevel.Unexpected;
	}

	internal static class Category
	{
		internal static ULSCatBase Generic = ULSCat.msoulscat_WordServices_General;

		internal static ULSCatBase ServiceInit = ULSCat.msoulscat_WordServices_ServiceInit;

		internal static ULSCatBase ObjectModel = ULSCat.msoulscat_WordServices_ObjectModel;

		internal static ULSCatBase TimerJob = ULSCat.msoulscat_WordServices_TimerJob;

		internal static ULSCatBase SaveDocument = ULSCat.msoulscat_WordServices_DocSave;

		internal static ULSCatBase DatabaseInteraction = ULSCat.msoulscat_WordServices_DatabaseInteraction;

		internal static ULSCatBase BackupRestore = ULSCat.msoulscat_WordServices_BackupRestore;

		internal static ULSCatBase PowerShell = ULSCat.msoulscat_WordServices_PowerShell;

		internal static ULSCatBase AdminUI = ULSCat.msoulscat_WordServices_AdminUI;

		internal static ULSCatBase SyncJob = ULSCat.msoulscat_WordServices_SyncJob;
	}

	internal static class POID
	{
		internal static Microsoft.Office.Server.Diagnostics.POID ConvSrvOmInstance_Obj = Microsoft.Office.Server.Diagnostics.POID.WdSrvOmInstance_Obj;

		internal static Microsoft.Office.Server.Diagnostics.POID ConvSrvAppInstance_Obj = Microsoft.Office.Server.Diagnostics.POID.WdSrvAppInstance_Obj;
	}

	internal static class PCID
	{
		internal static Microsoft.Office.Server.Diagnostics.PCID ConvSrvOmJobStart = Microsoft.Office.Server.Diagnostics.PCID.WdSrvOmJobStart;

		internal static Microsoft.Office.Server.Diagnostics.PCID ConvSrvOmJobStartBase = Microsoft.Office.Server.Diagnostics.PCID.WdSrvOmJobStartBase;

		internal static Microsoft.Office.Server.Diagnostics.PCID ConvSrvTimerJobDuration = Microsoft.Office.Server.Diagnostics.PCID.WdSrvTimerJobDuration;

		internal static Microsoft.Office.Server.Diagnostics.PCID ConvSrvTimerJobDurationBase = Microsoft.Office.Server.Diagnostics.PCID.WdSrvTimerJobDurationBase;
	}

	internal static class Event
	{
		internal static ULSEvent_xss SqlExceptionEvent = ULSEvent.eventWordServicesSqlExceptionEvent;

		internal static ULSEvent_ss ItemExceededMaxSyncConversion = ULSEvent.eventWordServicesItemExceededMaxSyncConversion;

		internal static ULSEvent_ss TimerJobInactive = ULSEvent.eventWordServicesTimerJobInactive;
	}

	internal delegate void SqmDataPointDelegate1(SQMDP dataPoint, uint value1);

	internal delegate void SqmDataPointDelegate2(SQMDP dataPoint, uint value1, uint value2);

	internal static void Trace(ULSCatBase category, ULSTraceLevel level, string message)
	{
		ULS.SendTraceTag(0u, category, level, message);
	}

	internal static void TraceTag(uint tag, ULSCatBase category, ULSTraceLevel level, string message)
	{
		ULS.SendTraceTag(tag, category, level, message);
	}

	internal static void Trace(ULSCatBase category, ULSTraceLevel level, string formatString, params object[] data)
	{
		ULS.SendTraceTag(0u, category, level, formatString, data);
	}

	internal static void TraceTag(uint tag, ULSCatBase category, ULSTraceLevel level, string formatString, params object[] data)
	{
		ULS.SendTraceTag(tag, category, level, formatString, data);
	}

	internal static bool ShouldTrace(ULSCatBase category, ULSTraceLevel level)
	{
		return ULS.ShouldTrace(category, level);
	}

	[Conditional("DEBUG")]
	internal static void DebugAssert(ULSCatBase category, bool condition, string formatString, params object[] data)
	{
	}

	[Conditional("DEBUG")]
	internal static void DebugAssertTag(uint tag, ULSCatBase category, bool condition, string formatString, params object[] data)
	{
	}

	internal static void ShipAssert(ULSCatBase category, bool condition, string formatString, params object[] data)
	{
		ULS.ShipAssertTag(0u, category, condition, formatString, data);
	}

	internal static void ShipAssertTag(uint tag, ULSCatBase category, bool condition, string formatString, params object[] data)
	{
		ULS.ShipAssertTag(tag, category, condition, formatString, data);
	}

	internal static void SendSqlException(ULSCatBase category, SqlException sqlException, string format, params object[] data)
	{
		SendSqlExceptionTag(0u, category, sqlException, format, data);
	}

	internal static void SendSqlExceptionTag(uint tag, ULSCatBase category, SqlException sqlException, string format, params object[] data)
	{
		if (sqlException.Number == 3906)
		{
			TraceTag(tag, category, Level.Warning, format + " Database is READ-ONLY.", data);
			throw new FaultException<ReadOnlyFault>(new ReadOnlyFault(), sqlException.Message);
		}
		if (sqlException.Class >= 11 && sqlException.Class <= 16)
		{
			SendExceptionTag(tag, category, sqlException, format, data);
		}
		else
		{
			TraceTag(tag, category, Level.Error, format, data);
		}
		if (ShouldTrace(category, Level.Verbose))
		{
			TraceTag(tag, category, Level.Verbose, "Error continuation . . .");
			int num = 0;
			foreach (SqlError error in sqlException.Errors)
			{
				TraceTag(tag, category, Level.Verbose, "Error {0}:  code - '{1}'; procedure - '{2}'; linenumber - '{3}'; message - '{4}'", num, error.Number, error.Procedure, error.LineNumber, error.Message);
				num++;
			}
		}
		Event.SqlExceptionEvent.Send(sqlException.ErrorCode, sqlException.Message, sqlException.HelpLink ?? string.Empty);
	}

	internal static void SendExceptionTag(uint tag, ULSCatBase category, Exception exc)
	{
		ULS.SendExceptionTag(tag, category, exc);
	}

	internal static void SendException(ULSCatBase category, Exception exc)
	{
		ULS.SendExceptionTag(0u, category, exc);
	}

	internal static void SendExceptionTag(uint tag, ULSCatBase category, Exception exc, string formatString, params object[] data)
	{
		ULS.SendExceptionTag(tag, category, exc, formatString, data);
	}

	internal static void SendException(ULSCatBase category, Exception exc, string formatString, params object[] data)
	{
		ULS.SendExceptionTag(0u, category, exc, formatString, data);
	}

	internal static string ToTraceString(this SPPersistedObject obj, string format, string baseString, IFormatProvider formatProvider)
	{
		if (string.IsNullOrEmpty(format))
		{
			return ((object)obj).ToString();
		}
		if (format.Equals("T"))
		{
			if (obj.Name == null)
			{
				return obj.ToFixedTraceString(format, baseString, formatProvider);
			}
			return baseString + " '" + obj.Name + "'";
		}
		return ((object)obj).ToString();
	}

	internal static string ToFixedTraceString(this object obj, string format, string fixedString, IFormatProvider formatProvider)
	{
		if (string.IsNullOrEmpty(format))
		{
			return obj.ToString();
		}
		if (format.Equals("T"))
		{
			return fixedString;
		}
		return obj.ToString();
	}

	internal static Stopwatch StartPerfStopwatch()
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		return stopwatch;
	}

	internal static void StopPerfStopwatch(Stopwatch stopwatch, Microsoft.Office.Server.Diagnostics.POID instanceId, string instanceName, Microsoft.Office.Server.Diagnostics.PCID counterId, Microsoft.Office.Server.Diagnostics.PCID baseCounterId)
	{
		stopwatch.Stop();
		ULSPerfmonInstance instance = ULSPerfmonInstanceManager.GetInstance(instanceId, instanceName);
		instance.PerfmonIncrement(counterId, stopwatch.ElapsedTicks);
		instance.PerfmonIncrement(baseCounterId, 1L);
	}

	internal static void SqmDataPointSafely1(SqmDataPointDelegate1 function, SQMDP dataPoint, uint value1)
	{
		try
		{
			TraceTag(1832023660u, Category.Generic, Level.Verbose, "SQM: Checking if enabled");
			if (SQM.IsSqmEnabled())
			{
				TraceTag(1832023661u, Category.Generic, Level.Verbose, "SQM: Writing {0} ({1}); value = {2}", dataPoint, (int)dataPoint, value1);
				function(dataPoint, value1);
				TraceTag(1832023662u, Category.Generic, Level.Verbose, "SQM: Complete");
			}
		}
		catch (Exception ex)
		{
			TraceTag(1832023663u, Category.Generic, Level.Error, "SQM: Error writing {0} ({1}): {2}", dataPoint, (int)dataPoint, ex);
		}
	}

	internal static void SqmDataPointSafely2(SqmDataPointDelegate2 function, SQMDP dataPoint, uint value1, uint value2)
	{
		try
		{
			TraceTag(1832023664u, Category.Generic, Level.Verbose, "SQM: Checking if enabled");
			if (SQM.IsSqmEnabled())
			{
				TraceTag(1832023665u, Category.Generic, Level.Verbose, "SQM: Writing {0} ({1}); value1 = {2}; value2 = {3}", dataPoint, (int)dataPoint, value1, value2);
				function(dataPoint, value1, value2);
				TraceTag(1832023666u, Category.Generic, Level.Verbose, "SQM: Complete");
			}
		}
		catch (Exception ex)
		{
			TraceTag(1832023667u, Category.Generic, Level.Error, "SQM: Error writing {0} ({1}): {2}", dataPoint, (int)dataPoint, ex);
		}
	}

	internal static string ToModulePidTraceString(this Process process)
	{
		return process.MainModule.ModuleName + '(' + process.Id + ')';
	}
}
