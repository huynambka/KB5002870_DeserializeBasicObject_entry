using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.Win32;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("5D9C9418-5B54-49EA-A575-A122D9508F9D")]
internal sealed class IndexingScheduleJobDefinition : SPJobDefinition
{
	public static readonly int DefaultScheduleMinutes = 5;

	private DateTime lastSqlExpressSizeEventReportedTime = DateTime.MinValue;

	public override string DisplayName => string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchServiceInstance_IndexingSchedule_Title), new object[1] { ((SPPersistedObject)((SPJobDefinition)this).Server).Name });

	public override string Description => StringResourceManager.GetString(LocStringId.IndexingScheduleJobDefinition_Description);

	public IndexingScheduleJobDefinition()
	{
	}

	internal IndexingScheduleJobDefinition(SearchServiceInstance instance)
		: base(GetName(((SPServiceInstance)instance).Server), ((SPServiceInstance)instance).Service, ((SPServiceInstance)instance).Server, (SPJobLockType)2)
	{
		((SPJobDefinition)this).Schedule = SPSchedule.FromString("every " + DefaultScheduleMinutes + " minutes between 0 and 59");
	}

	public override void Provision()
	{
		if (((SPJobDefinition)this).IsDisabled)
		{
			((SPJobDefinition)this).IsDisabled = false;
			((SPPersistedObject)this).Update();
		}
	}

	public override void Unprovision()
	{
		if (!((SPJobDefinition)this).IsDisabled)
		{
			((SPJobDefinition)this).IsDisabled = true;
			((SPPersistedObject)this).Update();
		}
	}

	private static float ReadMaxDBSizeForSqlExpress()
	{
		float result = 9216f;
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Office Server\\16.0\\Search\\Global"))
		{
			object value = registryKey.GetValue("MaxSearchDBSizeMB");
			if (value is int)
			{
				result = (int)value;
			}
		}
		return result;
	}

	private static IEnumerable<SearchDatabase> EnumerateSearchDBs(SearchServiceApplication ssa)
	{
		yield return ssa.SearchAdminDatabase;
		foreach (CrawlStore cs in (IEnumerable<CrawlStore>)ssa.CrawlStores)
		{
			yield return cs.Database;
		}
	}

	public override void Execute(Guid targetInstanceId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((SPPersistedObject)((SPJobDefinition)this).Service).Status != 0 || (int)((SPPersistedObject)this).Status != 0)
		{
			ULS.SendTraceTag(1684682356u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "not executing job {0} because the service status ({1}) or job status ({2}) is not Online", ((SPPersistedObject)this).Name, ((SPPersistedObject)((SPJobDefinition)this).Service).Status, ((SPPersistedObject)this).Status);
			return;
		}
		ULS.SendTraceTag(1684682357u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "executing job {0}", ((SPPersistedObject)this).Name);
		SearchServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPJobDefinition)this).Server.ServiceInstances).GetValue<SearchServiceInstance>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value || (int)((SPPersistedObject)value).Status != 0)
		{
			((SPPersistedObject)this).Delete();
			return;
		}
		DateTime dateTime = DateTime.Now + TimeSpan.FromMinutes(value.MinutesBetweenCrawlSchedulingAttempts + 1);
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
		{
			SearchServiceApplication searchServiceApplication = item as SearchServiceApplication;
			if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
			{
				continue;
			}
			if (searchServiceApplication.RestoreIsRunning)
			{
				ULS.SendTraceTag(1684682358u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "not processing application {0} because it was restoring", ((SPPersistedObject)searchServiceApplication).DisplayName);
				continue;
			}
			ULS.SendTraceTag(1684682359u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "processing application {0}", ((SPPersistedObject)searchServiceApplication).DisplayName);
			bool flag = false;
			string text = null;
			foreach (CrawlComponent item2 in (IEnumerable<CrawlComponent>)searchServiceApplication.CrawlComponents)
			{
				if (item2.State == CrawlComponentState.Inactive)
				{
					flag = true;
					text = item2.Name;
					break;
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(1684682360u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "not processing application {0} because crawl component {1} was dismounted", ((SPPersistedObject)searchServiceApplication).DisplayName, text);
				continue;
			}
			try
			{
				for (int i = 0; i < 2; i++)
				{
					searchServiceApplication = ((SPPersistedObject)searchServiceApplication).Clone() as SearchServiceApplication;
					if ((int)((SPPersistedObject)searchServiceApplication).Status != 0 || !value.IsAdmin(searchServiceApplication) || !searchServiceApplication.AdminComponent.Initialized || !searchServiceApplication.IsConfigurationOnline)
					{
						break;
					}
					bool flag2 = false;
					try
					{
						float num = ReadMaxDBSizeForSqlExpress();
						string text2 = "";
						foreach (SearchDatabase item3 in EnumerateSearchDBs(searchServiceApplication))
						{
							if (item3.IsSqlExpress())
							{
								float num2 = item3.RetrieveDBDataSizeInMB();
								if (num2 > num)
								{
									flag2 = true;
									text2 = ((SPPersistedObject)item3).Name;
									ULS.SendTraceTag(1714973299u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search database '{0}' size is {1}, greater than the maximum allowed {2}", ((SPPersistedObject)item3).Name, num2, num);
								}
							}
						}
						if (flag2 && DateTime.Now.Subtract(lastSqlExpressSizeEventReportedTime) >= TimeSpan.FromMinutes(30.0))
						{
							ULS.SendMappedEventTag(1731492193u, ULSEvent.eventSearchDBSizeCloseToLimit, text2);
							lastSqlExpressSizeEventReportedTime = DateTime.Now;
						}
					}
					catch (SqlException ex)
					{
						ULS.SendTraceTag(1714973300u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SQL Server Express Search DB size validation failed in IndexingScheduleJobDefinition.Execute() with exception {0}", ex.ToString());
					}
					try
					{
						Content content = new Content(searchServiceApplication);
						if (flag2)
						{
							Exception ex2 = null;
							foreach (ContentSource contentSource3 in content.ContentSources)
							{
								try
								{
									if (contentSource3.CrawlStatus == CrawlStatus.CrawlingFull || contentSource3.CrawlStatus == CrawlStatus.CrawlingIncremental)
									{
										contentSource3.StopCrawl();
									}
								}
								catch (Exception ex3)
								{
									ex2 = ex3;
								}
							}
							if (ex2 != null)
							{
								throw ex2;
							}
							break;
						}
						foreach (ContentSource contentSource4 in content.ContentSources)
						{
							if (contentSource4.CrawlStatus != CrawlStatus.Idle)
							{
								ULS.SendTraceTag(1684682361u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "skipping content source {0} because crawl was not idle ({1})", contentSource4.Name, contentSource4.CrawlStatus);
							}
							else if (contentSource4.FullCrawlSchedule != null && contentSource4.FullCrawlSchedule.NextRunTime < dateTime)
							{
								ULS.SendTraceTag(1684682362u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "[IndexingScheduleJobDefinition '{0}'] Starting full crawl on content source '{1}'.", ((SPPersistedObject)this).Name, contentSource4.Name);
								contentSource4.StartFullCrawl();
							}
							else if (contentSource4.IncrementalCrawlSchedule != null && contentSource4.IncrementalCrawlSchedule.NextRunTime < dateTime)
							{
								ULS.SendTraceTag(1684682544u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "[IndexingScheduleJobDefinition '{0}'] Starting incremental crawl on content source '{1}'.", ((SPPersistedObject)this).Name, contentSource4.Name);
								contentSource4.StartIncrementalCrawl();
							}
						}
					}
					catch (UpdatedConcurrencyException ex4)
					{
						ULS.SendTraceTag(1684682545u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "[IndexingScheduleJobDefinition '{0}'] Refreshing the search application '{1}' and ignoring this exception. {2}", ((SPPersistedObject)this).Name, ((SPPersistedObject)searchServiceApplication).Name, ex4.ToString());
						continue;
					}
					catch (DeletedConcurrencyException ex5)
					{
						ULS.SendTraceTag(1684682546u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "[IndexingScheduleJobDefinition '{0}'] Refreshing the search application '{1}' and ignoring this exception. {2}", ((SPPersistedObject)this).Name, ((SPPersistedObject)searchServiceApplication).Name, ex5.ToString());
						continue;
					}
					break;
				}
			}
			catch (KeyNotFoundException ex6)
			{
				ULS.SendTraceTag(1684682547u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "[IndexingScheduleJobDefinition '{0}'] The gatherer application is not ready. Skipping search application '{1}' and ignoring this exception. {2}", ((SPPersistedObject)this).Name, ((SPPersistedObject)searchServiceApplication).Name, ex6.ToString());
			}
			catch (HttpException ex7)
			{
				ULS.SendTraceTag(1684682548u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "[IndexingScheduleJobDefinition '{0}'] The gatherer application is not accessible. Skipping search application '{1}' and ignoring this exception. {2}", ((SPPersistedObject)this).Name, ((SPPersistedObject)searchServiceApplication).Name, ex7.ToString());
			}
			catch (COMException ex8)
			{
				if (ex8.ErrorCode == -2147023827)
				{
					throw new COMException(StringResourceManager.GetString(LocStringId.SearchServerPasswordExpired), ex8.ErrorCode);
				}
				throw;
			}
		}
	}

	internal static IndexingScheduleJobDefinition GetJobDefinition(SearchService service, SPServer server)
	{
		return ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)service).JobDefinitions).GetValue<IndexingScheduleJobDefinition>(GetName(server));
	}

	internal static void EnsureJobDefinition(SearchServiceInstance instance)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		IndexingScheduleJobDefinition indexingScheduleJobDefinition = GetJobDefinition(((SPServiceInstance)instance).Service as SearchService, ((SPServiceInstance)instance).Server);
		if ((SPPersistedObject)(object)indexingScheduleJobDefinition == (SPPersistedObject)null)
		{
			indexingScheduleJobDefinition = new IndexingScheduleJobDefinition(instance);
			((SPPersistedObject)indexingScheduleJobDefinition).Update();
		}
		if (!(((SPJobDefinition)indexingScheduleJobDefinition).Schedule is SPMinuteSchedule) || instance.MinutesBetweenCrawlSchedulingAttempts != ((SPMinuteSchedule)((SPJobDefinition)indexingScheduleJobDefinition).Schedule).Interval)
		{
			string text = ((object)((SPJobDefinition)indexingScheduleJobDefinition).Schedule).ToString();
			string text2 = string.Format(CultureInfo.InvariantCulture, "every {0} minutes between 0 and 59", new object[1] { instance.MinutesBetweenCrawlSchedulingAttempts });
			ULS.SendTraceTag(1684682549u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "changing indexing schedule job interval from {0} to {1}", new object[2] { text, text2 }));
			((SPJobDefinition)indexingScheduleJobDefinition).Schedule = SPSchedule.FromString(text2);
			((SPPersistedObject)indexingScheduleJobDefinition).Update();
		}
	}

	private static string GetName(SPServer server)
	{
		return string.Format(StringResourceManager.GetInvariantCultureString(LocStringId.SearchServiceInstance_IndexingSchedule_Title), ((SPPersistedObject)server).Name);
	}
}
