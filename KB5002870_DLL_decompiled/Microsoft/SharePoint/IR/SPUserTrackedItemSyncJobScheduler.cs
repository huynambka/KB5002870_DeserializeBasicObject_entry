using System;
using System.Globalization;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR;

internal class SPUserTrackedItemSyncJobScheduler
{
	private const string SyncJobLastScheduledTimeKey = "_VTI_IR_SyncJobLastScheduledTime";

	private const string SyncJobWorkitemIdKey = "_VTI_IR_SyncJobWorkItemId";

	private static readonly Guid SupportAlwaysSchedulingSyncJobWorkItem = new Guid("{486BD3AD-55FD-4B24-B5ED-7605B5A5AAFE}");

	private static readonly TimeSpan WorkItemScheduleInterval = TimeSpan.FromHours(6.0);

	private SPUserTrackedItemSyncJobConfiguration configuration;

	private SPUserTrackedItemSyncJobConfiguration Configuration
	{
		get
		{
			if (configuration == null)
			{
				configuration = SPUserTrackedItemSyncJobConfiguration.GetConfiguration();
			}
			return configuration;
		}
	}

	internal static void EnsureSyncJobWorkItemForCurrentUser()
	{
		try
		{
			string mySiteUrl = ItemReferenceUtil.GetStorageSiteUrl();
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using SPSite mySite = new SPSite(mySiteUrl);
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SWMAutoBackoffSyncJob))
				{
					SPUserTrackedItemSyncJobScheduler sPUserTrackedItemSyncJobScheduler = new SPUserTrackedItemSyncJobScheduler();
					sPUserTrackedItemSyncJobScheduler.EnsureAutoBackoffWorkItem(mySite, force: false);
				}
				else
				{
					EnsureSyncJobWorkItem(mySite, force: false);
				}
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(33568603u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to schedule work item. Error: {0}", ex);
			throw;
		}
	}

	private static DateTime GetLastScheduledTime(SPWeb rootWeb)
	{
		if (rootWeb.AllProperties.ContainsKey("_VTI_IR_SyncJobLastScheduledTime"))
		{
			object obj = null;
			try
			{
				obj = rootWeb.AllProperties["_VTI_IR_SyncJobLastScheduledTime"];
				return (DateTime)obj;
			}
			catch (InvalidCastException)
			{
				ULS.SendTraceTag(33568605u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Cannot get the last scheduled time since the value {0} cannot be cast to DateTime.", obj);
			}
		}
		return DateTime.MinValue;
	}

	internal static void EnsureSyncJobWorkItem(SPSite mySite, bool force)
	{
		if (mySite == null)
		{
			throw new ArgumentNullException("mySite");
		}
		if (mySite.RootWebTemplateId != SPWebTemplate.WebTemplate.MySitePersonalWebTemplate)
		{
			throw new InvalidOperationException("The TrackedItemUpdate work item can only be added to a MySite.");
		}
		DateTime utcNow = DateTime.UtcNow;
		DateTime dateTime = DateTime.MinValue;
		SPWeb rootWeb = mySite.RootWeb;
		ULS.SendTraceTag(33568604u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Trying to schedule tracked item sync job for MySite [Url = '{0}', Id = '{1}']", mySite.Url, mySite.ID);
		if (!SPKillSwitch.IsActivated(SupportAlwaysSchedulingSyncJobWorkItem, "4/18/2018", "Support always scheduling sync job work item."))
		{
			if (!force)
			{
				dateTime = GetLastScheduledTime(rootWeb);
			}
		}
		else if (rootWeb.AllProperties.ContainsKey("_VTI_IR_SyncJobLastScheduledTime"))
		{
			object obj = null;
			try
			{
				obj = rootWeb.AllProperties["_VTI_IR_SyncJobLastScheduledTime"];
				dateTime = (DateTime)obj;
			}
			catch (InvalidCastException)
			{
				ULS.SendTraceTag(36988192u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Cannot get the last scheduled time since the value {0} cannot be cast to DateTime.", obj);
			}
		}
		if (dateTime + WorkItemScheduleInterval < utcNow)
		{
			IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_SyncJob, SPOperationId.ItemReference_SyncJob_AddWorkItem);
			try
			{
				((QosEventBase)itemReferenceQosEvent).CallerId = mySite.OwnerLoginName;
				rootWeb.AllProperties["_VTI_IR_SyncJobLastScheduledTime"] = utcNow;
				rootWeb.Update();
				mySite.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, SPUserTrackedItemSyncJob.WorkItemTypeGuid, mySite.RootWeb.ID, mySite.RootWeb.ID, 0, fSetWebId: false, Guid.Empty, Guid.Empty, 0, null, string.Empty, Guid.Empty);
				ULS.SendTraceTag(33568606u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Successfully scheduled update job.");
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, "Success", 0, (string)null);
				return;
			}
			catch (Exception ex2)
			{
				((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, "Unexpected failure", 0, ex2.ToString());
				throw;
			}
			finally
			{
				SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "EnsureSyncJobWorkItem", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\SPUserTrackedItemSyncJob.cs", 494);
			}
		}
		ULS.SendTraceTag(33568607u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "The previous work item was scheduled at {0} and it is too early to schedule the next one.", dateTime);
	}

	internal void EnsureAutoBackoffWorkItem(SPSite mySite, bool force)
	{
		if (mySite == null)
		{
			throw new ArgumentNullException("mySite");
		}
		if (mySite.RootWebTemplateId != SPWebTemplate.WebTemplate.MySitePersonalWebTemplate)
		{
			throw new InvalidOperationException("The TrackedItemUpdate work item can only be added to a MySite.");
		}
		ULS.SendTraceTag(36284187u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Trying to schedule tracked item sync job for MySite [Url = '{0}', Id = '{1}']", mySite.Url, mySite.ID);
		DateTime utcNow = DateTime.UtcNow;
		SPWeb rootWeb = mySite.RootWeb;
		DateTime dateTime = DateTime.MinValue;
		if (!SPKillSwitch.IsActivated(SupportAlwaysSchedulingSyncJobWorkItem, "4/18/2018", "Support always scheduling sync job work item."))
		{
			if (!force)
			{
				dateTime = GetScheduleTime(rootWeb);
			}
		}
		else
		{
			dateTime = GetScheduleTime(rootWeb);
		}
		if (dateTime.AddMinutes(Configuration.MinTimeInMinutesBetweenRuns) >= utcNow)
		{
			ULS.SendTraceTag(36284188u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "The previous work item was scheduled at {0} and it is too early to schedule the next one.", dateTime);
			return;
		}
		IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_SyncJob, SPOperationId.ItemReference_SyncJob_AddAutoBackoffWorkItem);
		((QosEventBase)itemReferenceQosEvent).CallerId = mySite.OwnerLoginName;
		try
		{
			Guid gWorkItemId = Guid.NewGuid();
			SPUserTrackedItemSyncJobPayload sPUserTrackedItemSyncJobPayload = new SPUserTrackedItemSyncJobPayload();
			sPUserTrackedItemSyncJobPayload.RunCount = 0;
			sPUserTrackedItemSyncJobPayload.TimeInitiallyScheduled = utcNow;
			sPUserTrackedItemSyncJobPayload.WaitTimeBeforeNextRun = Configuration.MinTimeInMinutesBetweenRuns;
			SPUserTrackedItemSyncJobPayload sPUserTrackedItemSyncJobPayload2 = sPUserTrackedItemSyncJobPayload;
			mySite.AddWorkItem(gWorkItemId, DateTime.UtcNow, SPUserTrackedItemSyncJob.WorkItemTypeGuid, mySite.RootWeb.ID, mySite.RootWeb.ID, 0, fSetWebId: false, Guid.Empty, Guid.Empty, 0, null, sPUserTrackedItemSyncJobPayload2.Serialize(), Guid.Empty);
			rootWeb.AllProperties["_VTI_IR_SyncJobLastScheduledTime"] = utcNow;
			rootWeb.AllProperties["_VTI_IR_SyncJobWorkItemId"] = gWorkItemId.ToString("D", CultureInfo.InvariantCulture);
			rootWeb.Update();
			ULS.SendTraceTag(36284189u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Successfully scheduled auto-backoff update job.");
			((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, "Success auto-backoff", 0, (string)null);
		}
		catch (Exception ex)
		{
			((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, "Unexpected failure", 0, ex.ToString());
			throw;
		}
		finally
		{
			SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "EnsureAutoBackoffWorkItem", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\SPUserTrackedItemSyncJob.cs", 605);
		}
	}

	internal static DateTime GetScheduleTime(SPWeb web)
	{
		return GetConfiguration(web, "_VTI_IR_SyncJobLastScheduledTime", DateTime.MinValue);
	}

	internal static Guid GetScheduledWorkItemId(SPWeb web)
	{
		string text = GetConfiguration<string>(web, "_VTI_IR_SyncJobWorkItemId", null);
		if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out var result))
		{
			return result;
		}
		return Guid.Empty;
	}

	private static T GetConfiguration<T>(SPWeb web, string key, T defaultValue)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (web.AllProperties.ContainsKey(key))
		{
			try
			{
				object obj = web.AllProperties[key];
				return (T)obj;
			}
			catch (InvalidCastException ex)
			{
				ULS.SendTraceTag(36284190u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Cannot get the value for '{0}'. Error: {1}", key, ex);
			}
		}
		return defaultValue;
	}
}
