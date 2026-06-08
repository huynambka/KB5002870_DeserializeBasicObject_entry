using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("F0B1F912-0C35-4394-8B5A-AB85B6EE671E")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class CrawlReportCleanupJobDefinition : SearchJobDefinitionBase
{
	public override string Description => StringResourceManager.GetString(LocStringId.CrawlReportCleanupJobDefinition_Desc);

	public override string DisplayName
	{
		get
		{
			string arg = string.Empty;
			if ((SPPersistedObject)(object)base.SearchApplication != (SPPersistedObject)null && !string.IsNullOrEmpty(((SPPersistedObject)base.SearchApplication).DisplayName))
			{
				arg = ((SPPersistedObject)base.SearchApplication).DisplayName;
			}
			return string.Format(StringResourceManager.GetString(LocStringId.CrawlReportCleanupTimerJobName), arg);
		}
	}

	public CrawlReportCleanupJobDefinition()
	{
	}

	public CrawlReportCleanupJobDefinition(SearchServiceApplication application)
		: base(GetJobName(application), GetJobTitle(application), application, SearchJobDefinitionBase.GetServer(application), (SPJobLockType)0)
	{
		if ((SPPersistedObject)(object)application == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("application");
		}
		applicationId = ((SPPersistedObject)application).Id;
	}

	public static CrawlReportCleanupJobDefinition GetJob(SearchServiceApplication application)
	{
		return SearchJobDefinitionBase.GetJob<CrawlReportCleanupJobDefinition>(GetJobName(application));
	}

	private static string GetJobName(SearchServiceApplication application)
	{
		return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetInvariantCultureString(LocStringId.CrawlReportCleanupTimerJobName), new object[1] { ((SPPersistedObject)application).Id.ToString() });
	}

	private static string GetJobTitle(SearchServiceApplication application)
	{
		return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.CrawlReportCleanupTimerJobName), new object[1] { ((SPPersistedObject)application).DisplayName });
	}

	protected override void ExecuteTimerJob()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)base.SearchApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1684682085u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlReportCleanupTimerJob: Search application with ID='{0}' wasn't found.", applicationId.ToString());
			return;
		}
		if ((int)((SPPersistedObject)base.SearchApplication).Status != 0)
		{
			ULS.SendTraceTag(1684682086u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlReportCleanupTimerJob: Search application with ID='{0}' status is not online.", applicationId.ToString());
			return;
		}
		if (base.SearchApplication.IsPaused() != 0)
		{
			ULS.SendTraceTag(1731359864u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlReportCleanupTimerJob: Search application with ID='{0}' status is paused.", applicationId.ToString());
			return;
		}
		ULS.SendTraceTag(1684682087u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlReportCrawlReportCleanupTimerJob started for SearchApplication '{0}'.", ((SPPersistedObject)base.SearchApplication).DisplayName);
		try
		{
			int crawlLogCleanupIntervalInDays = (int)base.SearchApplication.CrawlLogCleanupIntervalInDays;
			ULS.SendTraceTag(4507648u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlReportCleanupTimerJob cleanupIntervalInDays {0}", crawlLogCleanupIntervalInDays);
			SearchServiceApplication searchServiceApplication = ((SPPersistedObject)base.SearchApplication).Clone() as SearchServiceApplication;
			int num = (int)searchServiceApplication.GetProperty("ErrorCountAllowed");
			int num2 = (int)searchServiceApplication.GetProperty("ErrorIntervalAllowedMax");
			int num3 = (int)searchServiceApplication.GetProperty("ErrorDeleteCountAllowed");
			int num4 = (int)searchServiceApplication.GetProperty("ErrorDeleteIntervalAllowedMax");
			ULS.SendTraceTag(7094306u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlReportCleanupTimerJob Retrieved Error Counts");
			if (crawlLogCleanupIntervalInDays > 1)
			{
				int num5 = 0;
				using (DataTable dataTable = new DataTable())
				{
					dataTable.Locale = CultureInfo.InvariantCulture;
					string cmdText = "proc_MSS_GetCrawlsToCleanup";
					using SqlCommand sqlCommand = new SqlCommand(cmdText);
					sqlCommand.CommandTimeout = 0;
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(new SqlParameter("@CleanupInterval", crawlLogCleanupIntervalInDays));
					SqlSession sqlSession = base.SearchApplication.SearchAdminDatabase.SqlSession;
					using (DataReaderAdapter dataReaderAdapter = new DataReaderAdapter())
					{
						using SqlDataReader dataReader = sqlSession.ExecuteReader(sqlCommand);
						dataReaderAdapter.FillFromReader(dataTable, dataReader);
					}
					num5 = (int)dataTable.Rows[0]["CrawlID"];
					ULS.SendTraceTag(4507649u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlReportCleanupTimerJob minCrawlID {0}", num5);
				}
				bool flag = true;
				foreach (CrawlStore item in (IEnumerable<CrawlStore>)base.SearchApplication.CrawlStores)
				{
					ULS.SendTraceTag(4507650u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlReportCleanupTimerJob Start Crawl Store {0}", item.Name);
					int num6 = 0;
					string cmdText2 = "proc_MSS_CrawlReportCleanup";
					using SqlCommand sqlCommand2 = new SqlCommand(cmdText2);
					sqlCommand2.CommandTimeout = 0;
					sqlCommand2.CommandType = CommandType.StoredProcedure;
					sqlCommand2.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
					sqlCommand2.Parameters.Add(new SqlParameter("@MinCrawlID", num5));
					sqlCommand2.Parameters.Add(new SqlParameter("@CleanupInterval", crawlLogCleanupIntervalInDays));
					bool flag2 = false;
					int num7 = 0;
					while (!flag2 && num7 < 10)
					{
						try
						{
							num6++;
							item.Database.SqlSession.ExecuteNonQuery(sqlCommand2);
							num7 = 0;
							flag2 = (int)sqlCommand2.Parameters["@ReturnValue"].Value == 1;
						}
						catch (SqlException ex)
						{
							ULS.SendExceptionTag(4507651u, ULSCat.msoulscat_SEARCH_Admin, ex, "proc_MSS_CrawlReportCleanup failed with SqlException {0}.", ex.Message);
							num7++;
						}
						if (!flag2 && num7 < 10)
						{
							Thread.Sleep(15000);
						}
					}
					if (!flag2)
					{
						flag = false;
					}
					ULS.SendTraceTag(4507652u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlReportCleanupTimerJob Done Crawl Store {0}, requests {1}", item.Name, num6);
				}
				ULS.SendTraceTag(4507653u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlReportCleanupTimerJob Cleanup Admin DB fCleanupAdminDB = {0}", flag);
				if (flag)
				{
					string cmdText3 = "proc_MSS_CleanupWithInterval";
					using SqlCommand sqlCommand3 = new SqlCommand(cmdText3);
					sqlCommand3.CommandTimeout = 0;
					sqlCommand3.CommandType = CommandType.StoredProcedure;
					sqlCommand3.Parameters.Add(new SqlParameter("@MinCrawlID", num5));
					sqlCommand3.Parameters.Add(new SqlParameter("@CleanupInterval", crawlLogCleanupIntervalInDays));
					base.SearchApplication.SearchAdminDatabase.SqlSession.ExecuteNonQuery(sqlCommand3);
				}
				foreach (CrawlStore item2 in (IEnumerable<CrawlStore>)base.SearchApplication.CrawlStores)
				{
					using SqlCommand sqlCommand4 = new SqlCommand("proc_MSS_CleanupStaleDocuments");
					DataTable dataTable2 = new DataTable();
					dataTable2.Locale = CultureInfo.InvariantCulture;
					sqlCommand4.CommandTimeout = 0;
					sqlCommand4.CommandType = CommandType.StoredProcedure;
					sqlCommand4.Parameters.Add("@ErrorCountAllowed", SqlDbType.Int).Value = num;
					sqlCommand4.Parameters.Add("@ErrorIntervalAllowedMax", SqlDbType.Int).Value = num2;
					sqlCommand4.Parameters.Add("@ErrorDeleteCountAllowed", SqlDbType.Int).Value = num3;
					sqlCommand4.Parameters.Add("@ErrorDeleteIntervalAllowedMax", SqlDbType.Int).Value = num4;
					SqlSession sqlSession2 = item2.Database.SqlSession;
					using (DataReaderAdapter dataReaderAdapter2 = new DataReaderAdapter())
					{
						using SqlDataReader dataReader2 = sqlSession2.ExecuteReader(sqlCommand4);
						dataReaderAdapter2.FillFromReader(dataTable2, dataReader2);
					}
					foreach (DataRow row in dataTable2.Rows)
					{
						int num8 = (int)row["DocID"];
						int num9 = (int)row["PartitionID"] / 256;
						DataTable dataTable3 = new DataTable();
						dataTable3.Locale = CultureInfo.InvariantCulture;
						using (SqlCommand sqlCommand5 = new SqlCommand("proc_MSS_GetMasterPartition"))
						{
							sqlCommand5.CommandTimeout = 0;
							sqlCommand5.CommandType = CommandType.StoredProcedure;
							sqlCommand5.Parameters.Add("@HostID", SqlDbType.Int).Value = 0;
							sqlCommand5.Parameters.Add("@PartitionName", SqlDbType.NVarChar, 3000).Value = "";
							sqlCommand5.Parameters.Add("@PartitionNameOut", SqlDbType.NVarChar, 3000).Value = "";
							sqlCommand5.Parameters.Add("@MasterPartitionID", SqlDbType.Int).Value = num9;
							sqlCommand5.Parameters.Add("@Partitions", SqlDbType.Int).Value = 0;
							SqlSession sqlSession3 = base.SearchApplication.SearchAdminDatabase.SqlSession;
							using DataReaderAdapter dataReaderAdapter3 = new DataReaderAdapter();
							using SqlDataReader dataReader3 = sqlSession3.ExecuteReader(sqlCommand5);
							dataReaderAdapter3.FillFromReader(dataTable3, dataReader3);
						}
						bool flag3 = false;
						foreach (DataRow row2 in dataTable3.Rows)
						{
							string g = (string)row2["CrawlStoreID"];
							using SqlCommand sqlCommand6 = new SqlCommand("proc_MSS_HasChildren");
							sqlCommand6.CommandTimeout = 0;
							sqlCommand6.CommandType = CommandType.StoredProcedure;
							sqlCommand6.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
							sqlCommand6.Parameters.Add("@DocID", SqlDbType.Int).Value = num8;
							SqlSession sqlSession4 = base.SearchApplication.CrawlStores[new Guid(g)].Database.SqlSession;
							sqlSession4.ExecuteNonQuery(sqlCommand6);
							if ((int)sqlCommand6.Parameters["@ReturnValue"].Value == 1)
							{
								flag3 = true;
								break;
							}
						}
						if (!flag3)
						{
							ULS.SendTraceTag(3286872u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlReportCleanupTimerJob marking document {0} for delete.", num8);
							using SqlCommand sqlCommand7 = new SqlCommand("proc_MSS_MarkDocumentForDelete");
							sqlCommand7.CommandTimeout = 0;
							sqlCommand7.CommandType = CommandType.StoredProcedure;
							sqlCommand7.Parameters.Add("@DocID", SqlDbType.Int).Value = num8;
							sqlSession2.ExecuteNonQuery(sqlCommand7);
						}
					}
				}
			}
			((SPJobDefinition)this).UpdateProgress(100);
			ULS.SendTraceTag(1684682089u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlReportCleanupTimerJob finished for SearchApplication '{0}'.", ((SPPersistedObject)base.SearchApplication).DisplayName);
		}
		catch (SqlException ex2)
		{
			ULS.SendExceptionTag(1701720176u, ULSCat.msoulscat_SEARCH_Admin, ex2, "CrawlReportCrawlReportCleanupTimerJob failed with SqlException {0}.", ex2.Message);
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(6907667u, ULSCat.msoulscat_SEARCH_Admin, ex3, "CrawlReportCrawlReportCleanupTimerJob failed with Exception {0}.", ex3.ToString());
		}
	}

	protected override void SetSchedule()
	{
		((SPJobDefinition)this).Schedule = SPSchedule.FromString("daily between 00:01:00 and 00:33:00");
		((SPPersistedObject)this).Update(true);
	}

	public static void EnsureJob(SearchServiceApplication application)
	{
		SearchJobDefinitionBase.EnsureSearchTimerJob(application, GetJobName(application), () => new CrawlReportCleanupJobDefinition(application));
	}

	protected override void ReportError(string message, string stackTrace)
	{
		ULS.SendTraceTag(1684682090u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Crawl Report timer job has failed. Timer job name: '{0}'. Error message: {1} Stack trace: {2}", ((SPPersistedObject)this).Name, message, stackTrace);
	}
}
