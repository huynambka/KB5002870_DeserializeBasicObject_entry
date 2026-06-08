using System;
using System.Globalization;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR;

internal class SPUserTrackedItemSyncJob : SPWorkItemJobDefinition
{
	internal const string DefaultName = "SingleUserTrackedItemSyncJob";

	internal static readonly Guid WorkItemTypeGuid = new Guid("{2507A33B-DF91-4056-817D-D1C672D974D1}");

	public override string DisplayName => SPResource.GetString(CultureInfo.CurrentUICulture, "UserTrackedItemSyncJobTitle");

	public override string Description => SPResource.GetString(CultureInfo.CurrentUICulture, "UserTrackedItemSyncJobDescription");

	public override Guid WorkItemType()
	{
		return WorkItemTypeGuid;
	}

	public SPUserTrackedItemSyncJob()
	{
	}

	public SPUserTrackedItemSyncJob(string name, SPWebApplication webApplication)
		: base(name, webApplication, SPJobLockType.None)
	{
	}

	protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		using (new SPMonitoredScope("SPTrackedItemSyncJob.ProcessWorkItem"))
		{
			using SPSite sPSite = new SPSite(workItem.SiteId);
			SPServiceContext context = SPServiceContext.GetContext(sPSite);
			if (string.IsNullOrWhiteSpace(workItem.TextPayload))
			{
				IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(context, SPFeatureId.ItemReference_SyncJob, SPOperationId.ItemReference_SyncJob_RunForOneUser);
				try
				{
					((QosEventBase)itemReferenceQosEvent).CallerId = sPSite.OwnerLoginName;
					if (sPSite.RootWebTemplateId == SPWebTemplate.WebTemplate.MySitePersonalWebTemplate)
					{
						using (new SPMonitoredScope("SPUserTrackedItemSyncJob.FullSync"))
						{
							if (!SPKillSwitch.IsActivated(SPUserTrackedItemSyncHelper.KillswitchHandleExternalItemInLocalFarm, "2/14/2018", "Handle external item in Sync Job"))
							{
								using SPUserTrackedItemSyncHelper sPUserTrackedItemSyncHelper = SPUserTrackedItemSyncHelper.CreateHelper(sPSite);
								sPUserTrackedItemSyncHelper.FullSync();
							}
							else
							{
								using SPUserTrackedItemSyncHelper sPUserTrackedItemSyncHelper2 = new SPUserTrackedItemSyncHelper(sPSite);
								sPUserTrackedItemSyncHelper2.FullSync();
							}
						}
						((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, "Success", 0, (string)null);
					}
					else
					{
						ULS.SendTraceTag(33568602u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "The parent site is not MySite. Skip processing the work tiem.");
						((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)1, "Parent site is not MySite.", 0, (string)null);
					}
				}
				catch (Exception ex)
				{
					((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, "Unexpected Failure.", 0, ex.ToString());
					ULS.SendTraceTag(34940437u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to process the work item. Error: {0}", ex);
				}
				finally
				{
					SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "ProcessWorkItem", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\SPUserTrackedItemSyncJob.cs", 149);
				}
				try
				{
					workItems.DeleteWorkItem(workItem.Id);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(34940438u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to delete the work item. Error: {0}", ex2);
					throw;
				}
				return true;
			}
			bool flag = true;
			if (IsFlightEnabled(sPSite, ExpFeatureId.SWMAutoBackoffSyncJob))
			{
				SPUserTrackedItemSyncJobProcessor sPUserTrackedItemSyncJobProcessor = new SPUserTrackedItemSyncJobProcessor(SPUserTrackedItemSyncJobConfiguration.GetConfiguration());
				flag = sPUserTrackedItemSyncJobProcessor.ProcessWorkItem(workItem, context, sPSite);
			}
			if (flag)
			{
				try
				{
					workItems.DeleteWorkItem(workItem.Id);
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(36284181u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to delete the work item. Error: {0}", ex3);
					throw;
				}
			}
		}
		return true;
	}

	private static bool IsFlightEnabled(SPSite contextSite, ExpFeatureId featureId)
	{
		return ItemReferenceUtil.IsFlightEnabledForUser(contextSite.Owner.LoginName, contextSite.SafeSubScriptionId, featureId);
	}
}
