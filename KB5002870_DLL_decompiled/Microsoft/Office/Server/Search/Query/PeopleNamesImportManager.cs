using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.Ceres.ContentEngine.NlpEvaluators.NameSearch;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.NlpBase.Phonetic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query;

internal class PeopleNamesImportManager : IDisposable
{
	private enum ImportStage
	{
		ProceedToNextStage,
		RetryLater
	}

	private enum ImportResult
	{
		Pass,
		Fail,
		Deferred,
		Unsupported
	}

	public static class Constants
	{
		public const int DatabaseCleanupTimeout = 30;

		public const int BatchSize = 10000;

		public const int JobScheduleThreshold = 2;

		public const int ConcurrentImportInterval = 6;

		public const int ImportRunnerInterval = 46800000;

		public const int TotalDaysBeforeMinimalNamesUpdate = 1;

		public const int WriterLockTimeout = 200;

		public const int DefaultLcid = 1033;

		public static readonly Guid DefaultSiteId = Guid.Empty;

		public static readonly Guid DefaultWebId = Guid.Empty;
	}

	private sealed class ImportResourcePerTenant
	{
		public DateTime LastImportTime { get; set; }

		public ImportResult LastImportResult { get; set; }

		public int LastImportRecordCount { get; set; }

		public ImportResourcePerTenant()
		{
			LastImportTime = DateTime.MinValue;
			LastImportResult = ImportResult.Unsupported;
			LastImportRecordCount = 0;
		}
	}

	private ICCASearcher m_ccaNameSearcher;

	private SearchServiceApplication m_searchApp;

	private Dictionary<Guid, ImportResourcePerTenant> m_importResourcePerTenant;

	private ReaderWriterLock m_importManagerRWLock;

	private Timer m_importRunner;

	private bool m_disposed;

	public static DateTime GetCurrentLocalTimeUtc => TimeZone.CurrentTimeZone.ToLocalTime(DateTime.UtcNow);

	private PeopleNamesImportManager(SearchServiceApplication searchApp)
	{
		m_searchApp = searchApp;
		m_ccaNameSearcher = CCASearcherFactory.GetCCASearcher((CCANameSearchType)3, null, null);
	}

	public static PeopleNamesImportManager ProvisionPeopleNamesImportManager(SearchServiceApplication searchApp, Guid dummyTenantId)
	{
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			return null;
		}
		PeopleNamesImportManager peopleNamesImportManager = new PeopleNamesImportManager(searchApp);
		if (!peopleNamesImportManager.BootStrapImportManager(dummyTenantId))
		{
			return null;
		}
		return peopleNamesImportManager;
	}

	private static bool CanInitiateImportRequest(ImportResourcePerTenant tenantizedResource, List<string> peopleNames)
	{
		if (tenantizedResource == null || peopleNames == null)
		{
			return false;
		}
		bool flag = false;
		if (tenantizedResource.LastImportResult == ImportResult.Pass)
		{
			int count = peopleNames.Count;
			int lastImportRecordCount = tenantizedResource.LastImportRecordCount;
			DateTime lastImportTime = tenantizedResource.LastImportTime;
			DateTime getCurrentLocalTimeUtc = GetCurrentLocalTimeUtc;
			double totalDays = (getCurrentLocalTimeUtc - lastImportTime).TotalDays;
			return Math.Abs(count - lastImportRecordCount) > lastImportRecordCount / 10 || (totalDays > 1.0 && Math.Abs(count - lastImportRecordCount) > 0);
		}
		return true;
	}

	internal bool BootStrapImportManager(Guid dummyTenantId)
	{
		if (!m_ccaNameSearcher.BootStrapSearcher(dummyTenantId, out var _))
		{
			ULS.SendTraceTag(2229829u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Boot-strapping of the Import-Manager isn't complete for Search Application: {0} on tenant: {1}. Will re-try later", ((SPPersistedObject)m_searchApp).Name, dummyTenantId);
			return false;
		}
		m_importResourcePerTenant = new Dictionary<Guid, ImportResourcePerTenant>();
		m_importManagerRWLock = new ReaderWriterLock();
		m_importRunner = new Timer(ImportPeopleNamesWorker, null, 0, 46800000);
		return true;
	}

	private ImportStage CanImportPeopleNames_Stage2(out string statMessage)
	{
		bool flag = false;
		statMessage = null;
		string strVal = string.Empty;
		bool flag2 = SearchAdminUtils.TryGetStringProperty(m_searchApp, "ImportPeopleNames_LastAttemptedTime", ref strVal);
		DateTime result = DateTime.MinValue;
		if (!flag2 || string.IsNullOrEmpty(strVal) || !DateTime.TryParse(strVal, out result) || result == DateTime.MinValue)
		{
			flag = true;
		}
		DateTime getCurrentLocalTimeUtc = GetCurrentLocalTimeUtc;
		string text = getCurrentLocalTimeUtc.ToString();
		if (!flag && (getCurrentLocalTimeUtc - result).TotalHours > 6.0)
		{
			flag = true;
		}
		if (flag)
		{
			SearchAdminUtils.SetStringProperty(m_searchApp, "ImportPeopleNames_LastAttemptedTime", text);
			string strVal2 = string.Empty;
			DateTime result2 = DateTime.MinValue;
			if (!SearchAdminUtils.TryGetStringProperty(m_searchApp, "ImportPeopleNames_LastAttemptedTime", ref strVal2) || string.IsNullOrEmpty(strVal2) || !DateTime.TryParse(strVal2, out result2) || result2 == DateTime.MinValue)
			{
				flag = false;
			}
			else if (!string.Equals(strVal2, text))
			{
				flag = false;
			}
		}
		ImportStage importStage = ((!flag) ? ImportStage.RetryLater : ImportStage.ProceedToNextStage);
		statMessage += string.Format(CultureInfo.InvariantCulture, " CanImportPeopleNames_Stage2 returned status: {0}.", new object[1] { importStage });
		return importStage;
	}

	private ImportStage CanImportPeopleNames_Stage1(out string statMessage)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		statMessage = null;
		string invariantCultureString = StringResourceManager.GetInvariantCultureString(LocStringId.PrepareQuerySuggestionsJobDefinition_Title);
		PrepareQuerySuggestionsJobDefinition prepareQuerySuggestionsJobDefinition = (((SPPersistedObject)(object)m_searchApp.SearchService != (SPPersistedObject)null && ((SPService)m_searchApp.SearchService).JobDefinitions != null) ? ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)m_searchApp.SearchService).JobDefinitions).GetValue<PrepareQuerySuggestionsJobDefinition>(invariantCultureString) : null);
		if ((SPPersistedObject)(object)prepareQuerySuggestionsJobDefinition == (SPPersistedObject)null)
		{
			statMessage += string.Format(CultureInfo.InvariantCulture, " CanImportPeopleNames_Stage1: Proceeding to next stage. PrepareQuerySuggestions Job definition is 'null'.");
			return ImportStage.ProceedToNextStage;
		}
		SPService service = ((SPJobDefinition)prepareQuerySuggestionsJobDefinition).Service;
		foreach (SPRunningJob item in (SPBaseCollection)service.RunningJobs)
		{
			SPRunningJob val = item;
			if (val.JobDefinitionId == ((SPPersistedObject)prepareQuerySuggestionsJobDefinition).Id)
			{
				statMessage += string.Format(CultureInfo.InvariantCulture, " CanImportPeopleNames_Stage1: Not proceeding to next stage. PrepareQuerySuggestions Job is currently running.");
				return ImportStage.RetryLater;
			}
		}
		DateTime lastRunTime = ((SPJobDefinition)prepareQuerySuggestionsJobDefinition).LastRunTime;
		if (lastRunTime == DateTime.MinValue)
		{
			statMessage += string.Format(CultureInfo.InvariantCulture, " CanImportPeopleNames_Stage1: Proceeding to next stage. PrepareQuerySuggestions LastRuntime: {0}.", new object[1] { lastRunTime });
			return ImportStage.ProceedToNextStage;
		}
		bool flag = true;
		DateTime getCurrentLocalTimeUtc = GetCurrentLocalTimeUtc;
		double totalHours = (getCurrentLocalTimeUtc - lastRunTime).TotalHours;
		double num = 2.0;
		SPSchedule schedule = ((SPJobDefinition)prepareQuerySuggestionsJobDefinition).Schedule;
		if (schedule is SPDailySchedule)
		{
			num = 24.0 - totalHours;
		}
		else if (schedule is SPWeeklySchedule)
		{
			num = 168.0 - totalHours;
		}
		else if (schedule is SPMonthlySchedule)
		{
			int num2 = DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month);
			num = (double)(num2 * 24) - totalHours;
		}
		if (num > 0.0 && num < 2.0)
		{
			flag = false;
		}
		ImportStage importStage = ((!flag) ? ImportStage.RetryLater : ImportStage.ProceedToNextStage);
		statMessage += string.Format(CultureInfo.InvariantCulture, " CanImportPeopleNames_Stage1 returned status: {0}.", new object[1] { importStage });
		return importStage;
	}

	private ImportResult ImportPeopleNamesCore(out string statMessage)
	{
		statMessage = null;
		bool flag = true;
		bool flag2 = false;
		Dictionary<Guid, List<string>> dictionary = m_ccaNameSearcher.FetchAllPeopleNames();
		if (dictionary == null)
		{
			statMessage += string.Format(CultureInfo.InvariantCulture, " ImportPeopleNamesCore will not proceed at this time as there are no tenantized name-containers present for Search Application: {0}.", new object[1] { ((SPPersistedObject)m_searchApp).Name });
			return ImportResult.Fail;
		}
		foreach (Guid key in dictionary.Keys)
		{
			try
			{
				List<string> list = dictionary[key];
				if (list == null)
				{
					continue;
				}
				bool flag3 = false;
				ImportResourcePerTenant importResourcePerTenant = null;
				if (m_importResourcePerTenant.ContainsKey(key))
				{
					importResourcePerTenant = m_importResourcePerTenant[key];
					flag3 = CanInitiateImportRequest(importResourcePerTenant, list);
					if (!flag3)
					{
						ULS.SendTraceTag(2229830u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ImportPeopleNamesCore will not proceed on tenant: {0} as Import request for this tenant has been processed recently. This is expected.", key);
					}
				}
				else
				{
					importResourcePerTenant = new ImportResourcePerTenant();
					m_importResourcePerTenant.Add(key, importResourcePerTenant);
					flag3 = true;
				}
				if (flag3)
				{
					ULS.SendTraceTag(2229831u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ImportPeopleNamesCore: Beginning Import Request for tenant: {0}.", key);
					DateTime completionTime = DateTime.MinValue;
					int num = 0;
					PrepareQueriesForQuerySuggestions prepareQueriesForQuerySuggestions = new PrepareQueriesForQuerySuggestions();
					num = prepareQueriesForQuerySuggestions.ImportPeopleNamesForQuerySuggestions(m_searchApp, key, Constants.DefaultSiteId, Constants.DefaultWebId, Source.LocalPeopleSourceId, 1033, list, out completionTime);
					importResourcePerTenant.LastImportTime = completionTime;
					importResourcePerTenant.LastImportRecordCount = num;
					importResourcePerTenant.LastImportResult = ((num < 0) ? ImportResult.Fail : ImportResult.Pass);
					flag = flag && num >= 0;
					flag2 = true;
					ULS.SendTraceTag(2229832u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ImportPeopleNamesCore: Completed Import Request for tenant: {0}. Status update: LastImportTime: {1}, LastImportRecordCount: {2}, LastImportResult: {2}.", key, importResourcePerTenant.LastImportTime, importResourcePerTenant.LastImportRecordCount, importResourcePerTenant.LastImportResult);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2229833u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ImportPeopleNamesCore: Import Request failed for tenant: {0}. Exception Details: {1}.", key, Logs.ExceptionInfo(ex));
				flag = false;
			}
		}
		if (flag2)
		{
			SearchAdminUtils.SetStringProperty(m_searchApp, "ImportPeopleNames_LastCompletedTime", GetCurrentLocalTimeUtc.ToString());
		}
		ImportResult importResult = ((!flag) ? ImportResult.Fail : ImportResult.Pass);
		statMessage += string.Format(CultureInfo.InvariantCulture, " ImportPeopleNamesCore: Returned import status: {0}.", new object[1] { importResult });
		return importResult;
	}

	private void ImportPeopleNamesWorker(object state)
	{
		string statMessage = null;
		ImportResult importResult = ImportResult.Deferred;
		ULS.SendTraceTag(2229834u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ImportPeopleNamesWorker: Begin names import for Search Application: {0} at time: {1}.", ((SPPersistedObject)m_searchApp).Name, GetCurrentLocalTimeUtc);
		try
		{
			try
			{
				m_importManagerRWLock.AcquireReaderLock(0);
				if (CanImportPeopleNames_Stage1(out statMessage) == ImportStage.ProceedToNextStage && CanImportPeopleNames_Stage2(out statMessage) == ImportStage.ProceedToNextStage)
				{
					try
					{
						LockCookie lockCookie = m_importManagerRWLock.UpgradeToWriterLock(200);
						try
						{
							importResult = ImportPeopleNamesCore(out statMessage);
						}
						finally
						{
							m_importManagerRWLock.DowngradeFromWriterLock(ref lockCookie);
						}
					}
					catch (Exception ex)
					{
						statMessage += string.Format(CultureInfo.InvariantCulture, " ImportPeopleNamesWorker failed to import names for one or more tenants. Exception Details: {0}.", new object[1] { ex.Message });
						importResult = ImportResult.Fail;
					}
				}
			}
			finally
			{
				m_importManagerRWLock.ReleaseReaderLock();
			}
		}
		catch (Exception ex2)
		{
			importResult = ImportResult.Fail;
			statMessage = ((!(ex2 is ApplicationException)) ? (statMessage + string.Format(CultureInfo.InvariantCulture, " ImportPeopleNamesWorker failed to import names for one or more tenants. Exception Details: {0}.", new object[1] { Logs.ExceptionInfo(ex2) })) : (statMessage + string.Format(CultureInfo.InvariantCulture, " ImportPeopleNamesWorker failed to acquire resource lock as a concurrent runner was using it. Exception Details: {0}.", new object[1] { Logs.ExceptionInfo(ex2) })));
		}
		switch (importResult)
		{
		case ImportResult.Pass:
			ULS.SendTraceTag(2229835u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ImportPeopleNamesWorker: People Names Import completed Successfully!");
			break;
		case ImportResult.Fail:
			ULS.SendTraceTag(2229836u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ImportPeopleNamesWorker: Failed to Import names of one or more tenants for Search Application: {0}. Details: {1}", ((SPPersistedObject)m_searchApp).Name, statMessage);
			break;
		case ImportResult.Deferred:
			ULS.SendTraceTag(2229837u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ImportPeopleNamesWorker: Deferring People Names Import Job to a later point. Details: {0}", statMessage);
			break;
		}
		ULS.SendTraceTag(2229838u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "ImportPeopleNamesWorker: Completed names import for Search Application: {0} at time: {1}.", ((SPPersistedObject)m_searchApp).Name, GetCurrentLocalTimeUtc);
	}

	private void Dispose(bool userRequested)
	{
		if (!m_disposed && userRequested && m_importRunner != null)
		{
			m_importRunner.Dispose();
		}
		m_disposed = true;
	}

	public void Dispose()
	{
		Dispose(userRequested: true);
		GC.SuppressFinalize(this);
	}
}
