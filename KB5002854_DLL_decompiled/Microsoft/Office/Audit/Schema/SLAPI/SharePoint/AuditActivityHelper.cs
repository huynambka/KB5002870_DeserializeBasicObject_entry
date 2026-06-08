using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint;

internal static class AuditActivityHelper
{
	private static HashSet<string> editOps = new HashSet<string>
	{
		SharePointAuditOperation.FileModified.FastToString(),
		SharePointAuditOperation.FileSyncUploadedFull.FastToString(),
		SharePointAuditOperation.FileSyncUploadedPartial.FastToString(),
		SharePointAuditOperation.FileModifiedExtended.FastToString(),
		SharePointAuditOperation.FileUploaded.FastToString()
	};

	private static HashSet<string> addOps = new HashSet<string>
	{
		SharePointAuditOperation.FileUploaded.FastToString(),
		SharePointAuditOperation.FileSyncUploadedFull.FastToString(),
		SharePointAuditOperation.FileSyncUploadedPartial.FastToString()
	};

	private static HashSet<string> activityMergedOperations = new HashSet<string>(editOps.Union(addOps));

	private static Dictionary<SPActivityType, HashSet<string>> matchedActivities = new Dictionary<SPActivityType, HashSet<string>>
	{
		{
			SPActivityType.Edit,
			editOps
		},
		{
			SPActivityType.Add,
			addOps
		}
	};

	internal static void AugmentActivityInfo(SharePointBaseAuditRecord auditData, Dictionary<string, KeyValuePair<bool, string>> properties, ISPActivity activity, ActivityResource resource)
	{
		try
		{
			if (auditData == null)
			{
				return;
			}
			if (!activityMergedOperations.Contains(auditData.Operation))
			{
				ULS.SendTraceTag(25003730u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "Unified audit doesn't support/need to merge with activity info for this operation.");
				return;
			}
			if (activity == null && SPRequestUsageMonitoredScope.Local.HasRecordableActivity)
			{
				activity = SPRequestUsageMonitoredScope.Local.ActivityInfo;
				resource = SPRequestUsageMonitoredScope.Local.ActivityResourceInfo;
			}
			if (activity == null)
			{
				ULS.SendTraceTag(25003731u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unified audit was called for an event that should have a matching activity event, but does not.");
				return;
			}
			SPActivityType sPActivityType = SPActivityType.Unknown;
			foreach (SPActivityType activityType in activity.ActivityTypes)
			{
				if (matchedActivities.ContainsKey(activityType) && matchedActivities[activityType].Contains(auditData.Operation))
				{
					sPActivityType = activityType;
					break;
				}
			}
			if (sPActivityType != SPActivityType.Unknown)
			{
				if (!string.Equals(auditData.ConvertSpLoginToUserId(activity.ActorUser.LoginName), auditData.UserId, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(25003732u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unified audit was called for user {0}, but the DB reported user {1} instead. Activity event will not be written to this event due to the mismatch.", SPAuditLog.FormatForPIIScrub(auditData.UserId), SPAuditLog.FormatForPIIScrub(activity.ActorUser.LoginName));
					return;
				}
				if (resource.FullPath.DecodedUrl != auditData.ObjectId)
				{
					ULS.SendTraceTag(25003733u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unified audit was called for objectid {0}, but the DB reported url {1} instead. Activity event will not be written to this event due to the mismatch.", SPAuditLog.FormatForPIIScrub(auditData.ObjectId), SPAuditLog.FormatForPIIScrub(resource.FullPath.DecodedUrl));
					return;
				}
				Guid uniqueId = resource.UniqueId;
				Guid? listItemUniqueId = auditData.ListItemUniqueId;
				if (uniqueId != listItemUniqueId)
				{
					ULS.SendTraceTag(25003734u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unified audit was called for ListItemUniqueId {0}, but the DB reported resource with UniqueId {1} instead. Activity event will not be written to this event due to the mismatch.", auditData.ListItemUniqueId, resource.UniqueId);
					return;
				}
				if (activity.IsCoalesced && activity.LastRecordedTime.HasValue)
				{
					auditData.CreationTime = activity.LastRecordedTime.Value;
				}
				else
				{
					auditData.CreationTime = activity.RecordedTime;
				}
				if (!properties.ContainsKey("ActivityId"))
				{
					properties.Add("ActivityId", new KeyValuePair<bool, string>(key: false, activity.ActivityId));
				}
				if (!properties.ContainsKey("IsActivityCoalesced"))
				{
					properties.Add("IsActivityCoalesced", new KeyValuePair<bool, string>(key: false, activity.IsCoalesced.ToString()));
				}
				if (!properties.ContainsKey("Activity"))
				{
					string value = string.Empty;
					try
					{
						value = SPActivityPipeline.ActivityEntityJson(activity, resource);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(34373706u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Message=Error getting ItemActivity in AuditActivityHelper.AugmentactivityInfo({0});Operation{1};Exception={2}", auditData, auditData.Operation, ex);
					}
					properties.Add("Activity", new KeyValuePair<bool, string>(key: true, value));
				}
				if (!properties.ContainsKey("ActivityType"))
				{
					properties.Add("ActivityType", new KeyValuePair<bool, string>(key: false, sPActivityType.ToString()));
				}
				SPRequestUsageMonitoredScope.Local.RecordActivityMergedToAudit();
			}
			else
			{
				ULS.SendTraceTag(25003735u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unified audit was called for a {0} event, but the DB reported these events instead: {1}. Activity event will not be written to this event due to the mismatch.", auditData.Operation, string.Join(",", activity.ActivityTypes));
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(25003736u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Message=Error in AuditActivityHelper.AugmentactivityInfo({0});Operation{1};Exception={2}", auditData, auditData.Operation, ex2);
		}
	}
}
