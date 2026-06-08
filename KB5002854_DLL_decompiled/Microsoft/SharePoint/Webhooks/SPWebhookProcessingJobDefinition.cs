using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Webhooks;

internal class SPWebhookProcessingJobDefinition : SPWorkItemJobDefinition
{
	internal struct WebIdentifier
	{
		public Guid SiteId;

		public Guid WebId;
	}

	internal const string DefaultName = "webhook-processing";

	private const int MaxNumberOfRetries = 5;

	private const int RetryWaitMinutes = 5;

	private static readonly Guid DoNotProcessExpiredRetriesKillSwitch = new Guid("{F6C98B1F-F8FE-4A48-97F0-7C1D4A7E0319}");

	public static Guid SPWebhookWorkItemType => new Guid("99746257-7730-475A-83F4-695ED572F319");

	public override string DisplayName => SPResource.GetString("SPMigrationJobDefinationTimerJobTitle");

	public SPWebhookProcessingJobDefinition()
	{
	}

	public SPWebhookProcessingJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication, SPJobLockType.None)
	{
	}

	public override Guid WorkItemType()
	{
		return SPWebhookWorkItemType;
	}

	protected override bool ProcessWorkItems(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPJobState jobState)
	{
		return ProcessWorkItemsInternal(workItems);
	}

	internal bool ProcessWorkItemsInternal(SPWorkItemCollection workItems)
	{
		JavaScriptSerializer serializer = new JavaScriptSerializer();
		Dictionary<WebIdentifier, HashSet<Guid>> dictionary = new Dictionary<WebIdentifier, HashSet<Guid>>();
		bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPPPLATWebhooksParallelNotifications);
		SPWebhookNotificationParallelSender sPWebhookNotificationParallelSender = null;
		SPWebhookNotificationSender sPWebhookNotificationSender = null;
		if (flag)
		{
			sPWebhookNotificationParallelSender = new SPWebhookNotificationParallelSender(serializer);
		}
		else
		{
			sPWebhookNotificationSender = new SPWebhookNotificationSender(serializer);
		}
		bool result = true;
		ULS.SendTraceTag(17313826u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Begin processing {0} work items for job: {1}", workItems.Count.ToString(CultureInfo.InvariantCulture), Name);
		SPUserEngagement.WriteLog("WebhooksProcessing work item");
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		foreach (SPWorkItem workItem in workItems)
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWebhookProcessingJobDefinition_workItem", TaggingUtilities.ReserveTag(18409243u), TaggingUtilities.ReserveTag(18409244u), TaggingUtilities.ReserveTag(18409245u), SPLogType.Diagnostic);
			num++;
			SPWebhookWorkItemProperties sPWebhookWorkItemProperties = DeserializeWebhookWorkItemProperties(serializer, workItem.TextPayload);
			if (sPWebhookWorkItemProperties == null)
			{
				ULS.SendTraceTag(18163154u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Skipping work item with ID {0} because the text payload failed to deserialize", workItem.Id);
				DeleteWorkItem(workItems, workItem.Id, sPReliabilityMonitor);
				num4++;
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409246u), "Failed to deserialize the work item");
				continue;
			}
			if (!SPKillSwitch.IsActivated(DoNotProcessExpiredRetriesKillSwitch, "12/14/2016", "Do not process expired retries") && sPWebhookWorkItemProperties.ExpirationDateTime.ToUniversalTime() < DateTime.UtcNow)
			{
				ULS.SendTraceTag(20993107u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipping work item with ID {0} because the work item is now expired", workItem.Id);
				DeleteWorkItem(workItems, workItem.Id, sPReliabilityMonitor);
				num5++;
				if (!SPKillSwitch.IsActivated(SPWebhookUtilities.DeleteExpiredEventReceiversKillSwitch, "10/16/2017", "Delete expired event receivers"))
				{
					if (Guid.TryParse(sPWebhookWorkItemProperties.Resource, out var result2))
					{
						ULS.SendTraceTag(25207008u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "List ID {0} has expired event receivers", sPWebhookWorkItemProperties.Resource);
						WebIdentifier key = new WebIdentifier
						{
							SiteId = workItem.SiteId,
							WebId = workItem.WebId
						};
						if (!dictionary.ContainsKey(key))
						{
							dictionary[key] = new HashSet<Guid>();
						}
						dictionary[key].Add(result2);
					}
					else
					{
						ULS.SendTraceTag(25207009u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Resource failed to parse: {0}", sPWebhookWorkItemProperties.Resource);
					}
				}
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20993108u), "Skipping work item because it is now expired");
				continue;
			}
			ULS.SendTraceTag(24933832u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Begin processing webhook work item; ID is {0}", workItem.Id);
			SPUserEngagement.WriteLog("WebhooksSendWebhookNotification", new Dictionary<string, object>
			{
				{ "SubId", sPWebhookWorkItemProperties.SubscriptionId },
				{ "Resource", sPWebhookWorkItemProperties.Resource },
				{ "WebId", workItem.WebId },
				{ "SiteId", workItem.SiteId },
				{ "TenantId", sPWebhookWorkItemProperties.TenantId },
				{
					"CallbackHost",
					sPWebhookWorkItemProperties.CallbackUri.Host
				}
			});
			if (flag)
			{
				sPWebhookNotificationParallelSender.QueueWebhookNotification(workItem, sPWebhookWorkItemProperties);
				sPReliabilityMonitor.Success();
				continue;
			}
			bool flag2 = true;
			SPWebhookNotificationStatus sPWebhookNotificationStatus = sPWebhookNotificationSender.SendWebhookNotification(workItem, sPWebhookWorkItemProperties, workItem.WebId);
			if (sPWebhookNotificationStatus == SPWebhookNotificationStatus.Success)
			{
				num2++;
				sPReliabilityMonitor.Success();
			}
			else
			{
				num3++;
				if (!ShouldRetryWorkItem(sPWebhookNotificationStatus))
				{
					string message = string.Format(CultureInfo.InvariantCulture, "Status code [{0}] indicates that work item with ID {1} should not be retried.", new object[2] { sPWebhookNotificationStatus, workItem.Id });
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18986195u), message);
				}
				else if (!RetryWorkItem(workItems, workItem.Id, sPWebhookWorkItemProperties))
				{
					string message2 = string.Format(CultureInfo.InvariantCulture, "Failed to send notification and work item with ID {0} was not retried.", new object[1] { workItem.Id });
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19251399u), message2);
				}
				else
				{
					flag2 = false;
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18986196u), "Failed to send notification but will be retried.");
				}
			}
			if (flag2)
			{
				DeleteWorkItem(workItems, workItem.Id, sPReliabilityMonitor);
			}
		}
		ULS.SendTraceTag(17313827u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Dequeued {0} work items", num);
		if (!SPKillSwitch.IsActivated(SPWebhookUtilities.DeleteExpiredEventReceiversKillSwitch, "10/16/2017", "Delete expired event receivers"))
		{
			DeleteExpiredEventReceivers(dictionary);
		}
		if (flag)
		{
			foreach (SPWebhookNotificationRequest item in sPWebhookNotificationParallelSender.SendWebhookNotifications())
			{
				bool flag3 = true;
				SPWebhookNotificationStatus finalStatus = item.FinalStatus;
				if (finalStatus == SPWebhookNotificationStatus.Success)
				{
					num2++;
				}
				else
				{
					num3++;
					if (!ShouldRetryWorkItem(finalStatus))
					{
						string output = string.Format(CultureInfo.InvariantCulture, "Status code [{0}] indicates that work item with ID {1} should not be retried.", new object[2] { finalStatus, item.WorkItemId });
						ULS.SendTraceTag(18986198u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output);
					}
					else if (!RetryWorkItem(workItems, item.WorkItemId, item.WorkItemProperties))
					{
						string output2 = string.Format(CultureInfo.InvariantCulture, "Failed to send notification and work item with ID {0} was not retried.", new object[1] { item.WorkItemId });
						ULS.SendTraceTag(18986199u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, output2);
					}
					else
					{
						flag3 = false;
						ULS.SendTraceTag(18986200u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to send notification but will be retried.");
					}
				}
				if (flag3)
				{
					DeleteWorkItem(workItems, item.WorkItemId, null);
				}
			}
		}
		ULS.SendTraceTag(18163155u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Success: {0}; Send error: {1}; Failed deserialization {2}; Otherwise did not send {3}", num2, num3, num4, num5);
		return result;
	}

	private static void DeleteWorkItem(SPWorkItemCollection workItems, Guid workItemId, SPReliabilityMonitor monitor)
	{
		try
		{
			workItems.DeleteWorkItem(workItemId);
		}
		catch (Exception ex)
		{
			string text = "Caught exception deleting the work item.";
			ULS.SendExceptionTag(18986202u, ULSCat.msoulscat_WSS_General, ex, text);
			monitor?.UnexpectedFailure(TaggingUtilities.ReserveTag(19251400u), text);
		}
	}

	private static void DeleteExpiredEventReceivers(Dictionary<WebIdentifier, HashSet<Guid>> expiredLists)
	{
		if (expiredLists.Count <= 0)
		{
			return;
		}
		ULS.SendTraceTag(25207010u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting to delete expired event receivers");
		foreach (WebIdentifier key in expiredLists.Keys)
		{
			try
			{
				using SPSite sPSite = new SPSite(key.SiteId);
				SPWeb sPWeb = sPSite.OpenWeb(key.WebId);
				foreach (Guid item in expiredLists[key])
				{
					SPList listById = sPWeb.Lists.GetListById(item, bThrowException: false);
					if (listById != null)
					{
						SPWebhookUtilities.RemoveExpiredWebhooks(listById);
						continue;
					}
					ULS.SendTraceTag(25207011u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to delete expired event webhooks on site {0}, web {1}, list id {2} because the list does not exist", key.SiteId, key.WebId, item);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25207040u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to delete expired webhooks on site {0} web {1}.  Error hit: {2}", key.SiteId, key.WebId, ex);
			}
		}
	}

	internal static SPWebhookWorkItemProperties DeserializeWebhookWorkItemProperties(JavaScriptSerializer serializer, string textPayload)
	{
		SPWebhookWorkItemProperties result = null;
		try
		{
			result = serializer.Deserialize<SPWebhookWorkItemProperties>(textPayload);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(18163156u, ULSCat.msoulscat_WSS_General, ex, "Caught exception deserializing webhook payload.  Ignoring exception.");
		}
		return result;
	}

	private static bool RetryWorkItem(SPWorkItemCollection workItems, Guid workItemId, SPWebhookWorkItemProperties workItemProperties)
	{
		bool result = false;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPWebhookProcessingJobDefinition_RetryWorkItem", TaggingUtilities.ReserveTag(18986203u), TaggingUtilities.ReserveTag(18986204u), TaggingUtilities.ReserveTag(18986205u), SPLogType.Diagnostic))
		{
			try
			{
				workItemProperties.NumberOfRetries++;
				if (workItemProperties.NumberOfRetries >= 5)
				{
					ULS.SendTraceTag(18986206u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Work item with ID {0} has run out of retries. Work item will be deleted.", workItemId);
					sPReliabilityMonitor.Success();
				}
				else
				{
					JavaScriptSerializer serializer = new JavaScriptSerializer();
					string text = SerializeWebhookWorkItemProperties(serializer, workItemProperties);
					if (!string.IsNullOrEmpty(text))
					{
						try
						{
							DateTime deliveryDate = DateTime.UtcNow.AddMinutes(5.0);
							workItems.UpdateWorkItem(workItemId, deliveryDate, null, text);
							sPReliabilityMonitor.Success();
							result = true;
						}
						catch (SPException ex)
						{
							ULS.SendExceptionTag(18986207u, ULSCat.msoulscat_WSS_General, ex, "Caught exception calling UpdateWorkItem, so work item could not be retried. Work item will be deleted.");
							ULS.SendTraceTag(18986208u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "workItemId: {0}; serializedWorkItemProperties: {1}", workItemId, text);
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18986209u), ex);
						}
					}
					else
					{
						string text2 = "Event properties could not be serialized, so work item could not be retried. Work item will be deleted.";
						ULS.SendTraceTag(18986210u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text2);
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18986211u), text2);
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(18986240u, ULSCat.msoulscat_WSS_General, ex2, "Caught exception retrying the work item. Work item will be deleted.");
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18986241u), ex2);
			}
		}
		return result;
	}

	internal static string SerializeWebhookWorkItemProperties(JavaScriptSerializer serializer, SPWebhookWorkItemProperties workItemProperties)
	{
		string result = null;
		try
		{
			result = serializer.Serialize(workItemProperties);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(18163157u, ULSCat.msoulscat_WSS_General, ex, "Caught exception serializing webhook payload.  Ignoring exception.");
		}
		return result;
	}

	private static bool ShouldRetryWorkItem(SPWebhookNotificationStatus status)
	{
		return status != SPWebhookNotificationStatus.Success;
	}
}
