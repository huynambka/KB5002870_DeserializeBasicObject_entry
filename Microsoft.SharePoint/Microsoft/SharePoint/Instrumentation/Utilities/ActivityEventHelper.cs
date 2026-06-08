using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using Cil.Events.Internal.Activity;
using Cil.Events.SharepointOnline.Activity;
using Microsoft.Office.Audit.Schema.SLAPI;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Instrumentation.DataContract;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Instrumentation.Utilities
{
	// Token: 0x02001BBB RID: 7099
	internal class ActivityEventHelper
	{
		// Token: 0x060119F4 RID: 72180 RVA: 0x006D3E4C File Offset: 0x006D204C
		public static Cil.Events.SharepointOnline.Activity.ActivityEvent GenerateActivityEvent(AuditRecord auditRecord, Dictionary<string, object> slapiCustomFields = null, PiiDictionary additionalProperties = null)
		{
			SharePointFileOperationAuditRecord sharePointFileOperationAuditRecord = auditRecord as SharePointFileOperationAuditRecord;
			SharePointSharingOperationAuditRecord sharePointSharingOperationAuditRecord = auditRecord as SharePointSharingOperationAuditRecord;
			SharePointBaseAuditRecord sharePointBaseAuditRecord = auditRecord as SharePointBaseAuditRecord;
			Cil.Events.SharepointOnline.Activity.ActivityEvent activityEvent;
			if (sharePointFileOperationAuditRecord != null)
			{
				activityEvent = new FileOperationEvent();
			}
			else if (sharePointSharingOperationAuditRecord != null)
			{
				activityEvent = new SharingOperationEvent();
			}
			else
			{
				activityEvent = new OtherEvent();
			}
			if (SPKillSwitch.IsActivated(SPAuditLog.CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch, "2017/12/21", "CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch"))
			{
				activityEvent.CorrelationId = ((SPMonitoredScope.Current != null) ? SPMonitoredScope.Current.Id : ULS.CorrelationGet());
			}
			activityEvent.FlightEnabled = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuditLogToSiphon);
			if (auditRecord != null)
			{
				activityEvent.Topic = (ActivityEventHelper.TopicDictionary.ContainsKey(auditRecord.Operation) ? ActivityEventHelper.TopicDictionary[auditRecord.Operation] : "Others");
				Guid guid;
				if (SPUtility.TryGetCurrentSiteSubscriptionId(global::System.Web.HttpContext.Current, out guid))
				{
					activityEvent.SiteSubscriptionId = guid;
				}
				if (SPKillSwitch.IsActivated(SPAuditLog.CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch, "2017/12/21", "CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch"))
				{
					AuditRecord.FillInActivityRecord(activityEvent, auditRecord);
					SharePointBaseAuditRecord.FillInActivityRecord(activityEvent, sharePointBaseAuditRecord);
					SharePointFileOperationAuditRecord.FillInActivityRecord(activityEvent, sharePointFileOperationAuditRecord);
					SharePointSharingOperationAuditRecord.FillInActivityRecord(activityEvent, sharePointSharingOperationAuditRecord);
				}
				else
				{
					SharePointSharingOperationAuditRecord.FillInActivityRecord(activityEvent, sharePointSharingOperationAuditRecord);
					SharePointFileOperationAuditRecord.FillInActivityRecord(activityEvent, sharePointFileOperationAuditRecord);
					SharePointBaseAuditRecord.FillInActivityRecord(activityEvent, sharePointBaseAuditRecord);
					AuditRecord.FillInActivityRecord(activityEvent, auditRecord);
				}
				if (!SPKillSwitch.IsActivated(ActivityEventHelper.SiphonEventGenerationKillSwitch, "12/01/2017", "Siphon event generation"))
				{
					if (additionalProperties != null)
					{
						if (additionalProperties.ContainsKey("Machine Name"))
						{
							activityEvent.MachineName = additionalProperties["Machine Name"];
						}
						if (additionalProperties.ContainsKey("ContentDbId"))
						{
							activityEvent.ContentDBId = new Guid(additionalProperties["ContentDbId"]);
						}
						if (additionalProperties.ContainsKey("FarmLabel"))
						{
							activityEvent.FarmLabel = additionalProperties["FarmLabel"];
						}
						if (!SPKillSwitch.IsActivated(ActivityEventHelper.SiphonItemActivityKillSwitch, "12/27/2017", "Siphon events have item activity"))
						{
							if (additionalProperties.ContainsKey("Activity"))
							{
								activityEvent.ItemActivity = additionalProperties["Activity"];
							}
							if (additionalProperties.ContainsKey("ActivityId"))
							{
								activityEvent.ActivityId = additionalProperties["ActivityId"];
							}
							bool flag;
							if (additionalProperties.ContainsKey("IsActivityCoalesced") && bool.TryParse(additionalProperties["IsActivityCoalesced"], out flag))
							{
								activityEvent.IsCoalesced = flag;
							}
						}
						if (!SPKillSwitch.IsActivated(ActivityEventHelper.SiphonEventPropertiesFilter, "12/27/2017", "Siphon events get EventProperties from additionalProperties"))
						{
							activityEvent.EventProperties = additionalProperties.SerializeToJson(new PiiDictionary.IncludeFieldFilter(ActivityEventHelper.IncludeInEventProperties));
						}
					}
					if (slapiCustomFields != null)
					{
						if (slapiCustomFields.ContainsKey("EventId"))
						{
							activityEvent.EventId = (Guid)slapiCustomFields["EventId"];
						}
						if (slapiCustomFields.ContainsKey("EventTimestampUtc"))
						{
							activityEvent.EventTimestampUtc = (DateTime)slapiCustomFields["EventTimestampUtc"];
						}
						if (slapiCustomFields.ContainsKey("EventType"))
						{
							activityEvent.EventActivityType = (string)slapiCustomFields["EventType"];
						}
						if (slapiCustomFields.ContainsKey("EventVersion"))
						{
							activityEvent.EventVersion = (string)slapiCustomFields["EventVersion"];
						}
						if (SPKillSwitch.IsActivated(ActivityEventHelper.SiphonEventPropertiesFilter, "12/27/2017", "Siphon events get EventProperties from additionalProperties") && slapiCustomFields.ContainsKey("EventProperties"))
						{
							activityEvent.EventProperties = (string)slapiCustomFields["EventProperties"];
						}
						if (slapiCustomFields.ContainsKey("SequenceNumber"))
						{
							activityEvent.SequenceNumber = (long)slapiCustomFields["SequenceNumber"];
						}
						if (slapiCustomFields.ContainsKey("ProcessAuditingIdentity"))
						{
							activityEvent.ProcessAuditingIdentity = (string)slapiCustomFields["ProcessAuditingIdentity"];
						}
					}
				}
			}
			return activityEvent;
		}

		// Token: 0x060119F5 RID: 72181 RVA: 0x006D41A4 File Offset: 0x006D23A4
		public static NormalizedUserAgent GetNormalizedUserAgent(string userAgent)
		{
			if (string.IsNullOrWhiteSpace(userAgent))
			{
				return NormalizedUserAgent.Empty;
			}
			userAgent = Uri.UnescapeDataString(userAgent);
			int num = userAgent.IndexOf('(');
			userAgent = ((num >= 0) ? userAgent.Substring(0, num) : userAgent);
			num = userAgent.IndexOf('/');
			userAgent = ((num >= 0) ? userAgent.Substring(0, num) : userAgent);
			userAgent = ActivityEventHelper.VersionRegex.Replace(userAgent, "$1");
			userAgent = ActivityEventHelper.SeparatorRegex.Replace(userAgent, string.Empty);
			userAgent = userAgent.ToLowerInvariant();
			if (ActivityEventHelper.DictionaryForNormalizedUserAgent.ContainsKey(userAgent))
			{
				return ActivityEventHelper.DictionaryForNormalizedUserAgent[userAgent];
			}
			return NormalizedUserAgent.Other;
		}

		// Token: 0x060119F6 RID: 72182 RVA: 0x006D4240 File Offset: 0x006D2440
		public static NormalizedFileExtension GetNormalizedFileExtension(string sourceFileExtension)
		{
			if (string.IsNullOrWhiteSpace(sourceFileExtension))
			{
				return NormalizedFileExtension.empty;
			}
			string text = sourceFileExtension.ToLowerInvariant();
			if (ActivityEventHelper.DictionaryForNormalizedFileExtension.ContainsKey(text))
			{
				return ActivityEventHelper.DictionaryForNormalizedFileExtension[text];
			}
			return NormalizedFileExtension.other;
		}

		// Token: 0x060119F7 RID: 72183 RVA: 0x006D427A File Offset: 0x006D247A
		public static bool IsHeartBeatTenantByUserLogin(string userLogin)
		{
			return !string.IsNullOrWhiteSpace(userLogin) && userLogin.Contains("a830edad9050849xamhb");
		}

		// Token: 0x060119F8 RID: 72184 RVA: 0x006D4294 File Offset: 0x006D2494
		public static InferredUserType GetInferredUserTypeByUserKey(string userKey)
		{
			if (string.IsNullOrWhiteSpace(userKey))
			{
				return InferredUserType.Empty;
			}
			if (userKey.EndsWith("@live.com", StringComparison.OrdinalIgnoreCase))
			{
				return InferredUserType.Default;
			}
			if (userKey.StartsWith("S-", StringComparison.OrdinalIgnoreCase))
			{
				return InferredUserType.Sid;
			}
			if (userKey == "DLPAgent")
			{
				return InferredUserType.Dlp;
			}
			if (userKey == "anonymous")
			{
				return InferredUserType.Anonymous;
			}
			if (userKey.StartsWith("SHAREPOINT\\system", StringComparison.OrdinalIgnoreCase))
			{
				return InferredUserType.System;
			}
			if (userKey.EndsWith("|app@sharepoint"))
			{
				return InferredUserType.AppSharepoint;
			}
			if (userKey.StartsWith("SHAREPOINT\\reader", StringComparison.OrdinalIgnoreCase) || userKey.StartsWith("SHAREPOINT\\writer", StringComparison.OrdinalIgnoreCase) || userKey.StartsWith("i:0#.f|membership|urn%3aspo%3aanon#", StringComparison.OrdinalIgnoreCase) || userKey.StartsWith("i:0h.f|membership|urn%3aspo%3aanon#", StringComparison.OrdinalIgnoreCase) || userKey.StartsWith("i:0#.f|membership|urn:spo:anon#", StringComparison.OrdinalIgnoreCase) || userKey.StartsWith("i:0h.f|membership|urn:spo:anon#", StringComparison.OrdinalIgnoreCase))
			{
				return InferredUserType.AnonymousLink;
			}
			if (userKey.IndexOf("#ext#", StringComparison.OrdinalIgnoreCase) > 0)
			{
				return InferredUserType.Guest;
			}
			return InferredUserType.PotentiallyInvalid;
		}

		// Token: 0x060119F9 RID: 72185 RVA: 0x006D4374 File Offset: 0x006D2574
		private static bool IncludeInEventProperties(string name)
		{
			bool flag = false;
			if (name != null && !ActivityEventHelper.ExcludeFromEventProperties.Contains(name))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0400B91B RID: 47387
		private const string AccessRequestChangedTopic = "AccessRequestChanged";

		// Token: 0x0400B91C RID: 47388
		private const string FileAccessedOrDownloadedTopic = "FileAccessedOrDownloaded";

		// Token: 0x0400B91D RID: 47389
		private const string FileCheckedInOrOutTopic = "FileCheckedInOrOut";

		// Token: 0x0400B91E RID: 47390
		private const string FileCopiedTopic = "FileCopied";

		// Token: 0x0400B91F RID: 47391
		private const string FileCreatedOrModifiedTopic = "FileCreatedOrModified";

		// Token: 0x0400B920 RID: 47392
		private const string FileDeletedOrRestoredTopic = "FileDeletedOrRestored";

		// Token: 0x0400B921 RID: 47393
		private const string FileMovedTopic = "FileMoved";

		// Token: 0x0400B922 RID: 47394
		private const string FilePreviewedTopic = "FilePreviewed";

		// Token: 0x0400B923 RID: 47395
		private const string FileRenamedTopic = "FileRenamed";

		// Token: 0x0400B924 RID: 47396
		private const string FileSyncDownloadedTopic = "FileSyncDownloaded";

		// Token: 0x0400B925 RID: 47397
		private const string FileSyncUploadedTopic = "FileSyncUploaded";

		// Token: 0x0400B926 RID: 47398
		private const string GroupModifiedTopic = "GroupModified";

		// Token: 0x0400B927 RID: 47399
		private const string SharingInvitationChangedTopic = "SharingInvitationChanged";

		// Token: 0x0400B928 RID: 47400
		private const string SharingSetOrRevokedTopic = "SharingSetOrRevoked";

		// Token: 0x0400B929 RID: 47401
		private const string SiteCollectionModifiedTopic = "SiteCollectionModified";

		// Token: 0x0400B92A RID: 47402
		private const string PageViewedTopic = "PageViewed";

		// Token: 0x0400B92B RID: 47403
		private const string VideoRequestedTopic = "VideoRequested";

		// Token: 0x0400B92C RID: 47404
		private const string OthersTopic = "Others";

		// Token: 0x0400B92D RID: 47405
		private const string HeartBeatTenantString = "a830edad9050849xamhb";

		// Token: 0x0400B92E RID: 47406
		private static Regex VersionRegex = new Regex("([^\\d]*\\d)\\.\\d.*", RegexOptions.Compiled);

		// Token: 0x0400B92F RID: 47407
		private static Regex SeparatorRegex = new Regex("[.| |-]", RegexOptions.Compiled);

		// Token: 0x0400B930 RID: 47408
		private static readonly Guid SiphonEventGenerationKillSwitch = new Guid("38087b0b-4ecd-4871-a63a-cb6942ebe2dd");

		// Token: 0x0400B931 RID: 47409
		private static readonly Guid SiphonItemActivityKillSwitch = new Guid("42656923-0840-41BA-9029-199B20287C95");

		// Token: 0x0400B932 RID: 47410
		private static readonly Guid SiphonEventPropertiesFilter = new Guid("2070B5B4-501C-42D6-B503-55FB6384FA79");

		// Token: 0x0400B933 RID: 47411
		private static StringDictionary TopicDictionary = new StringDictionary
		{
			{ "AccessRequestApproved", "AccessRequestChanged" },
			{ "AccessRequestCreated", "AccessRequestChanged" },
			{ "AccessRequestRejected", "AccessRequestChanged" },
			{ "FileAccessed", "FileAccessedOrDownloaded" },
			{ "FileDownloaded", "FileAccessedOrDownloaded" },
			{ "FileCheckedIn", "FileCheckedInOrOut" },
			{ "FileCheckedOut", "FileCheckedInOrOut" },
			{ "FileCheckOutDiscarded", "FileCheckedInOrOut" },
			{ "FileCopied", "FileCopied" },
			{ "FileModified", "FileCreatedOrModified" },
			{ "FileUploaded", "FileCreatedOrModified" },
			{ "FolderCreated", "FileCreatedOrModified" },
			{ "FolderModified", "FileCreatedOrModified" },
			{ "FileDeleted", "FileDeletedOrRestored" },
			{ "FileRestored", "FileDeletedOrRestored" },
			{ "FolderDeleted", "FileDeletedOrRestored" },
			{ "FolderRestored", "FileDeletedOrRestored" },
			{ "FileMoved", "FileMoved" },
			{ "FolderMoved", "FileMoved" },
			{ "FilePreviewed", "FilePreviewed" },
			{ "FileRenamed", "FileRenamed" },
			{ "FolderRenamed", "FileRenamed" },
			{ "FileSyncDownloaded", "FileSyncDownloaded" },
			{ "FileSyncUploaded", "FileSyncUploaded" },
			{ "AddedToGroup", "GroupModified" },
			{ "RemovedFromGroup", "GroupModified" },
			{ "GroupAdded", "GroupModified" },
			{ "GroupRemoved", "GroupModified" },
			{ "GroupUpdated", "GroupModified" },
			{ "PageViewed", "PageViewed" },
			{ "SharingInvitationAccepted", "SharingInvitationChanged" },
			{ "SharingInvitationCreated", "SharingInvitationChanged" },
			{ "SharingRevoked", "SharingSetOrRevoked" },
			{ "SharingSet", "SharingSetOrRevoked" },
			{ "RemovedFromSiteCollection", "SiteCollectionModified" },
			{ "SiteCollectionCreated", "SiteCollectionModified" },
			{ "SiteCollectionAdminAdded", "SiteCollectionModified" },
			{ "SiteCollectionAdminRemoved", "SiteCollectionModified" },
			{ "VideoRequested", "VideoRequested" }
		};

		// Token: 0x0400B934 RID: 47412
		private static readonly HashSet<string> ExcludeFromEventProperties = new HashSet<string> { "Activity", "ActivityId", "IsActivityCoalesced" };

		// Token: 0x0400B935 RID: 47413
		private static Dictionary<string, NormalizedUserAgent> DictionaryForNormalizedUserAgent = Enum.GetValues(typeof(NormalizedUserAgent)).Cast<NormalizedUserAgent>().ToDictionary<NormalizedUserAgent, string>((NormalizedUserAgent t) => t.ToString().ToLowerInvariant());

		// Token: 0x0400B936 RID: 47414
		private static Dictionary<string, NormalizedFileExtension> DictionaryForNormalizedFileExtension = Enum.GetValues(typeof(NormalizedFileExtension)).Cast<NormalizedFileExtension>().ToDictionary<NormalizedFileExtension, string>((NormalizedFileExtension t) => t.ToString());
	}
}
