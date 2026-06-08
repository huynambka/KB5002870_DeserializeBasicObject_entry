using System;
using System.Globalization;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BFE RID: 7166
	internal class SPUserTrackedItemSyncJobScheduler
	{
		// Token: 0x170056EB RID: 22251
		// (get) Token: 0x06011CEF RID: 72943 RVA: 0x006E37D4 File Offset: 0x006E19D4
		private SPUserTrackedItemSyncJobConfiguration Configuration
		{
			get
			{
				if (this.configuration == null)
				{
					this.configuration = SPUserTrackedItemSyncJobConfiguration.GetConfiguration();
				}
				return this.configuration;
			}
		}

		// Token: 0x06011CF0 RID: 72944 RVA: 0x006E385C File Offset: 0x006E1A5C
		internal static void EnsureSyncJobWorkItemForCurrentUser()
		{
			try
			{
				string mySiteUrl = ItemReferenceUtil.GetStorageSiteUrl();
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using (SPSite spsite = new SPSite(mySiteUrl))
					{
						if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SWMAutoBackoffSyncJob))
						{
							SPUserTrackedItemSyncJobScheduler spuserTrackedItemSyncJobScheduler = new SPUserTrackedItemSyncJobScheduler();
							spuserTrackedItemSyncJobScheduler.EnsureAutoBackoffWorkItem(spsite, false);
						}
						else
						{
							SPUserTrackedItemSyncJobScheduler.EnsureSyncJobWorkItem(spsite, false);
						}
					}
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(33568603U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to schedule work item. Error: {0}", new object[] { ex });
				throw;
			}
		}

		// Token: 0x06011CF1 RID: 72945 RVA: 0x006E38C4 File Offset: 0x006E1AC4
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
					ULS.SendTraceTag(33568605U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Cannot get the last scheduled time since the value {0} cannot be cast to DateTime.", new object[] { obj });
				}
			}
			return DateTime.MinValue;
		}

		// Token: 0x06011CF2 RID: 72946 RVA: 0x006E393C File Offset: 0x006E1B3C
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
			ULS.SendTraceTag(33568604U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Trying to schedule tracked item sync job for MySite [Url = '{0}', Id = '{1}']", new object[] { mySite.Url, mySite.ID });
			if (!SPKillSwitch.IsActivated(SPUserTrackedItemSyncJobScheduler.SupportAlwaysSchedulingSyncJobWorkItem, "4/18/2018", "Support always scheduling sync job work item."))
			{
				if (!force)
				{
					dateTime = SPUserTrackedItemSyncJobScheduler.GetLastScheduledTime(rootWeb);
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
					ULS.SendTraceTag(36988192U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Cannot get the last scheduled time since the value {0} cannot be cast to DateTime.", new object[] { obj });
				}
			}
			if (dateTime + SPUserTrackedItemSyncJobScheduler.WorkItemScheduleInterval < utcNow)
			{
				IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_SyncJob, SPOperationId.ItemReference_SyncJob_AddWorkItem);
				try
				{
					try
					{
						itemReferenceQosEvent.CallerId = mySite.OwnerLoginName;
						rootWeb.AllProperties["_VTI_IR_SyncJobLastScheduledTime"] = utcNow;
						rootWeb.Update();
						mySite.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, SPUserTrackedItemSyncJob.WorkItemTypeGuid, mySite.RootWeb.ID, mySite.RootWeb.ID, 0, false, Guid.Empty, Guid.Empty, 0, null, string.Empty, Guid.Empty);
						ULS.SendTraceTag(33568606U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Successfully scheduled update job.");
						itemReferenceQosEvent.SetResult(QosErrorType.Success, "Success", 0, null);
					}
					catch (Exception ex)
					{
						itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, "Unexpected failure", 0, ex.ToString());
						throw;
					}
					return;
				}
				finally
				{
					SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "EnsureSyncJobWorkItem", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\SPUserTrackedItemSyncJob.cs", 494);
				}
			}
			ULS.SendTraceTag(33568607U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "The previous work item was scheduled at {0} and it is too early to schedule the next one.", new object[] { dateTime });
		}

		// Token: 0x06011CF3 RID: 72947 RVA: 0x006E3B74 File Offset: 0x006E1D74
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
			ULS.SendTraceTag(36284187U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Trying to schedule tracked item sync job for MySite [Url = '{0}', Id = '{1}']", new object[] { mySite.Url, mySite.ID });
			DateTime utcNow = DateTime.UtcNow;
			SPWeb rootWeb = mySite.RootWeb;
			DateTime dateTime = DateTime.MinValue;
			if (!SPKillSwitch.IsActivated(SPUserTrackedItemSyncJobScheduler.SupportAlwaysSchedulingSyncJobWorkItem, "4/18/2018", "Support always scheduling sync job work item."))
			{
				if (!force)
				{
					dateTime = SPUserTrackedItemSyncJobScheduler.GetScheduleTime(rootWeb);
				}
			}
			else
			{
				dateTime = SPUserTrackedItemSyncJobScheduler.GetScheduleTime(rootWeb);
			}
			if (dateTime.AddMinutes((double)this.Configuration.MinTimeInMinutesBetweenRuns) >= utcNow)
			{
				ULS.SendTraceTag(36284188U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "The previous work item was scheduled at {0} and it is too early to schedule the next one.", new object[] { dateTime });
				return;
			}
			IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_SyncJob, SPOperationId.ItemReference_SyncJob_AddAutoBackoffWorkItem);
			itemReferenceQosEvent.CallerId = mySite.OwnerLoginName;
			try
			{
				Guid guid = Guid.NewGuid();
				SPUserTrackedItemSyncJobPayload spuserTrackedItemSyncJobPayload = new SPUserTrackedItemSyncJobPayload
				{
					RunCount = 0,
					TimeInitiallyScheduled = utcNow,
					WaitTimeBeforeNextRun = this.Configuration.MinTimeInMinutesBetweenRuns
				};
				mySite.AddWorkItem(guid, DateTime.UtcNow, SPUserTrackedItemSyncJob.WorkItemTypeGuid, mySite.RootWeb.ID, mySite.RootWeb.ID, 0, false, Guid.Empty, Guid.Empty, 0, null, spuserTrackedItemSyncJobPayload.Serialize(), Guid.Empty);
				rootWeb.AllProperties["_VTI_IR_SyncJobLastScheduledTime"] = utcNow;
				rootWeb.AllProperties["_VTI_IR_SyncJobWorkItemId"] = guid.ToString("D", CultureInfo.InvariantCulture);
				rootWeb.Update();
				ULS.SendTraceTag(36284189U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Successfully scheduled auto-backoff update job.");
				itemReferenceQosEvent.SetResult(QosErrorType.Success, "Success auto-backoff", 0, null);
			}
			catch (Exception ex)
			{
				itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, "Unexpected failure", 0, ex.ToString());
				throw;
			}
			finally
			{
				SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "EnsureAutoBackoffWorkItem", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\SPUserTrackedItemSyncJob.cs", 605);
			}
		}

		// Token: 0x06011CF4 RID: 72948 RVA: 0x006E3DA4 File Offset: 0x006E1FA4
		internal static DateTime GetScheduleTime(SPWeb web)
		{
			return SPUserTrackedItemSyncJobScheduler.GetConfiguration<DateTime>(web, "_VTI_IR_SyncJobLastScheduledTime", DateTime.MinValue);
		}

		// Token: 0x06011CF5 RID: 72949 RVA: 0x006E3DB8 File Offset: 0x006E1FB8
		internal static Guid GetScheduledWorkItemId(SPWeb web)
		{
			string text = SPUserTrackedItemSyncJobScheduler.GetConfiguration<string>(web, "_VTI_IR_SyncJobWorkItemId", null);
			Guid guid;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid))
			{
				return guid;
			}
			return Guid.Empty;
		}

		// Token: 0x06011CF6 RID: 72950 RVA: 0x006E3DEC File Offset: 0x006E1FEC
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
					return (T)((object)obj);
				}
				catch (InvalidCastException ex)
				{
					ULS.SendTraceTag(36284190U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Cannot get the value for '{0}'. Error: {1}", new object[] { key, ex });
				}
				return defaultValue;
			}
			return defaultValue;
		}

		// Token: 0x0400BA73 RID: 47731
		private const string SyncJobLastScheduledTimeKey = "_VTI_IR_SyncJobLastScheduledTime";

		// Token: 0x0400BA74 RID: 47732
		private const string SyncJobWorkitemIdKey = "_VTI_IR_SyncJobWorkItemId";

		// Token: 0x0400BA75 RID: 47733
		private static readonly Guid SupportAlwaysSchedulingSyncJobWorkItem = new Guid("{486BD3AD-55FD-4B24-B5ED-7605B5A5AAFE}");

		// Token: 0x0400BA76 RID: 47734
		private static readonly TimeSpan WorkItemScheduleInterval = TimeSpan.FromHours(6.0);

		// Token: 0x0400BA77 RID: 47735
		private SPUserTrackedItemSyncJobConfiguration configuration;
	}
}
