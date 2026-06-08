using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("00BB31B5-B41C-4609-AD1D-ACF1694ED523")]
internal class SearchConfigurationJobDefinition : SPAdministrationServiceJobDefinition
{
	[Persisted]
	private string failureMessage = string.Empty;

	[Persisted]
	private Guid searchAppGuid = Guid.Empty;

	[Persisted]
	private bool isCreatingNewSSA;

	[Persisted]
	private SearchConfigWizardFinishStageId currentStageId;

	[Persisted]
	private SearchConfigurationTimerJobStatus jobStatus;

	private AbstractSearchConfigWizard abstractSearchConfigWizard;

	private AbstractSearchConfigWizard originalSearchConfigWizard;

	internal static SearchService LocalSearchService
	{
		get
		{
			SearchService local = SearchService.Local;
			if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1684698166u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigurationJobDefinition.GetRunningJobStatus failed: SearchService.Local is null.");
				throw new ArgumentNullException("SearchService.Local");
			}
			return local;
		}
	}

	internal string FailureMessage => failureMessage;

	internal Guid SearchAppGuid => searchAppGuid;

	internal SearchServiceApplication SearchApplication
	{
		get
		{
			if (SearchAppGuid == Guid.Empty)
			{
				return null;
			}
			return ((SPPersistedObjectCollection<SPServiceApplication>)(object)LocalSearchService.SearchApplications).GetValue<SearchServiceApplication>(SearchAppGuid);
		}
	}

	internal bool IsCreatingNewSSA => isCreatingNewSSA;

	internal SearchConfigWizardFinishStageId CurrentStageId => currentStageId;

	internal AbstractSearchConfigWizard CurrentSearchConfigWizard
	{
		get
		{
			if (abstractSearchConfigWizard == null)
			{
				Interlocked.CompareExchange(ref abstractSearchConfigWizard, GetAbstractSearchConfigWizard(), null);
			}
			return abstractSearchConfigWizard;
		}
	}

	internal SearchConfigurationTimerJobStatus JobStatus => jobStatus;

	internal AbstractSearchConfigWizard OriginalSearchConfigWizard
	{
		get
		{
			if (originalSearchConfigWizard == null)
			{
				if (IsCreatingNewSSA)
				{
					originalSearchConfigWizard = CurrentSearchConfigWizard.GetFarmSearchConfigWizard();
				}
				else
				{
					originalSearchConfigWizard = CurrentSearchConfigWizard;
				}
			}
			return originalSearchConfigWizard;
		}
	}

	internal AbstractSearchConfigWizard FarmSearchConfigWizard => CurrentSearchConfigWizard.GetFarmSearchConfigWizard();

	public SearchConfigurationJobDefinition()
	{
	}

	protected SearchConfigurationJobDefinition(AbstractSearchConfigWizard wizard, SPServer server)
		: base(GetJobName(wizard), (SPService)(object)SearchService.Local, server, (SPJobLockType)0)
	{
		searchAppGuid = wizard.SearchAppGuid;
		isCreatingNewSSA = searchAppGuid == Guid.Empty;
		abstractSearchConfigWizard = wizard;
		((SPJobDefinition)this).Title = GetJobTitle(wizard);
	}

	public override void Execute(Guid targetInstanceId)
	{
		if (!SearchAdminUtils.IsPostSetupConfigurationRunning())
		{
			ExecuteTimerJob();
		}
	}

	internal static SearchConfigurationJobDefinition GetJob(AbstractSearchConfigWizard wizardOM)
	{
		return GetJob<SearchConfigurationJobDefinition>(wizardOM);
	}

	internal static SPRunningJobStatus? GetRunningJobStatus(Guid jobDefinitionId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		SearchService localSearchService = LocalSearchService;
		foreach (SPRunningJob item in (SPBaseCollection)((SPService)localSearchService).RunningJobs)
		{
			SPRunningJob val = item;
			if (object.Equals(val.JobDefinitionId, jobDefinitionId))
			{
				return val.Status;
			}
		}
		return null;
	}

	internal static T GetJob<T>(AbstractSearchConfigWizard wizardOM) where T : SearchConfigurationJobDefinition
	{
		CheckParameter(wizardOM);
		SearchService localSearchService = LocalSearchService;
		return ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)localSearchService).JobDefinitions).GetValue<T>(GetJobName(wizardOM));
	}

	internal static SearchConfigurationJobDefinition Create(AbstractSearchConfigWizard wizardOM)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		CheckParameter(wizardOM);
		SearchServiceInstance searchServiceInstance = SearchAdminUtils.SelectSearchServiceInstance();
		if ((SPPersistedObject)(object)searchServiceInstance == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.NoSearchServiceInstances));
		}
		ULS.SendTraceTag(9188549u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigurationJobDefinition. Using SearchServiceInstance on server {0} and application name {1}", ((SPPersistedObject)((SPServiceInstance)searchServiceInstance).Server).Name, wizardOM.SearchAppName);
		if ((int)((SPPersistedObject)searchServiceInstance).Status != 0)
		{
			SearchAdminUtils.EnsureServiceInstanceOnline((SPWindowsServiceInstance)(object)searchServiceInstance);
		}
		CreateSearchConfigurationTimerJobDelegate<SearchConfigurationJobDefinition> createSearchConfigTimerJobDelegate = (AbstractSearchConfigWizard abstractWizardOM) => new SearchConfigurationJobDefinition(abstractWizardOM, ((SPServiceInstance)searchServiceInstance).Server);
		return Create(wizardOM, createSearchConfigTimerJobDelegate);
	}

	internal static T Create<T>(AbstractSearchConfigWizard wizardOM, CreateSearchConfigurationTimerJobDelegate<T> createSearchConfigTimerJobDelegate) where T : SearchConfigurationJobDefinition
	{
		CheckParameter(wizardOM);
		T job = GetJob<T>(wizardOM);
		if ((SPPersistedObject)(object)job != (SPPersistedObject)null)
		{
			CheckIfJobReadyToRun(job);
			ULS.SendTraceTag(1684698167u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigurationJobDefinition.Create deletes old job.");
			((SPPersistedObject)job/*cast due to .constrained prefix*/).Delete();
		}
		job = createSearchConfigTimerJobDelegate(wizardOM);
		job.StartNow();
		return job;
	}

	internal virtual AbstractSearchConfigWizard GetAbstractSearchConfigWizard()
	{
		return new SearchConfigWizard(SearchAppGuid);
	}

	internal void StartNow()
	{
		CheckIfJobReadyToRun(this);
		jobStatus = SearchConfigurationTimerJobStatus.Running;
		failureMessage = string.Empty;
		((SPJobDefinition)this).RunNow();
	}

	protected void ExecuteTimerJob()
	{
		try
		{
			List<SearchConfigWizardFinishStageId> searchConfigurationActionList = CurrentSearchConfigWizard.GetSearchConfigurationActionList();
			int num = 100 / searchConfigurationActionList.Count;
			int num2 = 0;
			foreach (SearchConfigWizardFinishStageId item in searchConfigurationActionList)
			{
				SearchConfigWizardFinishStageId searchConfigWizardFinishStageId = (currentStageId = item);
				EnterStage(searchConfigWizardFinishStageId);
				switch (searchConfigWizardFinishStageId)
				{
				case SearchConfigWizardFinishStageId.SearchService:
					FarmSearchConfigWizard.UpdateSearchService();
					break;
				case SearchConfigWizardFinishStageId.SearchServiceApplication:
				{
					SearchServiceApplication searchServiceApplication = CurrentSearchConfigWizard.ProvisionSearchServiceApplication();
					if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
					{
						ULS.SendTraceTag(1684698168u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ProvisionSearchServiceApplication returns a null SSA.");
						throw new ArgumentNullException("ssa");
					}
					ULS.SendTraceTag(1684698169u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ssa.Id ={0} and searchAppGuid = {1}.", ((SPPersistedObject)searchServiceApplication).Id.ToString(), searchAppGuid.ToString());
					if (searchAppGuid != ((SPPersistedObject)searchServiceApplication).Id)
					{
						ULS.SendTraceTag(1684698416u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchAppGuid changed from {0} to {1}.", searchAppGuid.ToString(), ((SPPersistedObject)searchServiceApplication).Id.ToString());
						searchAppGuid = ((SPPersistedObject)searchServiceApplication).Id;
						ULS.SendTraceTag(1684698417u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Reset abstractSearchConfigWizard to refesh new SearchAppGuid");
						abstractSearchConfigWizard = null;
					}
					((SPPersistedObject)this).Update();
					break;
				}
				case SearchConfigWizardFinishStageId.UpdateProperty:
					CurrentSearchConfigWizard.UpdateProperties();
					break;
				default:
					ULS.SendTraceTag(1684698418u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigurationJobDefinition.ExecuteTimerJob failed: unexpected action.");
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchConfigurationTimerJob_UnexpectedAction), new object[1] { searchConfigWizardFinishStageId }));
				}
				RecordProvisionTimeOfStage();
				num2 += num;
				((SPJobDefinition)this).UpdateProgress(num2);
			}
			jobStatus = SearchConfigurationTimerJobStatus.Pass;
			ULS.SendTraceTag(1684698419u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigurationJobDefinition.ExecuteTimerJob passed.");
			Cleanup();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684698420u, ULSCat.msoulscat_SEARCH_Admin, ex, "SearchConfigurationJobDefinition.ExecuteTimerJob failed with exception at stage: {0}.", CurrentStageId.ToString());
			failureMessage = ex.ToString();
			jobStatus = SearchConfigurationTimerJobStatus.Fail;
			RecordProvisionTimeOfStage();
			try
			{
				Cleanup();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1684698421u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigurationTimerJob Ignoring exception. {0}", Logs.ExceptionInfo(ex2));
			}
			throw;
		}
		finally
		{
			((SPJobDefinition)this).UpdateProgress(100);
			((SPPersistedObject)this).Update();
			SearchConfigWizard scw = new SearchConfigWizard(OriginalSearchConfigWizard.SearchAppGuid);
			scw.UpdateIgnoreSPUpdatedConcurrencyException("Record the job exist status and failure message if applicable.", delegate
			{
				if (IsCreatingNewSSA)
				{
					scw.NewCreatedSearchAppGuid = searchAppGuid;
				}
				scw.TimerJobExitStatus = jobStatus;
				scw.TimerJobFailureMessage = failureMessage;
			});
			scw.ClearTopologySettings();
		}
	}

	internal static void ResetWelcomePage()
	{
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		if (!((SPPersistedObject)(object)local != (SPPersistedObject)null))
		{
			return;
		}
		SPSite val = ((SPWebApplication)local).Sites["/"];
		try
		{
			if (val == null)
			{
				return;
			}
			SPWeb rootWeb = val.RootWeb;
			if (rootWeb == null)
			{
				throw new ArgumentNullException("web");
			}
			bool allowUnsafeUpdates = rootWeb.AllowUnsafeUpdates;
			try
			{
				if (!rootWeb.AllowUnsafeUpdates)
				{
					rootWeb.AllowUnsafeUpdates = true;
				}
				SearchServerWizardFeatureReceiver.RemoveWelcomePage(rootWeb);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1684698423u, ULSCat.msoulscat_SEARCH_Admin, ex, "Error removing search configuration wizard as welcome page.");
			}
			finally
			{
				if (rootWeb.AllowUnsafeUpdates != allowUnsafeUpdates)
				{
					rootWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void Cleanup()
	{
		ResetWelcomePage();
	}

	private static void CheckIfJobReadyToRun(SearchConfigurationJobDefinition searchConfigurationJobDefinition)
	{
		if (searchConfigurationJobDefinition.JobStatus == SearchConfigurationTimerJobStatus.Running)
		{
			string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchConfigurationTimerJob_CreateNewJobFailure_JobExisted), new object[1] { ((SPPersistedObject)searchConfigurationJobDefinition).Name });
			InvalidOperationException ex = new InvalidOperationException(message);
			ULS.SendExceptionTag(1684698425u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw ex;
		}
	}

	private static string GetJobName(AbstractSearchConfigWizard abstractSearchConfigWizard)
	{
		CheckParameter(abstractSearchConfigWizard);
		string text = ((!(abstractSearchConfigWizard.SearchAppGuid == Guid.Empty)) ? string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetInvariantCultureString(LocStringId.SearchConfigurationTimerJob_TimerJobTitleForExistingSSA), new object[1] { abstractSearchConfigWizard.SearchAppName }) : string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetInvariantCultureString(LocStringId.SearchConfigurationTimerJob_TimerJobTitleForNewSSA), new object[1] { abstractSearchConfigWizard.SearchAppName }));
		ULS.SendTraceTag(1684698672u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchConfigurationJobDefinition.GetJobName: {0}.", text);
		return text;
	}

	private static string GetJobTitle(AbstractSearchConfigWizard abstractSearchConfigWizard)
	{
		CheckParameter(abstractSearchConfigWizard);
		string text = ((!(abstractSearchConfigWizard.SearchAppGuid == Guid.Empty)) ? string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchConfigurationTimerJob_TimerJobTitleForExistingSSA), new object[1] { abstractSearchConfigWizard.SearchAppName }) : string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchConfigurationTimerJob_TimerJobTitleForNewSSA), new object[1] { abstractSearchConfigWizard.SearchAppName }));
		ULS.SendTraceTag(1684698673u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchConfigurationJobDefinition.GetJobTitle: {0}.", text);
		return text;
	}

	private static void CheckParameter(AbstractSearchConfigWizard abstractSearchConfigWizard)
	{
		if (abstractSearchConfigWizard == null)
		{
			ULS.SendTraceTag(1684698674u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigurationJobDefinition.CheckParameter failed: abstractSearchConfigWizard is null.");
			throw new ArgumentNullException("abstractSearchConfigWizard");
		}
	}

	private void EnterStage(SearchConfigWizardFinishStageId stage)
	{
		OriginalSearchConfigWizard.SetProvisionStartingTime(stage, DateTime.Now);
		currentStageId = stage;
		((SPPersistedObject)this).Update();
	}

	private void RecordProvisionTimeOfStage()
	{
		OriginalSearchConfigWizard.SetProvisionTime(CurrentStageId, DateTime.Now - OriginalSearchConfigWizard.GetProvisionStartingTime(CurrentStageId));
	}
}
