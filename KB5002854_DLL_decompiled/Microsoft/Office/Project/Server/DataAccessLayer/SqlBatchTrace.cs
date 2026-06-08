using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class SqlBatchTrace
{
	public enum Action
	{
		AddSqlRequest,
		Building_AddRequestSeperator,
		Building_AddSqlViaExecute,
		Building_AddStoredProcedure,
		Building_InlineSql,
		Building_ParameterizingSql,
		Building_ParameterMapping,
		BuildFinish,
		BuildStart,
		DataSetResult,
		ExecuteFinish,
		ExecuteStart,
		ExecutingBatch,
		NonQueryResult,
		ProcessingRequestResults,
		ReturningStoredDataSet,
		StoringDataSet,
		SplitBatch,
		Exception
	}

	private const ULSTraceLevel DefaultULSTraceLevel = ULSTraceLevel.Verbose;

	private static Dictionary<Action, string> actionDisplayNames = new Dictionary<Action, string>
	{
		{
			Action.AddSqlRequest,
			"Add SQL command to SQL batch        "
		},
		{
			Action.Building_AddRequestSeperator,
			"Building, add request seperator     "
		},
		{
			Action.Building_AddSqlViaExecute,
			"Building, using sp_executesql       "
		},
		{
			Action.Building_AddStoredProcedure,
			"Building, adding stored procedure   "
		},
		{
			Action.Building_InlineSql,
			"Building, inline SQL command        "
		},
		{
			Action.Building_ParameterizingSql,
			"Building, passing SQL via parameter "
		},
		{
			Action.Building_ParameterMapping,
			"Buidling, mapping parameter         "
		},
		{
			Action.BuildFinish,
			"Building SQL Finished               "
		},
		{
			Action.BuildStart,
			"Building SQL Start                  "
		},
		{
			Action.DataSetResult,
			"Request results returns as data set "
		},
		{
			Action.ExecuteFinish,
			"Execute SQL Batch Finished          "
		},
		{
			Action.ExecuteStart,
			"Execute SQL Batch Start             "
		},
		{
			Action.ExecutingBatch,
			"Executing SQL batch                 "
		},
		{
			Action.NonQueryResult,
			"Request was a Non Query no results  "
		},
		{
			Action.ProcessingRequestResults,
			"Proccessing request results         "
		},
		{
			Action.ReturningStoredDataSet,
			"Returning stored data set for result"
		},
		{
			Action.StoringDataSet,
			"Storing data set result for request "
		},
		{
			Action.SplitBatch,
			"Processing in multiple batches      "
		},
		{
			Action.Exception,
			"Exception                           "
		}
	};

	private Guid BatchId { get; set; }

	private IPSError Error { get; set; }

	public static SqlBatchTrace GetInstance(IPlatformContext context)
	{
		return GetInstance(PSUtility.NewSequentialUid(), context.Error);
	}

	public static SqlBatchTrace GetInstance(Guid sqlBatchId, IPSError error)
	{
		return new SqlBatchTrace(sqlBatchId, error);
	}

	protected SqlBatchTrace(Guid sqlBatchId, IPSError error)
	{
		BatchId = sqlBatchId;
		Error = error;
	}

	private string LookupActionString(Action action)
	{
		if (actionDisplayNames.TryGetValue(action, out var value))
		{
			return value;
		}
		return string.Format(CultureInfo.InvariantCulture, "Action ({0})", new object[1] { action });
	}

	protected string PrefixFormatForSqlBatchAction(Guid requestId, Action action, string formatStr)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} | ", new object[1] { BatchId });
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} | ", new object[1] { requestId });
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} | ", new object[1] { LookupActionString(action) });
		stringBuilder.Append(formatStr);
		return stringBuilder.ToString();
	}

	public void SendTraceTag(uint ulsID, Action action, string formatStr, params object[] arguments)
	{
		SendTraceTag(ulsID, action, Guid.Empty, ULSTraceLevel.Verbose, formatStr, arguments);
	}

	public void SendTraceTag(uint ulsID, Action action, Guid requestId, string formatStr, params object[] arguments)
	{
		SendTraceTag(ulsID, action, requestId, ULSTraceLevel.Verbose, formatStr, arguments);
	}

	public void SendTraceTag(uint ulsID, Action action, Guid requestId, ULSTraceLevel traceLevel, string formatStr, params object[] arguments)
	{
		Error.SendTraceTag(ulsID, ULSCat.msoulscat_PS_Database_SQLBatch, traceLevel, PrefixFormatForSqlBatchAction(requestId, action, formatStr), arguments);
	}
}
