using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal class SqlTraceHelper : IDisposable
{
	private SqlConnection connectionObject;

	private SqlCommand commandObject;

	private SqlParameter sqlTraceID;

	private SqlParameter resultID;

	private SqlTraceParameters traceParameters;

	private static string ApplicationName = "SharePoint Extended Diagnostic Providers";

	private DataSet traceData;

	private SqlConnection connectionObject2;

	private SqlCommand commandObject2;

	internal SqlTraceParameters TraceParameters
	{
		get
		{
			return traceParameters;
		}
		set
		{
			traceParameters = value;
		}
	}

	internal DataSet TraceData => traceData;

	internal int TraceID => (int)sqlTraceID.Value;

	internal bool IsStopped
	{
		get
		{
			if (sqlTraceID != null)
			{
				return sqlTraceID.Value == null;
			}
			return true;
		}
	}

	public void Dispose()
	{
		if (commandObject != null)
		{
			commandObject.Dispose();
			commandObject = null;
		}
		if (commandObject2 != null)
		{
			commandObject2.Dispose();
			commandObject2 = null;
		}
		if (connectionObject != null)
		{
			connectionObject.Dispose();
			connectionObject = null;
		}
		if (connectionObject2 != null)
		{
			connectionObject2.Dispose();
			connectionObject2 = null;
		}
		GC.SuppressFinalize(this);
	}

	internal SqlTraceHelper()
		: this(new SqlTraceParameters())
	{
	}

	internal SqlTraceHelper(SqlTraceParameters parameters)
	{
		traceParameters = parameters;
	}

	internal void Connect()
	{
		commandObject = new SqlCommand();
		commandObject.CommandTimeout = 900000;
		sqlTraceID = commandObject.Parameters.Add("@traceID", SqlDbType.Int, 10);
		sqlTraceID.Direction = ParameterDirection.Output;
		sqlTraceID.Value = 0;
		resultID = commandObject.Parameters.Add("@Rc", SqlDbType.BigInt, 20);
		resultID.Direction = ParameterDirection.Output;
		UpdateTraceParametersConnectionString(traceParameters);
		connectionObject = new SqlConnection(traceParameters.ConnectionString);
		connectionObject.Open();
	}

	public static void UpdateTraceParametersConnectionString(SqlTraceParameters traceParameters)
	{
		if (!string.IsNullOrEmpty(traceParameters.ConnectionString))
		{
			return;
		}
		if (IsWMSDE(traceParameters.DataSource))
		{
			if (string.IsNullOrEmpty(traceParameters.UserName) || string.IsNullOrEmpty(traceParameters.Password))
			{
				traceParameters.ConnectionString = "Application Name=" + ApplicationName + ";Data Source=" + traceParameters.DataSource + ";Initial Catalog=master;Integrated Security=SSPI;Connect Timeout=30;";
			}
			else
			{
				traceParameters.ConnectionString = "Application Name=SQLTrace;Data Source=" + traceParameters.DataSource + ";Initial Catalog=master;uid=" + traceParameters.UserName + ";pwd=" + traceParameters.Password + ";Connect Timeout=30;";
			}
		}
		else if (IsWYukon(traceParameters.DataSource))
		{
			if (string.IsNullOrEmpty(traceParameters.UserName) || string.IsNullOrEmpty(traceParameters.Password))
			{
				traceParameters.ConnectionString = "Application Name=SQLTrace;Server=\\\\.\\pipe\\MSSQL$Microsoft##SSEE\\sql\\query;Database=WSS_Content;Trusted_Connection=yes;App=" + ApplicationName + ";Initial Catalog=master;Integrated Security=SSPI;Connect Timeout=30;";
				return;
			}
			traceParameters.ConnectionString = "Application Name=SQLTrace;Server=\\\\.\\pipe\\MSSQL$Microsoft##SSEE\\sql\\query;Database=WSS_Content;Trusted_Connection=yes;App=" + ApplicationName + ";uid=" + traceParameters.UserName + ";pwd=" + traceParameters.Password + ";Connect Timeout=30;;Initial Catalog=master;Integrated Security=SSPI;Connect Timeout=30;";
		}
		else if (string.IsNullOrEmpty(traceParameters.UserName) || string.IsNullOrEmpty(traceParameters.Password))
		{
			traceParameters.ConnectionString = "Application Name=SQLTrace;Data Source=" + traceParameters.DataSource + ";Initial Catalog=master;Integrated Security=SSPI;Connect Timeout=30;";
		}
		else
		{
			traceParameters.ConnectionString = "Application Name=SQLTrace;Data Source=" + traceParameters.DataSource + ";Initial Catalog=master;uid=" + traceParameters.UserName + ";pwd=" + traceParameters.Password + ";Connect Timeout=30;";
		}
	}

	private static string GetDescriptionFrom_SetFilter_ErrorCode(long errorCode)
	{
		if (errorCode <= 16 && errorCode >= 0)
		{
			switch (errorCode)
			{
			case 0L:
				return "No error.";
			case 1L:
				return "Unknown error.";
			case 2L:
				return "The trace is currently running. Changing the trace at this time will result in an error.";
			case 4L:
				return "The specified Column is not valid.";
			case 5L:
				return "The specified Column is not allowed for filtering. This value is returned only from sp_trace_setfilter.";
			case 6L:
				return "The specified Comparison Operator is not valid.";
			case 7L:
				return "The specified Logical Operator is not valid.";
			case 9L:
				return "The specified Trace Handle is not valid.";
			case 13L:
				return "Out of memory. Returned when there is not enough memory to perform the specified action.";
			case 16L:
				return "The function is not valid for this trace.";
			}
		}
		return "Not Documented";
	}

	private static bool IsWMSDE(string dataSource)
	{
		if (dataSource != null)
		{
			if (dataSource.ToLower().EndsWith("\\sharepoint"))
			{
				return true;
			}
			return false;
		}
		return false;
	}

	private static bool IsWYukon(string dataSource)
	{
		if (dataSource != null)
		{
			if (dataSource.ToLower().EndsWith("mssql$microsoft##ssee\\sql\\query".ToLower()))
			{
				return true;
			}
			return false;
		}
		return false;
	}

	internal bool CreateTrace()
	{
		if (commandObject == null)
		{
			commandObject = new SqlCommand();
		}
		SqlParameter sqlParameter = commandObject.Parameters.Add("@mfs", SqlDbType.BigInt);
		sqlParameter.Value = traceParameters.MaxFileSize;
		SqlParameter sqlParameter2 = commandObject.Parameters.Add("@Stop", SqlDbType.DateTime);
		sqlParameter2.Value = DateTime.Now.AddDays(1.0);
		if (string.IsNullOrEmpty(traceParameters.TraceFileName) || traceParameters.TraceFileName.ToLower() == "null")
		{
			commandObject.CommandText = "exec @Rc = sp_trace_create @traceID output, 1, @traceFile = NULL, @maxFileSize = NULL, @stoptime = @Stop";
			commandObject.Connection = connectionObject;
			commandObject.ExecuteNonQuery();
			commandObject.Parameters.RemoveAt("@mfs");
			if ((long)resultID.Value != 0)
			{
				return false;
			}
			sqlTraceID.Direction = ParameterDirection.Input;
			if (!string.IsNullOrEmpty(traceParameters.TemplateFileName) && !string.IsNullOrEmpty(traceParameters.TemplateName))
			{
				throw new Exception("SqlTrace: Template file is not supported");
			}
			if (traceParameters.Events != null && traceParameters.Filters != null)
			{
				SetFilters();
				if (traceParameters.HideSystemObjects && !traceParameters.Events.Contains("DeadlockGraphEvent,TextData") && !traceParameters.Events.Contains("BlockedProcessReport,TextData"))
				{
					SetFilter(new SqlTraceFilter(SqlTraceColumns.ObjectID, ">", 1000));
					SetFilter(new SqlTraceFilter(SqlTraceColumns.SPID, ">", 50));
				}
				SetEvents();
				if (traceParameters.ShowExecutionPlan)
				{
					SetEvent("ExecutionPlan", "SPID");
					SetEvent("ExecutionPlan", "TextData");
					SetEvent("ExecutionPlan", "ObjectID");
				}
				return true;
			}
			return false;
		}
		throw new Exception("SqlTrace: File trace is not supported");
	}

	protected bool SetEvent(int eventId, int columnId)
	{
		SqlParameter sqlParameter = commandObject.Parameters.Add("@on", SqlDbType.Bit, 1);
		sqlParameter.Value = 1;
		commandObject.CommandText = "exec @Rc = sp_trace_setevent @traceID," + eventId + "," + columnId + ", @on ";
		commandObject.Connection = connectionObject;
		commandObject.ExecuteNonQuery();
		commandObject.Parameters.RemoveAt("@on");
		return 0 == (long)resultID.Value;
	}

	protected bool SetEvent(string eventId, string columnId)
	{
		SqlParameter sqlParameter = commandObject.Parameters.Add("@on", SqlDbType.Bit, 1);
		sqlParameter.Value = 1;
		commandObject.CommandText = "exec @Rc = sp_trace_setevent @traceID," + ParseEventId(eventId) + "," + ParseColumnId(columnId) + ", @on ";
		commandObject.Connection = connectionObject;
		commandObject.ExecuteNonQuery();
		commandObject.Parameters.RemoveAt("@on");
		return (long)resultID.Value == 0;
	}

	internal static int ParseLogicalOperator(string logicalOperator)
	{
		switch (logicalOperator.ToLower())
		{
		case "&&":
		case "and":
		case "0":
			return 0;
		case "||":
		case "or":
		case "1":
			return 1;
		default:
			throw new NotSupportedException();
		}
	}

	internal static int ParseComparisonOperator(string comparisonOperator)
	{
		switch (comparisonOperator.ToLower())
		{
		case "=":
		case "==":
		case "eq":
		case "0":
			return 0;
		case "<>":
		case "!=":
		case "ne":
		case "1":
			return 1;
		case ">":
		case "2":
			return 2;
		case "<":
		case "3":
			return 3;
		case ">=":
		case "4":
			return 4;
		case "<=":
		case "5":
			return 5;
		case "like":
		case "~":
		case "6":
			return 6;
		case "not like":
		case "!like":
		case "! like":
		case "!~":
		case "7":
			return 7;
		default:
			throw new Exception("Invalid Comparison Operator:" + comparisonOperator);
		}
	}

	internal static int ParseColumnId(string columnName)
	{
		if (int.TryParse(columnName, out var result) && Enum.IsDefined(typeof(SqlTraceColumns), result))
		{
			return result;
		}
		try
		{
			return (int)Enum.Parse(typeof(SqlTraceColumns), columnName);
		}
		catch (Exception ex)
		{
			if (ex.GetType() != Type.GetType("System.ArgumentException"))
			{
				throw;
			}
			throw new Exception("Invalid Column Name:" + columnName);
		}
	}

	internal static string ParseEventId(string eventName)
	{
		if (int.TryParse(eventName, out var result) && Enum.IsDefined(typeof(SqlTraceEvents), result))
		{
			return eventName;
		}
		try
		{
			return string.Concat((int)Enum.Parse(typeof(SqlTraceEvents), eventName));
		}
		catch (ArgumentException)
		{
			throw new Exception("Invalid Event Name:" + eventName);
		}
	}

	protected bool SetFilter(SqlTraceFilter filter)
	{
		using (SqlCommand sqlCommand = new SqlCommand("sp_trace_setfilter", connectionObject))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@traceid", SqlDbType.Int).Value = TraceID;
			sqlCommand.Parameters.Add("@columnid", SqlDbType.Int).Value = filter.ColumnId;
			sqlCommand.Parameters.Add("@logical_operator", SqlDbType.Int).Value = filter.LogicalOperator;
			sqlCommand.Parameters.Add("@comparison_operator", SqlDbType.Int).Value = filter.ComparisonOperator;
			sqlCommand.Parameters.Add("@value", DbTypeToSqlDbType(TypeToDbType(filter.Value.GetType()))).Value = filter.Value;
			sqlCommand.ExecuteNonQuery();
		}
		if (0 != (long)resultID.Value)
		{
			throw new Exception("Set Filter exception: " + GetDescriptionFrom_SetFilter_ErrorCode((long)resultID.Value));
		}
		return true;
	}

	protected bool SetFilters()
	{
		if (traceParameters.Filters == null)
		{
			return false;
		}
		foreach (SqlTraceFilter filter in traceParameters.Filters)
		{
			SetFilter(filter);
		}
		return true;
	}

	public static DbType TypeToDbType(Type t)
	{
		if (t == typeof(bool))
		{
			return DbType.Boolean;
		}
		if (t == typeof(byte))
		{
			return DbType.Byte;
		}
		if (t == typeof(DateTime))
		{
			return DbType.DateTime;
		}
		if (t == typeof(decimal))
		{
			return DbType.Decimal;
		}
		if (t == typeof(double))
		{
			return DbType.Double;
		}
		if (t == typeof(Guid))
		{
			return DbType.Guid;
		}
		if (t == typeof(short))
		{
			return DbType.Int16;
		}
		if (t == typeof(int))
		{
			return DbType.Int32;
		}
		if (t == typeof(long))
		{
			return DbType.Int64;
		}
		if (t == typeof(sbyte))
		{
			return DbType.SByte;
		}
		if (t == typeof(float))
		{
			return DbType.Single;
		}
		if (t == typeof(string))
		{
			return DbType.String;
		}
		if (t == typeof(ushort))
		{
			return DbType.UInt16;
		}
		if (t == typeof(uint))
		{
			return DbType.UInt32;
		}
		if (t == typeof(ulong))
		{
			return DbType.UInt64;
		}
		throw new ArgumentException("Could not convert Type '" + t.ToString() + "' to DbType.");
	}

	public static SqlDbType DbTypeToSqlDbType(DbType t)
	{
		return t switch
		{
			DbType.AnsiString => SqlDbType.VarChar, 
			DbType.AnsiStringFixedLength => SqlDbType.Char, 
			DbType.Binary => SqlDbType.Binary, 
			DbType.Boolean => SqlDbType.Bit, 
			DbType.Byte => SqlDbType.TinyInt, 
			DbType.Currency => SqlDbType.Money, 
			DbType.Date => SqlDbType.DateTime, 
			DbType.DateTime => SqlDbType.DateTime, 
			DbType.Decimal => SqlDbType.Decimal, 
			DbType.Double => SqlDbType.Float, 
			DbType.Guid => SqlDbType.UniqueIdentifier, 
			DbType.Int16 => SqlDbType.SmallInt, 
			DbType.Int32 => SqlDbType.Int, 
			DbType.Int64 => SqlDbType.BigInt, 
			DbType.Object => SqlDbType.Udt, 
			DbType.SByte => SqlDbType.SmallInt, 
			DbType.Single => SqlDbType.Real, 
			DbType.String => SqlDbType.NVarChar, 
			DbType.StringFixedLength => SqlDbType.NChar, 
			DbType.Time => SqlDbType.DateTime, 
			DbType.UInt16 => SqlDbType.Int, 
			DbType.UInt32 => SqlDbType.Int, 
			DbType.UInt64 => SqlDbType.BigInt, 
			DbType.Xml => SqlDbType.Xml, 
			_ => throw new ArgumentException("Unexpected DbType encountered when converting to SqlDbType."), 
		};
	}

	protected bool SetEvents()
	{
		if (traceParameters.Events == null)
		{
			return false;
		}
		char[] separator = new char[1] { ',' };
		if (traceParameters.Events.Contains("LockTimeout,SPID"))
		{
			traceParameters.AddEventAndColumn("LockTimeout,Duration");
		}
		foreach (string @event in traceParameters.Events)
		{
			string[] array = @event.Split(separator, 4);
			if (array.Length < 2 || !SetEvent(array[0], array[1]))
			{
				return false;
			}
		}
		return true;
	}

	internal bool StartTrace()
	{
		commandObject.CommandText = " exec @Rc = sp_trace_setstatus @traceID,1";
		commandObject.Connection = connectionObject;
		commandObject.ExecuteNonQuery();
		if (0 != (long)resultID.Value)
		{
			return false;
		}
		return true;
	}

	internal bool StartAsyncTrace()
	{
		if (connectionObject2 == null)
		{
			connectionObject2 = new SqlConnection(traceParameters.ConnectionString);
			connectionObject2.Open();
		}
		return StartTrace();
	}

	internal SqlDataReader StartAsyncTraceListener()
	{
		if (commandObject2 == null)
		{
			commandObject2 = new SqlCommand();
			commandObject2.CommandText = "EXEC sp_trace_getdata  " + TraceID + ",0";
			commandObject2.Connection = connectionObject;
			commandObject2.CommandTimeout = 900000;
		}
		return commandObject2.ExecuteReader();
	}

	internal bool StopTrace()
	{
		try
		{
			if (connectionObject2 != null)
			{
				connectionObject2.Close();
			}
		}
		catch
		{
		}
		SqlConnection sqlConnection = new SqlConnection(traceParameters.ConnectionString);
		sqlConnection.Open();
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			try
			{
				if (sqlTraceID != null)
				{
					sqlCommand.Parameters.Add("@traceID", SqlDbType.Int, 10);
					sqlCommand.Parameters["@traceID"].Value = TraceID;
					sqlCommand.Parameters.Add("@Rc", SqlDbType.BigInt, 20);
					sqlCommand.Parameters["@Rc"].Direction = ParameterDirection.Output;
					sqlCommand.CommandText = " exec @Rc = sp_trace_setstatus @traceID,0";
					sqlCommand.Connection = sqlConnection;
					sqlCommand.ExecuteNonQuery();
					_ = 0;
					_ = (long)resultID.Value;
					sqlCommand.CommandText = " exec @Rc = sp_trace_setstatus @traceID,2";
					sqlCommand.Connection = sqlConnection;
					sqlCommand.ExecuteNonQuery();
					if (0 == (long)resultID.Value)
					{
						sqlTraceID = null;
					}
					sqlConnection.Close();
				}
			}
			catch (Exception)
			{
				throw;
			}
		}
		return true;
	}

	internal void WriteTraceToXml(string traceFileName, string xmlFileName)
	{
		WriteTraceToXml(traceFileName, xmlFileName, "");
	}

	internal void WriteTraceToXml(string traceFileName, string xmlFileName, string sqlQuery)
	{
		if (!xmlFileName.ToLower().EndsWith(".xml"))
		{
			xmlFileName += ".xml";
		}
		traceData = GetDataSet(traceFileName, sqlQuery);
		traceData.WriteXml(xmlFileName);
	}

	internal DataSet GetDataSet(string traceFileName)
	{
		return GetDataSet(traceFileName, "");
	}

	internal DataSet GetDataSet(string traceFileName, string sqlQuery)
	{
		if (!traceFileName.ToLower().EndsWith(".trc"))
		{
			traceFileName += ".trc";
		}
		if (sqlQuery == null || sqlQuery == "")
		{
			sqlQuery = "select TextData,BinaryData,DatabaseID,TransactionID,NTUserName,NTDomainName,HostName,ClientProcessID,ApplicationName,LoginName,SPID,Duration,StartTime,EndTime,Reads,Writes,CPU,Permissions,Severity,EventSubClass,ObjectID,Success,IndexID,IntegerData,ServerName,EventClass,ObjectType,NestLevel,State,Error,Mode,Handle,ObjectName,DatabaseName,FileName,OwnerName,RoleName,TargetUserName,DBUserName,LoginSid,TargetLoginName,TargetLoginSid,ColumnPermissions from   ::fn_trace_gettable('" + traceFileName + "', default)";
		}
		if (connectionObject == null)
		{
			connectionObject = new SqlConnection(traceParameters.ConnectionString);
		}
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlQuery, connectionObject);
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		sqlDataAdapter.Fill(dataSet);
		connectionObject.Close();
		return dataSet;
	}

	internal SqlDataReader GetDataEx(string traceFileName)
	{
		return GetDataEx(traceFileName, "");
	}

	internal SqlDataReader GetDataEx(string traceFileName, string sqlQuery)
	{
		if (!traceFileName.ToLower().EndsWith(".trc"))
		{
			traceFileName += ".trc";
		}
		if (sqlQuery == null || sqlQuery == "")
		{
			sqlQuery = "select TextData,BinaryData,DatabaseID,TransactionID,NTUserName,NTDomainName,HostName,ClientProcessID,ApplicationName,LoginName,SPID,Duration,StartTime,EndTime,Reads,Writes,CPU,Permissions,Severity,EventSubClass,ObjectID,Success,IndexID,IntegerData,ServerName,EventClass,ObjectType,NestLevel,State,Error,Mode,Handle,ObjectName,DatabaseName,FileName,OwnerName,RoleName,TargetUserName,DBUserName,LoginSid,TargetLoginName,TargetLoginSid,ColumnPermissions from ::fn_trace_gettable('" + traceFileName + "', default)";
		}
		if (connectionObject == null)
		{
			connectionObject = new SqlConnection(traceParameters.ConnectionString);
		}
		using SqlCommand sqlCommand = new SqlCommand(sqlQuery, connectionObject);
		return sqlCommand.ExecuteReader();
	}

	internal void CloseDataEx()
	{
		if (commandObject != null)
		{
			connectionObject.Close();
			connectionObject = null;
		}
	}
}
