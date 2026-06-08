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

namespace Microsoft.SharePoint.Diagnostics;

[Guid("719509DF-B5E7-457c-9618-6972B1B9929A")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPDiagnosticsPerformanceCounterProvider : SPDiagnosticsProvider
{
	internal struct CounterInfo
	{
		public string InstanceName;

		public int CounterId;

		public CounterInfo(string normalizedInstanceName, int counterId)
		{
			InstanceName = normalizedInstanceName;
			CounterId = counterId;
		}
	}

	internal class CounterCollection : Dictionary<SPSystemPerformanceCounterMonitor, CounterInfo>
	{
		private static SPReaderWriterLock s_Lock = new SPReaderWriterLock("PerfCounterCollectionInit");

		private static SPVolatileCache<string, CounterCollection> s_Collections = new SPVolatileCache<string, CounterCollection>("Performance Counter Collections");

		private static Dictionary<string, int> s_ExistingCounterIds;

		private static DateTime s_LastUpdateCounterIdTimeUtc;

		private static CounterCollection DiscoverInstances(SPPerformanceCategoryDefinition categoryDefinition, string machine)
		{
			CounterCollection counters = new CounterCollection();
			string localizedCategoryName = categoryDefinition.LocalizedCategoryName;
			SPGeneralPerformanceCategoryDefinition sPGeneralPerformanceCategoryDefinition = categoryDefinition as SPGeneralPerformanceCategoryDefinition;
			if (sPGeneralPerformanceCategoryDefinition.MonitorAllInstances)
			{
				foreach (string counterName in sPGeneralPerformanceCategoryDefinition.CounterNames)
				{
					SPPerformanceCounterMonitorInternal.Create(string.IsNullOrEmpty(machine) ? Environment.MachineName : machine, sPGeneralPerformanceCategoryDefinition.CategoryName, counterName, "*");
				}
			}
			SPPerformanceCounterCategory sPPerformanceCounterCategory = new SPPerformanceCounterCategory(localizedCategoryName, machine);
			if (sPPerformanceCounterCategory.CategoryType == PerformanceCounterCategoryType.SingleInstance)
			{
				AddAllCountersForInstance(categoryDefinition, sPPerformanceCounterCategory, null, ref counters);
			}
			else if (sPPerformanceCounterCategory.CategoryType == PerformanceCounterCategoryType.MultiInstance)
			{
				foreach (string instanceName in sPPerformanceCounterCategory.GetInstanceNames())
				{
					if (categoryDefinition.ShouldMonitorInstance(instanceName))
					{
						AddAllCountersForInstance(categoryDefinition, sPPerformanceCounterCategory, instanceName, ref counters);
					}
				}
			}
			InitializeCounterIds(categoryDefinition, ref counters);
			return counters;
		}

		private static void AddAllCountersForInstance(SPPerformanceCategoryDefinition categoryDefinition, SPPerformanceCounterCategory category, string instanceName, ref CounterCollection retval)
		{
			foreach (string counterName in categoryDefinition.CounterNames)
			{
				string text = (PdhLocalizationNameHelper.IsSystemUseEnglishName() ? counterName : PdhLocalizationNameHelper.EnglishNameToLocalizationName(counterName));
				if (category.CounterExists(text))
				{
					SPSystemPerformanceCounterMonitor sPSystemPerformanceCounterMonitor = new SPSystemPerformanceCounterMonitor(category.MachineName, categoryDefinition.CategoryName, counterName, instanceName);
					ULS.SendTraceTag(19178005u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Collecting Category : {0}, CounterName : {1}, InstanceName : {2} ; Possible Error : {3}", categoryDefinition.CategoryName, counterName, instanceName, sPSystemPerformanceCounterMonitor.CounterError);
					retval[sPSystemPerformanceCounterMonitor] = new CounterInfo(instanceName, 0);
				}
				else
				{
					ULS.SendTraceTag(19178006u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Could not find {0} in the catagories list", text);
				}
			}
		}

		private static void InitializeCounterIds(SPPerformanceCategoryDefinition category, ref CounterCollection counters)
		{
			using SPSqlCommand sPSqlCommand = new SPSqlCommand();
			sPSqlCommand.SetStoredProcedure("[dbo].[" + CounterDefinitionEnsureProcName + ']');
			SqlParameter sqlParameter = sPSqlCommand.Parameters.Add(new SqlParameter("@NewId", SqlDbType.Int));
			sqlParameter.Direction = ParameterDirection.Output;
			SqlParameter sqlParameter2 = sPSqlCommand.Parameters.Add(new SqlParameter("@MachineName", SqlDbType.NVarChar, SPConstants.ServerAddressMaxLength));
			SqlParameter sqlParameter3 = sPSqlCommand.Parameters.Add(new SqlParameter("@Category", SqlDbType.NVarChar, 1024));
			SqlParameter sqlParameter4 = sPSqlCommand.Parameters.Add(new SqlParameter("@Counter", SqlDbType.NVarChar, 1024));
			SqlParameter sqlParameter5 = sPSqlCommand.Parameters.Add(new SqlParameter("@Instance", SqlDbType.NVarChar, 1024));
			SqlSession sqlSession = ((SPDiagnosticsPerformanceCounterProvider)category.m_ContainingObject).SqlSession;
			Dictionary<SPSystemPerformanceCounterMonitor, int> dictionary = new Dictionary<SPSystemPerformanceCounterMonitor, int>();
			if (s_ExistingCounterIds == null || DateTime.UtcNow.AddMinutes(-10.0) > s_LastUpdateCounterIdTimeUtc)
			{
				s_ExistingCounterIds = GetExistingIds(sqlSession);
			}
			foreach (SPSystemPerformanceCounterMonitor key2 in counters.Keys)
			{
				sqlParameter2.Value = key2.Computer;
				sqlParameter3.Value = key2.Category;
				sqlParameter4.Value = key2.Counter;
				sqlParameter5.Value = RemoveInstancePidFromCounterDefinition(key2.Instance);
				string key = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}\\{2}\\{3}", sqlParameter2.Value, sqlParameter3.Value, sqlParameter4.Value, (sqlParameter5.Value == null) ? string.Empty : sqlParameter5.Value).ToUpperInvariant();
				if (s_ExistingCounterIds.ContainsKey(key))
				{
					dictionary[key2] = s_ExistingCounterIds[key];
					continue;
				}
				sqlSession.ExecuteNonQuery(sPSqlCommand);
				dictionary[key2] = (int)sqlParameter.Value;
				s_ExistingCounterIds[key] = (int)sqlParameter.Value;
			}
			foreach (KeyValuePair<SPSystemPerformanceCounterMonitor, int> item in dictionary)
			{
				CounterInfo value = counters[item.Key];
				value.CounterId = item.Value;
				counters[item.Key] = value;
			}
		}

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
							string text = instance.Remove(num, num2 - num).TrimEnd(')');
							text = text.Replace('-', '#');
							ULS.SendTraceTag(17309722u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.VerboseEx, "Original Value : {0} -  New Value : {1}", instance, text);
							return text;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17309723u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Unexpected, "Failed parsing Instance Id {0} : {1}", instance, ex.Message);
			}
			return instance;
		}

		private static Dictionary<string, int> GetExistingIds(SqlSession session)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			int num = int.MaxValue;
			do
			{
				using SPSqlCommand sPSqlCommand = new SPSqlCommand();
				sPSqlCommand.SetQuery(string.Format(CultureInfo.InvariantCulture, "SELECT TOP({2}) ID, MACHINE, CATEGORY, COUNTER, INSTANCE FROM {0} WHERE ID < {1} ORDER BY ID desc", new object[3] { DefinitionTableName, num, 100000 }));
				using SqlDataReader sqlDataReader = session.ExecuteReader(sPSqlCommand);
				if (!sqlDataReader.HasRows)
				{
					break;
				}
				while (sqlDataReader.Read())
				{
					num = sqlDataReader.GetInt32(0);
					string text = sqlDataReader.GetString(1);
					string text2 = sqlDataReader.GetString(2);
					string text3 = sqlDataReader.GetString(3);
					string text4 = sqlDataReader.GetString(4);
					string text5 = string.Format(CultureInfo.InvariantCulture, "{0}\\{1}\\{2}\\{3}", text, text2, text3, (text4 == null) ? string.Empty : text4);
					dictionary.Add(text5.ToUpperInvariant(), num);
				}
				continue;
			}
			while (dictionary.Count % 100000 == 0);
			s_LastUpdateCounterIdTimeUtc = DateTime.UtcNow;
			return dictionary;
		}

		internal static CounterCollection GetCollection(SPPerformanceCategoryDefinition category, string machine)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append((machine == null) ? "." : machine);
			stringBuilder.Append("\\");
			stringBuilder.Append(category.CategoryName);
			string key = stringBuilder.ToString();
			if (machine == null || !s_Collections.TryGetValue(key, out var retval))
			{
				CounterCollection counterCollection = DiscoverInstances(category, machine);
				using (s_Lock.AcquireWriterLock())
				{
					if (!s_Collections.TryGetValue(category.CategoryName, out retval))
					{
						retval = counterCollection;
						if (machine != null)
						{
							s_Collections[key] = retval;
						}
					}
				}
			}
			return retval;
		}

		internal static void InvalidateCollectionCache()
		{
			s_Collections.Clear();
		}

		private CounterCollection()
		{
		}
	}

	[Persisted]
	protected List<SPPerformanceCategoryDefinition> m_Categories;

	private static string s_TableName = "PerformanceCounters";

	private static SPReaderWriterLock s_ProvisioningLock = new SPReaderWriterLock("Diagnostic Provider Provision");

	internal SPBulkUsageDBProcessor m_BulkProcessor;

	protected static object s_CounterCollectionLock = new object();

	public override string TableName => s_TableName;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			List<SPColumnDefinition> list = new List<SPColumnDefinition>();
			list.Add(new SPColumnDefinition("CounterId", SqlDbType.Int));
			list.Add(new SPColumnDefinition("Value", SqlDbType.Float));
			list.Add(new SPColumnDefinition("ProcessId", SqlDbType.Int));
			return list;
		}
	}

	public IList<SPPerformanceCategoryDefinition> Categories => new ReadOnlyCollection<SPPerformanceCategoryDefinition>(m_Categories);

	protected static string DefinitionTableName => s_TableName + "Definitions";

	protected internal static string CounterDefinitionEnsureProcName => "proc_Ensure" + DefinitionTableName;

	public SPDiagnosticsPerformanceCounterProvider()
	{
	}

	protected SPDiagnosticsPerformanceCounterProvider(string title, string name, string schedule, SPService service, SPJobLockType lockType)
		: base(title, name, schedule, service, lockType)
	{
	}

	public virtual void AddPerformanceCategory(SPPerformanceCategoryDefinition defintion)
	{
		defintion.ProviderName = Name;
		m_Categories.Add(defintion);
	}

	internal SPPerformanceCategoryDefinition GetCategoryDefinition(string category)
	{
		SPPerformanceCategoryDefinition result = null;
		foreach (SPPerformanceCategoryDefinition category2 in m_Categories)
		{
			if (category2.CategoryName.Equals(category, StringComparison.OrdinalIgnoreCase))
			{
				result = category2;
				break;
			}
		}
		return result;
	}

	public override void OnProvisioning()
	{
		using (s_ProvisioningLock.AcquireWriterLock())
		{
			CreateHelperTable(DefinitionTableName, new SPColumnDefinition[5]
			{
				new SPColumnDefinition("Id", SqlDbType.Int),
				new SPColumnDefinition("Machine", SqlDbType.NVarChar, SPConstants.ServerAddressMaxLength),
				new SPColumnDefinition("Category", SqlDbType.NVarChar, 1024),
				new SPColumnDefinition("Counter", SqlDbType.NVarChar, 1024),
				new SPColumnDefinition("Instance", SqlDbType.NVarChar, 1024)
			});
			CreateHelperIndex(DefinitionTableName, "CX_" + DefinitionTableName, new List<SPColumnDefinition>
			{
				new SPColumnDefinition("Id", SqlDbType.Int)
			}, isClustered: true);
			CreateHelperIndex(DefinitionTableName, "IX_" + DefinitionTableName, new List<SPColumnDefinition>
			{
				new SPColumnDefinition("Machine", SqlDbType.NVarChar, SPConstants.ServerAddressMaxLength),
				new SPColumnDefinition("Category", SqlDbType.NVarChar, 1024),
				new SPColumnDefinition("Counter", SqlDbType.NVarChar, 1024),
				new SPColumnDefinition("Instance", SqlDbType.NVarChar, 1024),
				new SPColumnDefinition("Id", SqlDbType.Int)
			}, isClustered: false);
			SqlParameter sqlParameter = new SqlParameter("NewId", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.Output;
			SqlParameter sqlParameter2 = new SqlParameter("Instance", SqlDbType.NVarChar, 1024);
			sqlParameter2.IsNullable = true;
			CreateStoredProcedure(CounterDefinitionEnsureProcName, new SqlParameter[5]
			{
				sqlParameter,
				new SqlParameter("MachineName", SqlDbType.NVarChar, SPConstants.ServerAddressMaxLength),
				new SqlParameter("Category", SqlDbType.NVarChar, 1024),
				new SqlParameter("Counter", SqlDbType.NVarChar, 1024),
				sqlParameter2
			}, string.Format(CultureInfo.InvariantCulture, "\r\nAS\r\nBEGIN\r\n    SET NOCOUNT ON\r\n\t\r\n    SELECT \r\n        @NewId = Id \r\n    FROM\r\n        [dbo].[{0}] \r\n    WHERE\r\n        Machine = @MachineName AND \r\n        Category = @Category AND \r\n        Counter = @Counter AND \r\n        1 =     CASE \r\n                WHEN @Instance IS NULL \r\n                THEN\r\n                    CASE WHEN Instance IS NULL THEN 1 ELSE 0 END\r\n                ELSE\r\n                    CASE WHEN @Instance = Instance THEN 1 ELSE 0 END\r\n                END\r\n            \r\n\r\n    IF (@@ROWCOUNT = 0)\r\n    BEGIN\r\n        BEGIN TRAN\r\n        SELECT \r\n            @NewId = Id \r\n        FROM\r\n            [dbo].[{0}] WITH (TABLOCKX)\r\n        WHERE\r\n            Machine = @MachineName AND \r\n            Category = @Category AND \r\n            Counter = @Counter AND \r\n            1 =     CASE \r\n                    WHEN @Instance IS NULL \r\n                    THEN\r\n                        CASE WHEN Instance IS NULL THEN 1 ELSE 0 END\r\n                    ELSE\r\n                        CASE WHEN @Instance = Instance THEN 1 ELSE 0 END\r\n                    END\r\n                \r\n\r\n        IF (@@ROWCOUNT = 0)\r\n        BEGIN\r\n            SELECT TOP 1 \r\n                @NewId = Id + 1 \r\n            FROM\r\n                [dbo].[{0}]\r\n            ORDER BY Id DESC\r\n\r\n            IF (@NewId IS NULL) SET @NewId = 1\r\n\r\n            INSERT INTO [dbo].[{0}]\r\n               ([Id]\r\n               ,[Machine]\r\n               ,[Category]\r\n               ,[Counter]\r\n               ,[Instance])\r\n            VALUES\r\n               (@NewId,\r\n                @MachineName,\r\n                @Category,\r\n                @Counter,\r\n                @Instance)\r\n        END\r\n        COMMIT TRAN\r\n    END\r\nEND", new object[1] { DefinitionTableName }));
		}
	}

	public override void OnUnprovisioning()
	{
		lock (s_ProvisioningLock)
		{
			string definitionTableName = DefinitionTableName;
			DropHelperTable(definitionTableName);
			string counterDefinitionEnsureProcName = CounterDefinitionEnsureProcName;
			DropStoredProcedure(counterDefinitionEnsureProcName);
		}
	}

	protected virtual void CollectCounter(SPPerformanceCategoryDefinition category, string machine)
	{
		CounterCollection collection = CounterCollection.GetCollection(category, machine);
		foreach (KeyValuePair<SPSystemPerformanceCounterMonitor, CounterInfo> item in collection)
		{
			try
			{
				_ = string.Empty;
				object value = item.Key.Value;
				if (string.IsNullOrEmpty(item.Key.CounterError))
				{
					int num = ExtractPidFromSPCounter(item.Key.Instance);
					m_BulkProcessor.WriteToCache(DateTime.UtcNow, Columns, item.Key.Computer, item.Value.CounterId, value, num);
				}
				else
				{
					ULS.SendTraceTag(942963001u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Error collecting perfmon counter {0}.  {1}", item.Key.Name, item.Key.CounterError);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19178004u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Exception thrown Collecting Counter : {0}", ex.Message);
				throw ex;
			}
		}
	}

	private int ExtractPidFromSPCounter(string instance)
	{
		int result = 0;
		if (!string.IsNullOrEmpty(instance))
		{
			try
			{
				if (instance.EndsWith(")", StringComparison.Ordinal))
				{
					int num = instance.LastIndexOf('(') + 1;
					if (num != 0)
					{
						int num2 = instance.IndexOf('-', num);
						if (num2 != -1 && num2 < instance.Length)
						{
							string value = instance.Substring(num, num2 - num);
							result = Convert.ToInt32(value, 16);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17671128u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed extracting Pid from Counter {0} : {1}", instance, ex.Message);
			}
		}
		return result;
	}

	public virtual void AddCounter(string category, string counter)
	{
		AddCounter(category, counter, addAllInstances: false);
	}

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
		SPPerformanceCategoryDefinition categoryDefinition = GetCategoryDefinition(category);
		if (categoryDefinition != null)
		{
			if (!categoryDefinition.ContainsCounter(counter))
			{
				categoryDefinition.CounterNames.Add(counter);
				ULS.SendTraceTag(1701984050u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Add counter {0}\\{1} to SPDiagnosticsPerformanceCounterProvider", category, counter);
			}
			if (addAllInstances)
			{
				if (!(categoryDefinition is SPGeneralPerformanceCategoryDefinition sPGeneralPerformanceCategoryDefinition))
				{
					throw new InvalidOperationException("The definition doesn't support add all instances");
				}
				sPGeneralPerformanceCategoryDefinition.MonitorAllInstances = true;
			}
		}
		else
		{
			SPGeneralPerformanceCategoryDefinition defintion = new SPGeneralPerformanceCategoryDefinition(category, new List<string> { counter }, addAllInstances);
			AddPerformanceCategory(defintion);
		}
	}

	public virtual void AddInstance(string category, string instance)
	{
		AddInstance(category, null, instance);
	}

	public virtual void AddInstance(string category, string counter, string instance)
	{
		if (string.IsNullOrEmpty(category))
		{
			throw new ArgumentNullException("category");
		}
		SPPerformanceCategoryDefinition categoryDefinition = GetCategoryDefinition(category);
		if (categoryDefinition != null)
		{
			if (counter != null && !categoryDefinition.ContainsCounter(counter))
			{
				categoryDefinition.CounterNames.Add(counter);
				ULS.SendTraceTag(1647864162u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "Add throttle counter {0}\\{1}\\{2} to SPDiagnosticsPerformanceCounterProvider", category, counter, instance);
			}
			if (!categoryDefinition.ShouldMonitorInstance(instance) && instance != "PROCESS_NAME" && instance != "IISSITE_NAME")
			{
				categoryDefinition.AddInstance(instance);
			}
		}
		else
		{
			SPGeneralPerformanceCategoryDefinition sPGeneralPerformanceCategoryDefinition = new SPGeneralPerformanceCategoryDefinition(category, (counter == null) ? new List<string>() : new List<string> { counter });
			AddPerformanceCategory(sPGeneralPerformanceCategoryDefinition);
			if (!string.IsNullOrEmpty(instance) && !sPGeneralPerformanceCategoryDefinition.ShouldMonitorInstance(instance) && instance != "PROCESS_NAME" && instance != "IISSITE_NAME")
			{
				sPGeneralPerformanceCategoryDefinition.AddInstance(instance);
			}
		}
	}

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
		SPPerformanceCategoryDefinition categoryDefinition = GetCategoryDefinition(category);
		if (categoryDefinition != null && categoryDefinition.ShouldMonitorInstance(instance))
		{
			categoryDefinition.RemoveInstance(instance);
		}
	}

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
		GetCategoryDefinition(category)?.RemoveCounter(counter);
	}

	public virtual void RemovePerformanceCounterCategory(string category)
	{
		List<SPPerformanceCategoryDefinition> list = new List<SPPerformanceCategoryDefinition>();
		foreach (SPPerformanceCategoryDefinition category2 in m_Categories)
		{
			if (!category2.CategoryName.Equals(category, StringComparison.OrdinalIgnoreCase))
			{
				list.Add(category2);
			}
		}
		m_Categories = list;
	}

	internal static void AddCounterToDiagnosticProvider(SPDiagnosticsPerformanceCounterProvider provider, SPPerformanceMonitorCreationData creationData)
	{
		if (!(provider == null))
		{
			provider.AddInstance(creationData.Category, creationData.Counter, creationData.Instance);
		}
	}
}
