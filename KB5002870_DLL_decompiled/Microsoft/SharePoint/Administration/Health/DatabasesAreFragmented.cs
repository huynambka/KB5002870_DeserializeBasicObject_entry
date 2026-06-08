using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class DatabasesAreFragmented : SPRepairableHealthAnalysisRule
{
	private const string dbInfoStartTime = "DatabasesAreFragmentedStarted";

	private const string dbInfoEndTime = "DatabasesAreFragmentedEnded";

	private const string dbInfoResult = "DatabasesAreFragmentedResult";

	private const string dbInfoError = "DatabasesAreFragmentedError";

	private const string dbInfoLastSuccessTime = "DatabasesAreFragmentedLastSuccess";

	private static readonly Guid killswitchProcessOldestFirst = new Guid("901e31ed-197b-4fa3-9594-8cc2fda4331f");

	private DateTime m_LastDateTime = DateTime.MinValue;

	private string m_LastIndex;

	private string m_Method;

	private int m_Fragmentation;

	private int m_PageSpaceUsed;

	private static Regex s_IndexRegex = new Regex("\\[[0-9A-Za-z_]+\\]\\.\\[[0-9A-Za-z_]+\\] : \\[[0-9A-Za-z_]+\\]", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	public override string Summary => SPResource.GetString("HealthRule_Summary_DatabasesAreDefragmented", new object[0]);

	public override string Explanation => SPResource.GetString("HealthRule_Explanation_DatabasesAreDefragmented", new object[0]);

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_DatabasesAreDefragmented", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)2;

	public override long KnowledgeBaseArticleId => 142686L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)1;
			val.Scope = (SPHealthCheckScope)0;
			val.ServiceType = typeof(SPTimerService);
			val.RepairAutomatically = true;
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException();
		}
		return (SPHealthCheckStatus)1;
	}

	public override SPHealthRepairStatus Repair()
	{
		SPDiagnosticsState state = SPDiagnosticsState.Current;
		ULS.SendTraceTag(3728219u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Scanning all servers for index fragmentation in parallel.");
		SPServerCollection servers = SPFarm.Local.Servers;
		Action<SPServer> body = delegate(SPServer server)
		{
			RepairSPServer(server, state);
		};
		Parallel.ForEach((IEnumerable<SPServer>)servers, body);
		return (SPHealthRepairStatus)0;
	}

	private void LogStartToDatabaseInformation(SPDatabase database)
	{
		try
		{
			if (database is SPContentDatabase)
			{
				SPContentDatabase val = (SPContentDatabase)(object)((database is SPContentDatabase) ? database : null);
				val.SetDatabaseInformation("DatabasesAreFragmentedStarted", DateTime.UtcNow.ToString(CultureInfo.InvariantCulture));
				val.SetDatabaseInformation("DatabasesAreFragmentedResult", "INVALID");
				val.SetDatabaseInformation("DatabasesAreFragmentedError", string.Empty);
			}
		}
		catch (Exception)
		{
			ULS.SendTraceTag(19980897u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Error Logging Index Defrag StartTime to DatabaseInformation Table");
		}
	}

	private void LogEndToDatabaseInformation(SPDatabase database, bool result, string error)
	{
		try
		{
			if (database is SPContentDatabase)
			{
				SPContentDatabase val = (SPContentDatabase)(object)((database is SPContentDatabase) ? database : null);
				val.SetDatabaseInformation("DatabasesAreFragmentedEnded", DateTime.UtcNow.ToString(CultureInfo.InvariantCulture));
				val.SetDatabaseInformation("DatabasesAreFragmentedResult", result.ToString(CultureInfo.InvariantCulture));
				val.SetDatabaseInformation("DatabasesAreFragmentedError", error);
				if (result)
				{
					val.SetDatabaseInformation("DatabasesAreFragmentedLastSuccess", DateTime.UtcNow.ToString(CultureInfo.InvariantCulture));
				}
			}
		}
		catch (Exception)
		{
			ULS.SendTraceTag(19980898u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Error Logging Index Defrag EndTime to DatabaseInformation Table");
		}
	}

	private DateTime GetLastIndexDefragDateTimeUtc(SPDatabase database)
	{
		DateTime result = DateTime.MinValue;
		try
		{
			SPContentDatabase val = (SPContentDatabase)(object)((database is SPContentDatabase) ? database : null);
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				string databaseInformation = val.GetDatabaseInformation("DatabasesAreFragmentedStarted");
				if (databaseInformation != null)
				{
					result = DateTime.Parse(databaseInformation, CultureInfo.InvariantCulture);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36274817u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Error getting last index defrag time for {0}: {1}", new object[2]
			{
				((SPPersistedObject)database).Name,
				ex.ToString()
			});
		}
		return result;
	}

	private void RepairSPServer(SPServer server, SPDiagnosticsState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Expected O, but got Unknown
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		SPAsyncThreadDiagnosticsContext val = new SPAsyncThreadDiagnosticsContext(state);
		try
		{
			SPDatabaseServiceInstanceCollection val2 = new SPDatabaseServiceInstanceCollection(server);
			if (((SPPersistedObjectCollection<SPDatabaseServiceInstance>)(object)val2).Count == 0)
			{
				ULS.SendTraceTag(36480399u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Server {0} does not host DB's, skipping.", new object[1] { ((SPPersistedObject)server).Name });
				return;
			}
			bool flag = false;
			ULS.SendTraceTag(1953135212u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Scanning all databases on {0} for index fragmentation.", new object[1] { ((SPPersistedObject)server).Name });
			foreach (SPDatabaseServiceInstance item in (SPPersistedObjectCollection<SPDatabaseServiceInstance>)(object)val2)
			{
				if (flag)
				{
					break;
				}
				List<string> list = new List<string>();
				List<SPDatabase> list2 = new List<SPDatabase>();
				bool flag2 = !SPKillSwitch.IsActivated(killswitchProcessOldestFirst, "2/19/2018", "killOldestFirstDBProcessingForDefrag");
				foreach (SPDatabase item2 in (SPPersistedObjectCollection<SPDatabase>)(object)item.Databases)
				{
					list2.Add(item2);
				}
				list2 = ((!flag2) ? OrderRandomly(list2) : OrderOldestFirst(list2));
				for (int i = 0; i < 2; i++)
				{
					if (flag)
					{
						break;
					}
					foreach (SPDatabase item3 in list2)
					{
						if (!SPUtility.IsOffPeakTime())
						{
							ULS.SendTraceTag(24666267u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Time is now out of Off Peak window - skipping remaining index defrag for server {0}", new object[1] { ((SPPersistedObject)server).Name });
							flag = true;
							break;
						}
						string text = string.Format(CultureInfo.InvariantCulture, "{0}.{1}.Repair (Server [{2}], Database [{3}])", ((object)this).GetType().Namespace, ((object)this).GetType().Name, ((SPPersistedObject)server).Name, ((SPPersistedObject)item3).Name);
						SPMonitoredScope val3 = new SPMonitoredScope(text, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
						try
						{
							string text2 = string.Empty;
							bool flag3 = true;
							bool flag4 = false;
							if (list.Contains(((SPPersistedObject)item3).Name))
							{
								continue;
							}
							LogStartToDatabaseInformation(item3);
							if ((int)((SPPersistedObject)item3).Status != 0)
							{
								text2 = $"Skipping statistics update of the database {((SPPersistedObject)item3).Name} because it it's status is {((SPPersistedObject)item3).Status}.";
								ULS.SendTraceTag(4994641u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, text2);
								SPDatabaseMaintenanceJobUsageProvider.LogUsage(val3, ((SPPersistedObject)item3).Name, text2, false, "DatabasesAreFragmented", server.IsSqlAzure);
								LogEndToDatabaseInformation(item3, result: false, text2);
								continue;
							}
							SPContentDatabase val4 = (SPContentDatabase)(object)((item3 is SPContentDatabase) ? item3 : null);
							if (!((SPPersistedObject)(object)val4 != (SPPersistedObject)null))
							{
								goto IL_0334;
							}
							if (!SPContentDatabaseLockManager.CanProcessContentDatabase(val4))
							{
								text2 = $"Skipping auto defrag of the database {((SPPersistedObject)val4).Name} because it cannot be processed by a Timer Job.";
								ULS.SendTraceTag(4994642u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, text2);
								SPDatabaseMaintenanceJobUsageProvider.LogUsage(val3, ((SPPersistedObject)item3).Name, text2, false, "DatabasesAreFragmented", server.IsSqlAzure);
								LogEndToDatabaseInformation(item3, result: false, text2);
								continue;
							}
							string empty = string.Empty;
							if (!val4.AcquireUnsafeHighActivityLock("DatabasesAreFragmented", ref empty, "HighActivityLock"))
							{
								text2 = $"Skipping auto defrag of the database {((SPPersistedObject)val4).Name} because it was unable to acquire HighActivityLock. Locking Info: {empty}";
								ULS.SendTraceTag(5326920u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, text2);
								SPDatabaseMaintenanceJobUsageProvider.LogUsage(val3, ((SPPersistedObject)item3).Name, text2, false, "DatabasesAreFragmented", server.IsSqlAzure);
								LogEndToDatabaseInformation(item3, result: false, text2);
								continue;
							}
							flag4 = true;
							goto IL_0334;
							IL_0334:
							ULS.SendTraceTag(1953135213u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Scanning the database, {0}, for index fragmentation.", new object[1] { ((SPPersistedObject)item3).Name });
							try
							{
								bool flag5 = false;
								try
								{
									flag5 = SPDiagnosticsProvider.DatabaseObjectExists("proc_DefragmentIndices", 'P', item3.SqlSession);
								}
								catch (SqlException ex)
								{
									text2 = $"Skipping auto defrag of the database {((SPPersistedObject)item3).Name} because of a sql error: {ex.Message}.";
									ULS.SendTraceTag(1718368122u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, text2);
								}
								if (!flag5)
								{
									continue;
								}
								if ((int)((SPPersistedObject)item3).Status != 0)
								{
									text2 = $"Skipping auto defrag of the database {((SPPersistedObject)item3).Name} because it it's status is {((SPPersistedObject)item3).Status}.";
									ULS.SendTraceTag(1684171825u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, text2);
									SPDatabaseMaintenanceJobUsageProvider.LogUsage(val3, ((SPPersistedObject)item3).Name, text2, false, "DatabasesAreFragmented", server.IsSqlAzure);
									LogEndToDatabaseInformation(item3, result: false, text2);
									continue;
								}
								SPSqlCommand val5 = SPStoredProceduresContent.proc_DefragmentIndices();
								try
								{
									item3.SqlSession.ExecuteNonQuery(SPSqlCommand.op_Implicit(val5), (SqlInfoMessageEventHandler)HandleInfoMessage);
								}
								finally
								{
									((IDisposable)val5)?.Dispose();
								}
								list.Add(((SPPersistedObject)item3).Name);
							}
							catch (Exception ex2)
							{
								text2 = $"An error occured while scanning the database, {((SPPersistedObject)item3).Name}, for index fragmentation: {ex2.ToString()} ";
								flag3 = false;
								ULS.SendExceptionTag(946238073u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, ex2, text2, new object[0]);
							}
							finally
							{
								if (flag4)
								{
									try
									{
										if (val4.SupportsUpdateDatabaseDefaultOptions)
										{
											SPSqlCommand val6 = SPStoredProceduresContent.proc_UpdateDatabaseDefaultOptions();
											try
											{
												item3.SqlSession.ExecuteNonQuery(SPSqlCommand.op_Implicit(val6));
											}
											finally
											{
												((IDisposable)val6)?.Dispose();
											}
										}
									}
									catch (Exception ex3)
									{
										text2 = string.Format(CultureInfo.InvariantCulture, "An error occured while performing Post Rebuild Update to the database {0}: {1}", new object[2]
										{
											((SPPersistedObject)item3).Name,
											ex3.ToString()
										});
										flag3 = false;
										ULS.SendExceptionTag(19944914u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, ex3, text2, new object[0]);
									}
									val4.ReleaseUnsafeHighActivityLock("DatabasesAreFragmented", "HighActivityLock");
								}
								SPDatabaseMaintenanceJobUsageProvider.LogUsage(val3, ((SPPersistedObject)item3).Name, text2, flag3, "DatabasesAreFragmented", server.IsSqlAzure);
								LogEndToDatabaseInformation(item3, flag3, text2);
							}
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
				}
			}
		}
		catch (Exception ex4)
		{
			ULS.SendExceptionTag(3728222u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, ex4, "An error occured while enumerating SPDatabaseServiceInstance for index fragmentation: ", new object[1] { ex4.ToString() });
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static List<T> OrderRandomly<T>(List<T> items)
	{
		Random random = new Random();
		List<T> list = new List<T>(items);
		List<T> list2 = new List<T>();
		while (list.Count > 0)
		{
			int index = random.Next(list.Count);
			list2.Add(list[index]);
			list.RemoveAt(index);
		}
		return list2;
	}

	private List<SPDatabase> OrderOldestFirst(List<SPDatabase> databases)
	{
		foreach (SPDatabase database in databases)
		{
			database.LastIndexDefragDateTimeUtc = GetLastIndexDefragDateTimeUtc(database);
		}
		return databases.OrderBy((SPDatabase o) => o.LastIndexDefragDateTimeUtc).ToList();
	}

	private void HandleInfoMessage(object sender, SqlInfoMessageEventArgs ea)
	{
		try
		{
			string text = "[unknown]";
			string text2 = "[unknown]";
			if (sender is SqlConnection sqlConnection)
			{
				text = sqlConnection.DataSource;
				text2 = sqlConnection.Database;
			}
			foreach (SqlError error in ea.Errors)
			{
				if (error.Number != 0)
				{
					continue;
				}
				int num;
				if (error.Message.IndexOf("is now being defragmented.", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					DateTime dateTimeFromMessage = GetDateTimeFromMessage(error.Message);
					string indexNameFromMessage = GetIndexNameFromMessage(error.Message);
					if (dateTimeFromMessage != DateTime.MinValue)
					{
						m_LastDateTime = dateTimeFromMessage;
						m_LastIndex = indexNameFromMessage;
						m_Method = "[unknown]";
						m_Fragmentation = 0;
						m_PageSpaceUsed = 0;
					}
				}
				else if (error.Message.IndexOf("defragmention succeeded.", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					DateTime dateTimeFromMessage2 = GetDateTimeFromMessage(error.Message);
					string indexNameFromMessage2 = GetIndexNameFromMessage(error.Message);
					if (dateTimeFromMessage2 != DateTime.MinValue)
					{
						if (indexNameFromMessage2 == m_LastIndex)
						{
							ULS.SendTraceTag(4263936u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Health.DatabasesAreFragmented.Repair.HandleInfoMessage: [{0}], [{1}], {2}, {3} msec, {4} fragmentation%, {5} page space used %, {6}", new object[7]
							{
								text,
								text2,
								indexNameFromMessage2,
								dateTimeFromMessage2.Subtract(m_LastDateTime).TotalMilliseconds,
								m_Fragmentation,
								m_PageSpaceUsed,
								m_Method
							});
						}
						else
						{
							ULS.SendTraceTag(4263937u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Health.DatabasesAreFragmented.Repair.HandleInfoMessage: Index mismatch: last [{0}], current [{1}]", new object[2] { m_LastIndex, indexNameFromMessage2 });
						}
					}
				}
				else if ((num = error.Message.IndexOf(" fragmentation is ", StringComparison.OrdinalIgnoreCase)) >= 0)
				{
					string indexNameFromMessage3 = GetIndexNameFromMessage(error.Message);
					if (indexNameFromMessage3 == m_LastIndex)
					{
						int num2 = num + 18;
						int num3 = error.Message.IndexOf("percent", StringComparison.OrdinalIgnoreCase);
						if (!int.TryParse(error.Message.Substring(num2, num3 - num2), out m_Fragmentation))
						{
							ULS.SendTraceTag(4797907u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Health.DatabasesAreFragmented.Repair.HandleInfoMessage: Unable to parse fragmentation percentage: [{0}]", new object[1] { error.Message });
						}
					}
					else
					{
						ULS.SendTraceTag(4797908u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Health.DatabasesAreFragmented.Repair.HandleInfoMessage: Index mismatch: last [{0}], current [{1}]", new object[2] { m_LastIndex, indexNameFromMessage3 });
					}
				}
				else if ((num = error.Message.IndexOf(" page space used is ", StringComparison.OrdinalIgnoreCase)) >= 0)
				{
					string indexNameFromMessage4 = GetIndexNameFromMessage(error.Message);
					if (indexNameFromMessage4 == m_LastIndex)
					{
						int num4 = num + 20;
						int num5 = error.Message.IndexOf("percent", StringComparison.OrdinalIgnoreCase);
						if (!int.TryParse(error.Message.Substring(num4, num5 - num4), out m_PageSpaceUsed))
						{
							ULS.SendTraceTag(4797909u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Health.DatabasesAreFragmented.Repair.HandleInfoMessage: Unable to parse page space used percentage: [{0}]", new object[1] { error.Message });
						}
					}
					else
					{
						ULS.SendTraceTag(4797910u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Health.DatabasesAreFragmented.Repair.HandleInfoMessage: Index mismatch: last [{0}], current [{1}]", new object[2] { m_LastIndex, indexNameFromMessage4 });
					}
				}
				else if ((num = error.Message.IndexOf(" method: ", StringComparison.OrdinalIgnoreCase)) >= 0)
				{
					string indexNameFromMessage5 = GetIndexNameFromMessage(error.Message);
					if (indexNameFromMessage5 == m_LastIndex)
					{
						m_Method = error.Message.Substring(num + 9);
						continue;
					}
					ULS.SendTraceTag(4797911u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Health.DatabasesAreFragmented.Repair.HandleInfoMessage: Index mismatch: last [{0}], current [{1}]", new object[2] { m_LastIndex, indexNameFromMessage5 });
				}
				else
				{
					ULS.SendTraceTag(36508946u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "Health.DatabasesAreFragmented.Repair.HandleInfoMessage: {0}", new object[1] { error.Message });
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4263938u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Exception thrown inside Health.DatabasesAreFragmented.Repair.HandleInfoMessage: {0}", new object[1] { ex.ToString() });
		}
	}

	private static DateTime GetDateTimeFromMessage(string message)
	{
		string[] array = message.Split(' ');
		if (array.Length > 0)
		{
			string s = array[0].Trim(':');
			if (DateTime.TryParse(s, CultureInfo.InvariantCulture.DateTimeFormat, DateTimeStyles.AssumeUniversal, out var result))
			{
				return result;
			}
		}
		ULS.SendTraceTag(4263939u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Health.DatabasesAreFragmented.Repair.HandleInfoMessage: unable to parse DateTime stamp: [{0}]", new object[1] { message });
		return DateTime.MinValue;
	}

	private static string GetIndexNameFromMessage(string message)
	{
		MatchCollection matchCollection = s_IndexRegex.Matches(message);
		if (matchCollection.Count == 1)
		{
			return matchCollection[0].Value;
		}
		ULS.SendTraceTag(4263940u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)10, "Health.DatabasesAreFragmented.Repair.HandleInfoMessage: unable to parse Index name: [{0}]", new object[1] { message });
		return null;
	}
}
