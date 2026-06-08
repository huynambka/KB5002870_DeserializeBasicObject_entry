using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019C7 RID: 6599
	[Guid("719509DF-B5E7-457c-9618-6972B1B9929A")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPDiagnosticsPerformanceCounterProvider : SPDiagnosticsProvider
	{
		// Token: 0x1700527E RID: 21118
		// (get) Token: 0x06010A1F RID: 68127 RVA: 0x006611FE File Offset: 0x0065F3FE
		public override string TableName
		{
			get
			{
				return SPDiagnosticsPerformanceCounterProvider.s_TableName;
			}
		}

		// Token: 0x1700527F RID: 21119
		// (get) Token: 0x06010A20 RID: 68128 RVA: 0x00661208 File Offset: 0x0065F408
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return new List<SPColumnDefinition>
				{
					new SPColumnDefinition("CounterId", SqlDbType.Int),
					new SPColumnDefinition("Value", SqlDbType.Float),
					new SPColumnDefinition("ProcessId", SqlDbType.Int)
				};
			}
		}

		// Token: 0x17005280 RID: 21120
		// (get) Token: 0x06010A21 RID: 68129 RVA: 0x0066124F File Offset: 0x0065F44F
		public IList<SPPerformanceCategoryDefinition> Categories
		{
			get
			{
				return new ReadOnlyCollection<SPPerformanceCategoryDefinition>(this.m_Categories);
			}
		}

		// Token: 0x06010A22 RID: 68130 RVA: 0x0066125C File Offset: 0x0065F45C
		public SPDiagnosticsPerformanceCounterProvider()
		{
		}

		// Token: 0x06010A23 RID: 68131 RVA: 0x00661264 File Offset: 0x0065F464
		protected SPDiagnosticsPerformanceCounterProvider(string title, string name, string schedule, SPService service, SPJobLockType lockType)
			: base(title, name, schedule, service, lockType)
		{
		}

		// Token: 0x06010A24 RID: 68132 RVA: 0x00661273 File Offset: 0x0065F473
		public virtual void AddPerformanceCategory(SPPerformanceCategoryDefinition defintion)
		{
			defintion.ProviderName = this.Name;
			this.m_Categories.Add(defintion);
		}

		// Token: 0x06010A25 RID: 68133 RVA: 0x00661290 File Offset: 0x0065F490
		internal SPPerformanceCategoryDefinition GetCategoryDefinition(string category)
		{
			SPPerformanceCategoryDefinition spperformanceCategoryDefinition = null;
			foreach (SPPerformanceCategoryDefinition spperformanceCategoryDefinition2 in this.m_Categories)
			{
				if (spperformanceCategoryDefinition2.CategoryName.Equals(category, StringComparison.OrdinalIgnoreCase))
				{
					spperformanceCategoryDefinition = spperformanceCategoryDefinition2;
					break;
				}
			}
			return spperformanceCategoryDefinition;
		}

		// Token: 0x17005281 RID: 21121
		// (get) Token: 0x06010A26 RID: 68134 RVA: 0x006612F4 File Offset: 0x0065F4F4
		protected static string DefinitionTableName
		{
			get
			{
				return SPDiagnosticsPerformanceCounterProvider.s_TableName + "Definitions";
			}
		}

		// Token: 0x17005282 RID: 21122
		// (get) Token: 0x06010A27 RID: 68135 RVA: 0x00661305 File Offset: 0x0065F505
		protected internal static string CounterDefinitionEnsureProcName
		{
			get
			{
				return "proc_Ensure" + SPDiagnosticsPerformanceCounterProvider.DefinitionTableName;
			}
		}

		// Token: 0x06010A28 RID: 68136 RVA: 0x00661318 File Offset: 0x0065F518
		public override void OnProvisioning()
		{
			using (SPDiagnosticsPerformanceCounterProvider.s_ProvisioningLock.AcquireWriterLock())
			{
				base.CreateHelperTable(SPDiagnosticsPerformanceCounterProvider.DefinitionTableName, new SPColumnDefinition[]
				{
					new SPColumnDefinition("Id", SqlDbType.Int),
					new SPColumnDefinition("Machine", SqlDbType.NVarChar, SPConstants.ServerAddressMaxLength),
					new SPColumnDefinition("Category", SqlDbType.NVarChar, 1024),
					new SPColumnDefinition("Counter", SqlDbType.NVarChar, 1024),
					new SPColumnDefinition("Instance", SqlDbType.NVarChar, 1024)
				});
				base.CreateHelperIndex(SPDiagnosticsPerformanceCounterProvider.DefinitionTableName, "CX_" + SPDiagnosticsPerformanceCounterProvider.DefinitionTableName, new List<SPColumnDefinition>
				{
					new SPColumnDefinition("Id", SqlDbType.Int)
				}, true);
				base.CreateHelperIndex(SPDiagnosticsPerformanceCounterProvider.DefinitionTableName, "IX_" + SPDiagnosticsPerformanceCounterProvider.DefinitionTableName, new List<SPColumnDefinition>
				{
					new SPColumnDefinition("Machine", SqlDbType.NVarChar, SPConstants.ServerAddressMaxLength),
					new SPColumnDefinition("Category", SqlDbType.NVarChar, 1024),
					new SPColumnDefinition("Counter", SqlDbType.NVarChar, 1024),
					new SPColumnDefinition("Instance", SqlDbType.NVarChar, 1024),
					new SPColumnDefinition("Id", SqlDbType.Int)
				}, false);
				SqlParameter sqlParameter = new SqlParameter("NewId", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				SqlParameter sqlParameter2 = new SqlParameter("Instance", SqlDbType.NVarChar, 1024);
				sqlParameter2.IsNullable = true;
				base.CreateStoredProcedure(SPDiagnosticsPerformanceCounterProvider.CounterDefinitionEnsureProcName, new SqlParameter[]
				{
					sqlParameter,
					new SqlParameter("MachineName", SqlDbType.NVarChar, SPConstants.ServerAddressMaxLength),
					new SqlParameter("Category", SqlDbType.NVarChar, 1024),
					new SqlParameter("Counter", SqlDbType.NVarChar, 1024),
					sqlParameter2
				}, string.Format(CultureInfo.InvariantCulture, "\r\nAS\r\nBEGIN\r\n    SET NOCOUNT ON\r\n\t\r\n    SELECT \r\n        @NewId = Id \r\n    FROM\r\n        [dbo].[{0}] \r\n    WHERE\r\n        Machine = @MachineName AND \r\n        Category = @Category AND \r\n        Counter = @Counter AND \r\n        1 =     CASE \r\n                WHEN @Instance IS NULL \r\n                THEN\r\n                    CASE WHEN Instance IS NULL THEN 1 ELSE 0 END\r\n                ELSE\r\n                    CASE WHEN @Instance = Instance THEN 1 ELSE 0 END\r\n                END\r\n            \r\n\r\n    IF (@@ROWCOUNT = 0)\r\n    BEGIN\r\n        BEGIN TRAN\r\n        SELECT \r\n            @NewId = Id \r\n        FROM\r\n            [dbo].[{0}] WITH (TABLOCKX)\r\n        WHERE\r\n            Machine = @MachineName AND \r\n            Category = @Category AND \r\n            Counter = @Counter AND \r\n            1 =     CASE \r\n                    WHEN @Instance IS NULL \r\n                    THEN\r\n                        CASE WHEN Instance IS NULL THEN 1 ELSE 0 END\r\n                    ELSE\r\n                        CASE WHEN @Instance = Instance THEN 1 ELSE 0 END\r\n                    END\r\n                \r\n\r\n        IF (@@ROWCOUNT = 0)\r\n        BEGIN\r\n            SELECT TOP 1 \r\n                @NewId = Id + 1 \r\n            FROM\r\n                [dbo].[{0}]\r\n            ORDER BY Id DESC\r\n\r\n            IF (@NewId IS NULL) SET @NewId = 1\r\n\r\n            INSERT INTO [dbo].[{0}]\r\n               ([Id]\r\n               ,[Machine]\r\n               ,[Category]\r\n               ,[Counter]\r\n               ,[Instance])\r\n            VALUES\r\n               (@NewId,\r\n                @MachineName,\r\n                @Category,\r\n                @Counter,\r\n                @Instance)\r\n        END\r\n        COMMIT TRAN\r\n    END\r\nEND", new object[] { SPDiagnosticsPerformanceCounterProvider.DefinitionTableName }));
			}
		}

		// Token: 0x06010A29 RID: 68137 RVA: 0x00661570 File Offset: 0x0065F770
		public override void OnUnprovisioning()
		{
			lock (SPDiagnosticsPerformanceCounterProvider.s_ProvisioningLock)
			{
				string definitionTableName = SPDiagnosticsPerformanceCounterProvider.DefinitionTableName;
				base.DropHelperTable(definitionTableName);
				string counterDefinitionEnsureProcName = SPDiagnosticsPerformanceCounterProvider.CounterDefinitionEnsureProcName;
				base.DropStoredProcedure(counterDefinitionEnsureProcName);
			}
		}

		// Token: 0x06010A2A RID: 68138 RVA: 0x006615C4 File Offset: 0x0065F7C4
		protected virtual void CollectCounter(SPPerformanceCategoryDefinition category, string machine)
		{
			SPDiagnosticsPerformanceCounterProvider.CounterCollection collection = SPDiagnosticsPerformanceCounterProvider.CounterCollection.GetCollection(category, machine);
			foreach (KeyValuePair<SPSystemPerformanceCounterMonitor, SPDiagnosticsPerformanceCounterProvider.CounterInfo> keyValuePair in collection)
			{
				try
				{
					string empty = string.Empty;
					object value = keyValuePair.Key.Value;
					if (string.IsNullOrEmpty(keyValuePair.Key.CounterError))
					{
						int num = this.ExtractPidFromSPCounter(keyValuePair.Key.Instance);
						this.m_BulkProcessor.WriteToCache(DateTime.UtcNow, this.Columns, keyValuePair.Key.Computer, new object[]
						{
							keyValuePair.Value.CounterId,
							value,
							num
						});
					}
					else
					{
						ULS.SendTraceTag(942963001U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Error collecting perfmon counter {0}.  {1}", new object[]
						{
							keyValuePair.Key.Name,
							keyValuePair.Key.CounterError
						});
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(19178004U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Exception thrown Collecting Counter : {0}", new object[] { ex.Message });
					throw ex;
				}
			}
		}

		// Token: 0x06010A2B RID: 68139 RVA: 0x0066173C File Offset: 0x0065F93C
		private int ExtractPidFromSPCounter(string instance)
		{
			int num = 0;
			if (!string.IsNullOrEmpty(instance))
			{
				try
				{
					if (instance.EndsWith(")", StringComparison.Ordinal))
					{
						int num2 = instance.LastIndexOf('(') + 1;
						if (num2 != 0)
						{
							int num3 = instance.IndexOf('-', num2);
							if (num3 != -1 && num3 < instance.Length)
							{
								string text = instance.Substring(num2, num3 - num2);
								num = Convert.ToInt32(text, 16);
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17671128U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed extracting Pid from Counter {0} : {1}", new object[] { instance, ex.Message });
				}
			}
			return num;
		}

		// Token: 0x06010A2C RID: 68140 RVA: 0x006617E4 File Offset: 0x0065F9E4
		public virtual void AddCounter(string category, string counter)
		{
			this.AddCounter(category, counter, false);
		}

		// Token: 0x06010A2D RID: 68141 RVA: 0x006617F0 File Offset: 0x0065F9F0
		public virtual void AddCounter(string category, string counter, bool addAllInstances)
		{
			if (string.IsNullOrEmpty(category))
			{
				throw new ArgumentNullException("category");
			}
			if (string.IsNullOrEmpty(counter))
			{
				throw new ArgumentNullException("counter");
			}
			SPPerformanceCategoryDefinition categoryDefinition = this.GetCategoryDefinition(category);
			if (categoryDefinition != null)
			{
				if (!categoryDefinition.ContainsCounter(counter))
				{
					categoryDefinition.CounterNames.Add(counter);
					ULS.SendTraceTag(1701984050U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Add counter {0}\\{1} to SPDiagnosticsPerformanceCounterProvider", new object[] { category, counter });
				}
				if (addAllInstances)
				{
					SPGeneralPerformanceCategoryDefinition spgeneralPerformanceCategoryDefinition = categoryDefinition as SPGeneralPerformanceCategoryDefinition;
					if (spgeneralPerformanceCategoryDefinition == null)
					{
						throw new InvalidOperationException("The definition doesn't support add all instances");
					}
					spgeneralPerformanceCategoryDefinition.MonitorAllInstances = true;
					return;
				}
			}
			else
			{
				SPGeneralPerformanceCategoryDefinition spgeneralPerformanceCategoryDefinition2 = new SPGeneralPerformanceCategoryDefinition(category, new List<string> { counter }, addAllInstances);
				this.AddPerformanceCategory(spgeneralPerformanceCategoryDefinition2);
			}
		}

		// Token: 0x06010A2E RID: 68142 RVA: 0x006618AA File Offset: 0x0065FAAA
		public virtual void AddInstance(string category, string instance)
		{
			this.AddInstance(category, null, instance);
		}

		// Token: 0x06010A2F RID: 68143 RVA: 0x006618B8 File Offset: 0x0065FAB8
		public virtual void AddInstance(string category, string counter, string instance)
		{
			if (string.IsNullOrEmpty(category))
			{
				throw new ArgumentNullException("category");
			}
			SPPerformanceCategoryDefinition categoryDefinition = this.GetCategoryDefinition(category);
			if (categoryDefinition != null)
			{
				if (counter != null && !categoryDefinition.ContainsCounter(counter))
				{
					categoryDefinition.CounterNames.Add(counter);
					ULS.SendTraceTag(1647864162U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Add throttle counter {0}\\{1}\\{2} to SPDiagnosticsPerformanceCounterProvider", new object[] { category, counter, instance });
				}
				if (!categoryDefinition.ShouldMonitorInstance(instance) && instance != "PROCESS_NAME" && instance != "IISSITE_NAME")
				{
					categoryDefinition.AddInstance(instance);
					return;
				}
			}
			else
			{
				SPGeneralPerformanceCategoryDefinition spgeneralPerformanceCategoryDefinition = new SPGeneralPerformanceCategoryDefinition(category, (counter == null) ? new List<string>() : new List<string> { counter });
				this.AddPerformanceCategory(spgeneralPerformanceCategoryDefinition);
				if (!string.IsNullOrEmpty(instance) && !spgeneralPerformanceCategoryDefinition.ShouldMonitorInstance(instance) && instance != "PROCESS_NAME" && instance != "IISSITE_NAME")
				{
					spgeneralPerformanceCategoryDefinition.AddInstance(instance);
				}
			}
		}

		// Token: 0x06010A30 RID: 68144 RVA: 0x006619A8 File Offset: 0x0065FBA8
		public virtual void RemoveInstance(string category, string instance)
		{
			if (string.IsNullOrEmpty(category))
			{
				throw new ArgumentNullException("category");
			}
			if (string.IsNullOrEmpty(instance))
			{
				throw new ArgumentNullException("instance");
			}
			SPPerformanceCategoryDefinition categoryDefinition = this.GetCategoryDefinition(category);
			if (categoryDefinition != null && categoryDefinition.ShouldMonitorInstance(instance))
			{
				categoryDefinition.RemoveInstance(instance);
			}
		}

		// Token: 0x06010A31 RID: 68145 RVA: 0x006619F8 File Offset: 0x0065FBF8
		public virtual void RemoveCounter(string category, string counter)
		{
			if (string.IsNullOrEmpty(category))
			{
				throw new ArgumentNullException("category");
			}
			if (string.IsNullOrEmpty(counter))
			{
				throw new ArgumentNullException("counter");
			}
			SPPerformanceCategoryDefinition categoryDefinition = this.GetCategoryDefinition(category);
			if (categoryDefinition != null)
			{
				categoryDefinition.RemoveCounter(counter);
			}
		}

		// Token: 0x06010A32 RID: 68146 RVA: 0x00661A40 File Offset: 0x0065FC40
		public virtual void RemovePerformanceCounterCategory(string category)
		{
			List<SPPerformanceCategoryDefinition> list = new List<SPPerformanceCategoryDefinition>();
			foreach (SPPerformanceCategoryDefinition spperformanceCategoryDefinition in this.m_Categories)
			{
				if (!spperformanceCategoryDefinition.CategoryName.Equals(category, StringComparison.OrdinalIgnoreCase))
				{
					list.Add(spperformanceCategoryDefinition);
				}
			}
			this.m_Categories = list;
		}

		// Token: 0x06010A33 RID: 68147 RVA: 0x00661AB0 File Offset: 0x0065FCB0
		internal static void AddCounterToDiagnosticProvider(SPDiagnosticsPerformanceCounterProvider provider, SPPerformanceMonitorCreationData creationData)
		{
			if (provider == null)
			{
				return;
			}
			provider.AddInstance(creationData.Category, creationData.Counter, creationData.Instance);
		}

		// Token: 0x0400AA60 RID: 43616
		[Persisted]
		protected List<SPPerformanceCategoryDefinition> m_Categories;

		// Token: 0x0400AA61 RID: 43617
		private static string s_TableName = "PerformanceCounters";

		// Token: 0x0400AA62 RID: 43618
		private static SPReaderWriterLock s_ProvisioningLock = new SPReaderWriterLock("Diagnostic Provider Provision");

		// Token: 0x0400AA63 RID: 43619
		internal SPBulkUsageDBProcessor m_BulkProcessor;

		// Token: 0x0400AA64 RID: 43620
		protected static object s_CounterCollectionLock = new object();

		// Token: 0x020019C8 RID: 6600
		internal struct CounterInfo
		{
			// Token: 0x06010A35 RID: 68149 RVA: 0x00661AF9 File Offset: 0x0065FCF9
			public CounterInfo(string normalizedInstanceName, int counterId)
			{
				this.InstanceName = normalizedInstanceName;
				this.CounterId = counterId;
			}

			// Token: 0x0400AA65 RID: 43621
			public string InstanceName;

			// Token: 0x0400AA66 RID: 43622
			public int CounterId;
		}

		// Token: 0x020019C9 RID: 6601
		internal class CounterCollection : Dictionary<SPSystemPerformanceCounterMonitor, SPDiagnosticsPerformanceCounterProvider.CounterInfo>
		{
			// Token: 0x06010A36 RID: 68150 RVA: 0x00661B0C File Offset: 0x0065FD0C
			private static SPDiagnosticsPerformanceCounterProvider.CounterCollection DiscoverInstances(SPPerformanceCategoryDefinition categoryDefinition, string machine)
			{
				SPDiagnosticsPerformanceCounterProvider.CounterCollection counterCollection = new SPDiagnosticsPerformanceCounterProvider.CounterCollection();
				string localizedCategoryName = categoryDefinition.LocalizedCategoryName;
				SPGeneralPerformanceCategoryDefinition spgeneralPerformanceCategoryDefinition = categoryDefinition as SPGeneralPerformanceCategoryDefinition;
				if (spgeneralPerformanceCategoryDefinition.MonitorAllInstances)
				{
					foreach (string text in spgeneralPerformanceCategoryDefinition.CounterNames)
					{
						SPPerformanceCounterMonitorInternal.Create(string.IsNullOrEmpty(machine) ? Environment.MachineName : machine, spgeneralPerformanceCategoryDefinition.CategoryName, text, "*");
					}
				}
				SPPerformanceCounterCategory spperformanceCounterCategory = new SPPerformanceCounterCategory(localizedCategoryName, machine);
				if (spperformanceCounterCategory.CategoryType == PerformanceCounterCategoryType.SingleInstance)
				{
					SPDiagnosticsPerformanceCounterProvider.CounterCollection.AddAllCountersForInstance(categoryDefinition, spperformanceCounterCategory, null, ref counterCollection);
				}
				else if (spperformanceCounterCategory.CategoryType == PerformanceCounterCategoryType.MultiInstance)
				{
					foreach (string text2 in spperformanceCounterCategory.GetInstanceNames())
					{
						if (categoryDefinition.ShouldMonitorInstance(text2))
						{
							SPDiagnosticsPerformanceCounterProvider.CounterCollection.AddAllCountersForInstance(categoryDefinition, spperformanceCounterCategory, text2, ref counterCollection);
						}
					}
				}
				SPDiagnosticsPerformanceCounterProvider.CounterCollection.InitializeCounterIds(categoryDefinition, ref counterCollection);
				return counterCollection;
			}

			// Token: 0x06010A37 RID: 68151 RVA: 0x00661C1C File Offset: 0x0065FE1C
			private static void AddAllCountersForInstance(SPPerformanceCategoryDefinition categoryDefinition, SPPerformanceCounterCategory category, string instanceName, ref SPDiagnosticsPerformanceCounterProvider.CounterCollection retval)
			{
				foreach (string text in categoryDefinition.CounterNames)
				{
					string text2 = (PdhLocalizationNameHelper.IsSystemUseEnglishName() ? text : PdhLocalizationNameHelper.EnglishNameToLocalizationName(text));
					if (category.CounterExists(text2))
					{
						SPSystemPerformanceCounterMonitor spsystemPerformanceCounterMonitor = new SPSystemPerformanceCounterMonitor(category.MachineName, categoryDefinition.CategoryName, text, instanceName);
						ULS.SendTraceTag(19178005U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Collecting Category : {0}, CounterName : {1}, InstanceName : {2} ; Possible Error : {3}", new object[] { categoryDefinition.CategoryName, text, instanceName, spsystemPerformanceCounterMonitor.CounterError });
						retval[spsystemPerformanceCounterMonitor] = new SPDiagnosticsPerformanceCounterProvider.CounterInfo(instanceName, 0);
					}
					else
					{
						ULS.SendTraceTag(19178006U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Could not find {0} in the catagories list", new object[] { text2 });
					}
				}
			}

			// Token: 0x06010A38 RID: 68152 RVA: 0x00661D0C File Offset: 0x0065FF0C
			private static void InitializeCounterIds(SPPerformanceCategoryDefinition category, ref SPDiagnosticsPerformanceCounterProvider.CounterCollection counters)
			{
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.SetStoredProcedure("[dbo].[" + SPDiagnosticsPerformanceCounterProvider.CounterDefinitionEnsureProcName + ']');
					SqlParameter sqlParameter = spsqlCommand.Parameters.Add(new SqlParameter("@NewId", SqlDbType.Int));
					sqlParameter.Direction = ParameterDirection.Output;
					SqlParameter sqlParameter2 = spsqlCommand.Parameters.Add(new SqlParameter("@MachineName", SqlDbType.NVarChar, SPConstants.ServerAddressMaxLength));
					SqlParameter sqlParameter3 = spsqlCommand.Parameters.Add(new SqlParameter("@Category", SqlDbType.NVarChar, 1024));
					SqlParameter sqlParameter4 = spsqlCommand.Parameters.Add(new SqlParameter("@Counter", SqlDbType.NVarChar, 1024));
					SqlParameter sqlParameter5 = spsqlCommand.Parameters.Add(new SqlParameter("@Instance", SqlDbType.NVarChar, 1024));
					SqlSession sqlSession = ((SPDiagnosticsPerformanceCounterProvider)category.m_ContainingObject).SqlSession;
					Dictionary<SPSystemPerformanceCounterMonitor, int> dictionary = new Dictionary<SPSystemPerformanceCounterMonitor, int>();
					if (SPDiagnosticsPerformanceCounterProvider.CounterCollection.s_ExistingCounterIds == null || DateTime.UtcNow.AddMinutes(-10.0) > SPDiagnosticsPerformanceCounterProvider.CounterCollection.s_LastUpdateCounterIdTimeUtc)
					{
						SPDiagnosticsPerformanceCounterProvider.CounterCollection.s_ExistingCounterIds = SPDiagnosticsPerformanceCounterProvider.CounterCollection.GetExistingIds(sqlSession);
					}
					foreach (SPSystemPerformanceCounterMonitor spsystemPerformanceCounterMonitor in counters.Keys)
					{
						sqlParameter2.Value = spsystemPerformanceCounterMonitor.Computer;
						sqlParameter3.Value = spsystemPerformanceCounterMonitor.Category;
						sqlParameter4.Value = spsystemPerformanceCounterMonitor.Counter;
						sqlParameter5.Value = SPDiagnosticsPerformanceCounterProvider.CounterCollection.RemoveInstancePidFromCounterDefinition(spsystemPerformanceCounterMonitor.Instance);
						string text = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}\\{2}\\{3}", new object[]
						{
							sqlParameter2.Value,
							sqlParameter3.Value,
							sqlParameter4.Value,
							(sqlParameter5.Value == null) ? string.Empty : sqlParameter5.Value
						}).ToUpperInvariant();
						if (SPDiagnosticsPerformanceCounterProvider.CounterCollection.s_ExistingCounterIds.ContainsKey(text))
						{
							dictionary[spsystemPerformanceCounterMonitor] = SPDiagnosticsPerformanceCounterProvider.CounterCollection.s_ExistingCounterIds[text];
						}
						else
						{
							sqlSession.ExecuteNonQuery(spsqlCommand);
							dictionary[spsystemPerformanceCounterMonitor] = (int)sqlParameter.Value;
							SPDiagnosticsPerformanceCounterProvider.CounterCollection.s_ExistingCounterIds[text] = (int)sqlParameter.Value;
						}
					}
					foreach (KeyValuePair<SPSystemPerformanceCounterMonitor, int> keyValuePair in dictionary)
					{
						SPDiagnosticsPerformanceCounterProvider.CounterInfo counterInfo = counters[keyValuePair.Key];
						counterInfo.CounterId = keyValuePair.Value;
						counters[keyValuePair.Key] = counterInfo;
					}
				}
			}

			// Token: 0x06010A39 RID: 68153 RVA: 0x00661FFC File Offset: 0x006601FC
			private static string RemoveInstancePidFromCounterDefinition(string instance)
			{
				try
				{
					if (!string.IsNullOrEmpty(instance) && instance.EndsWith(")", StringComparison.OrdinalIgnoreCase))
					{
						int num = instance.LastIndexOf('(');
						if (num != -1)
						{
							int num2 = instance.IndexOf('-', num);
							if (num2 != -1 && num2 < instance.Length)
							{
								string text = instance.Remove(num, num2 - num).TrimEnd(new char[] { ')' });
								text = text.Replace('-', '#');
								ULS.SendTraceTag(17309722U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.VerboseEx, "Original Value : {0} -  New Value : {1}", new object[] { instance, text });
								return text;
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17309723U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "Failed parsing Instance Id {0} : {1}", new object[] { instance, ex.Message });
				}
				return instance;
			}

			// Token: 0x06010A3A RID: 68154 RVA: 0x006620F0 File Offset: 0x006602F0
			private static Dictionary<string, int> GetExistingIds(SqlSession session)
			{
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				int num = int.MaxValue;
				do
				{
					using (SPSqlCommand spsqlCommand = new SPSqlCommand())
					{
						spsqlCommand.SetQuery(string.Format(CultureInfo.InvariantCulture, "SELECT TOP({2}) ID, MACHINE, CATEGORY, COUNTER, INSTANCE FROM {0} WHERE ID < {1} ORDER BY ID desc", new object[]
						{
							SPDiagnosticsPerformanceCounterProvider.DefinitionTableName,
							num,
							100000
						}));
						using (SqlDataReader sqlDataReader = session.ExecuteReader(spsqlCommand))
						{
							if (!sqlDataReader.HasRows)
							{
								break;
							}
							while (sqlDataReader.Read())
							{
								num = sqlDataReader.GetInt32(0);
								string @string = sqlDataReader.GetString(1);
								string string2 = sqlDataReader.GetString(2);
								string string3 = sqlDataReader.GetString(3);
								string string4 = sqlDataReader.GetString(4);
								string text = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}\\{2}\\{3}", new object[]
								{
									@string,
									string2,
									string3,
									(string4 == null) ? string.Empty : string4
								});
								dictionary.Add(text.ToUpperInvariant(), num);
							}
						}
					}
				}
				while (dictionary.Count % 100000 == 0);
				SPDiagnosticsPerformanceCounterProvider.CounterCollection.s_LastUpdateCounterIdTimeUtc = DateTime.UtcNow;
				return dictionary;
			}

			// Token: 0x06010A3B RID: 68155 RVA: 0x0066223C File Offset: 0x0066043C
			internal static SPDiagnosticsPerformanceCounterProvider.CounterCollection GetCollection(SPPerformanceCategoryDefinition category, string machine)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append((machine == null) ? "." : machine);
				stringBuilder.Append("\\");
				stringBuilder.Append(category.CategoryName);
				string text = stringBuilder.ToString();
				SPDiagnosticsPerformanceCounterProvider.CounterCollection counterCollection;
				if (machine == null || !SPDiagnosticsPerformanceCounterProvider.CounterCollection.s_Collections.TryGetValue(text, out counterCollection))
				{
					SPDiagnosticsPerformanceCounterProvider.CounterCollection counterCollection2 = SPDiagnosticsPerformanceCounterProvider.CounterCollection.DiscoverInstances(category, machine);
					using (SPDiagnosticsPerformanceCounterProvider.CounterCollection.s_Lock.AcquireWriterLock())
					{
						if (!SPDiagnosticsPerformanceCounterProvider.CounterCollection.s_Collections.TryGetValue(category.CategoryName, out counterCollection))
						{
							counterCollection = counterCollection2;
							if (machine != null)
							{
								SPDiagnosticsPerformanceCounterProvider.CounterCollection.s_Collections[text] = counterCollection;
							}
						}
					}
				}
				return counterCollection;
			}

			// Token: 0x06010A3C RID: 68156 RVA: 0x006622EC File Offset: 0x006604EC
			internal static void InvalidateCollectionCache()
			{
				SPDiagnosticsPerformanceCounterProvider.CounterCollection.s_Collections.Clear();
			}

			// Token: 0x06010A3D RID: 68157 RVA: 0x006622F8 File Offset: 0x006604F8
			private CounterCollection()
			{
			}

			// Token: 0x0400AA67 RID: 43623
			private static SPReaderWriterLock s_Lock = new SPReaderWriterLock("PerfCounterCollectionInit");

			// Token: 0x0400AA68 RID: 43624
			private static SPVolatileCache<string, SPDiagnosticsPerformanceCounterProvider.CounterCollection> s_Collections = new SPVolatileCache<string, SPDiagnosticsPerformanceCounterProvider.CounterCollection>("Performance Counter Collections");

			// Token: 0x0400AA69 RID: 43625
			private static Dictionary<string, int> s_ExistingCounterIds;

			// Token: 0x0400AA6A RID: 43626
			private static DateTime s_LastUpdateCounterIdTimeUtc;
		}
	}
}
