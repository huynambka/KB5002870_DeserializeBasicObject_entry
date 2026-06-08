using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("81a0d9e6-4c81-40d4-9cd3-b77aea1752a4")]
internal sealed class QueryLogJobDefinition : SPJobDefinition
{
	private static readonly string ScheduleString = "every 15 minutes between 0 and 59";

	private static readonly string LogPrefix = "Query logging job: ";

	private static readonly string QueryLogJobDefinitionName = StringResourceManager.GetInvariantCultureString(LocStringId.QueryLogJobDefinition_Title);

	private static readonly Guid CleanupUsersKillSwitch = new Guid("E4CB9B6B-48B1-40B4-8104-6F1EC181B0B0");

	public override string DisplayName => StringResourceManager.GetString(LocStringId.QueryLogJobDefinition_Title);

	public override string Description => StringResourceManager.GetString(LocStringId.QueryLogJobDefinition_Description);

	public QueryLogJobDefinition()
	{
	}

	internal QueryLogJobDefinition(SearchService service)
		: base(QueryLogJobDefinitionName, (SPService)(object)service, (SPServer)null, (SPJobLockType)2)
	{
		((SPJobDefinition)this).Schedule = SPSchedule.FromString(ScheduleString);
	}

	public override void Provision()
	{
		ULS.SendTraceTag(1684694583u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Provision QueryLogJob: Begin ({0}).", ((SPJobDefinition)this).IsDisabled ? "Disabled" : "Enabled");
		if (((SPJobDefinition)this).IsDisabled)
		{
			((SPJobDefinition)this).IsDisabled = false;
			((SPPersistedObject)this).Update();
		}
		ULS.SendTraceTag(1684694584u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Provision QueryLogJob: End.");
	}

	public override void Unprovision()
	{
		if (!((SPJobDefinition)this).IsDisabled)
		{
			((SPJobDefinition)this).IsDisabled = true;
			((SPPersistedObject)this).Update();
		}
	}

	public override void Execute(Guid targetInstanceId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1684694585u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "Beginning execution.");
		if ((int)((SPPersistedObject)this).Status != 0 || (int)((SPPersistedObject)((SPJobDefinition)this).Service).Status != 0)
		{
			return;
		}
		try
		{
			foreach (SearchServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
			{
				try
				{
					if ((SPPersistedObject)(object)item == (SPPersistedObject)null)
					{
						continue;
					}
					if (item.RestoreIsRunning)
					{
						ULS.SendTraceTag(2451591u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "Skipping application '{0}', because application restore is in progress.", ((SPPersistedObject)item).Name);
						continue;
					}
					QueryLogSettings queryLogSettings = new QueryLogSettings(item);
					if ((SPPersistedObject)(object)item.SearchAdminDatabase == (SPPersistedObject)null)
					{
						ULS.SendTraceTag(1684694832u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "Admin DB is null in application '{0}'", ((SPPersistedObject)item).Name);
						continue;
					}
					if ((int)((SPPersistedObject)item).Status != 0 || (int)((SPPersistedObject)item.SearchAdminDatabase).Status != 0)
					{
						ULS.SendTraceTag(1684694833u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "Skipping application '{0}' because application status is '{1}' and search administration database status is '{2}'", ((SPPersistedObject)item).Name, ((object)((SPPersistedObject)item).Status).ToString(), ((object)((SPPersistedObject)item.SearchAdminDatabase).Status).ToString());
						continue;
					}
					if (!item.QueryLoggingEnabled)
					{
						ULS.SendTraceTag(1684694834u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "Skipping application '{0}' because query logging disabled", ((SPPersistedObject)item).Name);
						continue;
					}
					bool flag = false;
					DateTime dateTime = item.LastQLogCleanupTime.AddDays(1.0);
					DateTime dateTime2 = item.LastQLogCleanupTime;
					if (dateTime < DateTime.UtcNow)
					{
						flag = true;
						item.LastQLogCleanupTime = DateTime.UtcNow;
						((SPPersistedObject)item).Update();
						ULS.SendTraceTag(897411u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "QLog clean up scheduled for '{0}'", ((SPPersistedObject)item).Name);
					}
					if (flag)
					{
						foreach (LinksStore item2 in (IEnumerable<LinksStore>)item.LinksStores)
						{
							SqlSession sqlSession = item2.Database.SqlSession;
							using (SqlCommand sqlCommand = new SqlCommand("proc_MSS_QLog_Cleanup"))
							{
								sqlCommand.CommandType = CommandType.StoredProcedure;
								sqlCommand.Parameters.Add("@Days", SqlDbType.Int).Value = queryLogSettings.CleanupDays;
								sqlCommand.CommandTimeout = 86400;
								sqlSession.ExecuteNonQuery(sqlCommand);
							}
							if (!SPKillSwitch.IsActivated(CleanupUsersKillSwitch, "02/20/2018", "TWSCleanupUsersKillSwitch"))
							{
								if (dateTime2 == DateTime.MinValue)
								{
									dateTime2 = DateTime.UtcNow.AddDays(-365.0);
								}
								using SqlCommand sqlCommand2 = new SqlCommand("proc_MSS_QLog_Cleanup_Users");
								sqlCommand2.CommandType = CommandType.StoredProcedure;
								sqlCommand2.Parameters.Add("@LastCleanupTime", SqlDbType.DateTime).Value = dateTime2.AddHours(-1.0);
								sqlCommand2.Parameters.Add("@Days", SqlDbType.Int).Value = 30;
								sqlCommand2.CommandTimeout = 86400;
								sqlSession.ExecuteNonQuery(sqlCommand2);
							}
						}
					}
					QueryLogProcessor queryLogProcessor = new QueryLogProcessor(item);
					queryLogProcessor.ProcessRawQueryLogs();
					DateTime lastPatchBasePageImpressionsTime = item.LastPatchBasePageImpressionsTime;
					DateTime utcNow = DateTime.UtcNow;
					if (!(lastPatchBasePageImpressionsTime.AddDays(1.0) < utcNow))
					{
						continue;
					}
					DateTime dateTime3 = ((lastPatchBasePageImpressionsTime < utcNow.AddDays(-queryLogSettings.CleanupDays)) ? utcNow.AddDays(-queryLogSettings.CleanupDays) : lastPatchBasePageImpressionsTime.AddHours(-1.0));
					ULS.SendTraceTag(2487872u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, LogPrefix + "Starting patching base page impressions from {0} for '{1}'", dateTime3, ((SPPersistedObject)item).Name);
					foreach (LinksStore item3 in (IEnumerable<LinksStore>)item.LinksStores)
					{
						SqlSession sqlSession2 = item3.Database.SqlSession;
						using SqlCommand sqlCommand3 = new SqlCommand("proc_MSS_QLog_PatchBasePageImpressions");
						sqlCommand3.CommandType = CommandType.StoredProcedure;
						sqlCommand3.Parameters.Add("@StartTime", SqlDbType.DateTime).Value = dateTime3;
						sqlCommand3.CommandTimeout = 86400;
						sqlSession2.ExecuteNonQuery(sqlCommand3);
					}
					item.LastPatchBasePageImpressionsTime = utcNow;
					((SPPersistedObject)item).Update();
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(1684694835u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "Error inserting query info for application {0} : {1}", ((SPPersistedObject)item).Name, Logs.ExceptionInfo((Exception)ex));
					throw;
				}
				catch (InvalidOperationException ex2)
				{
					ULS.SendTraceTag(1337433u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "Error inserting query info for application {0} : {1}", ((SPPersistedObject)item).Name, Logs.ExceptionInfo((Exception)ex2));
					throw;
				}
			}
		}
		catch (SqlException ex3)
		{
			ULS.SendTraceTag(1684694836u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "Error preparing query suggesions. {0}", Logs.ExceptionInfo((Exception)ex3));
			throw;
		}
		ULS.SendTraceTag(1684694837u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, LogPrefix + "Executed successfully.");
	}

	internal static QueryLogJobDefinition GetInstance(SPFarm farm)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)farm)
		{
			return null;
		}
		QueryLogJobDefinition result = null;
		SPService value = (SPService)(object)((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<OfficeServerService>();
		if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
		{
			result = ((SPPersistedObjectCollection<SPJobDefinition>)(object)value.JobDefinitions).GetValue<QueryLogJobDefinition>(QueryLogJobDefinitionName);
		}
		return result;
	}

	internal static void EnsureInstantiated(SearchService service)
	{
		QueryLogJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)service).JobDefinitions).GetValue<QueryLogJobDefinition>(QueryLogJobDefinitionName);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value)
		{
			ULS.SendTraceTag(1684694838u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, LogPrefix + "Creating new job.");
			value = new QueryLogJobDefinition(service);
			((SPPersistedObject)value).Update(true);
		}
	}
}
