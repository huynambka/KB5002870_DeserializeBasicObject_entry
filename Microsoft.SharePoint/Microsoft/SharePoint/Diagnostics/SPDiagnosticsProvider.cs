using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02001997 RID: 6551
	[Guid("3E322B8A-078C-4df1-9196-002C4D4CAA46")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPDiagnosticsProvider : SPDiagnosticsProviderJobDefinition, ILoggingProvider
	{
		// Token: 0x060108EE RID: 67822 RVA: 0x0065AA5B File Offset: 0x00658C5B
		protected SPDiagnosticsProvider()
		{
		}

		// Token: 0x060108EF RID: 67823 RVA: 0x0065AA84 File Offset: 0x00658C84
		protected SPDiagnosticsProvider(string title, string name, string schedule, SPService service, SPJobLockType lockType)
			: base(name, service, lockType)
		{
			base.Title = title;
			base.Schedule = SPSchedule.FromString(schedule);
			base.IsDisabled = true;
		}

		// Token: 0x060108F0 RID: 67824 RVA: 0x0065AAD8 File Offset: 0x00658CD8
		protected SPDiagnosticsProvider(string title, string name, string schedule, SPWebApplication webApplication, SPJobLockType lockType)
			: base(name, webApplication, null, lockType)
		{
			base.Title = title;
			base.Schedule = SPSchedule.FromString(schedule);
			base.IsDisabled = true;
		}

		// Token: 0x060108F1 RID: 67825
		public abstract void Sync();

		// Token: 0x060108F2 RID: 67826 RVA: 0x0065AB2C File Offset: 0x00658D2C
		public DateTime GetLastSyncUtc(string machineName)
		{
			return this.GetLastSyncUtc(this.TableName, machineName);
		}

		// Token: 0x060108F3 RID: 67827 RVA: 0x0065AB3C File Offset: 0x00658D3C
		public DateTime GetLastSyncUtc(string tableName, string machineName)
		{
			DateTime dateTime3;
			using (SqlCommand sqlCommand = new SqlCommand("prc_GetLastUTCDate"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = new SqlParameter("@MinUTCDate", SqlDbType.DateTime);
				if (base.LockType == SPJobLockType.Job)
				{
					if ((base.Flags & 8) == 0)
					{
						DateTime dateTime = base.LastRunTime.ToUniversalTime();
						DateTime dateTime2 = DateTime.UtcNow.Subtract(TimeSpan.FromDays((double)this.RetentionPeriod));
						if (dateTime > dateTime2)
						{
							sqlParameter.Value = dateTime;
						}
						else
						{
							sqlParameter.Value = dateTime2;
						}
					}
					else
					{
						sqlParameter.Value = DateTime.UtcNow.Subtract(TimeSpan.FromSeconds(15.0));
					}
				}
				else
				{
					sqlParameter.Value = DateTime.UtcNow.Subtract(TimeSpan.FromDays((double)this.RetentionPeriod));
				}
				sqlCommand.Parameters.Add(sqlParameter);
				SqlParameter sqlParameter2 = new SqlParameter("@MachineName", SqlDbType.NVarChar, SPConstants.ServerAddressMaxLength);
				sqlParameter2.Value = machineName;
				sqlCommand.Parameters.Add(sqlParameter2);
				SqlParameter sqlParameter3 = new SqlParameter("@TypeName", SqlDbType.NVarChar, SPConstants.DisplayNameMaxLength);
				sqlParameter3.Value = tableName;
				sqlCommand.Parameters.Add(sqlParameter3);
				using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.Read())
					{
						dateTime3 = sqlDataReader.GetDateTime(0);
					}
					else
					{
						dateTime3 = DateTime.UtcNow.AddDays(-1.0);
					}
				}
			}
			return dateTime3;
		}

		// Token: 0x060108F4 RID: 67828 RVA: 0x0065AD08 File Offset: 0x00658F08
		public void WriteDataRowToServer(DateTime logTime, string machineName, params object[] row)
		{
			this.WriteDataRowToServer(this.TableName, this.Columns, logTime, machineName, row);
		}

		// Token: 0x060108F5 RID: 67829 RVA: 0x0065AD1F File Offset: 0x00658F1F
		internal void CreateIndex(string tableName, string indexName, IList<SPColumnDefinition> columns)
		{
			this.CreateIndex(tableName, indexName, columns, false);
		}

		// Token: 0x060108F6 RID: 67830 RVA: 0x0065AD2C File Offset: 0x00658F2C
		internal void CreateIndex(string tableName, string indexName, IList<SPColumnDefinition> columns, bool isClustered)
		{
			if (tableName == null)
			{
				throw new ArgumentNullException("tableName");
			}
			if (indexName == null)
			{
				throw new ArgumentNullException("indexName");
			}
			if (columns == null)
			{
				throw new ArgumentNullException("columns");
			}
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandText = "dbo.prc_EnsureIndexHelper";
				sqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 128)).Value = tableName;
				sqlCommand.Parameters.Add(new SqlParameter("@IndexName", SqlDbType.NVarChar)).Value = indexName;
				StringBuilder stringBuilder = new StringBuilder();
				foreach (SPColumnDefinition spcolumnDefinition in columns)
				{
					stringBuilder.Append(spcolumnDefinition.Name);
					if (spcolumnDefinition.IndexInASC)
					{
						stringBuilder.Append(" ASC,");
					}
					else
					{
						stringBuilder.Append(" DESC,");
					}
				}
				sqlCommand.Parameters.Add(new SqlParameter("@Columns", SqlDbType.NVarChar, 3000)).Value = stringBuilder.ToString();
				if (isClustered)
				{
					sqlCommand.Parameters.Add(new SqlParameter("@Clustered", SqlDbType.Bit)).Value = 1;
				}
				ULS.SendTraceTag(1802057777U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Create Index for Usage Report with name ({0}) columns ({1}).", new object[]
				{
					indexName,
					stringBuilder.ToString()
				});
				try
				{
					if (this.SqlSession != null)
					{
						this.SqlSession.ExecuteNonQuery(sqlCommand);
					}
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(1802057778U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Create Index failed with {0}.", new object[] { ex.Message });
				}
			}
		}

		// Token: 0x060108F7 RID: 67831 RVA: 0x0065AF34 File Offset: 0x00659134
		public static void ProvisionAll(SPFarm farm)
		{
			SPDiagnosticsProvider.EnsureDefaultProviders(farm);
		}

		// Token: 0x060108F8 RID: 67832 RVA: 0x0065AF3C File Offset: 0x0065913C
		public static void EnableAll(SPFarm farm)
		{
			SPDiagnosticsProvider.EnsureDefaultProviders(farm);
			SPDiagnosticsProvider.SetAllEnabled(farm, true);
		}

		// Token: 0x060108F9 RID: 67833 RVA: 0x0065AF4C File Offset: 0x0065914C
		public static void EnableProvider<TProvider>(SPFarm farm) where TProvider : SPDiagnosticsProvider
		{
			if (farm == null)
			{
				throw new ArgumentNullException("farm");
			}
			SPPersistedTypeCollection sppersistedTypeCollection = new SPPersistedTypeCollection(farm, typeof(SPDiagnosticsProvider));
			foreach (object obj in sppersistedTypeCollection)
			{
				SPDiagnosticsProvider spdiagnosticsProvider = (SPDiagnosticsProvider)obj;
				if (spdiagnosticsProvider is TProvider)
				{
					spdiagnosticsProvider.IsDisabled = false;
					spdiagnosticsProvider.Update();
				}
			}
		}

		// Token: 0x060108FA RID: 67834 RVA: 0x0065AFD4 File Offset: 0x006591D4
		public static void DisableProvider<TProvider>(SPFarm farm) where TProvider : SPDiagnosticsProvider
		{
			if (farm == null)
			{
				throw new ArgumentNullException("farm");
			}
			SPPersistedTypeCollection sppersistedTypeCollection = new SPPersistedTypeCollection(farm, typeof(SPDiagnosticsProvider));
			foreach (object obj in sppersistedTypeCollection)
			{
				SPDiagnosticsProvider spdiagnosticsProvider = (SPDiagnosticsProvider)obj;
				if (spdiagnosticsProvider is TProvider)
				{
					spdiagnosticsProvider.IsDisabled = true;
					spdiagnosticsProvider.Update();
				}
			}
		}

		// Token: 0x060108FB RID: 67835 RVA: 0x0065B05C File Offset: 0x0065925C
		public static void DisableAll(SPFarm farm)
		{
			SPDiagnosticsProvider.SetAllEnabled(farm, false);
		}

		// Token: 0x060108FC RID: 67836 RVA: 0x0065B068 File Offset: 0x00659268
		public override void Execute(Guid targetInstanceId)
		{
			if (this.SqlSession == null)
			{
				return;
			}
			if (DateTime.Now > this.m_NextRunTime)
			{
				this.Sync();
				return;
			}
			ULS.SendTraceTag(1718448184U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "The {0} will not execute because a database full error was encountered in the last hour.  Clear or archive the usage database.  Data collection will resume at {1}.", new object[] { this.Name, this.m_NextRunTime });
		}

		// Token: 0x060108FD RID: 67837 RVA: 0x0065B0CC File Offset: 0x006592CC
		public override void Delete()
		{
			base.Delete();
			this.Unprovision();
		}

		// Token: 0x060108FE RID: 67838 RVA: 0x0065B0DC File Offset: 0x006592DC
		public override void Update()
		{
			if (!base.WasCreated)
			{
				try
				{
					this.Ensure();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(19673569U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Error ensuring Diagnostics Provider {0} : {1}", new object[] { this.TableName, ex });
				}
			}
			if (this.m_UpdateRetentionPolicy && !base.WasCreated)
			{
				this.UpdateRetentionPeriod();
				this.m_UpdateRetentionPolicy = false;
			}
			base.Update();
		}

		// Token: 0x1700523E RID: 21054
		// (get) Token: 0x060108FF RID: 67839 RVA: 0x0065B15C File Offset: 0x0065935C
		// (set) Token: 0x06010900 RID: 67840 RVA: 0x0065B164 File Offset: 0x00659364
		public long MaxTotalSizeInBytes
		{
			get
			{
				return this.m_MaxTotalSizeInBytes;
			}
			set
			{
				this.m_MaxTotalSizeInBytes = value;
			}
		}

		// Token: 0x06010901 RID: 67841 RVA: 0x0065B16D File Offset: 0x0065936D
		private void EnsureDataStore()
		{
			this.CreateTable(this.TableName, this.Columns);
			this.OnProvisioning();
		}

		// Token: 0x06010902 RID: 67842 RVA: 0x0065B188 File Offset: 0x00659388
		internal static void EnsureDiagnosticsProviders()
		{
			SPUsageManager local = SPUsageManager.Local;
			if (local != null && local.Farm != null && local.Farm.DiagnosticsProviders != null)
			{
				foreach (SPDiagnosticsProvider spdiagnosticsProvider in local.Farm.DiagnosticsProviders)
				{
					try
					{
						if (spdiagnosticsProvider != null)
						{
							spdiagnosticsProvider.Ensure();
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(19673570U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Error ensuring Diagnostics Provider {0} : {1}", new object[] { spdiagnosticsProvider.TableName, ex });
					}
				}
			}
		}

		// Token: 0x06010903 RID: 67843 RVA: 0x0065B250 File Offset: 0x00659450
		public override void Unprovision()
		{
			this.OnUnprovisioning();
			this.DropTable(this.TableName);
		}

		// Token: 0x06010904 RID: 67844 RVA: 0x0065B264 File Offset: 0x00659464
		private static void EnsureDefaultProviders(SPFarm farm)
		{
			if (farm == null)
			{
				throw new ArgumentNullException("farm");
			}
			SPTimerService timerService = farm.TimerService;
			new SPDiagnosticsEventLogProvider(timerService).Update(true);
			new SPDiagnosticsSqlDmvProvider(timerService).Update(true);
			new SPWebFrontEndDiagnosticsPerformanceCounterProvider(timerService).Update(true);
			new SPDiagnosticsSqlMemoryProvider(timerService).Update(true);
			new SPDiagnosticsULSProvider(timerService).Update(true);
			new SPDatabaseServerDiagnosticsPerformanceCounterProvider(timerService).Update(true);
			new SPDatabaseIOSqlDiagnosticsProvider(timerService).Update(true);
			new SPSiteSizeDiagnosticProvider(timerService).Update(true);
			new SPIOIntensiveQueryDiagnosticProvider(timerService).Update(true);
			new SPSqlDeadlockDiagnosticProvider(timerService).Update(true);
			new SPSqlBlockingReportDiagnosticProvider(timerService).Update(true);
			new SPDiagnosticsBlockingQueryProvider(timerService).Update(true);
			new SPDiagnosticsMetricsProvider(timerService)
			{
				IsDisabled = false
			}.Update(true);
			new SPDiagnosticsXEventQueryDataProvider(timerService)
			{
				IsDisabled = false
			}.Update(true);
			SPDiagnosticsProvider.EnsureDefaultOverrideProviders(farm);
		}

		// Token: 0x06010905 RID: 67845 RVA: 0x0065B34C File Offset: 0x0065954C
		private static void EnsureDefaultOverrideProviders(SPFarm farm)
		{
			string[] array = farm.InitializationSettings.GetValueOrDefault<string>("DiagnosticProviderJobOverrideAssemblies", string.Empty).Split(";".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				try
				{
					Assembly assembly = Assembly.Load(text);
					foreach (Type type in assembly.GetTypes())
					{
						if (type.IsSubclassOf(typeof(SPDiagnosticsProvider)) && !type.IsAbstract)
						{
							bool flag = false;
							foreach (SPJobDefinition spjobDefinition in farm.DiagnosticsProviders)
							{
								if (type == spjobDefinition.GetType())
								{
									flag = true;
									break;
								}
							}
							if (!flag)
							{
								Type[] array3 = new Type[] { typeof(SPService) };
								Type[] array4 = new Type[] { typeof(SPWebApplication) };
								bool flag2 = true;
								ConstructorInfo constructorInfo = type.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, array3, null);
								if (constructorInfo == null)
								{
									flag2 = false;
									constructorInfo = type.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, array4, null);
								}
								if (!(constructorInfo == null))
								{
									if (flag2)
									{
										object[] array5 = new object[] { farm.TimerService };
										SPDiagnosticsProvider spdiagnosticsProvider = constructorInfo.Invoke(array5) as SPDiagnosticsProvider;
										spdiagnosticsProvider.Update(true);
									}
									else
									{
										SPWebApplicationCollection webApplications = SPWebService.ContentService.WebApplications;
										foreach (SPWebApplication spwebApplication in webApplications)
										{
											object[] array6 = new object[] { spwebApplication };
											SPDiagnosticsProvider spdiagnosticsProvider2 = constructorInfo.Invoke(array6) as SPDiagnosticsProvider;
											spdiagnosticsProvider2.Update(true);
										}
									}
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6878608U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "The override diagnostic provider job assembly [{0}] contained in unattend.txt could not be loaded: {1}", new object[] { text, ex });
				}
			}
		}

		// Token: 0x06010906 RID: 67846 RVA: 0x0065B5BC File Offset: 0x006597BC
		private static void SetAllEnabled(SPFarm farm, bool enabled)
		{
			if (farm == null)
			{
				throw new ArgumentNullException("farm");
			}
			SPPersistedTypeCollection sppersistedTypeCollection = new SPPersistedTypeCollection(farm, typeof(SPDiagnosticsProvider));
			foreach (object obj in sppersistedTypeCollection)
			{
				SPDiagnosticsProvider spdiagnosticsProvider = (SPDiagnosticsProvider)obj;
				if (!(spdiagnosticsProvider is SPDatabaseServerDiagnosticsPerformanceCounterProvider))
				{
					spdiagnosticsProvider.IsDisabled = !enabled;
					spdiagnosticsProvider.Update();
				}
			}
		}

		// Token: 0x1700523F RID: 21055
		// (get) Token: 0x06010907 RID: 67847 RVA: 0x0065B648 File Offset: 0x00659848
		internal SqlSession SqlSession
		{
			get
			{
				SqlSession sqlSession = this.m_SqlSession;
				if (sqlSession == null)
				{
					try
					{
						SPUsageApplicationProxy @default = SPUsageApplicationProxy.Default;
						if (@default != null && @default.UsageDataProcessor != null)
						{
							sqlSession = (this.m_SqlSession = @default.UsageApplication.UsageDatabase.SqlSession);
						}
					}
					catch
					{
					}
				}
				return sqlSession;
			}
		}

		// Token: 0x06010908 RID: 67848 RVA: 0x0065B6A4 File Offset: 0x006598A4
		protected virtual void Ensure()
		{
			this.EnsureDataStore();
		}

		// Token: 0x06010909 RID: 67849 RVA: 0x0065B6AC File Offset: 0x006598AC
		private void UpdateRetentionPeriod()
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.SetStoredProcedure("dbo.proc_AlterRetentionForType");
				spsqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 100)).Value = this.TableName;
				spsqlCommand.Parameters.Add(new SqlParameter("@RetentionPeriod", SqlDbType.TinyInt)).Value = this.RetentionPeriod;
				this.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x0601090A RID: 67850 RVA: 0x0065B744 File Offset: 0x00659944
		private static bool TypeIsVariable(SqlDbType type)
		{
			return type.ToString().ToUpperInvariant().Contains("VAR");
		}

		// Token: 0x17005240 RID: 21056
		// (get) Token: 0x0601090B RID: 67851
		public abstract string TableName { get; }

		// Token: 0x17005241 RID: 21057
		// (get) Token: 0x0601090C RID: 67852 RVA: 0x0065B760 File Offset: 0x00659960
		// (set) Token: 0x0601090D RID: 67853 RVA: 0x0065B768 File Offset: 0x00659968
		public byte RetentionPeriod
		{
			get
			{
				return this.m_RetentionPeriod;
			}
			set
			{
				if (value <= 0 || value > 31)
				{
					throw new ArgumentOutOfRangeException("value", value, SPResource.GetString("ValueOutOfRange", new object[] { "RetentionPeriod", 1, 31 }));
				}
				if (this.m_RetentionPeriod != value)
				{
					this.m_UpdateRetentionPolicy = true;
					this.m_RetentionPeriod = value;
				}
			}
		}

		// Token: 0x17005242 RID: 21058
		// (get) Token: 0x0601090E RID: 67854
		public abstract IList<SPColumnDefinition> Columns { get; }

		// Token: 0x0601090F RID: 67855 RVA: 0x0065B7D3 File Offset: 0x006599D3
		public virtual void OnProvisioning()
		{
		}

		// Token: 0x06010910 RID: 67856 RVA: 0x0065B7D5 File Offset: 0x006599D5
		public virtual void OnUnprovisioning()
		{
		}

		// Token: 0x06010911 RID: 67857 RVA: 0x0065B7D7 File Offset: 0x006599D7
		public virtual int ExecuteNonQuery(SqlCommand command)
		{
			if (this.SqlSession == null)
			{
				throw new InvalidOperationException(SPResource.GetString("SPUsageApplicationNotFoundExceptionMessage", new object[0]));
			}
			return this.SqlSession.ExecuteNonQuery(command);
		}

		// Token: 0x06010912 RID: 67858 RVA: 0x0065B803 File Offset: 0x00659A03
		public virtual SqlDataReader ExecuteReader(SqlCommand command)
		{
			if (this.SqlSession == null)
			{
				throw new InvalidOperationException(SPResource.GetString("SPUsageApplicationNotFoundExceptionMessage", new object[0]));
			}
			return this.SqlSession.ExecuteReader(command);
		}

		// Token: 0x06010913 RID: 67859 RVA: 0x0065B830 File Offset: 0x00659A30
		public virtual void CreateTable(string tableName, IList<SPColumnDefinition> columnDefs)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.SetStoredProcedure("dbo.prc_CreateObjectsHelper");
				spsqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 100)).Value = tableName;
				StringBuilder stringBuilder = new StringBuilder();
				foreach (SPColumnDefinition spcolumnDefinition in columnDefs)
				{
					stringBuilder.AppendFormat("{0} {1} , ", spcolumnDefinition.Name, spcolumnDefinition.TypeName);
				}
				spsqlCommand.Parameters.Add(new SqlParameter("@Columns", SqlDbType.NVarChar, 3800)).Value = stringBuilder.ToString();
				spsqlCommand.Parameters.Add(new SqlParameter("@RetentionPeriod", SqlDbType.TinyInt)).Value = this.RetentionPeriod;
				if (this.MaxTotalSizeInBytes > 0L)
				{
					spsqlCommand.Parameters.Add(new SqlParameter("@MaxTotalBytes", SqlDbType.BigInt)).Value = this.MaxTotalSizeInBytes;
				}
				this.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06010914 RID: 67860 RVA: 0x0065B984 File Offset: 0x00659B84
		public virtual void DropTable(string tableName)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.SetStoredProcedure("dbo.prc_CleanObjectsHelper");
				spsqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 100)).Value = tableName;
				this.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06010915 RID: 67861 RVA: 0x0065B9F0 File Offset: 0x00659BF0
		protected void CreateHelperTable(string name, IList<SPColumnDefinition> columnDefs)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				if (!this.TableExists(name))
				{
					spsqlCommand.SetQuery("CREATE TABLE [dbo].[");
					spsqlCommand.AppendQuery(name);
					spsqlCommand.AppendQuery("] (");
					int num = 0;
					foreach (SPColumnDefinition spcolumnDefinition in columnDefs)
					{
						spsqlCommand.AppendQuery(spcolumnDefinition.Name);
						spsqlCommand.AppendQuery(" ");
						spsqlCommand.AppendQuery(spcolumnDefinition.TypeName);
						if (++num < columnDefs.Count)
						{
							spsqlCommand.AppendQuery(", ");
						}
					}
					spsqlCommand.AppendQuery(") ");
					this.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06010916 RID: 67862 RVA: 0x0065BAD8 File Offset: 0x00659CD8
		internal void CreateHelperIndex(string tableName, string indexName, IList<SPColumnDefinition> columns, bool isClustered)
		{
			if (tableName == null)
			{
				throw new ArgumentNullException("tableName");
			}
			if (indexName == null)
			{
				throw new ArgumentNullException("indexName");
			}
			if (columns == null)
			{
				throw new ArgumentNullException("columns");
			}
			if (columns.Count <= 0)
			{
				throw new ArgumentOutOfRangeException("columns");
			}
			if (!this.TableExists(tableName))
			{
				ULS.SendTraceTag(9192418U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Usage table ({0}) does not exist.", new object[] { tableName });
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPColumnDefinition spcolumnDefinition in columns)
			{
				stringBuilder.Append(spcolumnDefinition.Name);
				if (spcolumnDefinition.IndexInASC)
				{
					stringBuilder.Append(" ASC,");
				}
				else
				{
					stringBuilder.Append(" DESC,");
				}
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			string text = string.Format(CultureInfo.InvariantCulture, "\r\nDECLARE @SQL nvarchar(MAX)\r\nSET @SQL = [dbo].[fn_EnsureIndexHelper]('{0}', '{1}', '{2}', {3})\r\nEXEC sp_executesql @SQL\r\n", new object[]
			{
				tableName,
				indexName,
				stringBuilder.ToString(),
				isClustered ? "1" : "0"
			});
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = text;
				ULS.SendTraceTag(9192419U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Create Index for Usage table ({0}) with name ({1}) columns ({2}).", new object[]
				{
					tableName,
					indexName,
					stringBuilder.ToString()
				});
				try
				{
					if (this.SqlSession != null)
					{
						this.SqlSession.ExecuteNonQuery(sqlCommand);
					}
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(9192448U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Create Index failed with {0}.", new object[] { ex.Message });
				}
			}
		}

		// Token: 0x06010917 RID: 67863 RVA: 0x0065BCC8 File Offset: 0x00659EC8
		protected void DropHelperTable(string tableName)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.SetQuery(string.Format(CultureInfo.InvariantCulture, "IF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[{0}]') AND OBJECTPROPERTY(id, N'IsUserTable') = 1) DROP TABLE [dbo].[{0}]", new object[] { tableName }));
				this.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06010918 RID: 67864 RVA: 0x0065BD2C File Offset: 0x00659F2C
		protected void CreateStoredProcedure(string name, IList<SqlParameter> parameters, string body)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				if (!this.StoredProcedureExists(name))
				{
					spsqlCommand.SetQuery("CREATE");
				}
				else
				{
					spsqlCommand.SetQuery("ALTER");
				}
				spsqlCommand.AppendQuery(" PROCEDURE [dbo].[");
				spsqlCommand.AppendQuery(name);
				spsqlCommand.AppendQuery("]");
				spsqlCommand.AppendQuery(" (");
				int num = 0;
				foreach (SqlParameter sqlParameter in parameters)
				{
					spsqlCommand.AppendQuery(SPDiagnosticsProvider.GenerateParameterDefinition(sqlParameter));
					if (++num < parameters.Count)
					{
						spsqlCommand.AppendQuery(", ");
					}
				}
				spsqlCommand.AppendQuery(") ");
				spsqlCommand.AppendQuery(body);
				this.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06010919 RID: 67865 RVA: 0x0065BE20 File Offset: 0x0065A020
		protected void DropStoredProcedure(string storedProcedureName)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.SetQuery(string.Format(CultureInfo.InvariantCulture, "IF EXISTS (SELECT * FROM sysobjects WHERE name = '{0}' AND type = 'P') DROP PROCEDURE [dbo].[{0}]", new object[] { storedProcedureName }));
				this.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x0601091A RID: 67866 RVA: 0x0065BE84 File Offset: 0x0065A084
		public virtual void WriteDataRowToServer(string tableName, IList<SPColumnDefinition> columns, DateTime logTime, string machineName, params object[] row)
		{
			using (SqlCommand sqlCommand = new SqlCommand("prc_Insert" + tableName))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = new SqlParameter("@LogTime", SqlDbType.DateTime);
				sqlParameter.Value = logTime;
				sqlCommand.Parameters.Add(sqlParameter);
				SqlParameter sqlParameter2 = new SqlParameter("@MachineName", SqlDbType.NVarChar, SPConstants.ServerAddressMaxLength);
				sqlParameter2.Value = machineName;
				sqlCommand.Parameters.Add(sqlParameter2);
				for (int i = 0; i < columns.Count; i++)
				{
					SqlParameter sqlParameter3 = new SqlParameter("@" + columns[i].Name, row[i]);
					sqlParameter3.SqlDbType = columns[i].Type;
					sqlCommand.Parameters.Add(sqlParameter3);
				}
				try
				{
					this.SqlSession.ExecuteNonQuery(sqlCommand);
				}
				catch (SqlException ex)
				{
					if (ex.Number == 1105)
					{
						this.m_NextRunTime = DateTime.Now.AddHours(1.0);
						throw;
					}
				}
			}
		}

		// Token: 0x0601091B RID: 67867 RVA: 0x0065BFB8 File Offset: 0x0065A1B8
		private bool TableExists(string storedProcedureName)
		{
			return this.HelperObjectExists(storedProcedureName, 'U');
		}

		// Token: 0x0601091C RID: 67868 RVA: 0x0065BFC3 File Offset: 0x0065A1C3
		private bool StoredProcedureExists(string storedProcedureName)
		{
			return this.HelperObjectExists(storedProcedureName, 'P');
		}

		// Token: 0x0601091D RID: 67869 RVA: 0x0065BFCE File Offset: 0x0065A1CE
		private bool HelperObjectExists(string objectName, char objectType)
		{
			return SPDiagnosticsProvider.DatabaseObjectExists(objectName, objectType, this.SqlSession);
		}

		// Token: 0x0601091E RID: 67870 RVA: 0x0065BFE0 File Offset: 0x0065A1E0
		internal static bool DatabaseObjectExists(string objectName, char objectType, SqlSession session)
		{
			bool flag = false;
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.SetQuery(string.Format(CultureInfo.InvariantCulture, "SELECT COUNT(*) FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[{0}]') AND type in (N'{1}')", new object[] { objectName, objectType }));
				using (SqlDataReader sqlDataReader = session.ExecuteReader(spsqlCommand))
				{
					if (sqlDataReader.Read() && sqlDataReader.GetInt32(0) > 0)
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x0601091F RID: 67871 RVA: 0x0065C078 File Offset: 0x0065A278
		private static string GenerateParameterDefinition(SqlParameter parameter)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("@{0} ", parameter.ParameterName);
			stringBuilder.AppendFormat("{0} ", parameter.SqlDbType.ToString().ToLowerInvariant());
			if (parameter.Size != 0)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "({0}) ", new object[] { parameter.Size });
			}
			if (parameter.Direction == ParameterDirection.Output)
			{
				stringBuilder.Append("OUTPUT ");
			}
			if (parameter.IsNullable)
			{
				stringBuilder.Append(" = NULL ");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400A92C RID: 43308
		[Persisted]
		private byte m_RetentionPeriod = 7;

		// Token: 0x0400A92D RID: 43309
		private SqlSession m_SqlSession;

		// Token: 0x0400A92E RID: 43310
		private bool m_UpdateRetentionPolicy;

		// Token: 0x0400A92F RID: 43311
		[Persisted]
		private long m_MaxTotalSizeInBytes = 10000000000000L;

		// Token: 0x0400A930 RID: 43312
		private DateTime m_NextRunTime = DateTime.MinValue;
	}
}
