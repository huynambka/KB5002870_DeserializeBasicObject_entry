using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration.Usage;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.MicroService;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("30AD499B-5DFB-4A7D-85B7-4C6DF157A3D2")]
internal class SPRemindSharingEmailJobDefinition : SPWorkItemJobDefinition
{
	internal const string DefaultName = "SPRemindSharingEmailJobDefinition";

	internal const string OrigEmailQueryParamEndWith = ":origemail";

	internal const string RemindEmailQueryParamEndWith = ":remindemail";

	internal const string OrigEmailQueryParamKeyword = "origemail";

	internal const string RemindEmailQueryParamKeyword = "remindemail";

	internal const string SharingLinkClickedUserEngagementKey = "SharingLinkEmailClicked";

	internal static readonly Guid SPRemindSharingEmailJobDefinitionWorkItemType = new Guid("082AD668-D8BB-412F-A271-C290264459AB");

	private static readonly int deafultMaxReminderWorkItemInDays = 8;

	internal static readonly string RemindEmailPropertyRecipientId = "RecipientId";

	internal static readonly string RemindEmailPropertyIsExternal = "IsExternal";

	internal static readonly string RemindEmailPropertyClickThroughId = "ClickThroughId";

	internal static readonly string RemindEmailPropertyMaxWorkItemInDays = "MaxWorkItemInDays";

	internal static readonly string RemindEmailPropertyShareableObjectUniqueId = "ShareableObjectUniqueId";

	internal static readonly string RemindEmailPropertyIsFolder = "IsFolder";

	internal static Guid RemindEmailExperimentKillswitchID = new Guid("218F8D85-BCB6-4B56-8229-B2A950531B1C");

	internal static Guid RemindEmailCheckShareAvailablekillswitch = new Guid("B5DF4608-C000-481C-9E05-67C5DB865D19");

	public override string DisplayName => SPResource.GetString("TimerJobTitleSPRemindSharingEmail");

	public override string Description => SPResource.GetString("TimerJobDescriptionSPRemindSharingEmail");

	public override bool AutoDeleteWorkItemWhenException => false;

	public override int BatchFetchLimit => 100;

	public override bool EnableBackup => true;

	public SPRemindSharingEmailJobDefinition()
	{
	}

	public SPRemindSharingEmailJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication, SPJobLockType.None)
	{
		base.Schedule = SPSchedule.FromString("hourly between 0 and 59");
	}

	public override Guid WorkItemType()
	{
		return SPRemindSharingEmailJobDefinitionWorkItemType;
	}

	protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		if (jobState != null && jobState.ShouldStop)
		{
			ULS.SendTraceTag(36234378u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The job is stopped processing as instructed by timer service.");
			return false;
		}
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPRemindSharingEmailJobDefinition.ProcessWorkItem", TaggingUtilities.ReserveTag(36234379u), TaggingUtilities.ReserveTag(36234380u), TaggingUtilities.ReserveTag(36234381u), SPComponentId.Sharing, SPFeatureId.Sharing_Experiment, SPOperationId.Sharing_Experiment_SendRemindEmailForUnclickSharing))
		{
			MicroServiceWorkItemProperties microServiceWorkItemProperties = null;
			bool flag = false;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			bool flag2 = true;
			int maxWorkItemLifeInDays = deafultMaxReminderWorkItemInDays;
			try
			{
				microServiceWorkItemProperties = MicroServiceWorkItemPropertiesSerializer.Deserialize(workItem.TextPayload);
				ULS.SendTraceTag(36443342u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Processing work item id={0} in content db {1} from site id {2} and web id {3}, execution count {4}, schedule time {5}.", workItem.Id, contentDatabase.Id, workItem.SiteId, workItem.WebId, microServiceWorkItemProperties.ExecutionCount, workItem.DeliveryDate);
				Guid guid = Guid.Empty;
				bool? flag3 = null;
				string text = microServiceWorkItemProperties.CustomProperties[RemindEmailPropertyClickThroughId].ToString();
				object value;
				if (!SPKillSwitch.IsActivated(RemindEmailCheckShareAvailablekillswitch, "04/03/2018", "Check share availablability kill switch"))
				{
					if (microServiceWorkItemProperties.CustomProperties.TryGetValue(RemindEmailPropertyShareableObjectUniqueId, out value))
					{
						guid = new Guid(value.ToString());
					}
					if (microServiceWorkItemProperties.CustomProperties.TryGetValue(RemindEmailPropertyIsFolder, out value))
					{
						flag3 = Convert.ToBoolean(value);
					}
					if (guid != Guid.Empty && flag3.HasValue && !IsShareAvailable(workItem.SiteId, workItem.WebId, guid, workItem.ParentId, flag3.Value))
					{
						ULS.SendTraceTag(36762714u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "This share is not available.");
						workItem.Delete();
						flag = true;
						dictionary.Add("Reason", "This share is not available now. Not sending reminder email");
						dictionary.Add("Work item id", workItem.Id);
						dictionary.Add("ClickThrough id", text);
						return true;
					}
				}
				if (microServiceWorkItemProperties.ExecutionCount == 0)
				{
					if (!IsRemindSharingEmailTimerJobAATestFlightEnabled())
					{
						ULS.SendTraceTag(36234383u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "A/A test flight disabled, delete work item.");
						workItem.Delete();
						flag = true;
						dictionary.Add("Reason", "Flight disabled. Delete work item");
						dictionary.Add("Work item id", workItem.Id);
						dictionary.Add("ClickThrough id", text);
						return true;
					}
					if (!ShouldSendSharingReminderEmail(microServiceWorkItemProperties.SiteSubscriptionId, microServiceWorkItemProperties.CustomProperties[RemindEmailPropertyRecipientId].ToString(), (bool)microServiceWorkItemProperties.CustomProperties[RemindEmailPropertyIsExternal], text))
					{
						ULS.SendTraceTag(36234382u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "A/B test flight disabled or A/B test flight enabled but in control group. So delete this work item without sending reminder email.");
						workItem.Delete();
						flag = true;
						dictionary.Add("Reason", "Flight disabled or in control group. Not sending reminder email");
						dictionary.Add("Work item id", workItem.Id);
						dictionary.Add("ClickThrough id", text);
						return true;
					}
				}
				if (microServiceWorkItemProperties.CustomProperties.TryGetValue(RemindEmailPropertyMaxWorkItemInDays, out value))
				{
					maxWorkItemLifeInDays = Convert.ToInt32(value);
				}
				ULS.SendTraceTag(36443343u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Process microservice work item");
				dictionary.Add("Reason", "Send reminder email success");
				dictionary.Add("Work item id", workItem.Id);
				dictionary.Add("Delivery time", workItem.DeliveryDate);
				dictionary.Add("ExecutionCount", microServiceWorkItemProperties.ExecutionCount);
				dictionary.Add("ClickThrough id", text);
				SPMicroserviceWorkItemJobDefinition.ProcessMicroserviceWorkItem(contentDatabase, workItem, microServiceWorkItemProperties);
			}
			catch (Exception ex)
			{
				flag2 = false;
				dictionary.Add("Error exception", ex.ToString());
				ULS.SendTraceTag(36234385u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPRemindSharingEmailJobDefinition message processing has failed with {0}", ex.ToString());
			}
			finally
			{
				if (!flag)
				{
					int daysOld = 0;
					if (SPMicroserviceWorkItemJobDefinition.IsWorkItemExpired(workItem.Created, maxWorkItemLifeInDays, out daysOld))
					{
						string text2 = string.Format(CultureInfo.InvariantCulture, "Deleting stale work item id={0} that is {1} days old.", new object[2] { workItem.Id, daysOld });
						ULS.SendTraceTag(36234386u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text2);
						workItem.Delete();
						dictionary.Add("Work item expires", text2);
					}
					else
					{
						workItem.TextPayload = MicroServiceWorkItemPropertiesSerializer.Serialize(microServiceWorkItemProperties);
						workItem.DeliveryDate = DateTime.UtcNow.AddHours(1.0);
						workItem.Update();
						ULS.SendTraceTag(36234387u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Updated execution count for work item id={0}, retry {1}", workItem.Id, microServiceWorkItemProperties.ExecutionCount);
					}
				}
				if (flag2)
				{
					sPReliabilityMonitor.Success(dictionary);
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36578651u), "Fail to execute work item", dictionary);
				}
			}
		}
		return true;
	}

	internal static bool IsRemindSharingEmailTimerJobAATestFlightEnabled()
	{
		return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ExperimentSendRemindEmail);
	}

	internal static bool IsRemindSharingEmailTimerJobABTestFlightEnabled()
	{
		return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ExperimentSendRemindEmailABTest);
	}

	internal static bool IsRemindSharingEmailDebugFlightEnabled()
	{
		return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ExperimentSendRemindEmailDebug);
	}

	internal static bool IsRemindSharingEmailTimerJobBBTestFlightEnabled()
	{
		return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ExperimentSendRemindEmailBBTest);
	}

	private bool ShouldSendSharingReminderEmail(Guid siteSubscirptionId, string recipientId, bool isExternal, string clickThroughId)
	{
		if (IsRemindSharingEmailTimerJobAATestFlightEnabled())
		{
			bool flag = recipientId.GetHashCode() % 2 == 0;
			bool flag2 = false;
			SPUserEngagementBag sPUserEngagementBag = new SPUserEngagementBag();
			if (!IsRemindSharingEmailTimerJobABTestFlightEnabled())
			{
				sPUserEngagementBag.TryAdd("Experiment", "SharingReminderAA:" + flag);
				flag2 = false;
			}
			else
			{
				sPUserEngagementBag.TryAdd("Experiment", "SharingReminder:" + flag);
				flag2 = flag;
			}
			sPUserEngagementBag.TryAdd("SiteSubscriptionId", siteSubscirptionId);
			sPUserEngagementBag.TryAdd("IsExternal", isExternal);
			sPUserEngagementBag.TryAdd("EmailLink", clickThroughId);
			if (!SPUtility.IsValidEmailAddress(recipientId))
			{
				sPUserEngagementBag.TryAdd("RecipientId", recipientId);
			}
			else
			{
				sPUserEngagementBag.TryAdd("RecipientId", recipientId, scrub: true);
			}
			SPUserEngagement.WriteLogWithPii("ExperimentAssignment", sPUserEngagementBag);
			if (IsRemindSharingEmailTimerJobBBTestFlightEnabled())
			{
				return true;
			}
			return flag2;
		}
		return false;
	}

	private bool IsShareAvailable(Guid siteId, Guid webId, Guid shareableObjectUniqueId, Guid shareId, bool isFolder)
	{
		using SPSite sPSite = new SPSite(siteId);
		SPWeb sPWeb = sPSite.OpenWeb(webId);
		ISPShareableByLinkObject iSPShareableByLinkObject = null;
		if (isFolder)
		{
			SPFolder folder = sPWeb.GetFolder(shareableObjectUniqueId);
			if (!folder.Exists)
			{
				ULS.SendTraceTag(36762715u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "This SPFolder does not exist.");
				return false;
			}
			iSPShareableByLinkObject = folder;
		}
		else
		{
			SPFile file = sPWeb.GetFile(shareableObjectUniqueId);
			if (!file.Exists)
			{
				ULS.SendTraceTag(36762716u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "This SPFile does not exist.");
				return false;
			}
			iSPShareableByLinkObject = file;
		}
		SPSharingManager sPSharingManager = new SPSharingManager(sPWeb);
		SPShare sPShareById = sPSharingManager.GetSPShareById(iSPShareableByLinkObject, shareId);
		if (sPShareById == null)
		{
			ULS.SendTraceTag(36762717u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShare does not exist.");
			return false;
		}
		if (!sPShareById.IsActive)
		{
			ULS.SendTraceTag(36762718u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShare is not active.");
			return false;
		}
		if (sPShareById.IsDeleted)
		{
			ULS.SendTraceTag(36762719u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShare is deleted.");
			return false;
		}
		if (!SPShareByLinkHelper.ValidateExpiration(sPSite.SiteSubscription, sPShareById))
		{
			ULS.SendTraceTag(36762720u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShare is expired.");
			return false;
		}
		return true;
	}
}
