using System;
using System.Globalization;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BFC RID: 7164
	internal class SPUserTrackedItemSyncJob : SPWorkItemJobDefinition
	{
		// Token: 0x170056E9 RID: 22249
		// (get) Token: 0x06011CE3 RID: 72931 RVA: 0x006E313F File Offset: 0x006E133F
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "UserTrackedItemSyncJobTitle", new object[0]);
			}
		}

		// Token: 0x170056EA RID: 22250
		// (get) Token: 0x06011CE4 RID: 72932 RVA: 0x006E3156 File Offset: 0x006E1356
		public override string Description
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "UserTrackedItemSyncJobDescription", new object[0]);
			}
		}

		// Token: 0x06011CE5 RID: 72933 RVA: 0x006E316D File Offset: 0x006E136D
		public override Guid WorkItemType()
		{
			return SPUserTrackedItemSyncJob.WorkItemTypeGuid;
		}

		// Token: 0x06011CE6 RID: 72934 RVA: 0x006E3174 File Offset: 0x006E1374
		public SPUserTrackedItemSyncJob()
		{
		}

		// Token: 0x06011CE7 RID: 72935 RVA: 0x006E317C File Offset: 0x006E137C
		public SPUserTrackedItemSyncJob(string name, SPWebApplication webApplication)
			: base(name, webApplication, SPJobLockType.None)
		{
		}

		// Token: 0x06011CE8 RID: 72936 RVA: 0x006E3188 File Offset: 0x006E1388
		protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
		{
			using (new SPMonitoredScope("SPTrackedItemSyncJob.ProcessWorkItem"))
			{
				using (SPSite spsite = new SPSite(workItem.SiteId))
				{
					SPServiceContext context = SPServiceContext.GetContext(spsite);
					if (!string.IsNullOrWhiteSpace(workItem.TextPayload))
					{
						bool flag = true;
						if (SPUserTrackedItemSyncJob.IsFlightEnabled(spsite, ExpFeatureId.SWMAutoBackoffSyncJob))
						{
							SPUserTrackedItemSyncJobProcessor spuserTrackedItemSyncJobProcessor = new SPUserTrackedItemSyncJobProcessor(SPUserTrackedItemSyncJobConfiguration.GetConfiguration());
							flag = spuserTrackedItemSyncJobProcessor.ProcessWorkItem(workItem, context, spsite);
						}
						if (flag)
						{
							try
							{
								workItems.DeleteWorkItem(workItem.Id);
								goto IL_01EF;
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(36284181U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to delete the work item. Error: {0}", new object[] { ex });
								throw;
							}
							goto IL_0091;
						}
						IL_01EF:
						goto IL_01FB;
					}
					IL_0091:
					IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(context, SPFeatureId.ItemReference_SyncJob, SPOperationId.ItemReference_SyncJob_RunForOneUser);
					try
					{
						itemReferenceQosEvent.CallerId = spsite.OwnerLoginName;
						if (spsite.RootWebTemplateId == SPWebTemplate.WebTemplate.MySitePersonalWebTemplate)
						{
							using (new SPMonitoredScope("SPUserTrackedItemSyncJob.FullSync"))
							{
								if (!SPKillSwitch.IsActivated(SPUserTrackedItemSyncHelper.KillswitchHandleExternalItemInLocalFarm, "2/14/2018", "Handle external item in Sync Job"))
								{
									using (SPUserTrackedItemSyncHelper spuserTrackedItemSyncHelper = SPUserTrackedItemSyncHelper.CreateHelper(spsite))
									{
										spuserTrackedItemSyncHelper.FullSync();
										goto IL_0113;
									}
								}
								using (SPUserTrackedItemSyncHelper spuserTrackedItemSyncHelper2 = new SPUserTrackedItemSyncHelper(spsite))
								{
									spuserTrackedItemSyncHelper2.FullSync();
								}
								IL_0113:;
							}
							itemReferenceQosEvent.SetResult(QosErrorType.Success, "Success", 0, null);
						}
						else
						{
							ULS.SendTraceTag(33568602U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "The parent site is not MySite. Skip processing the work tiem.");
							itemReferenceQosEvent.SetResult(QosErrorType.ExpectedFailure, "Parent site is not MySite.", 0, null);
						}
					}
					catch (Exception ex2)
					{
						itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, "Unexpected Failure.", 0, ex2.ToString());
						ULS.SendTraceTag(34940437U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to process the work item. Error: {0}", new object[] { ex2 });
					}
					finally
					{
						SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "ProcessWorkItem", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\SPUserTrackedItemSyncJob.cs", 149);
					}
					try
					{
						workItems.DeleteWorkItem(workItem.Id);
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(34940438U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to delete the work item. Error: {0}", new object[] { ex3 });
						throw;
					}
					return true;
				}
				IL_01FB:;
			}
			return true;
		}

		// Token: 0x06011CE9 RID: 72937 RVA: 0x006E3480 File Offset: 0x006E1680
		private static bool IsFlightEnabled(SPSite contextSite, ExpFeatureId featureId)
		{
			return ItemReferenceUtil.IsFlightEnabledForUser(contextSite.Owner.LoginName, contextSite.SafeSubScriptionId, featureId);
		}

		// Token: 0x0400BA70 RID: 47728
		internal const string DefaultName = "SingleUserTrackedItemSyncJob";

		// Token: 0x0400BA71 RID: 47729
		internal static readonly Guid WorkItemTypeGuid = new Guid("{2507A33B-DF91-4056-817D-D1C672D974D1}");
	}
}
