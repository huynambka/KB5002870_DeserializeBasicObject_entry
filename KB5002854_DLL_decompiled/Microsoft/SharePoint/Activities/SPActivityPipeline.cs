using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Activities;

internal static class SPActivityPipeline
{
	private class ActivityAuditTypes
	{
		public SharePointAuditOperation Operation;

		public Type Type;

		private static readonly Dictionary<SPActivityType, ActivityAuditTypes> dict = new Dictionary<SPActivityType, ActivityAuditTypes>
		{
			{
				SPActivityType.AddComment,
				new ActivityAuditTypes
				{
					Operation = SharePointAuditOperation.CommentAdded,
					Type = typeof(SharePointFileOperationAuditRecord)
				}
			},
			{
				SPActivityType.AddAtMention,
				new ActivityAuditTypes
				{
					Operation = SharePointAuditOperation.UserAtMentioned,
					Type = typeof(SharePointFileOperationAuditRecord)
				}
			},
			{
				SPActivityType.Share,
				new ActivityAuditTypes
				{
					Operation = SharePointAuditOperation.ActivitySignaled,
					Type = typeof(SharePointFileOperationAuditRecord)
				}
			}
		};

		private static ActivityAuditTypes AuditTypesFromActivity(ISPActivity activity)
		{
			ActivityAuditTypes activityAuditTypes = null;
			bool flag = false;
			foreach (SPActivityType activityType in activity.ActivityTypes)
			{
				if (!dict.ContainsKey(activityType))
				{
					continue;
				}
				if (flag)
				{
					if (dict[activityType].Operation != activityAuditTypes.Operation)
					{
						ULS.SendTraceTag(24962435u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "Activity has multiple types with different operations. Previous operation {0}, current type {1}, current operation {2}", activityAuditTypes.Operation.ToString(), activityType.ToString(), dict[activityType].Operation.ToString());
					}
				}
				else
				{
					activityAuditTypes = dict[activityType];
					flag = true;
				}
			}
			return activityAuditTypes;
		}

		public static SharePointAuditOperation? OperationFromActivity(ISPActivity activity)
		{
			return AuditTypesFromActivity(activity)?.Operation;
		}

		public static SharePointBaseAuditRecord AuditRecordForActivity(ISPActivity activity)
		{
			ActivityAuditTypes activityAuditTypes = AuditTypesFromActivity(activity);
			if (activityAuditTypes != null)
			{
				return (SharePointBaseAuditRecord)Activator.CreateInstance(activityAuditTypes.Type);
			}
			return null;
		}
	}

	private const string ActivityProperty = "Activity";

	private const string ActivityIdProperty = "ActivityId";

	private const string ActivityRecipientProperty = "ActivityRecipient";

	private const string ActivityTypeProperty = "ActivityType";

	public static bool Enabled => true;

	public static bool EnabledForInterop
	{
		get
		{
			if (Enabled)
			{
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ActivityPipelineInterop);
			}
			return false;
		}
	}

	internal static void WriteActivityFromInterop(ISPActivity activity, ActivityResource resource, bool supressAudit, SharePointFileOperationAuditRecord auditData, Dictionary<string, KeyValuePair<bool, string>> properties)
	{
		_ = activity.RecordedTime;
		if (resource == null)
		{
			resource = new SPActivityResourceNative(auditData);
		}
		string activityJson = ActivityEntityJson(activity, resource);
		if (supressAudit)
		{
			SPRequestUsageMonitoredScope local = SPRequestUsageMonitoredScope.Local;
			if (local == null)
			{
				ULS.SendTraceTag(25003728u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "There is no Local Request Usage Monitored Scope to store activity info inside of and auditing is suppressed. Calling WriteActivityNoAudit.");
				WriteActivityNoAudit(activityJson);
			}
			else
			{
				local.SetActivityInfo(activity as SPActivityNative, resource);
				ULS.SendTraceTag(25003729u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "Native activity info was stored for later use.");
			}
		}
		else
		{
			SPAuditLog.WriteAudit(auditData, properties, activity, resource);
		}
	}

	internal static bool WriteActivity(ISPActivity activity, ActivityResource resource)
	{
		try
		{
			DateTime recordedTime = activity.RecordedTime;
			string text = ActivityEntityJson(activity, resource);
			ULS.SendTraceTag(24991169u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Activity JSON for Pipeline {0}", text);
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ActivitiesPipelineAsAudit))
			{
				WriteActivityAudit(activity, resource, recordedTime, text);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(24991170u, ULSCat.msoulscat_WSS_UnifiedAudit, ex, "SPActivityPipeline.WriteActivity exception");
			return false;
		}
		return true;
	}

	internal static string ActivityEntityJson(ISPActivity activity, ActivityResource resource)
	{
		IActivitySerializer serializer = GetSerializer();
		return serializer.Serialize(activity, resource);
	}

	private static void WriteActivityAudit(ISPActivity activity, ActivityResource resource, DateTime time, string activityJson)
	{
		_ = string.Empty;
		SharePointBaseAuditRecord sharePointBaseAuditRecord = ActivityAuditTypes.AuditRecordForActivity(activity);
		if (sharePointBaseAuditRecord == null)
		{
			ULS.SendTraceTag(24962432u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Activity does not have an audit record to send through pipeline");
			return;
		}
		SharePointAuditOperation? sharePointAuditOperation = ActivityAuditTypes.OperationFromActivity(activity);
		if (sharePointAuditOperation.HasValue)
		{
			sharePointBaseAuditRecord.Operation = sharePointAuditOperation.Value.FastToString();
			if (SetUserOnAuditActivity(sharePointBaseAuditRecord, activity))
			{
				sharePointBaseAuditRecord.CreationTime = time;
				sharePointBaseAuditRecord.ObjectId = resource.FullPath.DecodedUrl;
				sharePointBaseAuditRecord.Site = resource.SiteId;
				sharePointBaseAuditRecord.WebId = resource.WebId;
				sharePointBaseAuditRecord.ListId = resource.ListId;
				sharePointBaseAuditRecord.ListItemUniqueId = resource.UniqueId;
				sharePointBaseAuditRecord.ItemType = (resource.IsFolder ? SPFileSystemObjectType.Folder.ToString() : SPFileSystemObjectType.File.ToString());
				if (sharePointBaseAuditRecord is SharePointFileOperationAuditRecord sharePointFileOperationAuditRecord)
				{
					sharePointFileOperationAuditRecord.SiteUrl = resource.SiteCollectionUrl;
					string decodedUrl = resource.ServerRelativePath.DecodedUrl;
					if (!string.IsNullOrEmpty(decodedUrl))
					{
						sharePointFileOperationAuditRecord.SourceRelativeUrl = SPUtility.GetUrlDirectory(decodedUrl);
						sharePointFileOperationAuditRecord.SourceFileName = resource.Name;
						sharePointFileOperationAuditRecord.SourceFileExtension = SPUtility.GetUrlLeafExtension(decodedUrl);
						_ = sharePointFileOperationAuditRecord.SourceFileExtension;
					}
				}
				{
					foreach (SPActivityType activityType in activity.ActivityTypes)
					{
						Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
						dictionary.Add("Activity", new KeyValuePair<bool, string>(key: true, activityJson));
						dictionary.Add("ActivityId", new KeyValuePair<bool, string>(key: false, activity.ActivityId));
						dictionary.Add("ActivityType", new KeyValuePair<bool, string>(key: false, activityType.ToString()));
						WriteActivityAuditData(activity, activityType, sharePointBaseAuditRecord, dictionary);
					}
					return;
				}
			}
			ULS.SendTraceTag(24962434u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Activity does not have an auditable user identity to send through pipeline");
		}
		else
		{
			ULS.SendTraceTag(24962433u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Activity does not have an audit Operation to send through pipeline");
		}
	}

	private static void WriteActivityAuditData(ISPActivity activity, SPActivityType activityType, SharePointBaseAuditRecord auditData, Dictionary<string, KeyValuePair<bool, string>> properties)
	{
		string text = ((auditData is SharePointFileOperationAuditRecord sharePointFileOperationAuditRecord) ? sharePointFileOperationAuditRecord.SourceFileExtension : string.Empty);
		if (activityType == SPActivityType.AddAtMention)
		{
			OutputProperties outputProperties = activity.GetOutputProperties(SPActivityType.AddAtMention);
			if (outputProperties != null)
			{
				if (outputProperties("MentionSPUserMentionees") is IEnumerable<SPUser> enumerable && enumerable.Count() > 0 && activity is SPActivityObject)
				{
					foreach (SPUser item in enumerable)
					{
						properties.Add("ActivityRecipient", new KeyValuePair<bool, string>(key: false, item.EmailWithFallback));
						ULS.SendTraceTag(36771398u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Sending Activity through Audit pipeline operation {0} object {1} folder source rel url {2} ", auditData.Operation.ToString(), auditData.ObjectId, text);
						SPAuditLog.WriteAudit(auditData, properties);
					}
					return;
				}
				ULS.SendTraceTag(36771399u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "WriteActivityAuditData: mentionee is empty, skip writing audit");
			}
			else
			{
				ULS.SendTraceTag(36771400u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "WriteActivityAuditData: AddAtMention: cannot get activityOutputProperties for AddAtMention, skip writing audit");
			}
		}
		else
		{
			ULS.SendTraceTag(36771401u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Sending Activity through Audit pipeline operation {0} object {1} folder source rel url {2} ", auditData.Operation.ToString(), auditData.ObjectId, text);
			SPAuditLog.WriteAudit(auditData, properties);
		}
	}

	internal static void WriteActivityNoAudit(string activityJson)
	{
		ULS.SendTraceTag(23627678u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "Sending Activity through pure Activity pipeline which does not exist yet. Activity {0}", activityJson);
	}

	private static IActivitySerializer GetSerializer()
	{
		return new PipelineActivitySerializer();
	}

	private static bool SetUserOnAuditActivity(SharePointBaseAuditRecord auditData, ISPActivity activity)
	{
		ISPActivityUser actorUser = activity.ActorUser;
		if (actorUser is SPUserActivityUser)
		{
			SPUserActivityUser sPUserActivityUser = actorUser as SPUserActivityUser;
			auditData.SetUserProperties(sPUserActivityUser.LoginName, sPUserActivityUser.SystemUserKey);
			return true;
		}
		SPSecurity.IdentityLoggingInfo currentIdentityLoggingInfo = SPSecurity.GetCurrentIdentityLoggingInfo();
		if (currentIdentityLoggingInfo != null && !string.IsNullOrEmpty(currentIdentityLoggingInfo.Name) && currentIdentityLoggingInfo.Name.Equals(actorUser.LoginName))
		{
			auditData.SetUserProperties(currentIdentityLoggingInfo.Name, currentIdentityLoggingInfo.UserKey);
			return true;
		}
		return false;
	}
}
