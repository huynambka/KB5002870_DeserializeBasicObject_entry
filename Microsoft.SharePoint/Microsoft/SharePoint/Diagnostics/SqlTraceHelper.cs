using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019E0 RID: 6624
	internal class SqlTraceHelper : IDisposable
	{
		// Token: 0x170052CE RID: 21198
		// (get) Token: 0x06010B15 RID: 68373 RVA: 0x00674F82 File Offset: 0x00673182
		// (set) Token: 0x06010B16 RID: 68374 RVA: 0x00674F8A File Offset: 0x0067318A
		internal SqlTraceParameters TraceParameters
		{
			get
			{
				return this.traceParameters;
			}
			set
			{
				this.traceParameters = value;
			}
		}

		// Token: 0x06010B17 RID: 68375 RVA: 0x00674F94 File Offset: 0x00673194
		public void Dispose()
		{
			if (this.commandObject != null)
			{
				this.commandObject.Dispose();
				this.commandObject = null;
			}
			if (this.commandObject2 != null)
			{
				this.commandObject2.Dispose();
				this.commandObject2 = null;
			}
			if (this.connectionObject != null)
			{
				this.connectionObject.Dispose();
				this.connectionObject = null;
			}
			if (this.connectionObject2 != null)
			{
				this.connectionObject2.Dispose();
				this.connectionObject2 = null;
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x170052CF RID: 21199
		// (get) Token: 0x06010B18 RID: 68376 RVA: 0x0067500F File Offset: 0x0067320F
		internal DataSet TraceData
		{
			get
			{
				return this.traceData;
			}
		}

		// Token: 0x170052D0 RID: 21200
		// (get) Token: 0x06010B19 RID: 68377 RVA: 0x00675017 File Offset: 0x00673217
		internal int TraceID
		{
			get
			{
				return (int)this.sqlTraceID.Value;
			}
		}

		// Token: 0x170052D1 RID: 21201
		// (get) Token: 0x06010B1A RID: 68378 RVA: 0x00675029 File Offset: 0x00673229
		internal bool IsStopped
		{
			get
			{
				return this.sqlTraceID == null || this.sqlTraceID.Value == null;
			}
		}

		// Token: 0x06010B1B RID: 68379 RVA: 0x00675043 File Offset: 0x00673243
		internal SqlTraceHelper()
			: this(new SqlTraceParameters())
		{
		}

		// Token: 0x06010B1C RID: 68380 RVA: 0x00675050 File Offset: 0x00673250
		internal SqlTraceHelper(SqlTraceParameters parameters)
		{
			this.traceParameters = parameters;
		}

		// Token: 0x06010B1D RID: 68381 RVA: 0x00675060 File Offset: 0x00673260
		internal void Connect()
		{
			this.commandObject = new SqlCommand();
			this.commandObject.CommandTimeout = 900000;
			this.sqlTraceID = this.commandObject.Parameters.Add("@traceID", SqlDbType.Int, 10);
			this.sqlTraceID.Direction = ParameterDirection.Output;
			this.sqlTraceID.Value = 0;
			this.resultID = this.commandObject.Parameters.Add("@Rc", SqlDbType.BigInt, 20);
			this.resultID.Direction = ParameterDirection.Output;
			SqlTraceHelper.UpdateTraceParametersConnectionString(this.traceParameters);
			this.connectionObject = new SqlConnection(this.traceParameters.ConnectionString);
			this.connectionObject.Open();
		}

		// Token: 0x06010B1E RID: 68382 RVA: 0x0067511C File Offset: 0x0067331C
		public static void UpdateTraceParametersConnectionString(SqlTraceParameters traceParameters)
		{
			if (string.IsNullOrEmpty(traceParameters.ConnectionString))
			{
				if (SqlTraceHelper.IsWMSDE(traceParameters.DataSource))
				{
					if (string.IsNullOrEmpty(traceParameters.UserName) || string.IsNullOrEmpty(traceParameters.Password))
					{
						traceParameters.ConnectionString = string.Concat(new string[]
						{
							"Application Name=",
							SqlTraceHelper.ApplicationName,
							";Data Source=",
							traceParameters.DataSource,
							";Initial Catalog=master;Integrated Security=SSPI;Connect Timeout=30;"
						});
						return;
					}
					traceParameters.ConnectionString = string.Concat(new string[] { "Application Name=SQLTrace;Data Source=", traceParameters.DataSource, ";Initial Catalog=master;uid=", traceParameters.UserName, ";pwd=", traceParameters.Password, ";Connect Timeout=30;" });
					return;
				}
				else if (SqlTraceHelper.IsWYukon(traceParameters.DataSource))
				{
					if (string.IsNullOrEmpty(traceParameters.UserName) || string.IsNullOrEmpty(traceParameters.Password))
					{
						traceParameters.ConnectionString = "Application Name=SQLTrace;Server=\\\\.\\pipe\\MSSQL$Microsoft##SSEE\\sql\\query;Database=WSS_Content;Trusted_Connection=yes;App=" + SqlTraceHelper.ApplicationName + ";Initial Catalog=master;Integrated Security=SSPI;Connect Timeout=30;";
						return;
					}
					traceParameters.ConnectionString = string.Concat(new string[]
					{
						"Application Name=SQLTrace;Server=\\\\.\\pipe\\MSSQL$Microsoft##SSEE\\sql\\query;Database=WSS_Content;Trusted_Connection=yes;App=",
						SqlTraceHelper.ApplicationName,
						";uid=",
						traceParameters.UserName,
						";pwd=",
						traceParameters.Password,
						";Connect Timeout=30;;Initial Catalog=master;Integrated Security=SSPI;Connect Timeout=30;"
					});
					return;
				}
				else
				{
					if (string.IsNullOrEmpty(traceParameters.UserName) || string.IsNullOrEmpty(traceParameters.Password))
					{
						traceParameters.ConnectionString = "Application Name=SQLTrace;Data Source=" + traceParameters.DataSource + ";Initial Catalog=master;Integrated Security=SSPI;Connect Timeout=30;";
						return;
					}
					traceParameters.ConnectionString = string.Concat(new string[] { "Application Name=SQLTrace;Data Source=", traceParameters.DataSource, ";Initial Catalog=master;uid=", traceParameters.UserName, ";pwd=", traceParameters.Password, ";Connect Timeout=30;" });
				}
			}
		}

		// Token: 0x06010B1F RID: 68383 RVA: 0x00675308 File Offset: 0x00673508
		private static string GetDescriptionFrom_SetFilter_ErrorCode(long errorCode)
		{
			if (errorCode <= 16L && errorCode >= 0L)
			{
				switch ((int)errorCode)
				{
				case 0:
					return "No error.";
				case 1:
					return "Unknown error.";
				case 2:
					return "The trace is currently running. Changing the trace at this time will result in an error.";
				case 4:
					return "The specified Column is not valid.";
				case 5:
					return "The specified Column is not allowed for filtering. This value is returned only from sp_trace_setfilter.";
				case 6:
					return "The specified Comparison Operator is not valid.";
				case 7:
					return "The specified Logical Operator is not valid.";
				case 9:
					return "The specified Trace Handle is not valid.";
				case 13:
					return "Out of memory. Returned when there is not enough memory to perform the specified action.";
				case 16:
					return "The function is not valid for this trace.";
				}
			}
			return "Not Documented";
		}

		// Token: 0x06010B20 RID: 68384 RVA: 0x006753B6 File Offset: 0x006735B6
		private static bool IsWMSDE(string dataSource)
		{
			return dataSource != null && dataSource.ToLower().EndsWith("\\sharepoint");
		}

		// Token: 0x06010B21 RID: 68385 RVA: 0x006753D2 File Offset: 0x006735D2
		private static bool IsWYukon(string dataSource)
		{
			return dataSource != null && dataSource.ToLower().EndsWith("mssql$microsoft##ssee\\sql\\query".ToLower());
		}

		// Token: 0x06010B22 RID: 68386 RVA: 0x006753F4 File Offset: 0x006735F4
		internal bool CreateTrace()
		{
			if (this.commandObject == null)
			{
				this.commandObject = new SqlCommand();
			}
			SqlParameter sqlParameter = this.commandObject.Parameters.Add("@mfs", SqlDbType.BigInt);
			sqlParameter.Value = this.traceParameters.MaxFileSize;
			SqlParameter sqlParameter2 = this.commandObject.Parameters.Add("@Stop", SqlDbType.DateTime);
			sqlParameter2.Value = DateTime.Now.AddDays(1.0);
			if (!string.IsNullOrEmpty(this.traceParameters.TraceFileName) && !(this.traceParameters.TraceFileName.ToLower() == "null"))
			{
				throw new Exception("SqlTrace: File trace is not supported");
			}
			this.commandObject.CommandText = "exec @Rc = sp_trace_create @traceID output, 1, @traceFile = NULL, @maxFileSize = NULL, @stoptime = @Stop";
			this.commandObject.Connection = this.connectionObject;
			this.commandObject.ExecuteNonQuery();
			this.commandObject.Parameters.RemoveAt("@mfs");
			if ((long)this.resultID.Value != 0L)
			{
				return false;
			}
			this.sqlTraceID.Direction = ParameterDirection.Input;
			if (!string.IsNullOrEmpty(this.traceParameters.TemplateFileName) && !string.IsNullOrEmpty(this.traceParameters.TemplateName))
			{
				throw new Exception("SqlTrace: Template file is not supported");
			}
			if (this.traceParameters.Events != null && this.traceParameters.Filters != null)
			{
				this.SetFilters();
				if (this.traceParameters.HideSystemObjects && !this.traceParameters.Events.Contains("DeadlockGraphEvent,TextData") && !this.traceParameters.Events.Contains("BlockedProcessReport,TextData"))
				{
					this.SetFilter(new SqlTraceFilter(SqlTraceColumns.ObjectID, ">", 1000));
					this.SetFilter(new SqlTraceFilter(SqlTraceColumns.SPID, ">", 50));
				}
				this.SetEvents();
				if (this.traceParameters.ShowExecutionPlan)
				{
					this.SetEvent("ExecutionPlan", "SPID");
					this.SetEvent("ExecutionPlan", "TextData");
					this.SetEvent("ExecutionPlan", "ObjectID");
				}
				return true;
			}
			return false;
		}

		// Token: 0x06010B23 RID: 68387 RVA: 0x0067562C File Offset: 0x0067382C
		protected bool SetEvent(int eventId, int columnId)
		{
			SqlParameter sqlParameter = this.commandObject.Parameters.Add("@on", SqlDbType.Bit, 1);
			sqlParameter.Value = 1;
			this.commandObject.CommandText = string.Concat(new object[] { "exec @Rc = sp_trace_setevent @traceID,", eventId, ",", columnId, ", @on " });
			this.commandObject.Connection = this.connectionObject;
			this.commandObject.ExecuteNonQuery();
			this.commandObject.Parameters.RemoveAt("@on");
			return 0L == (long)this.resultID.Value;
		}

		// Token: 0x06010B24 RID: 68388 RVA: 0x006756E8 File Offset: 0x006738E8
		protected bool SetEvent(string eventId, string columnId)
		{
			SqlParameter sqlParameter = this.commandObject.Parameters.Add("@on", SqlDbType.Bit, 1);
			sqlParameter.Value = 1;
			this.commandObject.CommandText = string.Concat(new object[]
			{
				"exec @Rc = sp_trace_setevent @traceID,",
				SqlTraceHelper.ParseEventId(eventId),
				",",
				SqlTraceHelper.ParseColumnId(columnId),
				", @on "
			});
			this.commandObject.Connection = this.connectionObject;
			this.commandObject.ExecuteNonQuery();
			this.commandObject.Parameters.RemoveAt("@on");
			return (long)this.resultID.Value == 0L;
		}

		// Token: 0x06010B25 RID: 68389 RVA: 0x006757A8 File Offset: 0x006739A8
		internal static int ParseLogicalOperator(string logicalOperator)
		{
			string text;
			switch (text = logicalOperator.ToLower())
			{
			case "&&":
			case "and":
			case "0":
				return 0;
			case "||":
			case "or":
			case "1":
				return 1;
			}
			throw new NotSupportedException();
		}

		// Token: 0x06010B26 RID: 68390 RVA: 0x0067585C File Offset: 0x00673A5C
		internal static int ParseComparisonOperator(string comparisonOperator)
		{
			string text;
			switch (text = comparisonOperator.ToLower())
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
			}
			throw new Exception("Invalid Comparison Operator:" + comparisonOperator);
		}

		// Token: 0x06010B27 RID: 68391 RVA: 0x00675A58 File Offset: 0x00673C58
		internal static int ParseColumnId(string columnName)
		{
			int num;
			if (int.TryParse(columnName, out num) && Enum.IsDefined(typeof(SqlTraceColumns), num))
			{
				return num;
			}
			int num2;
			try
			{
				num2 = (int)Enum.Parse(typeof(SqlTraceColumns), columnName);
			}
			catch (Exception ex)
			{
				if (ex.GetType() != Type.GetType("System.ArgumentException"))
				{
					throw;
				}
				throw new Exception("Invalid Column Name:" + columnName);
			}
			return num2;
		}

		// Token: 0x06010B28 RID: 68392 RVA: 0x00675ADC File Offset: 0x00673CDC
		internal static string ParseEventId(string eventName)
		{
			int num;
			if (int.TryParse(eventName, out num) && Enum.IsDefined(typeof(SqlTraceEvents), num))
			{
				return eventName;
			}
			string text;
			try
			{
				text = string.Concat((int)Enum.Parse(typeof(SqlTraceEvents), eventName));
			}
			catch (ArgumentException)
			{
				throw new Exception("Invalid Event Name:" + eventName);
			}
			return text;
		}

		// Token: 0x06010B29 RID: 68393 RVA: 0x00675B54 File Offset: 0x00673D54
		protected bool SetFilter(SqlTraceFilter filter)
		{
			using (SqlCommand sqlCommand = new SqlCommand("sp_trace_setfilter", this.connectionObject))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.Add("@traceid", SqlDbType.Int).Value = this.TraceID;
				sqlCommand.Parameters.Add("@columnid", SqlDbType.Int).Value = filter.ColumnId;
				sqlCommand.Parameters.Add("@logical_operator", SqlDbType.Int).Value = filter.LogicalOperator;
				sqlCommand.Parameters.Add("@comparison_operator", SqlDbType.Int).Value = filter.ComparisonOperator;
				sqlCommand.Parameters.Add("@value", SqlTraceHelper.DbTypeToSqlDbType(SqlTraceHelper.TypeToDbType(filter.Value.GetType()))).Value = filter.Value;
				sqlCommand.ExecuteNonQuery();
			}
			if (0L != (long)this.resultID.Value)
			{
				throw new Exception("Set Filter exception: " + SqlTraceHelper.GetDescriptionFrom_SetFilter_ErrorCode((long)this.resultID.Value));
			}
			return true;
		}

		// Token: 0x06010B2A RID: 68394 RVA: 0x00675C8C File Offset: 0x00673E8C
		protected bool SetFilters()
		{
			if (this.traceParameters.Filters == null)
			{
				return false;
			}
			foreach (SqlTraceFilter sqlTraceFilter in this.traceParameters.Filters)
			{
				this.SetFilter(sqlTraceFilter);
			}
			return true;
		}

		// Token: 0x06010B2B RID: 68395 RVA: 0x00675CF8 File Offset: 0x00673EF8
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

		// Token: 0x06010B2C RID: 68396 RVA: 0x00675E58 File Offset: 0x00674058
		public static SqlDbType DbTypeToSqlDbType(DbType t)
		{
			switch (t)
			{
			case DbType.AnsiString:
				return SqlDbType.VarChar;
			case DbType.Binary:
				return SqlDbType.Binary;
			case DbType.Byte:
				return SqlDbType.TinyInt;
			case DbType.Boolean:
				return SqlDbType.Bit;
			case DbType.Currency:
				return SqlDbType.Money;
			case DbType.Date:
				return SqlDbType.DateTime;
			case DbType.DateTime:
				return SqlDbType.DateTime;
			case DbType.Decimal:
				return SqlDbType.Decimal;
			case DbType.Double:
				return SqlDbType.Float;
			case DbType.Guid:
				return SqlDbType.UniqueIdentifier;
			case DbType.Int16:
				return SqlDbType.SmallInt;
			case DbType.Int32:
				return SqlDbType.Int;
			case DbType.Int64:
				return SqlDbType.BigInt;
			case DbType.Object:
				return SqlDbType.Udt;
			case DbType.SByte:
				return SqlDbType.SmallInt;
			case DbType.Single:
				return SqlDbType.Real;
			case DbType.String:
				return SqlDbType.NVarChar;
			case DbType.Time:
				return SqlDbType.DateTime;
			case DbType.UInt16:
				return SqlDbType.Int;
			case DbType.UInt32:
				return SqlDbType.Int;
			case DbType.UInt64:
				return SqlDbType.BigInt;
			case DbType.AnsiStringFixedLength:
				return SqlDbType.Char;
			case DbType.StringFixedLength:
				return SqlDbType.NChar;
			case DbType.Xml:
				return SqlDbType.Xml;
			}
			throw new ArgumentException("Unexpected DbType encountered when converting to SqlDbType.");
		}

		// Token: 0x06010B2D RID: 68397 RVA: 0x00675F1C File Offset: 0x0067411C
		protected bool SetEvents()
		{
			if (this.traceParameters.Events == null)
			{
				return false;
			}
			char[] array = new char[] { ',' };
			if (this.traceParameters.Events.Contains("LockTimeout,SPID"))
			{
				this.traceParameters.AddEventAndColumn("LockTimeout,Duration");
			}
			foreach (string text in this.traceParameters.Events)
			{
				string[] array2 = text.Split(array, 4);
				if (array2.Length < 2 || !this.SetEvent(array2[0], array2[1]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06010B2E RID: 68398 RVA: 0x00675FDC File Offset: 0x006741DC
		internal bool StartTrace()
		{
			this.commandObject.CommandText = " exec @Rc = sp_trace_setstatus @traceID,1";
			this.commandObject.Connection = this.connectionObject;
			this.commandObject.ExecuteNonQuery();
			return 0L == (long)this.resultID.Value;
		}

		// Token: 0x06010B2F RID: 68399 RVA: 0x0067602D File Offset: 0x0067422D
		internal bool StartAsyncTrace()
		{
			if (this.connectionObject2 == null)
			{
				this.connectionObject2 = new SqlConnection(this.traceParameters.ConnectionString);
				this.connectionObject2.Open();
			}
			return this.StartTrace();
		}

		// Token: 0x06010B30 RID: 68400 RVA: 0x00676060 File Offset: 0x00674260
		internal SqlDataReader StartAsyncTraceListener()
		{
			if (this.commandObject2 == null)
			{
				this.commandObject2 = new SqlCommand();
				this.commandObject2.CommandText = "EXEC sp_trace_getdata  " + this.TraceID + ",0";
				this.commandObject2.Connection = this.connectionObject;
				this.commandObject2.CommandTimeout = 900000;
			}
			return this.commandObject2.ExecuteReader();
		}

		// Token: 0x06010B31 RID: 68401 RVA: 0x006760D4 File Offset: 0x006742D4
		internal bool StopTrace()
		{
			try
			{
				if (this.connectionObject2 != null)
				{
					this.connectionObject2.Close();
				}
			}
			catch
			{
			}
			SqlConnection sqlConnection = new SqlConnection(this.traceParameters.ConnectionString);
			sqlConnection.Open();
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				try
				{
					if (this.sqlTraceID != null)
					{
						sqlCommand.Parameters.Add("@traceID", SqlDbType.Int, 10);
						sqlCommand.Parameters["@traceID"].Value = this.TraceID;
						sqlCommand.Parameters.Add("@Rc", SqlDbType.BigInt, 20);
						sqlCommand.Parameters["@Rc"].Direction = ParameterDirection.Output;
						sqlCommand.CommandText = " exec @Rc = sp_trace_setstatus @traceID,0";
						sqlCommand.Connection = sqlConnection;
						sqlCommand.ExecuteNonQuery();
						long num = (long)this.resultID.Value;
						sqlCommand.CommandText = " exec @Rc = sp_trace_setstatus @traceID,2";
						sqlCommand.Connection = sqlConnection;
						sqlCommand.ExecuteNonQuery();
						if (0L == (long)this.resultID.Value)
						{
							this.sqlTraceID = null;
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

		// Token: 0x06010B32 RID: 68402 RVA: 0x00676220 File Offset: 0x00674420
		internal void WriteTraceToXml(string traceFileName, string xmlFileName)
		{
			this.WriteTraceToXml(traceFileName, xmlFileName, "");
		}

		// Token: 0x06010B33 RID: 68403 RVA: 0x0067622F File Offset: 0x0067442F
		internal void WriteTraceToXml(string traceFileName, string xmlFileName, string sqlQuery)
		{
			if (!xmlFileName.ToLower().EndsWith(".xml"))
			{
				xmlFileName += ".xml";
			}
			this.traceData = this.GetDataSet(traceFileName, sqlQuery);
			this.traceData.WriteXml(xmlFileName);
		}

		// Token: 0x06010B34 RID: 68404 RVA: 0x0067626A File Offset: 0x0067446A
		internal DataSet GetDataSet(string traceFileName)
		{
			return this.GetDataSet(traceFileName, "");
		}

		// Token: 0x06010B35 RID: 68405 RVA: 0x00676278 File Offset: 0x00674478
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
			if (this.connectionObject == null)
			{
				this.connectionObject = new SqlConnection(this.traceParameters.ConnectionString);
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlQuery, this.connectionObject);
			DataSet dataSet = new DataSet();
			dataSet.Locale = CultureInfo.InvariantCulture;
			sqlDataAdapter.Fill(dataSet);
			this.connectionObject.Close();
			return dataSet;
		}

		// Token: 0x06010B36 RID: 68406 RVA: 0x00676316 File Offset: 0x00674516
		internal SqlDataReader GetDataEx(string traceFileName)
		{
			return this.GetDataEx(traceFileName, "");
		}

		// Token: 0x06010B37 RID: 68407 RVA: 0x00676324 File Offset: 0x00674524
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
			if (this.connectionObject == null)
			{
				this.connectionObject = new SqlConnection(this.traceParameters.ConnectionString);
			}
			SqlDataReader sqlDataReader;
			using (SqlCommand sqlCommand = new SqlCommand(sqlQuery, this.connectionObject))
			{
				sqlDataReader = sqlCommand.ExecuteReader();
			}
			return sqlDataReader;
		}

		// Token: 0x06010B38 RID: 68408 RVA: 0x006763C4 File Offset: 0x006745C4
		internal void CloseDataEx()
		{
			if (this.commandObject != null)
			{
				this.connectionObject.Close();
				this.connectionObject = null;
			}
		}

		// Token: 0x0400AB60 RID: 43872
		private SqlConnection connectionObject;

		// Token: 0x0400AB61 RID: 43873
		private SqlCommand commandObject;

		// Token: 0x0400AB62 RID: 43874
		private SqlParameter sqlTraceID;

		// Token: 0x0400AB63 RID: 43875
		private SqlParameter resultID;

		// Token: 0x0400AB64 RID: 43876
		private SqlTraceParameters traceParameters;

		// Token: 0x0400AB65 RID: 43877
		private static string ApplicationName = "SharePoint Extended Diagnostic Providers";

		// Token: 0x0400AB66 RID: 43878
		private DataSet traceData;

		// Token: 0x0400AB67 RID: 43879
		private SqlConnection connectionObject2;

		// Token: 0x0400AB68 RID: 43880
		private SqlCommand commandObject2;
	}
}
