using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("F1B1F912-0C35-4394-8B5A-AB85B6EE671F")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class CrawlStoreRebalancerJobDefinition : SearchJobDefinitionBase
{
	private TimeSpan maximumPauseStartWait;

	private TimeSpan maximumDeleteMovesWait;

	private int maximumRetries;

	private DateTime lastDeleteJobPrepStageTransition;

	private int moveFailuresThisExecution;

	private DateTime lastPartitionInfoRefresh;

	private TimeSpan partitionInfoRefreshInterval;

	public static string MaximumRetries => "MaximumRepartitioningRetries";

	public static int DefaultMaximumRetries => 20;

	public static string PauseStartWaitIntervalInSeconds => "PauseStartWaitIntervalInSeconds";

	public static int DefaultPauseStartWaitIntervalInSeconds => 60;

	public static int QueueUpdateSleepIntervalInMillis => 2000;

	public static string DeleteMovesWaitIntervalInSeconds => "DeleteMovesWaitIntervalInSeconds";

	public static int DefaultDeleteMovesWaitIntervalInSeconds => 300;

	public static string RefreshIntervalPropertyName => "CrawlDatabasePartitionInfoRefreshIntervalInMinutes";

	public static int DefaultRefreshIntervalInMinutes => 1440;

	public override string DisplayName => string.Format(StringResourceManager.GetString(LocStringId.TimerJob_CrawlStoreRebalancer_TitleFormatString), ((SPPersistedObject)base.SearchApplication).DisplayName);

	public override string Description => StringResourceManager.GetString(LocStringId.TimerJob_CrawlStoreRebalancer_Description);

	public CrawlStoreRebalancerJobDefinition()
	{
	}

	public CrawlStoreRebalancerJobDefinition(SearchServiceApplication application)
		: base(GetJobName(application), GetJobTitle(application), application, SearchJobDefinitionBase.GetServer(application), (SPJobLockType)0)
	{
		if ((SPPersistedObject)(object)application == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("application");
		}
		applicationId = ((SPPersistedObject)application).Id;
		maximumPauseStartWait = new TimeSpan(0, 0, DefaultPauseStartWaitIntervalInSeconds);
		maximumDeleteMovesWait = new TimeSpan(0, 0, DefaultDeleteMovesWaitIntervalInSeconds);
		maximumRetries = DefaultMaximumRetries;
		lastDeleteJobPrepStageTransition = DateTime.MinValue;
		moveFailuresThisExecution = 0;
		lastPartitionInfoRefresh = DateTime.MinValue;
		partitionInfoRefreshInterval = new TimeSpan(0, DefaultRefreshIntervalInMinutes, 0);
	}

	public static CrawlStoreRebalancerJobDefinition GetJob(SearchServiceApplication application)
	{
		return SearchJobDefinitionBase.GetJob<CrawlStoreRebalancerJobDefinition>(GetJobName(application));
	}

	private static string GetJobName(SearchServiceApplication application)
	{
		return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetInvariantCultureString(LocStringId.TimerJob_CrawlStoreRebalancer_TitleFormatString), new object[1] { ((SPPersistedObject)application).Id.ToString() });
	}

	private static string GetJobTitle(SearchServiceApplication application)
	{
		return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.TimerJob_CrawlStoreRebalancer_TitleFormatString), new object[1] { ((SPPersistedObject)application).DisplayName });
	}

	private SPRunningJob GetRunningJob()
	{
		SPRunningJob result = null;
		try
		{
			result = ((SPJobDefinition)this).Service.RunningJobs.GetInstance(((SPPersistedObject)this).Id, ((SPPersistedObject)((SPJobDefinition)this).Server).Name);
		}
		catch (ArgumentOutOfRangeException)
		{
		}
		return result;
	}

	public static void EnsureJob(SearchServiceApplication application)
	{
		SearchJobDefinitionBase.EnsureSearchTimerJob(application, GetJobName(application), () => new CrawlStoreRebalancerJobDefinition(application));
	}

	public static void DeleteJob(SearchServiceApplication application)
	{
		CrawlStoreRebalancerJobDefinition job = GetJob(application);
		if ((SPPersistedObject)(object)job != (SPPersistedObject)null)
		{
			((SPPersistedObject)job).Delete();
		}
	}

	public override void Execute(Guid targetInstanceId)
	{
		try
		{
			ExecuteCanThrow(targetInstanceId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2232527u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0} (crawl store rebalancer) timer job failed due to an exception: {1}", ((SPJobDefinition)this).Title, ex.ToString());
		}
	}

	private void ExecuteCanThrow(Guid targetInstanceId)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (SearchAdminUtils.IsPostSetupConfigurationRunning())
		{
			ULS.SendTraceTag(919751u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlStoreRebalancerJobDefinition.Execute: Cannot run.  Post setup configuration is running.");
			return;
		}
		if ((SPPersistedObject)(object)base.SearchApplication == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(919752u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlStoreRebalancerJobDefinition.Execute: Cannot run.  Search application '{0}' was not found.", applicationId.ToString());
			return;
		}
		if ((int)((SPPersistedObject)base.SearchApplication).Status != 0)
		{
			ULS.SendTraceTag(1955712u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlStoreRebalancerJobDefinition.Execute: Cannot run.  Search application '{0}' is not online.", applicationId.ToString());
			return;
		}
		int propertyWriteDefaultIfNotFound = RebalancerUtil.GetPropertyWriteDefaultIfNotFound(base.SearchApplication, PauseStartWaitIntervalInSeconds, DefaultPauseStartWaitIntervalInSeconds);
		maximumPauseStartWait = new TimeSpan(0, 0, propertyWriteDefaultIfNotFound);
		int propertyWriteDefaultIfNotFound2 = RebalancerUtil.GetPropertyWriteDefaultIfNotFound(base.SearchApplication, DeleteMovesWaitIntervalInSeconds, DefaultDeleteMovesWaitIntervalInSeconds);
		maximumDeleteMovesWait = new TimeSpan(0, 0, propertyWriteDefaultIfNotFound2);
		maximumRetries = RebalancerUtil.GetPropertyWriteDefaultIfNotFound(base.SearchApplication, MaximumRetries, DefaultMaximumRetries);
		int propertyWriteDefaultIfNotFound3 = RebalancerUtil.GetPropertyWriteDefaultIfNotFound(base.SearchApplication, RefreshIntervalPropertyName, DefaultRefreshIntervalInMinutes);
		partitionInfoRefreshInterval = new TimeSpan(0, propertyWriteDefaultIfNotFound3, 0);
		ULS.SendTraceTag(919754u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CrawlStoreRebalancerJobDefinition.Execute: Execution started for Search application '{0}'.", ((SPPersistedObject)base.SearchApplication).DisplayName);
		PartitionChangeController partitionChangeController = new PartitionChangeController(base.SearchApplication);
		if (partitionChangeController.GetChangeType() == PartitionChangeType.Move)
		{
			ExecutePartitionMove(partitionChangeController);
			return;
		}
		lastDeleteJobPrepStageTransition = DateTime.MinValue;
		SearchServiceApplication searchServiceApplication = ((SPPersistedObject)base.SearchApplication).Clone() as SearchServiceApplication;
		if (partitionChangeController.GetChangeType() == PartitionChangeType.None && (searchServiceApplication.ApplicationState & 0xC) != 0)
		{
			Thread.Sleep(10000);
			searchServiceApplication = ((SPPersistedObject)base.SearchApplication).Clone() as SearchServiceApplication;
			int num = searchServiceApplication.ApplicationState & 0xC;
			if (partitionChangeController.GetChangeType() == PartitionChangeType.None && (num & 0xC) != 0)
			{
				ULS.SendTraceTag(1848715u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Resetting SSA state because there is no partition change registered. Assuming the calling process got killed. Application '{0}', state {1}", ((SPPersistedObject)base.SearchApplication).DisplayName, num);
				if ((num & 4) != 0)
				{
					searchServiceApplication.ResetApplicationState(SearchApplicationState.Rebalance);
				}
				if ((num & 8) != 0)
				{
					searchServiceApplication.ResetApplicationState(SearchApplicationState.MovePartitions);
				}
			}
		}
		Dictionary<int, List<PartitionSplitState>> dictionary = new Dictionary<int, List<PartitionSplitState>>();
		PartitionSplitStateAccessor partitionSplitStateAccessor = new PartitionSplitStateAccessor(base.SearchApplication);
		List<PartitionSplitState> partitionSplitStates = partitionSplitStateAccessor.GetPartitionSplitStates();
		bool flag = false;
		if (partitionSplitStates.Count > 0)
		{
			flag = true;
			foreach (PartitionSplitState item in partitionSplitStates)
			{
				if (!dictionary.ContainsKey(item.MasterPartitionID))
				{
					ULS.SendTraceTag(919756u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlStoreRebalancerJobDefinition.Execute: Found an incompletely split master partition ID {0} on SSA {1}.  Will attempt to resume splitting.", item.MasterPartitionID, ((SPPersistedObject)base.SearchApplication).DisplayName);
					dictionary.Add(item.MasterPartitionID, new List<PartitionSplitState>());
				}
				dictionary[item.MasterPartitionID].Add(item);
			}
		}
		if (!flag)
		{
			if (DateTime.UtcNow - lastPartitionInfoRefresh < partitionInfoRefreshInterval)
			{
				ULS.SendTraceTag(1110557u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CrawlStoreRebalancerJobDefinition.Execute: We didn't recalculate partition sizes this time because we recently calculated them at {0}. We're stopping execution. Next recalculation time: {1}", lastPartitionInfoRefresh.ToLocalTime().ToString(), lastPartitionInfoRefresh.Add(partitionInfoRefreshInterval).ToLocalTime().ToString());
				return;
			}
			CrawlDatabaseInfoAccessor.RefreshCrawlDatabaseInfo(base.SearchApplication);
			lastPartitionInfoRefresh = DateTime.UtcNow;
			CrawlDatabaseInfoAccessor crawlDatabaseInfoAccessor = new CrawlDatabaseInfoAccessor(base.SearchApplication);
			Dictionary<Guid, CrawlDatabaseInfo> crawlDatabaseInfo = crawlDatabaseInfoAccessor.GetCrawlDatabaseInfo();
			int propertyWriteDefaultIfNotFound4 = RebalancerUtil.GetPropertyWriteDefaultIfNotFound(base.SearchApplication, Splitter.SplitThresholdPropertyName, Splitter.DefaultSplitThreshold);
			Splitter splitter = new Splitter(base.SearchApplication, propertyWriteDefaultIfNotFound4);
			List<CrawlDatabaseInfo> crawlDatabases = new List<CrawlDatabaseInfo>(crawlDatabaseInfo.Values);
			dictionary = splitter.GetPartitionSplits(crawlDatabases);
			if (dictionary.Count == 0)
			{
				ULS.SendTraceTag(919759u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.VerboseEx, "CrawlStoreRebalancerJobDefinition.Execute: No partitions on SSA {0} require split. Stopping.", ((SPPersistedObject)base.SearchApplication).DisplayName);
				if (partitionChangeController.GetChangeType() == PartitionChangeType.Split)
				{
					partitionChangeController.EndPartitionChange(PartitionChangeType.Split, remountCrawlComponents: false);
				}
				return;
			}
		}
		lastPartitionInfoRefresh = DateTime.MinValue;
		if (partitionChangeController.GetChangeType() != PartitionChangeType.Split && !partitionChangeController.RegisterPartitionChange(PartitionChangeType.Split, 0, out var text).HasValue)
		{
			ULS.SendTraceTag(919760u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlStoreRebalancerJobDefinition.Execute: Could not register partition split on SSA {0} for the following reason: {1}", ((SPPersistedObject)base.SearchApplication).DisplayName, text);
			return;
		}
		if (!partitionChangeController.IsPausedForRefactoring() && !partitionChangeController.PauseForRefactoring(out failureMessage))
		{
			ULS.SendTraceTag(919761u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.ExecutePartitionMove: Could not pause SSA {0} for the following reason: '{1}'  Will retry next timer job execution.", ((SPPersistedObject)base.SearchApplication).DisplayName);
			return;
		}
		if (!flag)
		{
			try
			{
				foreach (List<PartitionSplitState> value2 in dictionary.Values)
				{
					partitionSplitStateAccessor.SetPartitionSplitStates(value2);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(919762u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.Execute: Failed to persist split state due to exception '{0}'. Stack trace '{1}' Additional information: '{2}'", ex.Message, ex.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex));
				try
				{
					partitionChangeController.EndPartitionChange(PartitionChangeType.Split, remountCrawlComponents: false);
					foreach (int key2 in dictionary.Keys)
					{
						partitionSplitStateAccessor.ClearPartitionSplitState(key2);
					}
					return;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(919763u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.Execute: Persisted partition states are inconsistent!  Failed to clean split state due to exception '{0}'. Stack trace '{1}' Additional information: '{2}'", ex2.Message, ex2.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex2));
					return;
				}
			}
		}
		if (partitionChangeController.GetChangeType() != PartitionChangeType.Split)
		{
			ULS.SendTraceTag(919764u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.Execute: Expected controller to have registered a partition split.  Aborting execution on SSA {0}", ((SPPersistedObject)base.SearchApplication).DisplayName);
			return;
		}
		if (!partitionChangeController.IsPausedForRefactoring())
		{
			ULS.SendTraceTag(919765u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.Execute: Expected to be paused for refactoring but we are not.  Aborting execution on SSA {0}", ((SPPersistedObject)base.SearchApplication).DisplayName);
			return;
		}
		if (dictionary.Count == 0)
		{
			ULS.SendTraceTag(919766u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.Execute: Expected to have partition splits to execute but we do not.  Allowing job to finish to clear state tables.", ((SPPersistedObject)base.SearchApplication).DisplayName);
		}
		int num2 = 0;
		PartitionSplitExecutor partitionSplitExecutor = new PartitionSplitExecutor(base.SearchApplication);
		foreach (KeyValuePair<int, List<PartitionSplitState>> item2 in dictionary)
		{
			int key = item2.Key;
			List<PartitionSplitState> value = item2.Value;
			int num3 = 0;
			while (!partitionSplitExecutor.SplitMasterPartition(key, value))
			{
				num3++;
				if (maximumRetries > 0 && num3 > maximumRetries)
				{
					ULS.SendTraceTag(1955713u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlStoreRebalancerJobDefinition.Execute: Exceeded maximum number of retries ({0}) for a partition split.  Failing job.", maximumRetries);
					throw new InvalidOperationException($"Exceeded maximum number of retries ({maximumRetries}) for a partition split.");
				}
				ULS.SendTraceTag(919767u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlStoreRebalancerJobDefinition.Execute: Split failed for master partition {0}.  Retry attempt {1}", key, num3);
			}
			num2++;
			int num4 = (int)((double)num2 / (double)dictionary.Count * 100.0);
			if (num4 > 100)
			{
				num4 = 100;
			}
			((SPJobDefinition)this).UpdateProgress(num4);
		}
		partitionChangeController.EndPartitionChange(PartitionChangeType.Split, remountCrawlComponents: true);
		((SPJobDefinition)this).UpdateProgress(100);
		CrawlDatabaseInfoAccessor.RefreshCrawlDatabaseInfo(base.SearchApplication);
		ULS.SendTraceTag(919768u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlStoreRebalancerJobDefinition.Execute: Execution finished for SearchApplication '{0}'.", ((SPPersistedObject)base.SearchApplication).DisplayName);
	}

	protected override void ExecuteTimerJob()
	{
	}

	protected override void SetSchedule()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPMinuteSchedule val = new SPMinuteSchedule();
		val.Interval = 1;
		((SPJobDefinition)this).Schedule = (SPSchedule)(object)val;
	}

	protected override void ReportError(string message, string stackTrace)
	{
		ULS.SendTraceTag(919770u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Partition split timer job failed. Timer job name: {0}  Error message: {1}  Stack trace: {2}", ((SPPersistedObject)this).Name, message, stackTrace);
	}

	private void ExecutePartitionMove(PartitionChangeController controller)
	{
		ULS.SendTraceTag(919771u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.ExecutePartitionMove: Found registered partition move for SSA {0}", ((SPPersistedObject)base.SearchApplication).DisplayName);
		PartitionMoveJobState changeState = (PartitionMoveJobState)controller.GetChangeState(PartitionChangeType.Move);
		if (changeState == PartitionMoveJobState.WaitingForDeleteJob)
		{
			if (controller.IsPausedForRefactoring())
			{
				if (lastDeleteJobPrepStageTransition == DateTime.MinValue)
				{
					lastDeleteJobPrepStageTransition = DateTime.UtcNow;
					return;
				}
				TimeSpan timeSpan = DateTime.UtcNow - lastDeleteJobPrepStageTransition;
				if (timeSpan > maximumDeleteMovesWait)
				{
					ULS.SendTraceTag(2146338u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlStoreRebalancerJobDefinition.ExecutePartitionMove: Exceeded maximum wait time {0} for delete partition moves to be persisted. Actual wait time: {1}", maximumDeleteMovesWait.ToString(), timeSpan.ToString());
					PartitionMoveStateAccessor partitionMoveStateAccessor = new PartitionMoveStateAccessor(base.SearchApplication);
					partitionMoveStateAccessor.ClearPartitionMoveState();
					controller.EndPartitionChange(PartitionChangeType.Move, remountCrawlComponents: false);
					lastDeleteJobPrepStageTransition = DateTime.MinValue;
				}
			}
			else if (!controller.IsPausingForRefactoring())
			{
				if (lastDeleteJobPrepStageTransition == DateTime.MinValue)
				{
					lastDeleteJobPrepStageTransition = DateTime.UtcNow;
					return;
				}
				TimeSpan timeSpan2 = DateTime.UtcNow - lastDeleteJobPrepStageTransition;
				if (timeSpan2 > maximumPauseStartWait)
				{
					ULS.SendTraceTag(2146339u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlStoreRebalancerJobDefinition.ExecutePartitionMove: Exceeded maximum wait time {0} for the pause to be started. Actual wait time: {1}", maximumPauseStartWait.ToString(), timeSpan2.ToString());
					PartitionMoveStateAccessor partitionMoveStateAccessor2 = new PartitionMoveStateAccessor(base.SearchApplication);
					partitionMoveStateAccessor2.ClearPartitionMoveState();
					controller.EndPartitionChange(PartitionChangeType.Move, remountCrawlComponents: false);
					lastDeleteJobPrepStageTransition = DateTime.MinValue;
				}
			}
			else
			{
				lastDeleteJobPrepStageTransition = DateTime.MinValue;
			}
			return;
		}
		lastDeleteJobPrepStageTransition = DateTime.MinValue;
		if (changeState == PartitionMoveJobState.WaitingForJob)
		{
			if (!controller.IsPausedForRefactoring() && !controller.PauseForRefactoring(out var _))
			{
				ULS.SendTraceTag(919772u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.ExecutePartitionMove: Could not pause SSA {0} for the following reason: '{1}'  Will retry next timer job execution.", ((SPPersistedObject)base.SearchApplication).DisplayName);
				return;
			}
			try
			{
				GenerateAndPersistPartitionMovesForRebalancing();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(16868946u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlStoreRebalancerJobDefinition.ExecutePartitionMove: GenerateAndPersistPartitionMovesForRebalancing failed ; the move is recalled. {0}", ex.ToString());
				PartitionMoveStateAccessor partitionMoveStateAccessor3 = new PartitionMoveStateAccessor(base.SearchApplication);
				partitionMoveStateAccessor3.ClearPartitionMoveState();
				controller.EndPartitionChange(PartitionChangeType.Move, remountCrawlComponents: false);
				lastDeleteJobPrepStageTransition = DateTime.MinValue;
				return;
			}
			controller.SetChangeState(PartitionChangeType.Move, 2);
		}
		PartitionMoveWorkItemQueue queue = PartitionMoveWorkItemQueue.GetQueue(base.SearchApplication);
		if (queue == null)
		{
			ULS.SendTraceTag(919773u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.ExecutePartitionMove: Queue is null.  Aborting execution on SSA {0}", ((SPPersistedObject)base.SearchApplication).DisplayName);
			return;
		}
		Interlocked.Exchange(ref moveFailuresThisExecution, 0);
		while (IsPartitionMoveJobIncomplete())
		{
			if (moveFailuresThisExecution > maximumRetries)
			{
				ULS.SendTraceTag(1955714u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlStoreRebalancerJobDefinition.ExecutePartitionMove: Exceeded maximum number of retries ({0}) for a partition move.  Failing job.", maximumRetries);
				throw new InvalidOperationException($"Exceeded maximum number of retries ({maximumRetries}) for a partition ExecutePartitionMove.");
			}
			UpdatePartitionMoveJobState();
			PartitionMoveWorkItem partitionMoveWorkItem = null;
			try
			{
				partitionMoveWorkItem = queue.GetNextWorkItem();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(919774u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.ExecutePartitionMove: Failed to get next work item from queue due to exception '{0}'. Stack trace '{1}' Additional information: '{2}'", ex2.Message, ex2.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex2));
			}
			if (partitionMoveWorkItem != null)
			{
				bool flag = true;
				int num = 0;
				while (flag)
				{
					try
					{
						WaitCallback callBack = RunExecutor;
						ThreadPool.QueueUserWorkItem(callBack, partitionMoveWorkItem);
						flag = false;
					}
					catch (Exception ex3)
					{
						num++;
						ULS.SendTraceTag(919775u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.ExecutePartitionMove: Failed to get enqueue next work item in thread pool on attempt {0} due to exception '{1}'. Stack trace '{2}' Additional information: '{3}'", num, ex3.Message, ex3.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex3));
					}
				}
			}
			((SPJobDefinition)this).UpdateProgress(GetPercentProgress());
			Thread.Sleep(QueueUpdateSleepIntervalInMillis);
		}
		PartitionMoveStateAccessor partitionMoveStateAccessor4 = new PartitionMoveStateAccessor(base.SearchApplication);
		bool flag2 = true;
		int num2 = 0;
		while (flag2)
		{
			try
			{
				partitionMoveStateAccessor4.ClearPartitionMoveState();
				flag2 = false;
			}
			catch (Exception ex4)
			{
				num2++;
				ULS.SendTraceTag(919776u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.ExecutePartitionMove: Failed to clear partition move states on attempt {0} due to exception '{1}'. Stack trace '{2}' Additional information: '{3}'", num2, ex4.Message, ex4.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex4));
			}
		}
		controller.EndPartitionChange(PartitionChangeType.Move, remountCrawlComponents: true);
		((SPJobDefinition)this).UpdateProgress(100);
		CrawlDatabaseInfoAccessor.RefreshCrawlDatabaseInfo(base.SearchApplication);
	}

	private void GenerateAndPersistPartitionMovesForRebalancing()
	{
		CrawlLog crawlLog = new CrawlLog(base.SearchApplication);
		Dictionary<Guid, CrawlDatabaseInfo> crawlDatabaseInfo = crawlLog.GetCrawlDatabaseInfo();
		List<CrawlDatabaseInfo> crawlDatabases = new List<CrawlDatabaseInfo>(crawlDatabaseInfo.Values);
		RebalancerConfiguration config = RebalancerConfiguration.ReadFromRegistry(base.SearchApplication);
		Rebalancer rebalancer = new Rebalancer(base.SearchApplication, config);
		List<PartitionMove> partitionMoveStates = rebalancer.Rebalance(crawlDatabases);
		PartitionMoveStateAccessor partitionMoveStateAccessor = new PartitionMoveStateAccessor(base.SearchApplication);
		try
		{
			partitionMoveStateAccessor.SetPartitionMoveStates(partitionMoveStates);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(919777u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.GenerateAndPersistPartitionMovesForRebalancing: Failed to persist move state due to exception '{0}'. Stack trace '{1}' Additional information: '{2}'", ex.Message, ex.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex));
			try
			{
				partitionMoveStateAccessor.ClearPartitionMoveState();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(919778u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.GenerateAndPersistPartitionMovesForRebalancing: Persisted partition states are inconsistent!  Failed to clean move state due to exception '{0}'. Stack trace '{1}' Additional information: '{2}'", ex2.Message, ex2.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex2));
				throw ex2;
			}
			throw ex;
		}
	}

	private void UpdatePartitionMoveJobState()
	{
		PartitionChangeController partitionChangeController = new PartitionChangeController(base.SearchApplication);
		PartitionMoveJobState partitionMoveJobState = PartitionMoveJobState.WaitingForJob;
		try
		{
			PartitionChangeType changeType = partitionChangeController.GetChangeType();
			if (changeType != PartitionChangeType.Move)
			{
				throw new InvalidOperationException("Expected change type of Move!");
			}
			partitionMoveJobState = (PartitionMoveJobState)partitionChangeController.GetChangeState(PartitionChangeType.Move);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(919779u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.UpdatePartitionMoveJobState: Update failed.  Failed to get change state state due to exception '{0}'. Stack trace '{1}' Additional information: '{2}'", ex.Message, ex.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex));
			return;
		}
		PartitionMoveStateAccessor partitionMoveStateAccessor = new PartitionMoveStateAccessor(base.SearchApplication);
		List<PartitionMove> list = new List<PartitionMove>();
		try
		{
			list = partitionMoveStateAccessor.GetPartitionMoveStates();
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(921600u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.UpdatePartitionMoveJobState: Update failed.  Failed to read move states state due to exception '{0}'. Stack trace '{1}' Additional information: '{2}'", ex2.Message, ex2.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex2));
			return;
		}
		bool flag = true;
		foreach (PartitionMove item in list)
		{
			switch (partitionMoveJobState)
			{
			case PartitionMoveJobState.Executing:
				if (item.Location != PartitionLocation.Destination || item.CurrentWorkItemStatus.State != WorkItemState.Complete || item.CurrentWorkItemType != WorkItemType.DeleteFromSource)
				{
					flag = false;
				}
				break;
			case PartitionMoveJobState.Stopping:
				if ((item.Location != PartitionLocation.Source || item.CurrentWorkItemStatus.State != WorkItemState.Complete || item.CurrentWorkItemType != WorkItemType.None) && (item.Location != PartitionLocation.Destination || item.CurrentWorkItemStatus.State != WorkItemState.Complete || item.CurrentWorkItemType != WorkItemType.DeleteFromSource))
				{
					flag = false;
					goto end_IL_016c;
				}
				break;
			}
			continue;
			end_IL_016c:
			break;
		}
		if (flag)
		{
			try
			{
				partitionChangeController.SetChangeState(PartitionChangeType.Move, 4);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(921601u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.UpdatePartitionMoveJobState: Failed to update job state due to exception '{0}'. Stack trace '{1}' Additional information: '{2}'", ex3.Message, ex3.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex3));
			}
		}
	}

	private bool IsPartitionMoveJobIncomplete()
	{
		PartitionChangeController partitionChangeController = new PartitionChangeController(base.SearchApplication);
		PartitionMoveJobState partitionMoveJobState = PartitionMoveJobState.WaitingForJob;
		try
		{
			PartitionChangeType changeType = partitionChangeController.GetChangeType();
			if (changeType != PartitionChangeType.Move)
			{
				throw new InvalidOperationException("Expected change type of Move!");
			}
			partitionMoveJobState = (PartitionMoveJobState)partitionChangeController.GetChangeState(PartitionChangeType.Move);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(921602u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.IsPartitionMoveJobIncomplete: Failed to get change state state due to exception '{0}'. Stack trace '{1}' Additional information: '{2}'", ex.Message, ex.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex));
			return true;
		}
		if (partitionMoveJobState == PartitionMoveJobState.Complete)
		{
			return false;
		}
		return true;
	}

	private int GetPercentProgress()
	{
		PartitionMoveStateAccessor partitionMoveStateAccessor = new PartitionMoveStateAccessor(base.SearchApplication);
		int num = 0;
		try
		{
			List<PartitionMove> partitionMoveStates = partitionMoveStateAccessor.GetPartitionMoveStates();
			int num2 = 0;
			int num3 = 0;
			foreach (PartitionMove item in partitionMoveStates)
			{
				num2 += item.DocumentCount;
				if (item.CurrentWorkItemStatus.State == WorkItemState.Complete)
				{
					num3 += item.DocumentCount;
				}
			}
			if (num2 != 0)
			{
				num = (int)((double)num3 / (double)num2);
				if (num > 100)
				{
					num = 100;
				}
			}
			else
			{
				num = 0;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(921603u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.GetPercentProgress: Failed to read move states due to exception '{0}'. Stack trace '{1}' Additional information: '{2}'", ex.Message, ex.StackTrace, SqlExceptionReader.GetSqlErrorsAsString(ex));
		}
		return num;
	}

	public void RunExecutor(object o)
	{
		if (o == null)
		{
			ULS.SendTraceTag(921604u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.RunExecutor: Supplied object is null.");
			return;
		}
		if (!(o is PartitionMoveWorkItem workItem))
		{
			ULS.SendTraceTag(921605u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "CrawlStoreRebalancerJobDefinition.RunExecutor: Supplied object is not a PartitionMoveWorkItem.");
			return;
		}
		PartitionMoveWorkItemExecutor partitionMoveWorkItemExecutor = new PartitionMoveWorkItemExecutor(base.SearchApplication, workItem);
		if (partitionMoveWorkItemExecutor.Execute())
		{
			ULS.SendTraceTag(921606u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlStoreRebalancerJobDefinition.RunExecutor: Executor succeeded.");
			return;
		}
		ULS.SendTraceTag(921607u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlStoreRebalancerJobDefinition.RunExecutor: Executor failed.");
		Interlocked.Increment(ref moveFailuresThisExecution);
		if (moveFailuresThisExecution > maximumRetries)
		{
			ULS.SendTraceTag(1955715u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "CrawlStoreRebalancerJobDefinition.RunExecutor: Maximum number of failures ({0}) exceeded. Should throw the next time we try to dequeue a work item.", maximumRetries);
		}
	}
}
