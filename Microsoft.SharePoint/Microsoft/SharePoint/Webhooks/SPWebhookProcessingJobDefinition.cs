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

namespace Microsoft.SharePoint.Webhooks
{
	// Token: 0x02002447 RID: 9287
	internal class SPWebhookProcessingJobDefinition : SPWorkItemJobDefinition
	{
		// Token: 0x17006D9A RID: 28058
		// (get) Token: 0x06016D96 RID: 93590 RVA: 0x008B8C51 File Offset: 0x008B6E51
		public static Guid SPWebhookWorkItemType
		{
			get
			{
				return new Guid("99746257-7730-475A-83F4-695ED572F319");
			}
		}

		// Token: 0x06016D97 RID: 93591 RVA: 0x008B8C5D File Offset: 0x008B6E5D
		public SPWebhookProcessingJobDefinition()
		{
		}

		// Token: 0x06016D98 RID: 93592 RVA: 0x008B8C65 File Offset: 0x008B6E65
		public SPWebhookProcessingJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication, SPJobLockType.None)
		{
		}

		// Token: 0x06016D99 RID: 93593 RVA: 0x008B8C70 File Offset: 0x008B6E70
		public override Guid WorkItemType()
		{
			return SPWebhookProcessingJobDefinition.SPWebhookWorkItemType;
		}

		// Token: 0x06016D9A RID: 93594 RVA: 0x008B8C77 File Offset: 0x008B6E77
		protected override bool ProcessWorkItems(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPJobState jobState)
		{
			return this.ProcessWorkItemsInternal(workItems);
		}

		// Token: 0x06016D9B RID: 93595 RVA: 0x008B8C80 File Offset: 0x008B6E80
		internal bool ProcessWorkItemsInternal(SPWorkItemCollection workItems)
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			Dictionary<SPWebhookProcessingJobDefinition.WebIdentifier, HashSet<Guid>> dictionary = new Dictionary<SPWebhookProcessingJobDefinition.WebIdentifier, HashSet<Guid>>();
			bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPPPLATWebhooksParallelNotifications);
			SPWebhookNotificationParallelSender spwebhookNotificationParallelSender = null;
			SPWebhookNotificationSender spwebhookNotificationSender = null;
			if (flag)
			{
				spwebhookNotificationParallelSender = new SPWebhookNotificationParallelSender(javaScriptSerializer);
			}
			else
			{
				spwebhookNotificationSender = new SPWebhookNotificationSender(javaScriptSerializer);
			}
			bool flag2 = true;
			ULS.SendTraceTag(17313826U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Begin processing {0} work items for job: {1}", new object[]
			{
				workItems.Count.ToString(CultureInfo.InvariantCulture),
				this.Name
			});
			SPUserEngagement.WriteLog("WebhooksProcessing work item", null);
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			foreach (object obj in workItems)
			{
				SPWorkItem spworkItem = (SPWorkItem)obj;
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWebhookProcessingJobDefinition_workItem", TaggingUtilities.ReserveTag(18409243U), TaggingUtilities.ReserveTag(18409244U), TaggingUtilities.ReserveTag(18409245U), SPLogType.Diagnostic, null))
				{
					num++;
					SPWebhookWorkItemProperties spwebhookWorkItemProperties = SPWebhookProcessingJobDefinition.DeserializeWebhookWorkItemProperties(javaScriptSerializer, spworkItem.TextPayload);
					if (spwebhookWorkItemProperties == null)
					{
						ULS.SendTraceTag(18163154U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Skipping work item with ID {0} because the text payload failed to deserialize", new object[] { spworkItem.Id });
						SPWebhookProcessingJobDefinition.DeleteWorkItem(workItems, spworkItem.Id, spreliabilityMonitor);
						num4++;
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18409246U), "Failed to deserialize the work item", null);
					}
					else if (!SPKillSwitch.IsActivated(SPWebhookProcessingJobDefinition.DoNotProcessExpiredRetriesKillSwitch, "12/14/2016", "Do not process expired retries") && spwebhookWorkItemProperties.ExpirationDateTime.ToUniversalTime() < DateTime.UtcNow)
					{
						ULS.SendTraceTag(20993107U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipping work item with ID {0} because the work item is now expired", new object[] { spworkItem.Id });
						SPWebhookProcessingJobDefinition.DeleteWorkItem(workItems, spworkItem.Id, spreliabilityMonitor);
						num5++;
						if (!SPKillSwitch.IsActivated(SPWebhookUtilities.DeleteExpiredEventReceiversKillSwitch, "10/16/2017", "Delete expired event receivers"))
						{
							Guid guid;
							if (Guid.TryParse(spwebhookWorkItemProperties.Resource, out guid))
							{
								ULS.SendTraceTag(25207008U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "List ID {0} has expired event receivers", new object[] { spwebhookWorkItemProperties.Resource });
								SPWebhookProcessingJobDefinition.WebIdentifier webIdentifier = new SPWebhookProcessingJobDefinition.WebIdentifier
								{
									SiteId = spworkItem.SiteId,
									WebId = spworkItem.WebId
								};
								if (!dictionary.ContainsKey(webIdentifier))
								{
									dictionary[webIdentifier] = new HashSet<Guid>();
								}
								dictionary[webIdentifier].Add(guid);
							}
							else
							{
								ULS.SendTraceTag(25207009U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Resource failed to parse: {0}", new object[] { spwebhookWorkItemProperties.Resource });
							}
						}
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20993108U), "Skipping work item because it is now expired", null);
					}
					else
					{
						ULS.SendTraceTag(24933832U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Begin processing webhook work item; ID is {0}", new object[] { spworkItem.Id });
						SPUserEngagement.WriteLog("WebhooksSendWebhookNotification", new Dictionary<string, object>
						{
							{ "SubId", spwebhookWorkItemProperties.SubscriptionId },
							{ "Resource", spwebhookWorkItemProperties.Resource },
							{ "WebId", spworkItem.WebId },
							{ "SiteId", spworkItem.SiteId },
							{ "TenantId", spwebhookWorkItemProperties.TenantId },
							{
								"CallbackHost",
								spwebhookWorkItemProperties.CallbackUri.Host
							}
						});
						if (flag)
						{
							spwebhookNotificationParallelSender.QueueWebhookNotification(spworkItem, spwebhookWorkItemProperties);
							spreliabilityMonitor.Success(null);
						}
						else
						{
							bool flag3 = true;
							SPWebhookNotificationStatus spwebhookNotificationStatus = spwebhookNotificationSender.SendWebhookNotification(spworkItem, spwebhookWorkItemProperties, spworkItem.WebId);
							if (spwebhookNotificationStatus == SPWebhookNotificationStatus.Success)
							{
								num2++;
								spreliabilityMonitor.Success(null);
							}
							else
							{
								num3++;
								if (!SPWebhookProcessingJobDefinition.ShouldRetryWorkItem(spwebhookNotificationStatus))
								{
									string text = string.Format(CultureInfo.InvariantCulture, "Status code [{0}] indicates that work item with ID {1} should not be retried.", new object[] { spwebhookNotificationStatus, spworkItem.Id });
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18986195U), text, null);
								}
								else if (!SPWebhookProcessingJobDefinition.RetryWorkItem(workItems, spworkItem.Id, spwebhookWorkItemProperties))
								{
									string text2 = string.Format(CultureInfo.InvariantCulture, "Failed to send notification and work item with ID {0} was not retried.", new object[] { spworkItem.Id });
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19251399U), text2, null);
								}
								else
								{
									flag3 = false;
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18986196U), "Failed to send notification but will be retried.", null);
								}
							}
							if (flag3)
							{
								SPWebhookProcessingJobDefinition.DeleteWorkItem(workItems, spworkItem.Id, spreliabilityMonitor);
							}
						}
					}
				}
			}
			ULS.SendTraceTag(17313827U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Dequeued {0} work items", new object[] { num });
			if (!SPKillSwitch.IsActivated(SPWebhookUtilities.DeleteExpiredEventReceiversKillSwitch, "10/16/2017", "Delete expired event receivers"))
			{
				SPWebhookProcessingJobDefinition.DeleteExpiredEventReceivers(dictionary);
			}
			if (flag)
			{
				foreach (SPWebhookNotificationRequest spwebhookNotificationRequest in spwebhookNotificationParallelSender.SendWebhookNotifications())
				{
					bool flag4 = true;
					SPWebhookNotificationStatus finalStatus = spwebhookNotificationRequest.FinalStatus;
					if (finalStatus == SPWebhookNotificationStatus.Success)
					{
						num2++;
					}
					else
					{
						num3++;
						if (!SPWebhookProcessingJobDefinition.ShouldRetryWorkItem(finalStatus))
						{
							string text3 = string.Format(CultureInfo.InvariantCulture, "Status code [{0}] indicates that work item with ID {1} should not be retried.", new object[] { finalStatus, spwebhookNotificationRequest.WorkItemId });
							ULS.SendTraceTag(18986198U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text3);
						}
						else if (!SPWebhookProcessingJobDefinition.RetryWorkItem(workItems, spwebhookNotificationRequest.WorkItemId, spwebhookNotificationRequest.WorkItemProperties))
						{
							string text4 = string.Format(CultureInfo.InvariantCulture, "Failed to send notification and work item with ID {0} was not retried.", new object[] { spwebhookNotificationRequest.WorkItemId });
							ULS.SendTraceTag(18986199U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text4);
						}
						else
						{
							flag4 = false;
							ULS.SendTraceTag(18986200U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to send notification but will be retried.");
						}
					}
					if (flag4)
					{
						SPWebhookProcessingJobDefinition.DeleteWorkItem(workItems, spwebhookNotificationRequest.WorkItemId, null);
					}
				}
			}
			ULS.SendTraceTag(18163155U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Success: {0}; Send error: {1}; Failed deserialization {2}; Otherwise did not send {3}", new object[] { num2, num3, num4, num5 });
			return flag2;
		}

		// Token: 0x06016D9C RID: 93596 RVA: 0x008B9378 File Offset: 0x008B7578
		private static void DeleteWorkItem(SPWorkItemCollection workItems, Guid workItemId, SPReliabilityMonitor monitor)
		{
			try
			{
				workItems.DeleteWorkItem(workItemId);
			}
			catch (Exception ex)
			{
				string text = "Caught exception deleting the work item.";
				ULS.SendExceptionTag(18986202U, ULSCat.msoulscat_WSS_General, ex, text, new object[0]);
				if (monitor != null)
				{
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19251400U), text, null);
				}
			}
		}

		// Token: 0x06016D9D RID: 93597 RVA: 0x008B93D4 File Offset: 0x008B75D4
		private static void DeleteExpiredEventReceivers(Dictionary<SPWebhookProcessingJobDefinition.WebIdentifier, HashSet<Guid>> expiredLists)
		{
			if (expiredLists.Count > 0)
			{
				ULS.SendTraceTag(25207010U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting to delete expired event receivers");
				foreach (SPWebhookProcessingJobDefinition.WebIdentifier webIdentifier in expiredLists.Keys)
				{
					try
					{
						using (SPSite spsite = new SPSite(webIdentifier.SiteId))
						{
							SPWeb spweb = spsite.OpenWeb(webIdentifier.WebId);
							foreach (Guid guid in expiredLists[webIdentifier])
							{
								SPList listById = spweb.Lists.GetListById(guid, false);
								if (listById != null)
								{
									SPWebhookUtilities.RemoveExpiredWebhooks(listById);
								}
								else
								{
									ULS.SendTraceTag(25207011U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to delete expired event webhooks on site {0}, web {1}, list id {2} because the list does not exist", new object[] { webIdentifier.SiteId, webIdentifier.WebId, guid });
								}
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(25207040U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to delete expired webhooks on site {0} web {1}.  Error hit: {2}", new object[] { webIdentifier.SiteId, webIdentifier.WebId, ex });
					}
				}
			}
		}

		// Token: 0x17006D9B RID: 28059
		// (get) Token: 0x06016D9E RID: 93598 RVA: 0x008B95A8 File Offset: 0x008B77A8
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPMigrationJobDefinationTimerJobTitle", new object[0]);
			}
		}

		// Token: 0x06016D9F RID: 93599 RVA: 0x008B95BC File Offset: 0x008B77BC
		internal static SPWebhookWorkItemProperties DeserializeWebhookWorkItemProperties(JavaScriptSerializer serializer, string textPayload)
		{
			SPWebhookWorkItemProperties spwebhookWorkItemProperties = null;
			try
			{
				spwebhookWorkItemProperties = serializer.Deserialize<SPWebhookWorkItemProperties>(textPayload);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(18163156U, ULSCat.msoulscat_WSS_General, ex, "Caught exception deserializing webhook payload.  Ignoring exception.", new object[0]);
			}
			return spwebhookWorkItemProperties;
		}

		// Token: 0x06016DA0 RID: 93600 RVA: 0x008B9604 File Offset: 0x008B7804
		private static bool RetryWorkItem(SPWorkItemCollection workItems, Guid workItemId, SPWebhookWorkItemProperties workItemProperties)
		{
			bool flag = false;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPWebhookProcessingJobDefinition_RetryWorkItem", TaggingUtilities.ReserveTag(18986203U), TaggingUtilities.ReserveTag(18986204U), TaggingUtilities.ReserveTag(18986205U), SPLogType.Diagnostic, null))
			{
				try
				{
					workItemProperties.NumberOfRetries++;
					if (workItemProperties.NumberOfRetries >= 5)
					{
						ULS.SendTraceTag(18986206U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Work item with ID {0} has run out of retries. Work item will be deleted.", new object[] { workItemId });
						spreliabilityMonitor.Success(null);
					}
					else
					{
						JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
						string text = SPWebhookProcessingJobDefinition.SerializeWebhookWorkItemProperties(javaScriptSerializer, workItemProperties);
						if (!string.IsNullOrEmpty(text))
						{
							try
							{
								DateTime dateTime = DateTime.UtcNow.AddMinutes(5.0);
								workItems.UpdateWorkItem(workItemId, dateTime, null, text);
								spreliabilityMonitor.Success(null);
								flag = true;
								goto IL_0154;
							}
							catch (SPException ex)
							{
								ULS.SendExceptionTag(18986207U, ULSCat.msoulscat_WSS_General, ex, "Caught exception calling UpdateWorkItem, so work item could not be retried. Work item will be deleted.", new object[0]);
								ULS.SendTraceTag(18986208U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "workItemId: {0}; serializedWorkItemProperties: {1}", new object[] { workItemId, text });
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18986209U), ex, null);
								goto IL_0154;
							}
						}
						string text2 = "Event properties could not be serialized, so work item could not be retried. Work item will be deleted.";
						ULS.SendTraceTag(18986210U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text2);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18986211U), text2, null);
					}
					IL_0154:;
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(18986240U, ULSCat.msoulscat_WSS_General, ex2, "Caught exception retrying the work item. Work item will be deleted.", new object[0]);
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18986241U), ex2, null);
				}
			}
			return flag;
		}

		// Token: 0x06016DA1 RID: 93601 RVA: 0x008B97F4 File Offset: 0x008B79F4
		internal static string SerializeWebhookWorkItemProperties(JavaScriptSerializer serializer, SPWebhookWorkItemProperties workItemProperties)
		{
			string text = null;
			try
			{
				text = serializer.Serialize(workItemProperties);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(18163157U, ULSCat.msoulscat_WSS_General, ex, "Caught exception serializing webhook payload.  Ignoring exception.", new object[0]);
			}
			return text;
		}

		// Token: 0x06016DA2 RID: 93602 RVA: 0x008B983C File Offset: 0x008B7A3C
		private static bool ShouldRetryWorkItem(SPWebhookNotificationStatus status)
		{
			return status != SPWebhookNotificationStatus.Success;
		}

		// Token: 0x0400E97F RID: 59775
		internal const string DefaultName = "webhook-processing";

		// Token: 0x0400E980 RID: 59776
		private const int MaxNumberOfRetries = 5;

		// Token: 0x0400E981 RID: 59777
		private const int RetryWaitMinutes = 5;

		// Token: 0x0400E982 RID: 59778
		private static readonly Guid DoNotProcessExpiredRetriesKillSwitch = new Guid("{F6C98B1F-F8FE-4A48-97F0-7C1D4A7E0319}");

		// Token: 0x02002448 RID: 9288
		internal struct WebIdentifier
		{
			// Token: 0x0400E983 RID: 59779
			public Guid SiteId;

			// Token: 0x0400E984 RID: 59780
			public Guid WebId;
		}
	}
}
