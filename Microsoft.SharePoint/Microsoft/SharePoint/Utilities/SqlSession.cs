using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities.Sql;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020007D2 RID: 2002
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SqlSession
	{
		// Token: 0x1700158D RID: 5517
		// (get) Token: 0x06004EAD RID: 20141 RVA: 0x00261E75 File Offset: 0x00260075
		protected virtual int MaximumRetryCount
		{
			get
			{
				if (this.m_IsSqlAzure != null && this.m_IsSqlAzure.Value)
				{
					return 5;
				}
				return 2;
			}
		}

		// Token: 0x1700158E RID: 5518
		// (get) Token: 0x06004EAE RID: 20142 RVA: 0x00261E94 File Offset: 0x00260094
		// (set) Token: 0x06004EAF RID: 20143 RVA: 0x00261E9C File Offset: 0x0026009C
		public string RoutingDestination
		{
			get
			{
				return this.m_RoutingDestination;
			}
			internal set
			{
				this.m_RoutingDestination = value;
			}
		}

		// Token: 0x1700158F RID: 5519
		// (get) Token: 0x06004EB0 RID: 20144 RVA: 0x00261EA5 File Offset: 0x002600A5
		public static string DefaultCollation
		{
			get
			{
				return "Latin1_General_CI_AS_KS_WS";
			}
		}

		// Token: 0x17001590 RID: 5520
		// (get) Token: 0x06004EB1 RID: 20145 RVA: 0x00261EAC File Offset: 0x002600AC
		// (set) Token: 0x06004EB2 RID: 20146 RVA: 0x00261EB4 File Offset: 0x002600B4
		internal bool LogQueries { get; set; }

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06004EB3 RID: 20147 RVA: 0x00261EC0 File Offset: 0x002600C0
		// (remove) Token: 0x06004EB4 RID: 20148 RVA: 0x00261EF8 File Offset: 0x002600F8
		public event Action<SqlSession, SqlCommand> OnExecuteCommandEvent;

		// Token: 0x06004EB5 RID: 20149 RVA: 0x00261F2D File Offset: 0x0026012D
		public SqlSession(string connectionString, SqlPartitionKey partKey = null)
			: this(connectionString, SqlSessionIdentity.Process, partKey)
		{
		}

		// Token: 0x06004EB6 RID: 20150 RVA: 0x00261F38 File Offset: 0x00260138
		public SqlSession(string connectionString, SPFeatureId qosFeatureId, bool? isSqlAzure = null)
			: this(new SafeSqlConnectionStringBuilder(connectionString), SqlSessionIdentity.Process, 0, true, isSqlAzure, qosFeatureId, null)
		{
		}

		// Token: 0x06004EB7 RID: 20151 RVA: 0x00261F4C File Offset: 0x0026014C
		public SqlSession(string connectionString, SqlSessionIdentity identity, SqlPartitionKey partKey = null)
			: this(connectionString, identity, 0, true, null, partKey)
		{
		}

		// Token: 0x06004EB8 RID: 20152 RVA: 0x00261F70 File Offset: 0x00260170
		public SqlSession(string connectionString, SqlSessionIdentity identity, int minCmdTimeout, bool bindReqGuid, SqlPartitionKey partKey = null)
			: this(new SafeSqlConnectionStringBuilder(connectionString), identity, minCmdTimeout, bindReqGuid, null, partKey)
		{
		}

		// Token: 0x06004EB9 RID: 20153 RVA: 0x00261F98 File Offset: 0x00260198
		public SqlSession(string connectionString, SqlSessionIdentity identity, int minCmdTimeout, bool bindReqGuid, bool? isSqlAzure, SqlPartitionKey partKey = null)
			: this(new SafeSqlConnectionStringBuilder(connectionString), identity, minCmdTimeout, bindReqGuid, isSqlAzure, partKey)
		{
		}

		// Token: 0x06004EBA RID: 20154 RVA: 0x00261FAE File Offset: 0x002601AE
		public SqlSession(string connectionString, SqlSessionIdentity identity, int minCmdTimeout, bool bindReqGuid, bool? isSqlAzure, SPFeatureId qosFeatureId, SqlPartitionKey partKey = null)
			: this(new SafeSqlConnectionStringBuilder(connectionString), identity, minCmdTimeout, bindReqGuid, isSqlAzure, qosFeatureId, partKey)
		{
		}

		// Token: 0x06004EBB RID: 20155 RVA: 0x00261FC6 File Offset: 0x002601C6
		public SqlSession(SPDatabase database, SqlSessionIdentity identity, bool bindReqGuid, bool? isSqlAzure, SqlPartitionKey partitionKey)
			: this(database.ConnectionString, identity, database.ServiceInstance.DatabaseService.CommandTimeout, bindReqGuid, isSqlAzure, partitionKey)
		{
		}

		// Token: 0x06004EBC RID: 20156 RVA: 0x00261FEA File Offset: 0x002601EA
		public SqlSession(SqlConnectionStringBuilder connectionStringBuilder, SqlSessionIdentity identity, int minCmdTimeout, bool bindReqGuid, bool? isSqlAzure, SqlPartitionKey partitionKey = null)
			: this(new SafeSqlConnectionStringBuilder(connectionStringBuilder, true), identity, minCmdTimeout, bindReqGuid, isSqlAzure, partitionKey)
		{
		}

		// Token: 0x06004EBD RID: 20157 RVA: 0x00262001 File Offset: 0x00260201
		public SqlSession(SafeSqlConnectionStringBuilder connectionStringBuilder, SqlSessionIdentity identity, int minCmdTimeout, bool bindReqGuid, bool? isSqlAzure, SqlPartitionKey partitionKey = null)
			: this(connectionStringBuilder, identity, minCmdTimeout, bindReqGuid, isSqlAzure, SPFeatureId.SPDatabase_SqlSessionUnknown, partitionKey)
		{
		}

		// Token: 0x06004EBE RID: 20158 RVA: 0x00262014 File Offset: 0x00260214
		public SqlSession(SafeSqlConnectionStringBuilder connectionStringBuilder, SqlSessionIdentity identity, int minCmdTimeout, bool bindReqGuid, bool? isSqlAzure, SPFeatureId qosFeatureId, SqlPartitionKey partitionKey = null)
		{
			this.m_BindRequestGuid = true;
			base..ctor();
			if (connectionStringBuilder == null)
			{
				throw new ArgumentNullException("connectionStringBuilder");
			}
			this.m_ConnectionStringBuilder = connectionStringBuilder;
			if (identity != SqlSessionIdentity.Process && SqlSessionIdentity.Current != identity)
			{
				throw new InvalidEnumArgumentException("identity", (int)identity, typeof(SqlSessionIdentity));
			}
			this.m_Identity = identity;
			this.m_partitionKey = partitionKey;
			this.m_MinimumCommandTimeout = minCmdTimeout;
			this.MaxRecommendedCommandTextLength = SqlSession.s_defaultMaxRecommendedCommandTextLength;
			this.m_id = Guid.NewGuid();
			this.m_EffectiveConnectionString = null;
			this.m_BindRequestGuid = bindReqGuid;
			this.m_IsSqlAzure = isSqlAzure;
			this.m_ReadOnlyIntent = this.m_ConnectionStringBuilder.ReadOnlyIntent;
			if (string.IsNullOrEmpty(this.m_ConnectionStringBuilder.ApplicationName) || this.m_ConnectionStringBuilder.ApplicationName.Equals(".Net SqlClient Data Provider", StringComparison.Ordinal))
			{
				string text = string.Format(CultureInfo.InvariantCulture, "SqlSession[{0}][{1}][{2}]", new object[]
				{
					Process.GetCurrentProcess().ProcessName,
					AppDomain.CurrentDomain.Id,
					this.m_ConnectionStringBuilder.InitialCatalog
				});
				if (text.Length > 128)
				{
					text = text.Substring(0, 128);
				}
				this.m_ConnectionStringBuilder.ApplicationName = text;
			}
			this.m_QosFeatureId = qosFeatureId;
		}

		// Token: 0x06004EBF RID: 20159 RVA: 0x00262154 File Offset: 0x00260354
		public SqlSession(SqlSession session)
		{
			this.m_BindRequestGuid = true;
			base..ctor();
			this.m_ConnectionStringBuilder = session.m_ConnectionStringBuilder;
			this.m_EffectiveConnectionString = null;
			this.m_Identity = session.m_Identity;
			this.m_MinimumCommandTimeout = session.m_MinimumCommandTimeout;
			this.MaxRecommendedCommandTextLength = session.MaxRecommendedCommandTextLength;
			this.m_id = session.m_id;
			this.m_BindRequestGuid = session.m_BindRequestGuid;
			this.m_LogIOStatistics = session.m_LogIOStatistics;
			this.m_SecurityOnOperationCheck = session.m_SecurityOnOperationCheck;
			this.m_partitionKey = session.m_partitionKey;
		}

		// Token: 0x06004EC0 RID: 20160 RVA: 0x002621E1 File Offset: 0x002603E1
		public static SqlSession GetSession(string connectionString)
		{
			return new SqlSession(connectionString, SqlSessionIdentity.Process, null);
		}

		// Token: 0x06004EC1 RID: 20161 RVA: 0x002621EC File Offset: 0x002603EC
		public static SqlSession GetSession(string connectionString, SPFeatureId qosFeatureId)
		{
			return new SqlSession(connectionString, qosFeatureId, null);
		}

		// Token: 0x06004EC2 RID: 20162 RVA: 0x00262209 File Offset: 0x00260409
		public static SqlSession GetSession(string connectionString, SqlSessionIdentity identity)
		{
			return new SqlSession(connectionString, identity, null);
		}

		// Token: 0x17001591 RID: 5521
		// (get) Token: 0x06004EC3 RID: 20163 RVA: 0x00262213 File Offset: 0x00260413
		public SqlPartitionKey PartitionKey
		{
			get
			{
				return this.m_partitionKey;
			}
		}

		// Token: 0x17001592 RID: 5522
		// (get) Token: 0x06004EC4 RID: 20164 RVA: 0x0026221B File Offset: 0x0026041B
		// (set) Token: 0x06004EC5 RID: 20165 RVA: 0x00262223 File Offset: 0x00260423
		public int MinimumCommandTimeout
		{
			get
			{
				return this.m_MinimumCommandTimeout;
			}
			set
			{
				if (this.m_MinimumCommandTimeout != value)
				{
					this.m_MinimumCommandTimeout = value;
				}
			}
		}

		// Token: 0x17001593 RID: 5523
		// (get) Token: 0x06004EC6 RID: 20166 RVA: 0x00262235 File Offset: 0x00260435
		// (set) Token: 0x06004EC7 RID: 20167 RVA: 0x00262242 File Offset: 0x00260442
		public int ConnectionTimeout
		{
			get
			{
				return this.m_ConnectionStringBuilder.ConnectTimeout;
			}
			set
			{
				if (this.m_ConnectionStringBuilder.ConnectTimeout != value)
				{
					this.m_ConnectionStringBuilder.ConnectTimeout = value;
					this.m_EffectiveConnectionString = null;
				}
			}
		}

		// Token: 0x17001594 RID: 5524
		// (get) Token: 0x06004EC8 RID: 20168 RVA: 0x00262265 File Offset: 0x00260465
		internal string ConnectionString
		{
			get
			{
				return this.EffectiveConnectionString();
			}
		}

		// Token: 0x17001595 RID: 5525
		// (get) Token: 0x06004EC9 RID: 20169 RVA: 0x0026226D File Offset: 0x0026046D
		// (set) Token: 0x06004ECA RID: 20170 RVA: 0x00262275 File Offset: 0x00260475
		internal bool LogIOStatistics
		{
			get
			{
				return this.m_LogIOStatistics;
			}
			set
			{
				this.m_LogIOStatistics = value;
			}
		}

		// Token: 0x17001596 RID: 5526
		// (get) Token: 0x06004ECB RID: 20171 RVA: 0x0026227E File Offset: 0x0026047E
		// (set) Token: 0x06004ECC RID: 20172 RVA: 0x00262286 File Offset: 0x00260486
		internal bool BindRequestGuid
		{
			get
			{
				return this.m_BindRequestGuid;
			}
			set
			{
				this.m_BindRequestGuid = value;
			}
		}

		// Token: 0x17001597 RID: 5527
		// (get) Token: 0x06004ECD RID: 20173 RVA: 0x0026228F File Offset: 0x0026048F
		// (set) Token: 0x06004ECE RID: 20174 RVA: 0x00262297 File Offset: 0x00260497
		internal bool SecurityOnOperationCheck
		{
			get
			{
				return this.m_SecurityOnOperationCheck;
			}
			set
			{
				this.m_SecurityOnOperationCheck = value;
			}
		}

		// Token: 0x06004ECF RID: 20175 RVA: 0x002622A0 File Offset: 0x002604A0
		private void BindRequestGuidParameter(ref SqlCommand command)
		{
			StringBuilder stringBuilder = new StringBuilder(command.CommandText.Trim());
			stringBuilder.Replace("dbo.", "");
			bool flag;
			List<StoredProcedureParameterInfo> parameters = SPStoredProcedures.GetParameters(stringBuilder.ToString(), out flag);
			if (!flag)
			{
				return;
			}
			SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
			for (int i = 0; i < parameters.Count; i++)
			{
				StoredProcedureParameterInfo storedProcedureParameterInfo = parameters[i];
				if (storedProcedureParameterInfo.Name == SPConstants.RequestGuid)
				{
					SqlParameter sqlParameter;
					if (command.Parameters.Contains(SPConstants.RequestGuid))
					{
						sqlParameter = command.Parameters[SPConstants.RequestGuid];
					}
					else
					{
						sqlParameter = command.Parameters.Add(SPConstants.RequestGuid, SqlDbType.UniqueIdentifier);
					}
					sqlParameter.Value = ((spmonitoredScope == null) ? ULS.CorrelationGetVisibleID() : spmonitoredScope.Id);
					sqlParameter.Direction = ParameterDirection.Input;
					return;
				}
			}
		}

		// Token: 0x06004ED0 RID: 20176 RVA: 0x00262382 File Offset: 0x00260582
		internal void StripSqlAzureNonCompliantTextFromCommand(SqlCommand command)
		{
		}

		// Token: 0x06004ED1 RID: 20177 RVA: 0x00262384 File Offset: 0x00260584
		internal string StripSqlAzureNonCompliantText(string sLine)
		{
			if (sLine.IndexOf("DELETE_SQL_AZURE_START", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				this.m_InStripBlock = true;
				return "";
			}
			if (sLine.IndexOf("DELETE_SQL_AZURE_END", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				this.m_InStripBlock = false;
				return "";
			}
			if (this.m_InStripBlock)
			{
				return "";
			}
			if (sLine.IndexOf("DELETE_SQL_AZURE", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return "";
			}
			foreach (string text in SqlSession.s_sprocs)
			{
				if (sLine.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return "";
				}
			}
			foreach (string text2 in SqlSession.s_keywords)
			{
				sLine = sLine.Replace(text2, "");
			}
			return sLine;
		}

		// Token: 0x06004ED2 RID: 20178 RVA: 0x00262450 File Offset: 0x00260650
		internal string StripSqlLocalNonCompliantText(string sLine)
		{
			if (sLine.IndexOf("DELETE_SQL_LOCAL_START", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				this.m_InStripBlock = true;
				return "";
			}
			if (sLine.IndexOf("DELETE_SQL_LOCAL_END", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				this.m_InStripBlock = false;
				return "";
			}
			if (this.m_InStripBlock)
			{
				return "";
			}
			if (sLine.IndexOf("DELETE_SQL_LOCAL", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return "";
			}
			return sLine;
		}

		// Token: 0x06004ED3 RID: 20179 RVA: 0x002624B9 File Offset: 0x002606B9
		internal virtual bool ShouldRetryForException(SqlException se)
		{
			return this.ShouldRetryForException(se, false);
		}

		// Token: 0x06004ED4 RID: 20180 RVA: 0x002624C4 File Offset: 0x002606C4
		internal virtual bool ShouldRetryForException(SqlException se, bool retryForDeadlock)
		{
			return SqlSession.ShouldRetryForException(this.m_IsSqlAzure != null && this.m_IsSqlAzure.Value, se) || (retryForDeadlock && (se.Number == 1205 || se.Number == 233));
		}

		// Token: 0x06004ED5 RID: 20181 RVA: 0x00262518 File Offset: 0x00260718
		internal static bool ShouldRetryForException(bool isSqlAzure, SqlException se)
		{
			int number = se.Number;
			if (number <= 10054)
			{
				if (number <= 64)
				{
					switch (number)
					{
					case 52:
					case 53:
						break;
					default:
						if (number != 64)
						{
							return false;
						}
						break;
					}
				}
				else if (number != 121)
				{
					if (number == 258)
					{
						return true;
					}
					switch (number)
					{
					case 10053:
					case 10054:
						return true;
					default:
						return false;
					}
				}
			}
			else if (number <= 40197)
			{
				if (number != 10060 && number != 40143)
				{
					if (number != 40197)
					{
						return false;
					}
					return true;
				}
			}
			else
			{
				if (number == 40501 || number == 40553)
				{
					return false;
				}
				if (number != 40613)
				{
					return false;
				}
			}
			return isSqlAzure;
		}

		// Token: 0x17001598 RID: 5528
		// (get) Token: 0x06004ED6 RID: 20182 RVA: 0x002625BA File Offset: 0x002607BA
		// (set) Token: 0x06004ED7 RID: 20183 RVA: 0x002625E6 File Offset: 0x002607E6
		internal virtual bool IsSqlAzure
		{
			get
			{
				if (this.m_IsSqlAzure == null)
				{
					this.m_IsSqlAzure = new bool?(this.IsSqlEngineEdition(SqlSession.SPSqlServerEngineEdition.SqlAzure));
				}
				return this.m_IsSqlAzure.Value;
			}
			set
			{
				this.m_IsSqlAzure = new bool?(value);
			}
		}

		// Token: 0x17001599 RID: 5529
		// (get) Token: 0x06004ED8 RID: 20184 RVA: 0x002625F4 File Offset: 0x002607F4
		internal bool IsSqlAzureMI
		{
			get
			{
				return this.IsSqlEngineEdition(SqlSession.SPSqlServerEngineEdition.SqlAzureMI);
			}
		}

		// Token: 0x1700159A RID: 5530
		// (get) Token: 0x06004ED9 RID: 20185 RVA: 0x002625FD File Offset: 0x002607FD
		internal bool IsSqlIntegratedSecurity
		{
			get
			{
				return this.m_ConnectionStringBuilder.IntegratedSecurity;
			}
		}

		// Token: 0x06004EDA RID: 20186 RVA: 0x0026260C File Offset: 0x0026080C
		private bool IsSqlEngineEdition(SqlSession.SPSqlServerEngineEdition sqlEdition)
		{
			bool flag = false;
			string dataSource = this.m_ConnectionStringBuilder.DataSource;
			SqlSession.SPSqlServerEngineEdition spsqlServerEngineEdition;
			if (SqlSession.s_SqlEdition.TryGetValue(dataSource, out spsqlServerEngineEdition))
			{
				return spsqlServerEngineEdition == sqlEdition;
			}
			string text = "InIsSqlEdition" + sqlEdition.ToString();
			if (SPThreadContext.Get(text) != null)
			{
				return false;
			}
			SPThreadContext.Set(text, true);
			try
			{
				using (SqlConnection sqlConnection = new SqlConnection(this.EffectiveConnectionString()))
				{
					try
					{
						using (SecurityContext.RevertToSelf())
						{
							sqlConnection.Open();
						}
						int num = 0;
						using (SqlCommand sqlCommand = new SqlCommand("SELECT(SERVERPROPERTY('EngineEdition'))"))
						{
							sqlCommand.CommandType = CommandType.Text;
							sqlCommand.Connection = sqlConnection;
							using (this.GetDatabaseConcurrencyMonitorScope())
							{
								using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
								{
									if (sqlDataReader.Read())
									{
										num = sqlDataReader.GetInt32(0);
									}
									flag = num == (int)sqlEdition;
								}
							}
						}
						if (Enum.IsDefined(typeof(SqlSession.SPSqlServerEngineEdition), num))
						{
							SqlSession.s_SqlEdition.TryAdd(dataSource, (SqlSession.SPSqlServerEngineEdition)num);
						}
						else
						{
							SqlSession.s_SqlEdition.TryAdd(dataSource, SqlSession.SPSqlServerEngineEdition.Unknown);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1856091U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Could not determine SQL engine edition");
						this.LogException(ex, sqlConnection);
						return false;
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1802055784U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Could not determine SQL engine edition: {0}", new object[] { ex2 });
				return false;
			}
			finally
			{
				SPThreadContext.Set(text, null);
			}
			return flag;
		}

		// Token: 0x06004EDB RID: 20187 RVA: 0x00262874 File Offset: 0x00260A74
		[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
		public int ExecuteNonQuery(SqlCommand command, SqlPartitionKey partKey)
		{
			SqlPartitionKey partitionKey = this.m_partitionKey;
			int num;
			try
			{
				this.m_partitionKey = partKey;
				num = this.ExecuteNonQuery(command);
			}
			finally
			{
				this.m_partitionKey = partitionKey;
			}
			return num;
		}

		// Token: 0x06004EDC RID: 20188 RVA: 0x002628B4 File Offset: 0x00260AB4
		[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
		public int ExecuteNonQuery(SqlCommand command)
		{
			return this.ExecuteNonQuery(command, null);
		}

		// Token: 0x06004EDD RID: 20189 RVA: 0x002628C0 File Offset: 0x00260AC0
		[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
		public int ExecuteNonQuery(SqlCommand command, SqlInfoMessageEventHandler handler)
		{
			SqlConnection sqlConnection = null;
			int num = 0;
			bool flag = false;
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			if (this.IsSqlAzure)
			{
				this.StripSqlAzureNonCompliantTextFromCommand(command);
			}
			if (!this.BindRequestGuid || command.CommandType != CommandType.StoredProcedure)
			{
				goto IL_003C;
			}
			this.BindRequestGuidParameter(ref command);
			try
			{
				do
				{
					IL_003C:
					SqlQueryData sqlQueryData = new SqlQueryData();
					bool flag2 = false;
					try
					{
						SqlQueryData.SaveToThreadContext(sqlQueryData);
						sqlQueryData.Retries = num;
						SPExecutionTimeCounter spexecutionTimeCounter = new SPExecutionTimeCounter();
						try
						{
							sqlConnection = this.OpenConnection();
							flag2 = true;
							sqlQueryData.ClientConnectionId = sqlConnection.ClientConnectionId;
						}
						finally
						{
							if (spexecutionTimeCounter != null)
							{
								sqlQueryData.ConnectionDuration = Convert.ToDouble(spexecutionTimeCounter.Value, CultureInfo.InvariantCulture);
								spexecutionTimeCounter.Dispose();
							}
						}
						if (handler != null)
						{
							sqlConnection.InfoMessage += handler;
						}
						command.Connection = sqlConnection;
						this.OnPreExecuteCommandInternal(command);
						using (this.GetDatabaseConcurrencyMonitorScope())
						{
							command.ExecuteNonQuery();
						}
						flag = false;
						SPSqlExceptionsMonitor.ReportSuccess(sqlConnection.DataSource, sqlConnection.Database);
					}
					catch (SqlException ex)
					{
						if (!this.ShouldRetryForException(ex) || num++ >= this.MaximumRetryCount)
						{
							if (!flag2 || SqlSession.IsConnectionException(ex))
							{
								sqlQueryData.ConnectionExceptions++;
							}
							else
							{
								sqlQueryData.QueryExceptions++;
							}
							sqlQueryData.ExceptionNumber = ex.Number;
							throw;
						}
						this.LogException(ex, command, true);
						this.CloseConnection(sqlConnection);
						flag = true;
					}
					finally
					{
						this.OnPostExecuteCommand(command, sqlQueryData);
						sqlQueryData.Dispose();
					}
				}
				while (flag);
			}
			catch (Exception ex2)
			{
				this.LogException(ex2, command);
				throw;
			}
			finally
			{
				command.Connection = null;
				this.CloseConnection(sqlConnection);
			}
			return -1;
		}

		// Token: 0x06004EDE RID: 20190 RVA: 0x00262AE4 File Offset: 0x00260CE4
		[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
		public void ExecuteBulkCopy(DataTable table, string tableName, SqlBulkCopyColumnMapping[] columnMappings, bool setIdentityInsertOn)
		{
			SqlConnection sqlConnection = this.OpenConnection();
			try
			{
				this.ThrowForWrongAuthMode();
				SqlBulkCopyOptions sqlBulkCopyOptions = (setIdentityInsertOn ? SqlBulkCopyOptions.KeepIdentity : SqlBulkCopyOptions.Default);
				using (SqlBulkCopy sqlBulkCopy = this.CreateSqlBulkCopy(sqlConnection, sqlBulkCopyOptions))
				{
					sqlBulkCopy.BulkCopyTimeout = 0;
					sqlBulkCopy.DestinationTableName = tableName;
					if (columnMappings != null)
					{
						foreach (SqlBulkCopyColumnMapping sqlBulkCopyColumnMapping in columnMappings)
						{
							sqlBulkCopy.ColumnMappings.Add(sqlBulkCopyColumnMapping);
						}
					}
					using (this.GetDatabaseConcurrencyMonitorScope())
					{
						sqlBulkCopy.WriteToServer(table);
					}
				}
			}
			catch (Exception ex)
			{
				try
				{
					this.LogException(ex, sqlConnection);
				}
				finally
				{
					this.CloseConnection(sqlConnection);
				}
				throw;
			}
			finally
			{
				this.CloseConnection(sqlConnection);
			}
		}

		// Token: 0x06004EDF RID: 20191 RVA: 0x00262BD8 File Offset: 0x00260DD8
		[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
		public void ExecuteBulkCopy(DataTable table, string tableName, SqlBulkCopyColumnMapping[] columnMappings, SqlBulkCopyOptions options, int timeOut)
		{
			SqlConnection sqlConnection = this.OpenConnection();
			try
			{
				using (SqlBulkCopy sqlBulkCopy = this.CreateSqlBulkCopy(sqlConnection, options))
				{
					sqlBulkCopy.BulkCopyTimeout = timeOut;
					sqlBulkCopy.DestinationTableName = tableName;
					if (columnMappings != null)
					{
						foreach (SqlBulkCopyColumnMapping sqlBulkCopyColumnMapping in columnMappings)
						{
							sqlBulkCopy.ColumnMappings.Add(sqlBulkCopyColumnMapping);
						}
					}
					using (new SqlQueryData())
					{
						using (this.GetDatabaseConcurrencyMonitorScope())
						{
							sqlBulkCopy.WriteToServer(table);
						}
					}
				}
			}
			catch (Exception ex)
			{
				try
				{
					this.LogException(ex, sqlConnection);
				}
				finally
				{
					this.CloseConnection(sqlConnection);
				}
				throw;
			}
			finally
			{
				this.CloseConnection(sqlConnection);
			}
		}

		// Token: 0x06004EE0 RID: 20192 RVA: 0x00262CE0 File Offset: 0x00260EE0
		[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
		public void ExecuteBulkCopy(DataTable table, string tableName, SqlBulkCopyColumnMapping[] columnMappings, SqlBulkCopyOptions options)
		{
			this.ExecuteBulkCopy(table, tableName, columnMappings, options, 0);
		}

		// Token: 0x06004EE1 RID: 20193 RVA: 0x00262CF0 File Offset: 0x00260EF0
		[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
		public void ExecuteBulkCopy(DataRow[] rows, string tableName, SqlBulkCopyColumnMapping[] columnMappings, SqlBulkCopyOptions options, int timeOut)
		{
			SqlConnection sqlConnection = this.OpenConnection();
			try
			{
				using (SqlBulkCopy sqlBulkCopy = this.CreateSqlBulkCopy(sqlConnection, options))
				{
					sqlBulkCopy.BulkCopyTimeout = timeOut;
					sqlBulkCopy.DestinationTableName = tableName;
					if (columnMappings != null)
					{
						foreach (SqlBulkCopyColumnMapping sqlBulkCopyColumnMapping in columnMappings)
						{
							sqlBulkCopy.ColumnMappings.Add(sqlBulkCopyColumnMapping);
						}
					}
					using (new SqlQueryData())
					{
						using (this.GetDatabaseConcurrencyMonitorScope())
						{
							sqlBulkCopy.WriteToServer(rows);
						}
					}
				}
			}
			catch (Exception ex)
			{
				try
				{
					this.LogException(ex, sqlConnection);
				}
				finally
				{
					this.CloseConnection(sqlConnection);
				}
				throw;
			}
			finally
			{
				this.CloseConnection(sqlConnection);
			}
		}

		// Token: 0x06004EE2 RID: 20194 RVA: 0x00262DF8 File Offset: 0x00260FF8
		[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
		public void ExecuteBulkCopy(DataRow[] rows, string tableName, SqlBulkCopyColumnMapping[] columnMappings, SqlBulkCopyOptions options)
		{
			this.ExecuteBulkCopy(rows, tableName, columnMappings, options, 0);
		}

		// Token: 0x06004EE3 RID: 20195 RVA: 0x00262E08 File Offset: 0x00261008
		[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
		public void ExecuteBulkCopy(IDataReader reader, string tableName, SqlBulkCopyOptions options, SqlBulkCopyColumnMapping[] columnMappings, bool enableStreaming, int batchSize, int timeOut)
		{
			SqlConnection sqlConnection = this.OpenConnection();
			try
			{
				using (SqlBulkCopy sqlBulkCopy = this.CreateSqlBulkCopy(sqlConnection, options))
				{
					if (columnMappings != null)
					{
						foreach (SqlBulkCopyColumnMapping sqlBulkCopyColumnMapping in columnMappings)
						{
							sqlBulkCopy.ColumnMappings.Add(sqlBulkCopyColumnMapping);
						}
					}
					sqlBulkCopy.EnableStreaming = enableStreaming;
					sqlBulkCopy.BatchSize = batchSize;
					sqlBulkCopy.BulkCopyTimeout = timeOut;
					sqlBulkCopy.DestinationTableName = tableName;
					using (new SqlQueryData())
					{
						using (this.GetDatabaseConcurrencyMonitorScope())
						{
							sqlBulkCopy.WriteToServer(reader);
						}
					}
				}
			}
			catch (Exception ex)
			{
				try
				{
					this.LogException(ex, sqlConnection);
				}
				finally
				{
					this.CloseConnection(sqlConnection);
				}
				throw;
			}
			finally
			{
				this.CloseConnection(sqlConnection);
			}
		}

		// Token: 0x06004EE4 RID: 20196 RVA: 0x00262F24 File Offset: 0x00261124
		[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
		public void ExecuteBulkCopy(IDataReader reader, string tableName, SqlBulkCopyOptions options, SqlBulkCopyColumnMapping[] columnMappings, int timeOut)
		{
			this.ExecuteBulkCopy(reader, tableName, options, columnMappings, false, 0, timeOut);
		}

		// Token: 0x06004EE5 RID: 20197 RVA: 0x00262F35 File Offset: 0x00261135
		[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
		public void ExecuteBulkCopy(IDataReader reader, string tableName, SqlBulkCopyOptions options)
		{
			this.ExecuteBulkCopy(reader, tableName, options, null, 0);
		}

		// Token: 0x06004EE6 RID: 20198 RVA: 0x00262F42 File Offset: 0x00261142
		public SqlDataReader ExecuteReader(SqlCommand command)
		{
			return this.ExecuteReader(command, false);
		}

		// Token: 0x06004EE7 RID: 20199 RVA: 0x00262F4C File Offset: 0x0026114C
		public SPSqlDataReader ExecuteSPReader(SqlCommand command)
		{
			SqlDataReader sqlDataReader = this.ExecuteReader(command);
			if (sqlDataReader != null)
			{
				return new SPSqlDataReader(sqlDataReader);
			}
			return null;
		}

		// Token: 0x06004EE8 RID: 20200 RVA: 0x00262F6C File Offset: 0x0026116C
		public SqlDataReader ExecuteReader(SqlCommand command, bool retryForDeadLock)
		{
			SqlQueryData sqlQueryData = null;
			bool flag = true;
			flag = false;
			SqlDataReader sqlDataReader;
			try
			{
				if (!flag)
				{
					SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
					if (sqlQueryData == null)
					{
						flag = true;
						sqlQueryData = new SqlQueryData();
					}
				}
				else
				{
					sqlQueryData = new SqlQueryData();
				}
				sqlDataReader = this.ExecuteReader(command, CommandBehavior.Default, sqlQueryData, retryForDeadLock);
			}
			finally
			{
				if (flag && sqlQueryData != null)
				{
					sqlQueryData.Dispose();
				}
			}
			return sqlDataReader;
		}

		// Token: 0x06004EE9 RID: 20201 RVA: 0x00262FC8 File Offset: 0x002611C8
		public SPSqlDataReader ExecuteSPReader(SqlCommand command, bool retryForDeadLock)
		{
			SqlDataReader sqlDataReader = this.ExecuteReader(command, retryForDeadLock);
			if (sqlDataReader != null)
			{
				return new SPSqlDataReader(sqlDataReader);
			}
			return null;
		}

		// Token: 0x06004EEA RID: 20202 RVA: 0x00262FEC File Offset: 0x002611EC
		[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
		public SqlDataReader ExecuteReader(SqlCommand command, CommandBehavior behavior, SqlPartitionKey partKey)
		{
			SqlPartitionKey partitionKey = this.m_partitionKey;
			SqlDataReader sqlDataReader;
			try
			{
				this.m_partitionKey = partKey;
				sqlDataReader = this.ExecuteReader(command, behavior);
			}
			finally
			{
				this.m_partitionKey = partitionKey;
			}
			return sqlDataReader;
		}

		// Token: 0x06004EEB RID: 20203 RVA: 0x0026302C File Offset: 0x0026122C
		public SPSqlDataReader ExecuteSPReader(SqlCommand command, CommandBehavior behavior, SqlPartitionKey partKey)
		{
			SqlDataReader sqlDataReader = this.ExecuteReader(command, behavior, partKey);
			if (sqlDataReader != null)
			{
				return new SPSqlDataReader(sqlDataReader);
			}
			return null;
		}

		// Token: 0x06004EEC RID: 20204 RVA: 0x00263050 File Offset: 0x00261250
		[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
		public SqlDataReader ExecuteReader(SqlCommand command, CommandBehavior behavior)
		{
			SqlQueryData sqlQueryData = null;
			bool flag = true;
			flag = false;
			SqlDataReader sqlDataReader;
			try
			{
				if (!flag)
				{
					SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
					if (sqlQueryData == null)
					{
						flag = true;
						sqlQueryData = new SqlQueryData();
					}
				}
				else
				{
					sqlQueryData = new SqlQueryData();
				}
				sqlDataReader = this.ExecuteReader(command, behavior, sqlQueryData, false);
			}
			finally
			{
				if (flag && sqlQueryData != null)
				{
					sqlQueryData.Dispose();
				}
			}
			return sqlDataReader;
		}

		// Token: 0x06004EED RID: 20205 RVA: 0x002630AC File Offset: 0x002612AC
		public SPSqlDataReader ExecuteSPReader(SqlCommand command, CommandBehavior behavior)
		{
			SqlDataReader sqlDataReader = this.ExecuteReader(command, behavior);
			if (sqlDataReader != null)
			{
				return new SPSqlDataReader(sqlDataReader);
			}
			return null;
		}

		// Token: 0x06004EEE RID: 20206 RVA: 0x002630CD File Offset: 0x002612CD
		[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
		internal SqlDataReader ExecuteReader(SqlCommand command, CommandBehavior behavior, SqlQueryData monitoringData)
		{
			return this.ExecuteReader(command, behavior, monitoringData, false);
		}

		// Token: 0x06004EEF RID: 20207 RVA: 0x002630DC File Offset: 0x002612DC
		[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
		internal SqlDataReader ExecuteReader(SqlCommand command, CommandBehavior behavior, SqlQueryData monitoringData, bool retryForDeadLock)
		{
			SqlDataReader sqlDataReader = null;
			int num = 0;
			bool flag = false;
			SqlConnection sqlConnection = null;
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			if (this.IsSqlAzure)
			{
				this.StripSqlAzureNonCompliantTextFromCommand(command);
			}
			if (this.BindRequestGuid && command.CommandType == CommandType.StoredProcedure)
			{
				this.BindRequestGuidParameter(ref command);
			}
			this.OnExecuteReader(ref behavior);
			SqlQueryData.SaveToThreadContext(monitoringData);
			try
			{
				do
				{
					bool flag2 = false;
					try
					{
						this.ThrowForWrongAuthMode();
						monitoringData.Retries = num;
						SPExecutionTimeCounter spexecutionTimeCounter = new SPExecutionTimeCounter();
						try
						{
							sqlConnection = this.OpenConnection();
							flag2 = true;
							monitoringData.ClientConnectionId = sqlConnection.ClientConnectionId;
						}
						finally
						{
							if (spexecutionTimeCounter != null)
							{
								monitoringData.ConnectionDuration = Convert.ToDouble(spexecutionTimeCounter.Value, CultureInfo.InvariantCulture);
								spexecutionTimeCounter.Dispose();
							}
						}
						command.Connection = sqlConnection;
						this.OnPreExecuteCommandInternal(command);
						using (this.GetDatabaseConcurrencyMonitorScope())
						{
							sqlDataReader = command.ExecuteReader(behavior);
						}
						flag = false;
						SPSqlExceptionsMonitor.ReportSuccess(sqlConnection.DataSource, sqlConnection.Database);
					}
					catch (SqlException ex)
					{
						bool flag3 = this.ShouldRetryForException(ex, retryForDeadLock);
						if (!flag3 || num++ >= this.MaximumRetryCount)
						{
							if (!flag2 || SqlSession.IsConnectionException(ex))
							{
								monitoringData.ConnectionExceptions++;
							}
							else
							{
								monitoringData.QueryExceptions++;
							}
							monitoringData.ExceptionNumber = ex.Number;
							throw;
						}
						this.LogException(ex, command, true);
						this.CloseConnection(sqlConnection);
						flag = true;
					}
					finally
					{
						this.OnPostExecuteCommand(command, monitoringData);
					}
				}
				while (flag);
			}
			catch (Exception ex2)
			{
				try
				{
					this.LogException(ex2, command);
				}
				finally
				{
					command.Connection = null;
					this.CloseConnection(sqlConnection);
				}
				throw;
			}
			return sqlDataReader;
		}

		// Token: 0x06004EF0 RID: 20208 RVA: 0x00263394 File Offset: 0x00261594
		internal List<SPSqlRowset> ExecuteReaderWithValues(SqlCommand command, CommandBehavior behavior = CommandBehavior.SequentialAccess)
		{
			List<SPSqlRowset> rowsets = new List<SPSqlRowset>();
			this.ThrowForWrongAuthMode();
			this.ProcessRetryableSqlCommand(command, true, delegate(SqlCommand cmd)
			{
				using (SqlDataReader sqlDataReader = cmd.ExecuteReader(behavior))
				{
					for (;;)
					{
						List<object[]> list = new List<object[]>();
						while (sqlDataReader.Read())
						{
							object[] array = new object[sqlDataReader.FieldCount];
							if (array.Length != sqlDataReader.GetValues(array))
							{
								goto Block_2;
							}
							list.Add(array);
						}
						rowsets.Add(new SPSqlRowset(list.ToArray()));
						if (!sqlDataReader.NextResult())
						{
							goto Block_4;
						}
					}
					Block_2:
					throw new InvalidOperationException();
					Block_4:;
				}
			});
			return rowsets;
		}

		// Token: 0x06004EF1 RID: 20209 RVA: 0x002633D9 File Offset: 0x002615D9
		public void ExecuteScript(string path)
		{
			this.ExecuteScript(path, 0);
		}

		// Token: 0x06004EF2 RID: 20210 RVA: 0x002633E4 File Offset: 0x002615E4
		public void ExecuteScript(string path, int commandTimeout)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			using (StreamReader streamReader = File.OpenText(path))
			{
				this.ExecuteScript(streamReader, commandTimeout);
			}
		}

		// Token: 0x06004EF3 RID: 20211 RVA: 0x0026342C File Offset: 0x0026162C
		[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
		public void ExecuteScript(TextReader textReader, int commandTimeout)
		{
			if (textReader == null)
			{
				throw new ArgumentNullException("textReader");
			}
			this.ThrowForWrongAuthMode();
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				SqlConnection sqlConnection = this.OpenConnection();
				try
				{
					sqlCommand.CommandTimeout = commandTimeout;
					sqlCommand.Connection = sqlConnection;
					StringBuilder stringBuilder = new StringBuilder();
					string text;
					do
					{
						text = textReader.ReadLine();
						if (text == null || text.Trim().Equals("GO", StringComparison.OrdinalIgnoreCase))
						{
							if (0 < stringBuilder.Length)
							{
								sqlCommand.CommandText = stringBuilder.ToString();
								sqlCommand.CommandType = CommandType.Text;
								this.OnPreExecuteCommandInternal(sqlCommand);
								using (this.GetDatabaseConcurrencyMonitorScope())
								{
									sqlCommand.ExecuteNonQuery();
								}
								stringBuilder.Length = 0;
							}
						}
						else if (0 < text.Length || 0 < stringBuilder.Length)
						{
							if (this.IsSqlAzure)
							{
								text = this.StripSqlAzureNonCompliantText(text);
							}
							else
							{
								text = this.StripSqlLocalNonCompliantText(text);
							}
							stringBuilder.Append(text);
							stringBuilder.Append("\r\n");
						}
					}
					while (text != null);
				}
				catch (Exception ex)
				{
					this.LogException(ex, sqlCommand);
					throw;
				}
				finally
				{
					this.CloseConnection(sqlConnection);
				}
			}
		}

		// Token: 0x06004EF4 RID: 20212 RVA: 0x00263578 File Offset: 0x00261778
		public int Fill(DataSet dataSet, SqlCommand selectCommand, bool retryForDeadlock = false)
		{
			return this.Fill(dataSet, 0, 0, "Table", selectCommand, retryForDeadlock);
		}

		// Token: 0x06004EF5 RID: 20213 RVA: 0x0026358A File Offset: 0x0026178A
		public int Fill(DataSet dataSet, string sourceTable, SqlCommand selectCommand, bool retryForDeadlock = false)
		{
			return this.Fill(dataSet, 0, 0, sourceTable, selectCommand, retryForDeadlock);
		}

		// Token: 0x06004EF6 RID: 20214 RVA: 0x0026359C File Offset: 0x0026179C
		public int Fill(DataSet dataSet, int startRecord, int maxRecords, string sourceTable, SqlCommand selectCommand, bool retryForDeadlock = false)
		{
			if (dataSet == null)
			{
				throw new ArgumentNullException("dataSet");
			}
			if (sourceTable == null)
			{
				throw new ArgumentNullException("sourceTable");
			}
			if (selectCommand == null)
			{
				throw new ArgumentNullException("selectCommand");
			}
			int num = -1;
			bool flag = false;
			int num2 = 0;
			using (SqlQueryData sqlQueryData = new SqlQueryData())
			{
				SqlQueryData.SaveToThreadContext(sqlQueryData);
				SqlDataAdapter sqlDataAdapter = null;
				SqlConnection sqlConnection = null;
				bool flag2 = false;
				try
				{
					do
					{
						try
						{
							sqlQueryData.Retries = num2;
							SPExecutionTimeCounter spexecutionTimeCounter = new SPExecutionTimeCounter();
							try
							{
								sqlConnection = this.OpenConnection();
								flag2 = true;
							}
							finally
							{
								if (spexecutionTimeCounter != null)
								{
									sqlQueryData.ConnectionDuration = Convert.ToDouble(spexecutionTimeCounter.Value, CultureInfo.InvariantCulture);
									spexecutionTimeCounter.Dispose();
								}
							}
							selectCommand.Connection = sqlConnection;
							this.OnPreExecuteCommandInternal(selectCommand);
							sqlDataAdapter = new SqlDataAdapter(selectCommand);
							using (this.GetDatabaseConcurrencyMonitorScope())
							{
								num = sqlDataAdapter.Fill(dataSet, startRecord, maxRecords, sourceTable);
							}
							flag = false;
							SPSqlExceptionsMonitor.ReportSuccess(sqlConnection.DataSource, sqlConnection.Database);
						}
						catch (SqlException ex)
						{
							if (!this.ShouldRetryForException(ex, retryForDeadlock) || num2++ >= this.MaximumRetryCount)
							{
								if (!flag2 || SqlSession.IsConnectionException(ex))
								{
									sqlQueryData.ConnectionExceptions++;
								}
								else
								{
									sqlQueryData.QueryExceptions++;
								}
								sqlQueryData.ExceptionNumber = ex.Number;
								throw;
							}
							this.LogException(ex, selectCommand, true);
							this.CloseConnection(sqlConnection);
							flag = true;
						}
						finally
						{
							this.OnPostExecuteCommand(selectCommand, sqlQueryData);
						}
					}
					while (flag);
				}
				catch (Exception ex2)
				{
					this.LogException(ex2, selectCommand);
					throw;
				}
				finally
				{
					selectCommand.Connection = null;
					this.CloseConnection(sqlConnection);
					if (sqlDataAdapter != null)
					{
						sqlDataAdapter.Dispose();
					}
				}
			}
			return num;
		}

		// Token: 0x06004EF7 RID: 20215 RVA: 0x002638F8 File Offset: 0x00261AF8
		public void Fill(DataSet dataset, string[] tables, SqlCommand command, CommandBehavior behavior, bool retryForDeadlock = false)
		{
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			this.OnExecuteReader(ref behavior);
			this.ProcessRetryableSqlCommand(command, retryForDeadlock, delegate(SqlCommand cmd)
			{
				using (SqlDataReader sqlDataReader = cmd.ExecuteReader(behavior))
				{
					using (SPSqlDataReader spsqlDataReader = new SPSqlDataReader(sqlDataReader))
					{
						IEnumerable<string> enumerable = SqlSession.TableNameEnumerator(tables);
						foreach (string text in enumerable)
						{
							DataTable dataTable;
							if (dataset.Tables.Contains(text))
							{
								dataTable = dataset.Tables[text];
							}
							else
							{
								dataTable = new DataTable();
								dataTable.Locale = dataset.Locale;
								dataTable.TableName = text;
								dataset.Tables.Add(dataTable);
							}
							dataTable.Load(spsqlDataReader);
							if (spsqlDataReader.IsClosed)
							{
								break;
							}
						}
					}
				}
			});
		}

		// Token: 0x06004EF8 RID: 20216 RVA: 0x00263B68 File Offset: 0x00261D68
		private static IEnumerable<string> TableNameEnumerator(string[] tables)
		{
			foreach (string tableName in tables)
			{
				yield return tableName;
			}
			for (int tableIndex = tables.Length; tableIndex < 2000; tableIndex++)
			{
				yield return string.Format(CultureInfo.InvariantCulture, "Table{0}", new object[] { tableIndex });
			}
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "DataSets with more that {0} tables are not supported.", new object[] { 2000 }));
			yield break;
		}

		// Token: 0x06004EF9 RID: 20217 RVA: 0x00263B88 File Offset: 0x00261D88
		private void ProcessRetryableSqlCommand(SqlCommand command, bool retryForDeadlock, Action<SqlCommand> commandAction)
		{
			int num = 0;
			bool flag = false;
			SqlConnection sqlConnection = null;
			if (this.IsSqlAzure)
			{
				this.StripSqlAzureNonCompliantTextFromCommand(command);
			}
			if (!this.BindRequestGuid || command.CommandType != CommandType.StoredProcedure)
			{
				goto IL_002E;
			}
			this.BindRequestGuidParameter(ref command);
			try
			{
				do
				{
					IL_002E:
					SqlQueryData sqlQueryData = new SqlQueryData();
					bool flag2 = false;
					try
					{
						SqlQueryData.SaveToThreadContext(sqlQueryData);
						sqlQueryData.Retries = num;
						SPExecutionTimeCounter spexecutionTimeCounter = new SPExecutionTimeCounter();
						try
						{
							sqlConnection = this.OpenConnection();
							flag2 = true;
						}
						finally
						{
							if (spexecutionTimeCounter != null)
							{
								sqlQueryData.ConnectionDuration = Convert.ToDouble(spexecutionTimeCounter.Value, CultureInfo.InvariantCulture);
								spexecutionTimeCounter.Dispose();
							}
						}
						command.Connection = sqlConnection;
						this.OnPreExecuteCommandInternal(command);
						using (this.GetDatabaseConcurrencyMonitorScope())
						{
							commandAction(command);
						}
						flag = false;
						SPSqlExceptionsMonitor.ReportSuccess(sqlConnection.DataSource, sqlConnection.Database);
					}
					catch (SqlException ex)
					{
						if (!this.ShouldRetryForException(ex, retryForDeadlock) || num++ >= this.MaximumRetryCount)
						{
							if (!flag2 || SqlSession.IsConnectionException(ex))
							{
								sqlQueryData.ConnectionExceptions++;
							}
							else
							{
								sqlQueryData.QueryExceptions++;
							}
							sqlQueryData.ExceptionNumber = ex.Number;
							throw;
						}
						this.LogException(ex, command, true);
						this.CloseConnection(sqlConnection);
						flag = true;
					}
					finally
					{
						this.OnPostExecuteCommand(command, sqlQueryData);
						sqlQueryData.Dispose();
					}
				}
				while (flag);
			}
			catch (Exception ex2)
			{
				this.LogException(ex2, command);
				throw;
			}
			finally
			{
				command.Connection = null;
				this.CloseConnection(sqlConnection);
			}
		}

		// Token: 0x06004EFA RID: 20218 RVA: 0x00263D88 File Offset: 0x00261F88
		[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
		public object ExecuteScalar(SqlCommand command)
		{
			object obj = null;
			SqlConnection sqlConnection = null;
			int num = 0;
			bool flag = false;
			this.ThrowForWrongAuthMode();
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			if (!this.BindRequestGuid || command.CommandType != CommandType.StoredProcedure)
			{
				goto IL_0035;
			}
			this.BindRequestGuidParameter(ref command);
			try
			{
				do
				{
					IL_0035:
					SqlQueryData sqlQueryData = new SqlQueryData();
					bool flag2 = false;
					try
					{
						SqlQueryData.SaveToThreadContext(sqlQueryData);
						sqlQueryData.Retries = num;
						SPExecutionTimeCounter spexecutionTimeCounter = new SPExecutionTimeCounter();
						try
						{
							sqlConnection = this.OpenConnection();
							flag2 = true;
						}
						finally
						{
							if (spexecutionTimeCounter != null)
							{
								sqlQueryData.ConnectionDuration = Convert.ToDouble(spexecutionTimeCounter.Value, CultureInfo.InvariantCulture);
								spexecutionTimeCounter.Dispose();
							}
						}
						command.Connection = sqlConnection;
						this.OnPreExecuteCommandInternal(command);
						using (this.GetDatabaseConcurrencyMonitorScope())
						{
							obj = command.ExecuteScalar();
						}
						flag = false;
						SPSqlExceptionsMonitor.ReportSuccess(sqlConnection.DataSource, sqlConnection.Database);
					}
					catch (SqlException ex)
					{
						if (!this.ShouldRetryForException(ex) || num++ >= this.MaximumRetryCount)
						{
							if (!flag2 || SqlSession.IsConnectionException(ex))
							{
								sqlQueryData.ConnectionExceptions++;
							}
							else
							{
								sqlQueryData.QueryExceptions++;
							}
							sqlQueryData.ExceptionNumber = ex.Number;
							throw;
						}
						this.LogException(ex, command, true);
						this.CloseConnection(sqlConnection);
						flag = true;
					}
					finally
					{
						this.OnPostExecuteCommand(command, sqlQueryData);
						sqlQueryData.Dispose();
					}
				}
				while (flag);
			}
			catch (Exception ex2)
			{
				this.LogException(ex2, command);
				throw;
			}
			finally
			{
				command.Connection = null;
				this.CloseConnection(sqlConnection);
			}
			return obj;
		}

		// Token: 0x06004EFB RID: 20219 RVA: 0x00263F98 File Offset: 0x00262198
		public void TestConnection()
		{
			SqlConnection sqlConnection = this.OpenNonpooledConnection();
			sqlConnection.Close();
		}

		// Token: 0x06004EFC RID: 20220 RVA: 0x00263FB2 File Offset: 0x002621B2
		internal static string QuoteIdentifier(string identifier)
		{
			if (identifier == null)
			{
				return null;
			}
			return "[" + identifier.Replace("]", "]]") + "]";
		}

		// Token: 0x06004EFD RID: 20221 RVA: 0x00263FD8 File Offset: 0x002621D8
		internal static string QuoteString(string str)
		{
			return str.Replace("'", "''");
		}

		// Token: 0x1700159B RID: 5531
		// (get) Token: 0x06004EFE RID: 20222 RVA: 0x00263FEA File Offset: 0x002621EA
		public Guid Id
		{
			get
			{
				return this.m_id;
			}
		}

		// Token: 0x06004EFF RID: 20223 RVA: 0x00263FF2 File Offset: 0x002621F2
		private string EffectiveConnectionString()
		{
			if (this.m_EffectiveConnectionString == null)
			{
				this.m_EffectiveConnectionString = this.m_ConnectionStringBuilder.ToString();
			}
			return this.m_EffectiveConnectionString;
		}

		// Token: 0x06004F00 RID: 20224 RVA: 0x00264014 File Offset: 0x00262214
		private void ThrowForWrongAuthMode()
		{
			bool flag = (this.m_IsSqlAzure != null && this.m_IsSqlAzure.Value) || SqlSession.DataSourceLooksLikeAzure(this.m_ConnectionStringBuilder.DataSource);
			if (flag && (this.m_ConnectionStringBuilder.IntegratedSecurity || string.IsNullOrEmpty(this.m_ConnectionStringBuilder.UserID) || string.IsNullOrEmpty(this.m_ConnectionStringBuilder.Password)))
			{
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "SQL Azure SQL does not support intergrated authentication", new object[0]));
			}
		}

		// Token: 0x06004F01 RID: 20225 RVA: 0x002640B8 File Offset: 0x002622B8
		[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
		[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
		protected virtual SqlConnection OpenConnection()
		{
			string text = this.EffectiveConnectionString();
			SqlConnection sqlConnection = new SqlConnection(text);
			try
			{
				SqlSession.LogConnection(sqlConnection, true, this.m_partitionKey);
				SecurityContext securityContext = null;
				try
				{
					this.ThrowForWrongAuthMode();
					if (this.m_Identity == SqlSessionIdentity.Process)
					{
						ULS.SendTraceTag(945906530U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx, "Reverting to process identity");
						securityContext = SecurityContext.RevertToSelf();
					}
					ULS.SendTraceTag(945906531U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx, "Current user before SqlConnection.Open: {0}", new object[] { ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx) ? SqlSession.GetCurrentUserForLogging() : null });
					if (DeveloperDashboard.IsEnabled)
					{
						SqlSession.RewriteConnectionString(sqlConnection);
					}
					string dataSource = sqlConnection.DataSource;
					SPExecutionTimeCounter spexecutionTimeCounter = new SPExecutionTimeCounter(100U);
					try
					{
						sqlConnection.Open();
					}
					finally
					{
						if (spexecutionTimeCounter != null)
						{
							if (spexecutionTimeCounter.ValueIsExcessive)
							{
								ULS.SendTraceTag(1671768U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SQL connection time: {0} for {1} ConnectionId: {2}", new object[]
								{
									spexecutionTimeCounter.Value,
									SqlSession.GetConnectionStringForLogging(text),
									sqlConnection.ClientConnectionId
								}));
							}
							else
							{
								ULS.SendTraceTag(1872911U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SQL connection time: {0} for {1} ConnectionId: {2}", new object[]
								{
									spexecutionTimeCounter.Value,
									SqlSession.GetConnectionStringForLogging(text),
									sqlConnection.ClientConnectionId
								}));
							}
							spexecutionTimeCounter.Dispose();
						}
					}
					try
					{
						string text2 = dataSource + "." + sqlConnection.DataSource;
						SqlSession.SqlSessionFailoverData sqlSessionFailoverData;
						if (!string.Equals(dataSource, sqlConnection.DataSource, StringComparison.OrdinalIgnoreCase))
						{
							SqlSession.SqlSessionFailoverData orAdd = SqlSession.s_FailoverData.GetOrAdd(text2, (string s) => new SqlSession.SqlSessionFailoverData(false));
							if (!orAdd.HasFailedOver && DateTime.UtcNow.Subtract(orAdd.FirstFailoverTime).Seconds > 30)
							{
								ULSEvent.eventWSSSqlServerFailoverDetected.Send(dataSource, sqlConnection.DataSource);
								SqlSession.s_FailoverData.AddOrUpdate(text2, (string key) => new SqlSession.SqlSessionFailoverData(true), delegate(string key, SqlSession.SqlSessionFailoverData oldValue)
								{
									oldValue.HasFailedOver = true;
									return oldValue;
								});
							}
						}
						else if (SqlSession.s_FailoverData.TryGetValue(text2, out sqlSessionFailoverData))
						{
							ULSEvent.eventWSSSqlServerFailbackDetected.Send(dataSource, sqlConnection.DataSource);
							SqlSession.s_FailoverData.TryRemove(text2, out sqlSessionFailoverData);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(2148450U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Exception thrown while detecting failover in SqlSession.OpenConnection: {0)}", new object[] { ex.ToString() });
					}
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx))
					{
						ULS.SendTraceTag(945906534U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx, "Current user after SqlConnection.Open: {0}", new object[] { SqlSession.GetCurrentUserForLogging() });
					}
					bool flag = false;
					if (SPThreadContext.Get("OnOpenConnection") == null)
					{
						SPThreadContext.Set("OnOpenConnection", true);
						flag = SPSqlIoMonitor.Enabled || (this.m_LogIOStatistics && ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx)) || DeveloperDashboard.IsEnabled;
						SPThreadContext.Set("OnOpenConnection", null);
					}
					if (flag)
					{
						try
						{
							sqlConnection.InfoMessage += this.HandleInfoMessage;
							using (SqlCommand sqlCommand = new SqlCommand("SET STATISTICS IO ON"))
							{
								sqlCommand.Connection = sqlConnection;
								using (this.GetDatabaseConcurrencyMonitorScope())
								{
									sqlCommand.ExecuteNonQuery();
								}
							}
						}
						catch
						{
						}
					}
					if (this.RoutingDestination == null && this.IsSqlAzure)
					{
						try
						{
							object value = sqlConnection.GetType().GetProperty("InnerConnection", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(sqlConnection);
							string text3 = (string)value.GetType().GetProperty("RoutingDestination", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(value);
							if (text3 == null)
							{
								ULS.SendTraceTag(20979846U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Redirection is not enabled on {0}", new object[] { SqlSession.GetConnectionStringForLogging(text) });
								this.RoutingDestination = string.Empty;
							}
							else
							{
								this.RoutingDestination = text3;
							}
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(20979847U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "We failed to get the routing destination from sql connection object {0}", new object[] { ex2 });
							this.RoutingDestination = string.Empty;
						}
					}
				}
				finally
				{
					if (securityContext != null)
					{
						securityContext.Dispose();
					}
				}
			}
			catch (Exception ex3)
			{
				try
				{
					this.LogException(ex3, sqlConnection);
				}
				finally
				{
					if (sqlConnection.State != ConnectionState.Closed)
					{
						sqlConnection.Close();
					}
				}
				throw;
			}
			return sqlConnection;
		}

		// Token: 0x06004F02 RID: 20226 RVA: 0x0026462C File Offset: 0x0026282C
		private void HandleInfoMessage(object sender, SqlInfoMessageEventArgs ea)
		{
			try
			{
				if (SqlQueryData.GetThreadLock("InHandleMessage"))
				{
					SqlQueryData fromThreadContext = SqlQueryData.GetFromThreadContext();
					foreach (object obj in ea.Errors)
					{
						SqlError sqlError = (SqlError)obj;
						int num = 0;
						int num2 = 0;
						int num3 = 0;
						int num4 = 0;
						bool flag = false;
						if (sqlError.Number == 3615)
						{
							ULS.SendTraceTag(1717860914U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx, "SQL IO Statistics: Procedure {0}, {1}", new object[] { sqlError.Procedure, sqlError.Message });
							MatchCollection matchCollection = SqlSession.s_StatsRegex.Matches(sqlError.Message);
							if (matchCollection.Count == 1 && matchCollection[0].Groups.Count == 9 && int.TryParse(matchCollection[0].Groups[3].Value, out num) && int.TryParse(matchCollection[0].Groups[4].Value, out num3) && int.TryParse(matchCollection[0].Groups[6].Value, out num2) && int.TryParse(matchCollection[0].Groups[7].Value, out num4))
							{
								flag = true;
								string value = matchCollection[0].Groups[1].Value;
								string initialCatalog = this.m_ConnectionStringBuilder.InitialCatalog;
								SPSqlIoMonitor.IncrementCounter(initialCatalog, value, this.m_Caller, (long)num, (long)num3, (long)num2, (long)num4);
							}
						}
						else if (sqlError.Number == 50000 && sqlError.Message.StartsWith("SP_SQL_ERROR:"))
						{
							this.LogException(new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "SQL Error: Procedure {0}, {1}", new object[] { sqlError.Procedure, sqlError.Message })), false);
						}
						if (fromThreadContext != null)
						{
							if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx) || DeveloperDashboard.IsEnabled)
							{
								fromThreadContext.IOStatistics.Add(sqlError.Procedure + ":" + sqlError.Message);
							}
							if (flag)
							{
								int num5 = num + num2;
								fromThreadContext.NumLogicalReads += num5;
								fromThreadContext.NumSqlPageReads += (long)num5 + (long)num3 + (long)num2 + (long)num4;
								SPAggregateResourceTally.ChargeCurrent(SPResourceKind.SqlReads, num5);
							}
						}
					}
				}
			}
			catch
			{
			}
			finally
			{
				SqlQueryData.ReleaseThreadLock("InHandleMessage");
			}
		}

		// Token: 0x06004F03 RID: 20227 RVA: 0x00264924 File Offset: 0x00262B24
		private SqlConnection OpenNonpooledConnection()
		{
			SqlConnection sqlConnection = new SqlConnection(new SqlConnectionStringBuilder(this.EffectiveConnectionString())
			{
				Pooling = false
			}.ToString());
			try
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(943206498U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "{0}", new object[] { "Opening non-pooled SQL connection." });
					SqlSession.LogConnection(sqlConnection, true, this.m_partitionKey);
				}
				SecurityContext securityContext = null;
				try
				{
					if (this.m_Identity == SqlSessionIdentity.Process)
					{
						securityContext = SecurityContext.RevertToSelf();
					}
					if (DeveloperDashboard.IsEnabled)
					{
						SqlSession.RewriteConnectionString(sqlConnection);
					}
					string dataSource = sqlConnection.DataSource;
					sqlConnection.Open();
					if (!string.Equals(dataSource, sqlConnection.DataSource, StringComparison.InvariantCultureIgnoreCase))
					{
						ULS.SendTraceTag(1954179956U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SQL Server failover connection detected. SQL Server {0} failing over to SQL server {1}.", new object[] { dataSource, sqlConnection.DataSource }));
					}
				}
				finally
				{
					if (securityContext != null)
					{
						securityContext.Dispose();
					}
				}
			}
			catch (Exception ex)
			{
				try
				{
					this.LogException(ex, sqlConnection);
				}
				finally
				{
					if (sqlConnection.State != ConnectionState.Closed)
					{
						sqlConnection.Close();
					}
				}
				throw;
			}
			return sqlConnection;
		}

		// Token: 0x06004F04 RID: 20228 RVA: 0x00264A5C File Offset: 0x00262C5C
		protected virtual void CloseConnection(SqlConnection sqlConnection)
		{
			if (sqlConnection != null)
			{
				sqlConnection.Close();
			}
		}

		// Token: 0x06004F05 RID: 20229 RVA: 0x00264A67 File Offset: 0x00262C67
		protected virtual void OnExecuteReader(ref CommandBehavior behavior)
		{
			behavior |= CommandBehavior.CloseConnection;
		}

		// Token: 0x06004F06 RID: 20230 RVA: 0x00264A70 File Offset: 0x00262C70
		private void OnPreExecuteCommandInternal(SqlCommand command)
		{
			if (this.OnExecuteCommandEvent != null)
			{
				this.OnExecuteCommandEvent(this, command);
			}
			this.OnPreExecuteCommand(command);
		}

		// Token: 0x06004F07 RID: 20231 RVA: 0x00264A90 File Offset: 0x00262C90
		protected virtual void OnPreExecuteCommand(SqlCommand command)
		{
			if (command.CommandTimeout != 0 && (this.m_MinimumCommandTimeout == 0 || command.CommandTimeout < this.m_MinimumCommandTimeout))
			{
				command.CommandTimeout = this.m_MinimumCommandTimeout;
			}
			bool flag = false;
			if (command.CommandType == CommandType.StoredProcedure)
			{
				this.m_Caller = command.CommandText;
			}
			else
			{
				int num = command.CommandText.IndexOf("/*<spsqlio caller=\"");
				if (num >= 0)
				{
					int num2 = command.CommandText.IndexOf("\" dbname=\"dbnameplaceholder\">*/", num);
					if (num2 >= 0)
					{
						if (flag)
						{
							string text = command.CommandText.Substring(num + "/*<spsqlio caller=\"".Length, num2 - num - "/*<spsqlio caller=\"".Length);
							this.m_Caller = text;
						}
						else
						{
							this.m_Caller = command.CommandText.Substring(num + "/*<spsqlio caller=\"".Length, num2 - num - "/*<spsqlio caller=\"".Length);
						}
						command.CommandText = command.CommandText.Remove(num, num2 - num + "\" dbname=\"dbnameplaceholder\">*/".Length);
					}
				}
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx))
			{
				SqlSession.LogCommand(command, true, this.m_partitionKey, this.m_SecurityOnOperationCheck, this.MaxRecommendedCommandTextLength);
				ULS.SendTraceTag(1954179947U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx, "SqlCommand StackTrace-Managed: {0}", new object[]
				{
					new StackTrace()
				});
			}
			SPSqlLatencyMonitor.RegisterSqlServer(this.ConnectionString);
			SPAggregateResourceTally.CheckCurrent(SPResourceKind.SqlReads, 0);
			SPAggregateResourceTally.CheckCurrent(SPResourceKind.SqlDuration, 0);
		}

		// Token: 0x06004F08 RID: 20232 RVA: 0x00264C00 File Offset: 0x00262E00
		protected virtual void OnPostExecuteCommand(SqlCommand command, SqlQueryData monitoringData)
		{
			int num = 250;
			if (monitoringData != null)
			{
				if (command.CommandType == CommandType.StoredProcedure)
				{
					monitoringData.Procedure = SqlSession.RemoveSchemaForDBObject(command.CommandText);
				}
				else
				{
					monitoringData.Procedure = "RAW_SQL_QUERY";
					monitoringData.Text = ((command.CommandText.Length > num) ? command.CommandText.Substring(0, num) : command.CommandText);
				}
				bool flag = ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx) || DeveloperDashboard.IsEnabled;
				bool flag2 = monitoringData.Duration > SqlQueryData.MonitorableDuration;
				if (command.CommandType == CommandType.Text && command.CommandText.Length > this.MaxRecommendedCommandTextLength)
				{
					flag2 = true;
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable))
					{
						ULS.SendTraceTag(1717646386U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "A large block of literal text was sent to sql (length {0}).  This can result in blocking in sql and excessive memory use on the front end.  Verify that no binary parameters are being passed as literals, and consider breaking up batches into smaller components.  If this request is for a SharePoint list or list item, you may be able to resolve this by reducing the number of fields. Call stack: {1}", new object[]
						{
							command.CommandText.Length,
							new StackTrace()
						});
					}
				}
				string text;
				string text2;
				if (command.Connection != null)
				{
					text = command.Connection.Database;
					text2 = command.Connection.DataSource;
				}
				else if (this.m_ConnectionStringBuilder != null)
				{
					text = this.m_ConnectionStringBuilder.InitialCatalog;
					text2 = this.m_ConnectionStringBuilder.DataSource + ";" + this.m_ConnectionStringBuilder.FailoverPartner;
				}
				else
				{
					text = "unknown";
					text2 = "unknown";
				}
				monitoringData.Database = text;
				monitoringData.Server = text2;
				if (this.LogQueries)
				{
					ULS.SendTraceTag(7639496U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Query {0}, connection {1} for procedure {2} in database {3} on server {4}", new object[]
					{
						monitoringData.Duration - monitoringData.ConnectionDuration,
						monitoringData.ConnectionDuration,
						monitoringData.Procedure,
						text,
						text2
					});
				}
				bool flag3 = false;
				if (flag2 || flag || flag3)
				{
					if (flag2)
					{
						ULS.SendTraceTag(1717646387U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Slow Query Duration: query {0}, connection {1} for procedure {2} in database {3} on server {4}", new object[]
						{
							monitoringData.Duration - monitoringData.ConnectionDuration,
							monitoringData.ConnectionDuration,
							monitoringData.Procedure,
							text,
							text2
						});
					}
					string text3 = new StackTrace().ToString();
					if (!flag)
					{
						ULS.SendTraceTag(1717646388U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Slow Query StackTrace-Managed: {0}", new object[] { text3 });
					}
					if (!flag)
					{
						SqlSession.LogCommand(command, false, this.m_partitionKey, this.m_SecurityOnOperationCheck, this.MaxRecommendedCommandTextLength);
					}
					else
					{
						string text4 = SqlSession.BuildCommandTextForLogging(command, flag, this.MaxRecommendedCommandTextLength).ToString();
						monitoringData.Text = text4;
						monitoringData.CallStack = text3;
					}
				}
				else
				{
					ULS.SendTraceTag(4801747U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Query Duration: query {0}, connection {1} for procedure {2} in database {3} on server {4}", new object[]
					{
						monitoringData.Duration - monitoringData.ConnectionDuration,
						monitoringData.ConnectionDuration,
						monitoringData.Procedure,
						text,
						text2
					});
				}
				SPAggregateResourceTally.ChargeCurrent(SPResourceKind.SqlDuration, (int)monitoringData.Duration);
				return;
			}
			ULS.SendTraceTag(4801748U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Query executed with no monitoring data");
		}

		// Token: 0x06004F09 RID: 20233 RVA: 0x00264F3C File Offset: 0x0026313C
		[SqlClientPermission(SecurityAction.Assert, Unrestricted = true)]
		public void ClearPool()
		{
			SqlConnection sqlConnection = new SqlConnection(this.EffectiveConnectionString());
			try
			{
				ULS.SendTraceTag(947204452U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Flushing connection pool '{0}'", new object[] { SqlSession.GetConnectionStringForLogging(this.EffectiveConnectionString()) });
				SqlConnection.ClearPool(sqlConnection);
			}
			catch (Exception ex)
			{
				this.LogException(ex, sqlConnection);
				throw;
			}
			finally
			{
				sqlConnection.Dispose();
			}
		}

		// Token: 0x06004F0A RID: 20234 RVA: 0x00264FBC File Offset: 0x002631BC
		protected virtual void LogException(Exception exception, SqlConnection sqlConnection)
		{
			this.LogException(exception, false);
			SqlSession.LogConnection(sqlConnection, false, this.m_partitionKey);
		}

		// Token: 0x06004F0B RID: 20235 RVA: 0x00264FD3 File Offset: 0x002631D3
		private void LogException(Exception exception, SqlCommand sqlCommand, bool bWillRetry)
		{
			this.LogException(exception, bWillRetry);
			SqlSession.LogCommand(sqlCommand, false, this.m_partitionKey, this.m_SecurityOnOperationCheck, this.MaxRecommendedCommandTextLength);
		}

		// Token: 0x06004F0C RID: 20236 RVA: 0x00264FF6 File Offset: 0x002631F6
		protected virtual void LogException(Exception exception, SqlCommand sqlCommand)
		{
			this.LogException(exception, sqlCommand, false);
		}

		// Token: 0x06004F0D RID: 20237 RVA: 0x00265004 File Offset: 0x00263204
		private static bool IsConnectionException(SqlException se)
		{
			if (se == null)
			{
				return false;
			}
			SqlExceptionNumber number = (SqlExceptionNumber)se.Number;
			if (number <= SqlExceptionNumber.CouldNotOpenConnection3)
			{
				if (number <= SqlExceptionNumber.CouldNotOpenConnection)
				{
					if (number <= SqlExceptionNumber.NetworkProtocolFailure)
					{
						if (number != SqlExceptionNumber.ServerNotFound && number != SqlExceptionNumber.NetworkProtocolFailure)
						{
							return false;
						}
					}
					else if (number != SqlExceptionNumber.ServerNotFound2)
					{
						switch (number)
						{
						case SqlExceptionNumber.ServerOrInstanceNotReachable:
						case SqlExceptionNumber.CouldNotOpenConnection:
							break;
						default:
							return false;
						}
					}
				}
				else if (number <= SqlExceptionNumber.NotEnoughPermissions)
				{
					if (number != SqlExceptionNumber.NetworkNameNotAvailable && number != SqlExceptionNumber.NotEnoughPermissions)
					{
						return false;
					}
				}
				else if (number != SqlExceptionNumber.TransportErrorNoProcessForPipe && number != SqlExceptionNumber.LoginTimeout && number != SqlExceptionNumber.CouldNotOpenConnection3)
				{
					return false;
				}
			}
			else if (number <= SqlExceptionNumber.CouldNotOpenConnection2)
			{
				if (number <= SqlExceptionNumber.ServerNotConfigured)
				{
					if (number != SqlExceptionNumber.DatabaseNotFound && number != SqlExceptionNumber.ServerNotConfigured)
					{
						return false;
					}
				}
				else
				{
					switch (number)
					{
					case SqlExceptionNumber.ConnectionResetByPeer2:
					case SqlExceptionNumber.ConnectionResetByPeer:
						break;
					default:
						if (number != SqlExceptionNumber.CouldNotOpenConnection2)
						{
							return false;
						}
						break;
					}
				}
			}
			else if (number <= SqlExceptionNumber.LoginAlreadyHasUserOnDatabase)
			{
				if (number != SqlExceptionNumber.LoginAlreadyExists && number != SqlExceptionNumber.LoginAlreadyHasUserOnDatabase)
				{
					return false;
				}
			}
			else if (number != SqlExceptionNumber.LoginDoesNotExist && number != SqlExceptionNumber.ServerAccessDenied && number != SqlExceptionNumber.LoginFailed)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06004F0E RID: 20238 RVA: 0x00265114 File Offset: 0x00263314
		internal static string GetConnectionStringForLogging(string connectionString)
		{
			if (connectionString == null || connectionString.Length == 0)
			{
				return connectionString;
			}
			if (-1 == CultureInfo.InvariantCulture.CompareInfo.IndexOf(connectionString, "password", CompareOptions.OrdinalIgnoreCase) && -1 == CultureInfo.InvariantCulture.CompareInfo.IndexOf(connectionString, "pwd", CompareOptions.OrdinalIgnoreCase))
			{
				return connectionString;
			}
			return new SqlConnectionStringBuilder(connectionString)
			{
				Password = "***"
			}.ToString();
		}

		// Token: 0x06004F0F RID: 20239 RVA: 0x00265184 File Offset: 0x00263384
		private void LogException(Exception exception, bool bWillRetry)
		{
			try
			{
				SqlException ex = exception as SqlException;
				if (ex != null)
				{
					SPSqlExceptionsMonitor.ReportException(this.EffectiveConnectionString(), (ex.Number == 0) ? int.MaxValue : ex.Number, bWillRetry);
				}
				ULSTraceLevel ulstraceLevel = ULSTraceLevel.High;
				if (bWillRetry)
				{
					ulstraceLevel = ULSTraceLevel.Medium;
				}
				SqlException ex2 = exception as SqlException;
				if (ex2 == null)
				{
					ULS.SendTraceTag(1717646389U, ULSCat.msoulscat_WSS_Database, ulstraceLevel, "{0}", new object[] { exception });
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ulstraceLevel))
					{
						ULS.SendTraceTag(1717646390U, ULSCat.msoulscat_WSS_Database, ulstraceLevel, "{0}", new object[] { new StackTrace(3, true).ToString() });
					}
				}
				else
				{
					SqlExceptionNumber number = (SqlExceptionNumber)ex2.Number;
					if (number <= SqlExceptionNumber.ServerNotFound2)
					{
						if (number != SqlExceptionNumber.ServerNotFound && number != SqlExceptionNumber.ServerNotFound2)
						{
							goto IL_011E;
						}
					}
					else if (number != SqlExceptionNumber.DatabaseNotFound && number != SqlExceptionNumber.LoginFailed)
					{
						goto IL_011E;
					}
					if (SqlSession.s_LastFatalSqlException == (SqlExceptionNumber)ex2.Number && (DateTime.Now - SqlSession.s_LastFatalSqlExceptionTime).TotalMinutes < 1.0)
					{
						return;
					}
					SqlSession.s_LastFatalSqlException = (SqlExceptionNumber)ex2.Number;
					SqlSession.s_LastFatalSqlExceptionTime = DateTime.Now;
					IL_011E:
					ULS.SendTraceTag(943206505U, ULSCat.msoulscat_WSS_Database, ulstraceLevel, "{0}", new object[] { ex2 });
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ulstraceLevel))
					{
						ULS.SendTraceTag(943206507U, ULSCat.msoulscat_WSS_Database, ulstraceLevel, "{0}", new object[] { new StackTrace(3, true).ToString() });
					}
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ulstraceLevel))
					{
						foreach (object obj in ex2.Errors)
						{
							SqlError sqlError = (SqlError)obj;
							ULS.SendTraceTag(943206506U, ULSCat.msoulscat_WSS_Database, ulstraceLevel, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "SqlError: '{0}'\r\n  Source: '{1}' Number: {2} State: {3} Class: {4} Procedure: '{5}' LineNumber: {6} Server: '{7}'", new object[] { sqlError.Message, sqlError.Source, sqlError.Number, sqlError.State, sqlError.Class, sqlError.Procedure, sqlError.LineNumber, sqlError.Server }) });
						}
					}
					SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(SqlSession.GetConnectionStringForLogging(this.EffectiveConnectionString()));
					SqlExceptionNumber number2 = (SqlExceptionNumber)ex2.Number;
					if (number2 <= SqlExceptionNumber.LoginFailedOnDatabase)
					{
						if (number2 <= SqlExceptionNumber.ServerNotFound2)
						{
							if (number2 != SqlExceptionNumber.ServerNotFound)
							{
								if (number2 == SqlExceptionNumber.NetworkProtocolFailure)
								{
									ULSEvent.eventWSSNetworkProtocolFailure.Send(ex2.Message);
									goto IL_059D;
								}
								if (number2 != SqlExceptionNumber.ServerNotFound2)
								{
									goto IL_0587;
								}
							}
							ULSEvent.eventWSSServerNotFound.Send((sqlConnectionStringBuilder.DataSource == null) ? "" : sqlConnectionStringBuilder.DataSource, ex2.Message);
							goto IL_059D;
						}
						if (number2 == SqlExceptionNumber.NotEnoughPermissions)
						{
							ULSEvent.eventWSSNotEnoughPermission.Send(string.IsNullOrEmpty(sqlConnectionStringBuilder.UserID) ? SqlSession.GetCurrentUserForLogging() : sqlConnectionStringBuilder.UserID, sqlConnectionStringBuilder.InitialCatalog, sqlConnectionStringBuilder.DataSource, ex2.Message);
							goto IL_059D;
						}
						if (number2 == SqlExceptionNumber.TransactionMisMatch)
						{
							goto IL_059D;
						}
						if (number2 != SqlExceptionNumber.LoginFailedOnDatabase)
						{
							goto IL_0587;
						}
					}
					else if (number2 <= SqlExceptionNumber.PrimaryKeyViolation)
					{
						if (number2 == SqlExceptionNumber.DatabaseFull)
						{
							ULSEvent.eventWSSDatabaseFull.Send(sqlConnectionStringBuilder.DataSource, sqlConnectionStringBuilder.InitialCatalog, ex2.Message);
							goto IL_059D;
						}
						if (number2 != SqlExceptionNumber.DuplicateUniqueIndex && number2 != SqlExceptionNumber.PrimaryKeyViolation)
						{
							goto IL_0587;
						}
						goto IL_059D;
					}
					else if (number2 <= SqlExceptionNumber.DatabaseNotFound)
					{
						if (number2 == SqlExceptionNumber.DatabaseReadOnly)
						{
							ULSEvent.eventWSSDatabaseReadOnly.Send(sqlConnectionStringBuilder.DataSource, ex2.Message);
							goto IL_059D;
						}
						if (number2 != SqlExceptionNumber.DatabaseNotFound)
						{
							goto IL_0587;
						}
						ULSEvent.eventWSSDatabaseNotFound.Send((sqlConnectionStringBuilder.InitialCatalog == null) ? "" : sqlConnectionStringBuilder.InitialCatalog, sqlConnectionStringBuilder.DataSource, ex2.Message);
						goto IL_059D;
					}
					else
					{
						if (number2 == SqlExceptionNumber.ServerAccessDenied)
						{
							ULSEvent.eventWSSUncleanDatabase.Send(sqlConnectionStringBuilder.InitialCatalog, sqlConnectionStringBuilder.DataSource);
							goto IL_059D;
						}
						if (number2 != SqlExceptionNumber.LoginFailed)
						{
							goto IL_0587;
						}
					}
					bool flag = (this.m_IsSqlAzure != null && this.m_IsSqlAzure.Value) || SqlSession.DataSourceLooksLikeAzure(sqlConnectionStringBuilder.DataSource);
					if (flag)
					{
						string text = "";
						if (!string.IsNullOrEmpty(sqlConnectionStringBuilder.Password))
						{
							byte[] bytes = new UTF8Encoding().GetBytes(sqlConnectionStringBuilder.Password);
							using (SHA256 sha = SHA256.Create())
							{
								byte[] array = sha.ComputeHash(bytes);
								text = Convert.ToBase64String(array);
								text = text.Substring(0, 10);
							}
						}
						ULSEvent.eventWSSAzureLoginFailed.Send((sqlConnectionStringBuilder.InitialCatalog == null) ? "" : sqlConnectionStringBuilder.InitialCatalog, sqlConnectionStringBuilder.DataSource, string.Concat(new string[] { ex2.Message, " UserName:", sqlConnectionStringBuilder.UserID, " Password SHA256 Hash: ", text }));
						goto IL_059D;
					}
					ULSEvent.eventWSSLoginFailed.Send((sqlConnectionStringBuilder.InitialCatalog == null) ? "" : sqlConnectionStringBuilder.InitialCatalog, sqlConnectionStringBuilder.DataSource, ex2.Message);
					goto IL_059D;
					IL_0587:
					ULSEvent.eventULS5586.Send(ex2.Number, ex2.Message);
				}
				IL_059D:;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(4248594U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "SqlSession.LogException threw an exception: {0}", new object[] { ex3.Message });
			}
		}

		// Token: 0x06004F10 RID: 20240 RVA: 0x002657AC File Offset: 0x002639AC
		private static void LogConnection(SqlConnection connection, bool verbose, SqlPartitionKey key)
		{
			if (connection != null)
			{
				try
				{
					ULSTraceLevel ulstraceLevel = (verbose ? ULSTraceLevel.Verbose : ULSTraceLevel.High);
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ulstraceLevel))
					{
						string text = ((key == null) ? "NULL" : key.ToString());
						ULS.SendTraceTag(1954179957U, ULSCat.msoulscat_WSS_Database, ulstraceLevel, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "ConnectionString: '{0}'\r\n  Partition: {3} ConnectionState: {1} ConnectionTimeout: {2} ConnectionClientId:{4}", new object[]
						{
							SqlSession.GetConnectionStringForLogging(connection.ConnectionString),
							connection.State,
							connection.ConnectionTimeout,
							text,
							connection.ClientConnectionId
						}) });
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06004F11 RID: 20241 RVA: 0x00265874 File Offset: 0x00263A74
		private static void LogCommand(SqlCommand sqlCommand, bool verbose, SqlPartitionKey partitionKey, bool securityOnOperationCheck, int maxRecommendedLength)
		{
			if (sqlCommand != null)
			{
				try
				{
					SqlSession.LogConnection(sqlCommand.Connection, verbose, partitionKey);
					ULSTraceLevel ulstraceLevel = (verbose ? ULSTraceLevel.Verbose : ULSTraceLevel.High);
					if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ulstraceLevel))
					{
						StringBuilder stringBuilder = SqlSession.BuildCommandTextForLogging(sqlCommand, verbose, maxRecommendedLength);
						ULS.SendTraceTag(1954179958U, ULSCat.msoulscat_WSS_Database, ulstraceLevel, "{0}", new object[] { stringBuilder.ToString() });
						ULS.SendTraceTag(1091802U, ULSCat.msoulscat_WSS_Database, ulstraceLevel, "SecurityOnOperationCheck = {0}", new object[] { securityOnOperationCheck.ToString() });
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x1700159C RID: 5532
		// (get) Token: 0x06004F12 RID: 20242 RVA: 0x00265918 File Offset: 0x00263B18
		// (set) Token: 0x06004F13 RID: 20243 RVA: 0x00265920 File Offset: 0x00263B20
		public int MaxRecommendedCommandTextLength { get; set; }

		// Token: 0x06004F14 RID: 20244 RVA: 0x0026592C File Offset: 0x00263B2C
		private static StringBuilder BuildCommandTextForLogging(SqlCommand sqlCommand, bool verbose, int maxRecommendedLength)
		{
			int num = (verbose ? int.MaxValue : maxRecommendedLength);
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				string text = SqlSession.SanitizeCommandText(sqlCommand.CommandText);
				stringBuilder.AppendFormat("SqlCommand: '{0}'\r\n   CommandType: {1} CommandTimeout: {2}", (text.Length > num) ? text.Substring(0, num) : text, sqlCommand.CommandType, sqlCommand.CommandTimeout);
				foreach (object obj in sqlCommand.Parameters)
				{
					SqlParameter sqlParameter = (SqlParameter)obj;
					string text2 = null;
					bool flag = true;
					if (!(sqlParameter.Value is DBNull))
					{
						switch (sqlParameter.SqlDbType)
						{
						case SqlDbType.BigInt:
						case SqlDbType.Bit:
						case SqlDbType.Char:
						case SqlDbType.Decimal:
						case SqlDbType.Float:
						case SqlDbType.Int:
						case SqlDbType.Money:
						case SqlDbType.NChar:
						case SqlDbType.NText:
						case SqlDbType.NVarChar:
						case SqlDbType.Real:
						case SqlDbType.UniqueIdentifier:
						case SqlDbType.SmallDateTime:
						case SqlDbType.SmallInt:
						case SqlDbType.SmallMoney:
						case SqlDbType.Timestamp:
						case SqlDbType.TinyInt:
						case SqlDbType.VarChar:
							if (sqlParameter.Value != null)
							{
								text2 = sqlParameter.Value.ToString();
								goto IL_0135;
							}
							goto IL_0135;
						case SqlDbType.DateTime:
							if (sqlParameter.Value != null)
							{
								text2 = ((DateTime)sqlParameter.Value).ToString(CultureInfo.InvariantCulture);
								goto IL_0135;
							}
							goto IL_0135;
						}
						flag = false;
					}
					IL_0135:
					if (flag)
					{
						if (text2 != null && text2 != null && 64 <= text2.Length)
						{
							text2 = text2.Substring(0, 64) + "...";
						}
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n   Parameter: '{0}' Type: {1} Size: {2} Direction: {3} Value: '{4}'", new object[] { sqlParameter.ParameterName, sqlParameter.SqlDbType, sqlParameter.Size, sqlParameter.Direction, text2 });
					}
					else
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n   Parameter: '{0}' Type: {1} Size: {2} Direction: {3}", new object[] { sqlParameter.ParameterName, sqlParameter.SqlDbType, sqlParameter.Size, sqlParameter.Direction });
					}
				}
			}
			catch
			{
			}
			return stringBuilder;
		}

		// Token: 0x06004F15 RID: 20245 RVA: 0x00265BA8 File Offset: 0x00263DA8
		internal static string SanitizeCommandText(string command)
		{
			Match match = SqlSession.s_RegexClause.Match(command);
			if (match == null || !match.Success)
			{
				return command;
			}
			Match match2 = SqlSession.s_RegexText.Match(match.Value);
			if (match2 == null || !match2.Success)
			{
				return command;
			}
			return command.Replace(match2.Value, "<credentials>");
		}

		// Token: 0x06004F16 RID: 20246 RVA: 0x00265BFD File Offset: 0x00263DFD
		internal static bool DataSourceLooksLikeAzure(string dataSource)
		{
			return !string.IsNullOrEmpty(dataSource) && SqlSession.s_RegexAzureServer.IsMatch(dataSource);
		}

		// Token: 0x06004F17 RID: 20247 RVA: 0x00265C14 File Offset: 0x00263E14
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlPrincipal)]
		private static string GetCurrentUserForLogging()
		{
			string text;
			using (WindowsIdentity current = WindowsIdentity.GetCurrent())
			{
				if (current == null)
				{
					text = "(null)";
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("Name: ");
					stringBuilder.Append(current.Name);
					stringBuilder.Append(" SID: ");
					if (null == current.User)
					{
						stringBuilder.Append("(null)");
					}
					else
					{
						stringBuilder.Append(current.User.ToString());
					}
					stringBuilder.Append(" ImpersonationLevel: ");
					stringBuilder.Append(current.ImpersonationLevel.ToString());
					text = stringBuilder.ToString();
				}
			}
			return text;
		}

		// Token: 0x1700159D RID: 5533
		// (get) Token: 0x06004F18 RID: 20248 RVA: 0x00265CD8 File Offset: 0x00263ED8
		// (set) Token: 0x06004F19 RID: 20249 RVA: 0x00265CE5 File Offset: 0x00263EE5
		protected bool AsynchronousProcessing
		{
			get
			{
				return this.m_ConnectionStringBuilder.AsynchronousProcessing;
			}
			set
			{
				if (this.m_ConnectionStringBuilder.AsynchronousProcessing != value)
				{
					this.m_ConnectionStringBuilder.AsynchronousProcessing = value;
					this.m_EffectiveConnectionString = null;
				}
			}
		}

		// Token: 0x06004F1A RID: 20250 RVA: 0x00265D08 File Offset: 0x00263F08
		protected virtual SqlBulkCopy CreateSqlBulkCopy(SqlConnection sqlConnection, SqlBulkCopyOptions bulkCopyOptions)
		{
			return new SqlBulkCopy(sqlConnection, bulkCopyOptions, null);
		}

		// Token: 0x06004F1B RID: 20251 RVA: 0x00265D14 File Offset: 0x00263F14
		private static void RewriteConnectionString(SqlConnection connection)
		{
			if (connection.State != ConnectionState.Closed)
			{
				return;
			}
			SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
			if (spmonitoredScope != null)
			{
				connection.ConnectionString = new SqlConnectionStringBuilder(connection.ConnectionString)
				{
					ApplicationName = string.Format(CultureInfo.InvariantCulture, "SharePoint Diagnostics:{0}#{1}", new object[]
					{
						ULS.CorrelationGetVisibleID(),
						spmonitoredScope.ScopeId
					}),
					Pooling = false
				}.ConnectionString;
			}
		}

		// Token: 0x06004F1C RID: 20252 RVA: 0x00265D8C File Offset: 0x00263F8C
		private static string RemoveSchemaForDBObject(string objectName)
		{
			if (string.IsNullOrEmpty(objectName))
			{
				return string.Empty;
			}
			int num = objectName.IndexOf('.');
			if (num < 0)
			{
				return objectName;
			}
			if (num == objectName.Length - 1)
			{
				return string.Empty;
			}
			return objectName.Substring(num + 1);
		}

		// Token: 0x06004F1D RID: 20253 RVA: 0x00265DD0 File Offset: 0x00263FD0
		private void CheckForPossibleUnsafeUpdates()
		{
			try
			{
				if (HttpContext.Current != null && HttpContext.Current.Request != null)
				{
					HttpRequest request = HttpContext.Current.Request;
					if (request.RequestType.Equals("GET", StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(1445958U, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "Possible unsafe update of Content DB: {0}", new object[]
						{
							new StackTrace()
						});
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06004F1E RID: 20254 RVA: 0x00265E4C File Offset: 0x0026404C
		private IDisposable GetDatabaseConcurrencyMonitorScope()
		{
			return new SqlSession.DummyDatabaseConcurrencyMonitor();
		}

		// Token: 0x04002FF6 RID: 12278
		protected const int DefaultScriptCommandTimeout = 0;

		// Token: 0x04002FF7 RID: 12279
		protected internal const int ConnectionStringMaxNameLength = 128;

		// Token: 0x04002FF8 RID: 12280
		private const int MaxTableNames = 2000;

		// Token: 0x04002FF9 RID: 12281
		private const int c_MaximumRetryCount = 2;

		// Token: 0x04002FFA RID: 12282
		private const int c_MaximumRetryCountForAzure = 5;

		// Token: 0x04002FFB RID: 12283
		private const SPFeatureId c_DefaultQosFeatureId = SPFeatureId.SPDatabase_SqlSessionUnknown;

		// Token: 0x04002FFC RID: 12284
		private const string s_DefaultCollation = "Latin1_General_CI_AS_KS_WS";

		// Token: 0x04002FFD RID: 12285
		private SafeSqlConnectionStringBuilder m_ConnectionStringBuilder;

		// Token: 0x04002FFE RID: 12286
		private string m_EffectiveConnectionString;

		// Token: 0x04002FFF RID: 12287
		private SqlSessionIdentity m_Identity;

		// Token: 0x04003000 RID: 12288
		private SPFeatureId m_QosFeatureId;

		// Token: 0x04003001 RID: 12289
		private static SqlExceptionNumber s_LastFatalSqlException = SqlExceptionNumber.None;

		// Token: 0x04003002 RID: 12290
		private static DateTime s_LastFatalSqlExceptionTime = new DateTime(1900, 1, 1);

		// Token: 0x04003003 RID: 12291
		private int m_MinimumCommandTimeout;

		// Token: 0x04003004 RID: 12292
		private Guid m_id;

		// Token: 0x04003005 RID: 12293
		private bool m_LogIOStatistics;

		// Token: 0x04003006 RID: 12294
		private bool m_BindRequestGuid;

		// Token: 0x04003007 RID: 12295
		private bool m_ReadOnlyIntent;

		// Token: 0x04003008 RID: 12296
		private bool m_SecurityOnOperationCheck;

		// Token: 0x04003009 RID: 12297
		private bool? m_IsSqlAzure;

		// Token: 0x0400300A RID: 12298
		private SqlPartitionKey m_partitionKey;

		// Token: 0x0400300B RID: 12299
		private static Regex s_StatsRegex = new Regex("Table \\'(?<table>.+)\\'\\. Scan count (?<scan>[0-9]+)\\, logical reads (?<log>[0-9]+)\\, physical reads (?<phys>[0-9]+)\\, read-ahead reads (?<ahead>[0-9]+)\\, lob logical reads (?<loblog>[0-9]+)\\, lob physical reads (?<lobphy>[0-9]+)\\, lob read-ahead reads (?<lobahead>[0-9]+)\\.", RegexOptions.Compiled);

		// Token: 0x0400300C RID: 12300
		private string m_Caller;

		// Token: 0x0400300D RID: 12301
		private string m_RoutingDestination;

		// Token: 0x0400300E RID: 12302
		private static ConcurrentDictionary<string, SqlSession.SqlSessionFailoverData> s_FailoverData = new ConcurrentDictionary<string, SqlSession.SqlSessionFailoverData>();

		// Token: 0x0400300F RID: 12303
		private static readonly ConcurrentDictionary<string, SqlSession.SPSqlServerEngineEdition> s_SqlEdition = new ConcurrentDictionary<string, SqlSession.SPSqlServerEngineEdition>();

		// Token: 0x04003011 RID: 12305
		private static string[] s_keywords = new string[0];

		// Token: 0x04003012 RID: 12306
		private static string[] s_sprocs = new string[0];

		// Token: 0x04003013 RID: 12307
		private bool m_InStripBlock;

		// Token: 0x04003014 RID: 12308
		private static int s_defaultMaxRecommendedCommandTextLength = 40000;

		// Token: 0x04003015 RID: 12309
		private static Regex s_RegexClause = new Regex("password\\s*=\\s*N*'.*'", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		// Token: 0x04003016 RID: 12310
		private static Regex s_RegexText = new Regex("N*'.*'", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		// Token: 0x04003017 RID: 12311
		private static Regex s_RegexAzureServer = new Regex("\\.database\\.(\\w)+\\.(\\w)+$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		// Token: 0x020007D3 RID: 2003
		private class SqlSessionFailoverData
		{
			// Token: 0x1700159E RID: 5534
			// (get) Token: 0x06004F23 RID: 20259 RVA: 0x00265EEF File Offset: 0x002640EF
			// (set) Token: 0x06004F24 RID: 20260 RVA: 0x00265EF7 File Offset: 0x002640F7
			internal bool HasFailedOver { get; set; }

			// Token: 0x1700159F RID: 5535
			// (get) Token: 0x06004F25 RID: 20261 RVA: 0x00265F00 File Offset: 0x00264100
			// (set) Token: 0x06004F26 RID: 20262 RVA: 0x00265F08 File Offset: 0x00264108
			internal DateTime FirstFailoverTime { get; set; }

			// Token: 0x06004F27 RID: 20263 RVA: 0x00265F11 File Offset: 0x00264111
			internal SqlSessionFailoverData(bool failedOver = false)
			{
				this.HasFailedOver = failedOver;
				this.FirstFailoverTime = DateTime.UtcNow;
			}
		}

		// Token: 0x020007D4 RID: 2004
		internal enum SPSqlServerEngineEdition
		{
			// Token: 0x04003020 RID: 12320
			Unknown = -1,
			// Token: 0x04003021 RID: 12321
			Personal = 1,
			// Token: 0x04003022 RID: 12322
			Standard,
			// Token: 0x04003023 RID: 12323
			Enterprise,
			// Token: 0x04003024 RID: 12324
			Express,
			// Token: 0x04003025 RID: 12325
			SqlAzure,
			// Token: 0x04003026 RID: 12326
			SqlAzureMI = 8
		}

		// Token: 0x020007D5 RID: 2005
		private class DummyDatabaseConcurrencyMonitor : IDisposable
		{
			// Token: 0x06004F28 RID: 20264 RVA: 0x00265F2B File Offset: 0x0026412B
			internal DummyDatabaseConcurrencyMonitor()
			{
			}

			// Token: 0x06004F29 RID: 20265 RVA: 0x00265F33 File Offset: 0x00264133
			void IDisposable.Dispose()
			{
			}
		}
	}
}
