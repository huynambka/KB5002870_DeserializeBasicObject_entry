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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000991 RID: 2449
	[Guid("30AD499B-5DFB-4A7D-85B7-4C6DF157A3D2")]
	internal class SPRemindSharingEmailJobDefinition : SPWorkItemJobDefinition
	{
		// Token: 0x0600655A RID: 25946 RVA: 0x002FC0A8 File Offset: 0x002FA2A8
		public SPRemindSharingEmailJobDefinition()
		{
		}

		// Token: 0x0600655B RID: 25947 RVA: 0x002FC0B0 File Offset: 0x002FA2B0
		public SPRemindSharingEmailJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication, SPJobLockType.None)
		{
			base.Schedule = SPSchedule.FromString("hourly between 0 and 59");
		}

		// Token: 0x17001CBC RID: 7356
		// (get) Token: 0x0600655C RID: 25948 RVA: 0x002FC0CB File Offset: 0x002FA2CB
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleSPRemindSharingEmail", new object[0]);
			}
		}

		// Token: 0x17001CBD RID: 7357
		// (get) Token: 0x0600655D RID: 25949 RVA: 0x002FC0DD File Offset: 0x002FA2DD
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescriptionSPRemindSharingEmail", new object[0]);
			}
		}

		// Token: 0x0600655E RID: 25950 RVA: 0x002FC0EF File Offset: 0x002FA2EF
		public override Guid WorkItemType()
		{
			return SPRemindSharingEmailJobDefinition.SPRemindSharingEmailJobDefinitionWorkItemType;
		}

		// Token: 0x17001CBE RID: 7358
		// (get) Token: 0x0600655F RID: 25951 RVA: 0x002FC0F6 File Offset: 0x002FA2F6
		public override bool AutoDeleteWorkItemWhenException
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001CBF RID: 7359
		// (get) Token: 0x06006560 RID: 25952 RVA: 0x002FC0F9 File Offset: 0x002FA2F9
		public override int BatchFetchLimit
		{
			get
			{
				return 100;
			}
		}

		// Token: 0x17001CC0 RID: 7360
		// (get) Token: 0x06006561 RID: 25953 RVA: 0x002FC0FD File Offset: 0x002FA2FD
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06006562 RID: 25954 RVA: 0x002FC100 File Offset: 0x002FA300
		protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
		{
			if (jobState != null && jobState.ShouldStop)
			{
				ULS.SendTraceTag(36234378U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The job is stopped processing as instructed by timer service.");
				return false;
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPRemindSharingEmailJobDefinition.ProcessWorkItem", TaggingUtilities.ReserveTag(36234379U), TaggingUtilities.ReserveTag(36234380U), TaggingUtilities.ReserveTag(36234381U), SPComponentId.Sharing, SPFeatureId.Sharing_Experiment, SPOperationId.Sharing_Experiment_SendRemindEmailForUnclickSharing, SPLogType.Engagement, null))
			{
				MicroServiceWorkItemProperties microServiceWorkItemProperties = null;
				bool flag = false;
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				bool flag2 = true;
				int num = SPRemindSharingEmailJobDefinition.deafultMaxReminderWorkItemInDays;
				try
				{
					microServiceWorkItemProperties = MicroServiceWorkItemPropertiesSerializer.Deserialize(workItem.TextPayload);
					ULS.SendTraceTag(36443342U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Processing work item id={0} in content db {1} from site id {2} and web id {3}, execution count {4}, schedule time {5}.", new object[] { workItem.Id, contentDatabase.Id, workItem.SiteId, workItem.WebId, microServiceWorkItemProperties.ExecutionCount, workItem.DeliveryDate });
					Guid empty = Guid.Empty;
					bool? flag3 = null;
					string text = microServiceWorkItemProperties.CustomProperties[SPRemindSharingEmailJobDefinition.RemindEmailPropertyClickThroughId].ToString();
					object obj;
					if (!SPKillSwitch.IsActivated(SPRemindSharingEmailJobDefinition.RemindEmailCheckShareAvailablekillswitch, "04/03/2018", "Check share availablability kill switch"))
					{
						if (microServiceWorkItemProperties.CustomProperties.TryGetValue(SPRemindSharingEmailJobDefinition.RemindEmailPropertyShareableObjectUniqueId, out obj))
						{
							empty = new Guid(obj.ToString());
						}
						if (microServiceWorkItemProperties.CustomProperties.TryGetValue(SPRemindSharingEmailJobDefinition.RemindEmailPropertyIsFolder, out obj))
						{
							flag3 = new bool?(Convert.ToBoolean(obj));
						}
						if (empty != Guid.Empty && flag3 != null && !this.IsShareAvailable(workItem.SiteId, workItem.WebId, empty, workItem.ParentId, flag3.Value))
						{
							ULS.SendTraceTag(36762714U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "This share is not available.");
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
						if (!SPRemindSharingEmailJobDefinition.IsRemindSharingEmailTimerJobAATestFlightEnabled())
						{
							ULS.SendTraceTag(36234383U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "A/A test flight disabled, delete work item.");
							workItem.Delete();
							flag = true;
							dictionary.Add("Reason", "Flight disabled. Delete work item");
							dictionary.Add("Work item id", workItem.Id);
							dictionary.Add("ClickThrough id", text);
							return true;
						}
						if (!this.ShouldSendSharingReminderEmail(microServiceWorkItemProperties.SiteSubscriptionId, microServiceWorkItemProperties.CustomProperties[SPRemindSharingEmailJobDefinition.RemindEmailPropertyRecipientId].ToString(), (bool)microServiceWorkItemProperties.CustomProperties[SPRemindSharingEmailJobDefinition.RemindEmailPropertyIsExternal], text))
						{
							ULS.SendTraceTag(36234382U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "A/B test flight disabled or A/B test flight enabled but in control group. So delete this work item without sending reminder email.");
							workItem.Delete();
							flag = true;
							dictionary.Add("Reason", "Flight disabled or in control group. Not sending reminder email");
							dictionary.Add("Work item id", workItem.Id);
							dictionary.Add("ClickThrough id", text);
							return true;
						}
					}
					if (microServiceWorkItemProperties.CustomProperties.TryGetValue(SPRemindSharingEmailJobDefinition.RemindEmailPropertyMaxWorkItemInDays, out obj))
					{
						num = Convert.ToInt32(obj);
					}
					ULS.SendTraceTag(36443343U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Process microservice work item");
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
					ULS.SendTraceTag(36234385U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPRemindSharingEmailJobDefinition message processing has failed with {0}", new object[] { ex.ToString() });
				}
				finally
				{
					if (!flag)
					{
						int num2 = 0;
						if (SPMicroserviceWorkItemJobDefinition.IsWorkItemExpired(workItem.Created, num, out num2))
						{
							string text2 = string.Format(CultureInfo.InvariantCulture, "Deleting stale work item id={0} that is {1} days old.", new object[] { workItem.Id, num2 });
							ULS.SendTraceTag(36234386U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text2);
							workItem.Delete();
							dictionary.Add("Work item expires", text2);
						}
						else
						{
							workItem.TextPayload = MicroServiceWorkItemPropertiesSerializer.Serialize(microServiceWorkItemProperties);
							workItem.DeliveryDate = DateTime.UtcNow.AddHours(1.0);
							workItem.Update();
							ULS.SendTraceTag(36234387U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Updated execution count for work item id={0}, retry {1}", new object[] { workItem.Id, microServiceWorkItemProperties.ExecutionCount });
						}
					}
					if (flag2)
					{
						spreliabilityMonitor.Success(dictionary);
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36578651U), "Fail to execute work item", dictionary);
					}
				}
			}
			return true;
		}

		// Token: 0x06006563 RID: 25955 RVA: 0x002FC678 File Offset: 0x002FA878
		internal static bool IsRemindSharingEmailTimerJobAATestFlightEnabled()
		{
			return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ExperimentSendRemindEmail);
		}

		// Token: 0x06006564 RID: 25956 RVA: 0x002FC684 File Offset: 0x002FA884
		internal static bool IsRemindSharingEmailTimerJobABTestFlightEnabled()
		{
			return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ExperimentSendRemindEmailABTest);
		}

		// Token: 0x06006565 RID: 25957 RVA: 0x002FC690 File Offset: 0x002FA890
		internal static bool IsRemindSharingEmailDebugFlightEnabled()
		{
			return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ExperimentSendRemindEmailDebug);
		}

		// Token: 0x06006566 RID: 25958 RVA: 0x002FC69C File Offset: 0x002FA89C
		internal static bool IsRemindSharingEmailTimerJobBBTestFlightEnabled()
		{
			return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ExperimentSendRemindEmailBBTest);
		}

		// Token: 0x06006567 RID: 25959 RVA: 0x002FC6A8 File Offset: 0x002FA8A8
		private bool ShouldSendSharingReminderEmail(Guid siteSubscirptionId, string recipientId, bool isExternal, string clickThroughId)
		{
			if (SPRemindSharingEmailJobDefinition.IsRemindSharingEmailTimerJobAATestFlightEnabled())
			{
				bool flag = recipientId.GetHashCode() % 2 == 0;
				SPUserEngagementBag spuserEngagementBag = new SPUserEngagementBag();
				bool flag2;
				if (!SPRemindSharingEmailJobDefinition.IsRemindSharingEmailTimerJobABTestFlightEnabled())
				{
					spuserEngagementBag.TryAdd("Experiment", "SharingReminderAA:" + flag, false);
					flag2 = false;
				}
				else
				{
					spuserEngagementBag.TryAdd("Experiment", "SharingReminder:" + flag, false);
					flag2 = flag;
				}
				spuserEngagementBag.TryAdd("SiteSubscriptionId", siteSubscirptionId, false);
				spuserEngagementBag.TryAdd("IsExternal", isExternal, false);
				spuserEngagementBag.TryAdd("EmailLink", clickThroughId, false);
				if (!SPUtility.IsValidEmailAddress(recipientId))
				{
					spuserEngagementBag.TryAdd("RecipientId", recipientId, false);
				}
				else
				{
					spuserEngagementBag.TryAdd("RecipientId", recipientId, true);
				}
				SPUserEngagement.WriteLogWithPii("ExperimentAssignment", spuserEngagementBag);
				return SPRemindSharingEmailJobDefinition.IsRemindSharingEmailTimerJobBBTestFlightEnabled() || flag2;
			}
			return false;
		}

		// Token: 0x06006568 RID: 25960 RVA: 0x002FC78C File Offset: 0x002FA98C
		private bool IsShareAvailable(Guid siteId, Guid webId, Guid shareableObjectUniqueId, Guid shareId, bool isFolder)
		{
			bool flag;
			using (SPSite spsite = new SPSite(siteId))
			{
				SPWeb spweb = spsite.OpenWeb(webId);
				ISPShareableByLinkObject ispshareableByLinkObject;
				if (isFolder)
				{
					SPFolder folder = spweb.GetFolder(shareableObjectUniqueId);
					if (!folder.Exists)
					{
						ULS.SendTraceTag(36762715U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "This SPFolder does not exist.");
						return false;
					}
					ispshareableByLinkObject = folder;
				}
				else
				{
					SPFile file = spweb.GetFile(shareableObjectUniqueId);
					if (!file.Exists)
					{
						ULS.SendTraceTag(36762716U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "This SPFile does not exist.");
						return false;
					}
					ispshareableByLinkObject = file;
				}
				SPSharingManager spsharingManager = new SPSharingManager(spweb);
				SPShare spshareById = spsharingManager.GetSPShareById(ispshareableByLinkObject, shareId);
				if (spshareById == null)
				{
					ULS.SendTraceTag(36762717U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShare does not exist.");
					flag = false;
				}
				else if (!spshareById.IsActive)
				{
					ULS.SendTraceTag(36762718U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShare is not active.");
					flag = false;
				}
				else if (spshareById.IsDeleted)
				{
					ULS.SendTraceTag(36762719U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShare is deleted.");
					flag = false;
				}
				else if (!SPShareByLinkHelper.ValidateExpiration(spsite.SiteSubscription, spshareById))
				{
					ULS.SendTraceTag(36762720U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShare is expired.");
					flag = false;
				}
				else
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x04003C6A RID: 15466
		internal const string DefaultName = "SPRemindSharingEmailJobDefinition";

		// Token: 0x04003C6B RID: 15467
		internal const string OrigEmailQueryParamEndWith = ":origemail";

		// Token: 0x04003C6C RID: 15468
		internal const string RemindEmailQueryParamEndWith = ":remindemail";

		// Token: 0x04003C6D RID: 15469
		internal const string OrigEmailQueryParamKeyword = "origemail";

		// Token: 0x04003C6E RID: 15470
		internal const string RemindEmailQueryParamKeyword = "remindemail";

		// Token: 0x04003C6F RID: 15471
		internal const string SharingLinkClickedUserEngagementKey = "SharingLinkEmailClicked";

		// Token: 0x04003C70 RID: 15472
		internal static readonly Guid SPRemindSharingEmailJobDefinitionWorkItemType = new Guid("082AD668-D8BB-412F-A271-C290264459AB");

		// Token: 0x04003C71 RID: 15473
		private static readonly int deafultMaxReminderWorkItemInDays = 8;

		// Token: 0x04003C72 RID: 15474
		internal static readonly string RemindEmailPropertyRecipientId = "RecipientId";

		// Token: 0x04003C73 RID: 15475
		internal static readonly string RemindEmailPropertyIsExternal = "IsExternal";

		// Token: 0x04003C74 RID: 15476
		internal static readonly string RemindEmailPropertyClickThroughId = "ClickThroughId";

		// Token: 0x04003C75 RID: 15477
		internal static readonly string RemindEmailPropertyMaxWorkItemInDays = "MaxWorkItemInDays";

		// Token: 0x04003C76 RID: 15478
		internal static readonly string RemindEmailPropertyShareableObjectUniqueId = "ShareableObjectUniqueId";

		// Token: 0x04003C77 RID: 15479
		internal static readonly string RemindEmailPropertyIsFolder = "IsFolder";

		// Token: 0x04003C78 RID: 15480
		internal static Guid RemindEmailExperimentKillswitchID = new Guid("218F8D85-BCB6-4B56-8229-B2A950531B1C");

		// Token: 0x04003C79 RID: 15481
		internal static Guid RemindEmailCheckShareAvailablekillswitch = new Guid("B5DF4608-C000-481C-9E05-67C5DB865D19");
	}
}
