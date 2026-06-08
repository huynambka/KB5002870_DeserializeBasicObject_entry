using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Translation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal abstract class TranslationTimerJobDefinition : SPWorkItemJobDefinition
{
	private WorkItemTimerJobState workItemTimerJobState;

	public override bool EnableBackup => true;

	internal abstract string JobName { get; }

	protected virtual IterationGranularity CancellationGranularity => IterationGranularity.SiteCollection;

	protected virtual IterationGranularity ResumeGranularity => IterationGranularity.SiteCollection;

	protected TranslationTimerJobDefinition()
	{
	}

	protected TranslationTimerJobDefinition(string name, SPWebApplication webApp)
		: base(name, webApp)
	{
	}

	public override void Execute(SPJobState jobState)
	{
		DateTime utcNow = DateTime.UtcNow;
		ULS.SendTraceTag(1639390u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "{0} has started", JobName);
		workItemTimerJobState = new WorkItemTimerJobState(fetchWeb: true);
		try
		{
			((SPWorkItemJobDefinition)this).Execute(jobState);
		}
		finally
		{
			workItemTimerJobState.Dispose();
			workItemTimerJobState = null;
		}
		DateTime utcNow2 = DateTime.UtcNow;
		ULS.SendTraceTag(1639391u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "{0} has finished.\nTime Spent: {1}", JobName, utcNow2.Subtract(utcNow).ToString());
	}

	protected sealed override bool ProcessWorkItems(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPJobState jobState)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)contentDatabase, "contentDatabase");
		CommonUtilities.ConfirmNotNull((object)contentDatabase.WebApplication, "contentDatabase.WebApplication");
		CommonUtilities.ConfirmNotNull((object)((SPPersistedObject)contentDatabase.WebApplication).Farm, "contentDatabase.WebApplication.Farm");
		CommonUtilities.ConfirmNotNull((object)workItems, "workItems");
		CommonUtilities.ConfirmNotNull((object)jobState, "jobState");
		DateTime nextIteration = GetNextIteration();
		SPFarm farm = ((SPPersistedObject)contentDatabase.WebApplication).Farm;
		TranslationThrottlingSettings translationThrottlingSettings = ((SPPersistedObject)farm).GetChild<TranslationThrottlingSettings>(TranslationThrottlingSettings.persistedObjectName);
		if ((SPPersistedObject)(object)translationThrottlingSettings == (SPPersistedObject)null)
		{
			translationThrottlingSettings = new TranslationThrottlingSettings(farm);
		}
		ThrottlingManager throttlingManager = new ThrottlingManager(workItems, translationThrottlingSettings);
		DateTime yieldTime;
		SPWorkItem nextWorkItem = throttlingManager.GetNextWorkItem(out yieldTime, jobState.ShouldStop);
		while (nextWorkItem != null)
		{
			DateTime utcNow = DateTime.UtcNow;
			RecordCollection records = new RecordCollection();
			ProcessWorkItemResult workItemResults = ProcessWorkItemResult.Failed;
			SPSite val = new SPSite(nextWorkItem.SiteId);
			try
			{
				SPWeb val2 = val.OpenWeb(nextWorkItem.WebId);
				try
				{
					CachedVariationSettings val3 = CachedVariationSettings.CreateVariationSettings(val);
					ThreadCultureScope val4 = new ThreadCultureScope(val3.RootWebLocale, val3.RootWebUICulture);
					try
					{
						TranslationPayload payload = null;
						try
						{
							workItemResults = ProcessWorkItemCore(nextWorkItem, workItems, jobState, val2, yieldTime, records, out payload);
						}
						finally
						{
							DateTime utcNow2 = DateTime.UtcNow;
							throttlingManager.UpdateWorkItem(nextWorkItem, workItems, workItemResults, records, val, val2, utcNow2 - utcNow, payload);
						}
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			nextWorkItem = throttlingManager.GetNextWorkItem(out yieldTime, jobState.ShouldStop);
			if (!jobState.ShouldStop && (nextWorkItem == null || nextIteration < DateTime.UtcNow))
			{
				CheckForAndEnqueueAdditionalWorkItems(contentDatabase, throttlingManager);
				if (nextIteration < DateTime.UtcNow)
				{
					ULS.SendTraceTag(2363656u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationTimerJobDefinition.ProcessWorkItems: Exceeded scheduled run time, will attempt to process for another scheduled iteration or until no work items remain. (Job Name: {0}, Content DB: {1})", JobName, ((SPPersistedObject)contentDatabase).DisplayName);
					nextIteration = GetNextIteration();
				}
				if (nextWorkItem == null)
				{
					ULS.SendTraceTag(2363657u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationTimerJobDefinition.ProcessWorkItems: Completed processing current batch, attempting to find new Work Items to process. (Job Name: {0}, Content DB: {1})", JobName, ((SPPersistedObject)contentDatabase).DisplayName);
					nextWorkItem = throttlingManager.GetNextWorkItem(out yieldTime, jobState.ShouldStop);
				}
			}
		}
		return !jobState.ShouldStop;
	}

	protected abstract ProcessWorkItemResult ProcessWorkItemCore(SPWorkItem workItem, SPWorkItemCollection workItems, SPJobState jobState, SPWeb web, DateTime yieldTime, RecordCollection records, out TranslationPayload payload);

	private void CheckForAndEnqueueAdditionalWorkItems(SPContentDatabase contentDatabase, ThrottlingManager throttlingManager)
	{
		CommonUtilities.ConfirmNotNull((object)contentDatabase, "contentDatabase");
		CommonUtilities.ConfirmNotNull((object)throttlingManager, "throttlingManager");
		SPWorkItemCollection activeWorkItems = contentDatabase.GetActiveWorkItems(((SPWorkItemJobDefinition)this).WorkItemType());
		if (((SPBaseCollection)activeWorkItems).Count > 0)
		{
			ULS.SendTraceTag(2363658u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationTimerJobDefinition.CheckForAndEnqueueAdditionalWorkItems: Found additional Jobs to process, enqueueing. (Job Name: {0}, Content DB: {1}, Additional Work Items: {2})", JobName, ((SPPersistedObject)contentDatabase).DisplayName, ((SPBaseCollection)activeWorkItems).Count);
			throttlingManager.EnqueueAdditionalWorkItems(activeWorkItems);
		}
	}

	private DateTime GetNextIteration()
	{
		if (((SPJobDefinition)this).Schedule is SPMinuteSchedule)
		{
			SPSchedule schedule = ((SPJobDefinition)this).Schedule;
			SPMinuteSchedule val = (SPMinuteSchedule)(object)((schedule is SPMinuteSchedule) ? schedule : null);
			return DateTime.UtcNow + new TimeSpan(0, val.Interval, 0);
		}
		if (((SPJobDefinition)this).Schedule is SPHourlySchedule)
		{
			return DateTime.UtcNow.AddHours(1.0);
		}
		if (((SPJobDefinition)this).Schedule is SPDailySchedule)
		{
			return DateTime.UtcNow.AddDays(1.0);
		}
		if (((SPJobDefinition)this).Schedule is SPMonthlySchedule)
		{
			return DateTime.UtcNow.AddMonths(1);
		}
		return DateTime.UtcNow.AddYears(1);
	}
}
