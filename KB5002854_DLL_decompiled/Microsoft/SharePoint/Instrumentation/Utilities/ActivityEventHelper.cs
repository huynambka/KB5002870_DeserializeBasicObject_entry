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

namespace Microsoft.SharePoint.Instrumentation.Utilities;

internal class ActivityEventHelper
{
	private const string AccessRequestChangedTopic = "AccessRequestChanged";

	private const string FileAccessedOrDownloadedTopic = "FileAccessedOrDownloaded";

	private const string FileCheckedInOrOutTopic = "FileCheckedInOrOut";

	private const string FileCopiedTopic = "FileCopied";

	private const string FileCreatedOrModifiedTopic = "FileCreatedOrModified";

	private const string FileDeletedOrRestoredTopic = "FileDeletedOrRestored";

	private const string FileMovedTopic = "FileMoved";

	private const string FilePreviewedTopic = "FilePreviewed";

	private const string FileRenamedTopic = "FileRenamed";

	private const string FileSyncDownloadedTopic = "FileSyncDownloaded";

	private const string FileSyncUploadedTopic = "FileSyncUploaded";

	private const string GroupModifiedTopic = "GroupModified";

	private const string SharingInvitationChangedTopic = "SharingInvitationChanged";

	private const string SharingSetOrRevokedTopic = "SharingSetOrRevoked";

	private const string SiteCollectionModifiedTopic = "SiteCollectionModified";

	private const string PageViewedTopic = "PageViewed";

	private const string VideoRequestedTopic = "VideoRequested";

	private const string OthersTopic = "Others";

	private const string HeartBeatTenantString = "a830edad9050849xamhb";

	private static Regex VersionRegex = new Regex("([^\\d]*\\d)\\.\\d.*", RegexOptions.Compiled);

	private static Regex SeparatorRegex = new Regex("[.| |-]", RegexOptions.Compiled);

	private static readonly Guid SiphonEventGenerationKillSwitch = new Guid("38087b0b-4ecd-4871-a63a-cb6942ebe2dd");

	private static readonly Guid SiphonItemActivityKillSwitch = new Guid("42656923-0840-41BA-9029-199B20287C95");

	private static readonly Guid SiphonEventPropertiesFilter = new Guid("2070B5B4-501C-42D6-B503-55FB6384FA79");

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

	private static readonly HashSet<string> ExcludeFromEventProperties = new HashSet<string> { "Activity", "ActivityId", "IsActivityCoalesced" };

	private static Dictionary<string, NormalizedUserAgent> DictionaryForNormalizedUserAgent = Enum.GetValues(typeof(NormalizedUserAgent)).Cast<NormalizedUserAgent>().ToDictionary((NormalizedUserAgent t) => ((object)t).ToString().ToLowerInvariant());

	private static Dictionary<string, NormalizedFileExtension> DictionaryForNormalizedFileExtension = Enum.GetValues(typeof(NormalizedFileExtension)).Cast<NormalizedFileExtension>().ToDictionary((NormalizedFileExtension t) => ((object)t).ToString());

	public static ActivityEvent GenerateActivityEvent(AuditRecord auditRecord, Dictionary<string, object> slapiCustomFields = null, PiiDictionary additionalProperties = null)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		SharePointFileOperationAuditRecord sharePointFileOperationAuditRecord = auditRecord as SharePointFileOperationAuditRecord;
		SharePointSharingOperationAuditRecord sharePointSharingOperationAuditRecord = auditRecord as SharePointSharingOperationAuditRecord;
		SharePointBaseAuditRecord sharePointBaseAuditRecord = auditRecord as SharePointBaseAuditRecord;
		ActivityEvent val = (ActivityEvent)((sharePointFileOperationAuditRecord != null) ? ((object)new FileOperationEvent()) : ((sharePointSharingOperationAuditRecord == null) ? ((object)new OtherEvent()) : ((object)new SharingOperationEvent())));
		if (SPKillSwitch.IsActivated(SPAuditLog.CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch, "2017/12/21", "CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch"))
		{
			val.CorrelationId = ((SPMonitoredScope.Current != null) ? SPMonitoredScope.Current.Id : ULS.CorrelationGet());
		}
		((ActivityEvent)val).FlightEnabled = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuditLogToSiphon);
		if (auditRecord != null)
		{
			((ActivityEvent)val).Topic = (TopicDictionary.ContainsKey(auditRecord.Operation) ? TopicDictionary[auditRecord.Operation] : "Others");
			if (SPUtility.TryGetCurrentSiteSubscriptionId(System.Web.HttpContext.Current, out var siteSubscriptionId))
			{
				val.SiteSubscriptionId = siteSubscriptionId;
			}
			if (SPKillSwitch.IsActivated(SPAuditLog.CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch, "2017/12/21", "CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch"))
			{
				AuditRecord.FillInActivityRecord(val, auditRecord);
				SharePointBaseAuditRecord.FillInActivityRecord(val, sharePointBaseAuditRecord);
				SharePointFileOperationAuditRecord.FillInActivityRecord(val, sharePointFileOperationAuditRecord);
				SharePointSharingOperationAuditRecord.FillInActivityRecord(val, sharePointSharingOperationAuditRecord);
			}
			else
			{
				SharePointSharingOperationAuditRecord.FillInActivityRecord(val, sharePointSharingOperationAuditRecord);
				SharePointFileOperationAuditRecord.FillInActivityRecord(val, sharePointFileOperationAuditRecord);
				SharePointBaseAuditRecord.FillInActivityRecord(val, sharePointBaseAuditRecord);
				AuditRecord.FillInActivityRecord(val, auditRecord);
			}
			if (!SPKillSwitch.IsActivated(SiphonEventGenerationKillSwitch, "12/01/2017", "Siphon event generation"))
			{
				if (additionalProperties != null)
				{
					if (additionalProperties.ContainsKey("Machine Name"))
					{
						((ActivityEvent)val).MachineName = additionalProperties["Machine Name"];
					}
					if (additionalProperties.ContainsKey("ContentDbId"))
					{
						val.ContentDBId = new Guid(additionalProperties["ContentDbId"]);
					}
					if (additionalProperties.ContainsKey("FarmLabel"))
					{
						val.FarmLabel = additionalProperties["FarmLabel"];
					}
					if (!SPKillSwitch.IsActivated(SiphonItemActivityKillSwitch, "12/27/2017", "Siphon events have item activity"))
					{
						if (additionalProperties.ContainsKey("Activity"))
						{
							((ActivityEvent)val).ItemActivity = additionalProperties["Activity"];
						}
						if (additionalProperties.ContainsKey("ActivityId"))
						{
							((ActivityEvent)val).ActivityId = additionalProperties["ActivityId"];
						}
						if (additionalProperties.ContainsKey("IsActivityCoalesced") && bool.TryParse(additionalProperties["IsActivityCoalesced"], out var result))
						{
							((ActivityEvent)val).IsCoalesced = result;
						}
					}
					if (!SPKillSwitch.IsActivated(SiphonEventPropertiesFilter, "12/27/2017", "Siphon events get EventProperties from additionalProperties"))
					{
						((ActivityEvent)val).EventProperties = additionalProperties.SerializeToJson(IncludeInEventProperties);
					}
				}
				if (slapiCustomFields != null)
				{
					if (slapiCustomFields.ContainsKey("EventId"))
					{
						((ActivityEvent)val).EventId = (Guid)slapiCustomFields["EventId"];
					}
					if (slapiCustomFields.ContainsKey("EventTimestampUtc"))
					{
						((ActivityEvent)val).EventTimestampUtc = (DateTime)slapiCustomFields["EventTimestampUtc"];
					}
					if (slapiCustomFields.ContainsKey("EventType"))
					{
						((ActivityEvent)val).EventActivityType = (string)slapiCustomFields["EventType"];
					}
					if (slapiCustomFields.ContainsKey("EventVersion"))
					{
						((ActivityEvent)val).EventVersion = (string)slapiCustomFields["EventVersion"];
					}
					if (SPKillSwitch.IsActivated(SiphonEventPropertiesFilter, "12/27/2017", "Siphon events get EventProperties from additionalProperties") && slapiCustomFields.ContainsKey("EventProperties"))
					{
						((ActivityEvent)val).EventProperties = (string)slapiCustomFields["EventProperties"];
					}
					if (slapiCustomFields.ContainsKey("SequenceNumber"))
					{
						((ActivityEvent)val).SequenceNumber = (long)slapiCustomFields["SequenceNumber"];
					}
					if (slapiCustomFields.ContainsKey("ProcessAuditingIdentity"))
					{
						((ActivityEvent)val).ProcessAuditingIdentity = (string)slapiCustomFields["ProcessAuditingIdentity"];
					}
				}
			}
		}
		return val;
	}

	public static NormalizedUserAgent GetNormalizedUserAgent(string userAgent)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrWhiteSpace(userAgent))
		{
			return (NormalizedUserAgent)54;
		}
		userAgent = Uri.UnescapeDataString(userAgent);
		int num = userAgent.IndexOf('(');
		userAgent = ((num >= 0) ? userAgent.Substring(0, num) : userAgent);
		num = userAgent.IndexOf('/');
		userAgent = ((num >= 0) ? userAgent.Substring(0, num) : userAgent);
		userAgent = VersionRegex.Replace(userAgent, "$1");
		userAgent = SeparatorRegex.Replace(userAgent, string.Empty);
		userAgent = userAgent.ToLowerInvariant();
		if (DictionaryForNormalizedUserAgent.ContainsKey(userAgent))
		{
			return DictionaryForNormalizedUserAgent[userAgent];
		}
		return (NormalizedUserAgent)55;
	}

	public static NormalizedFileExtension GetNormalizedFileExtension(string sourceFileExtension)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrWhiteSpace(sourceFileExtension))
		{
			return (NormalizedFileExtension)68;
		}
		string key = sourceFileExtension.ToLowerInvariant();
		if (DictionaryForNormalizedFileExtension.ContainsKey(key))
		{
			return DictionaryForNormalizedFileExtension[key];
		}
		return (NormalizedFileExtension)69;
	}

	public static bool IsHeartBeatTenantByUserLogin(string userLogin)
	{
		if (!string.IsNullOrWhiteSpace(userLogin))
		{
			return userLogin.Contains("a830edad9050849xamhb");
		}
		return false;
	}

	public static InferredUserType GetInferredUserTypeByUserKey(string userKey)
	{
		if (!string.IsNullOrWhiteSpace(userKey))
		{
			if (!userKey.EndsWith("@live.com", StringComparison.OrdinalIgnoreCase))
			{
				if (!userKey.StartsWith("S-", StringComparison.OrdinalIgnoreCase))
				{
					if (!(userKey == "DLPAgent"))
					{
						if (!(userKey == "anonymous"))
						{
							if (!userKey.StartsWith("SHAREPOINT\\system", StringComparison.OrdinalIgnoreCase))
							{
								if (!userKey.EndsWith("|app@sharepoint"))
								{
									if (!userKey.StartsWith("SHAREPOINT\\reader", StringComparison.OrdinalIgnoreCase) && !userKey.StartsWith("SHAREPOINT\\writer", StringComparison.OrdinalIgnoreCase) && !userKey.StartsWith("i:0#.f|membership|urn%3aspo%3aanon#", StringComparison.OrdinalIgnoreCase) && !userKey.StartsWith("i:0h.f|membership|urn%3aspo%3aanon#", StringComparison.OrdinalIgnoreCase) && !userKey.StartsWith("i:0#.f|membership|urn:spo:anon#", StringComparison.OrdinalIgnoreCase) && !userKey.StartsWith("i:0h.f|membership|urn:spo:anon#", StringComparison.OrdinalIgnoreCase))
									{
										if (userKey.IndexOf("#ext#", StringComparison.OrdinalIgnoreCase) <= 0)
										{
											return (InferredUserType)7;
										}
										return (InferredUserType)4;
									}
									return (InferredUserType)2;
								}
								return (InferredUserType)1;
							}
							return (InferredUserType)0;
						}
						return (InferredUserType)3;
					}
					return (InferredUserType)6;
				}
				return (InferredUserType)5;
			}
			return (InferredUserType)8;
		}
		return (InferredUserType)9;
	}

	private static bool IncludeInEventProperties(string name)
	{
		bool result = false;
		if (name != null && !ExcludeFromEventProperties.Contains(name))
		{
			result = true;
		}
		return result;
	}
}
