using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint
{
	// Token: 0x0200027E RID: 638
	internal static class AuditActivityHelper
	{
		// Token: 0x0600200A RID: 8202 RVA: 0x001D5E5C File Offset: 0x001D405C
		internal static void AugmentActivityInfo(SharePointBaseAuditRecord auditData, Dictionary<string, KeyValuePair<bool, string>> properties, ISPActivity activity, ActivityResource resource)
		{
			try
			{
				if (auditData != null)
				{
					if (!AuditActivityHelper.activityMergedOperations.Contains(auditData.Operation))
					{
						ULS.SendTraceTag(25003730U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "Unified audit doesn't support/need to merge with activity info for this operation.");
					}
					else
					{
						if (activity == null && SPRequestUsageMonitoredScope.Local.HasRecordableActivity)
						{
							activity = SPRequestUsageMonitoredScope.Local.ActivityInfo;
							resource = SPRequestUsageMonitoredScope.Local.ActivityResourceInfo;
						}
						if (activity == null)
						{
							ULS.SendTraceTag(25003731U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unified audit was called for an event that should have a matching activity event, but does not.");
						}
						else
						{
							SPActivityType spactivityType = SPActivityType.Unknown;
							foreach (SPActivityType spactivityType2 in activity.ActivityTypes)
							{
								if (AuditActivityHelper.matchedActivities.ContainsKey(spactivityType2) && AuditActivityHelper.matchedActivities[spactivityType2].Contains(auditData.Operation))
								{
									spactivityType = spactivityType2;
									break;
								}
							}
							if (spactivityType != SPActivityType.Unknown)
							{
								if (!string.Equals(auditData.ConvertSpLoginToUserId(activity.ActorUser.LoginName), auditData.UserId, StringComparison.OrdinalIgnoreCase))
								{
									ULS.SendTraceTag(25003732U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unified audit was called for user {0}, but the DB reported user {1} instead. Activity event will not be written to this event due to the mismatch.", new object[]
									{
										SPAuditLog.FormatForPIIScrub(auditData.UserId),
										SPAuditLog.FormatForPIIScrub(activity.ActorUser.LoginName)
									});
								}
								else if (resource.FullPath.DecodedUrl != auditData.ObjectId)
								{
									ULS.SendTraceTag(25003733U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unified audit was called for objectid {0}, but the DB reported url {1} instead. Activity event will not be written to this event due to the mismatch.", new object[]
									{
										SPAuditLog.FormatForPIIScrub(auditData.ObjectId),
										SPAuditLog.FormatForPIIScrub(resource.FullPath.DecodedUrl)
									});
								}
								else if (resource.UniqueId != auditData.ListItemUniqueId)
								{
									ULS.SendTraceTag(25003734U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unified audit was called for ListItemUniqueId {0}, but the DB reported resource with UniqueId {1} instead. Activity event will not be written to this event due to the mismatch.", new object[] { auditData.ListItemUniqueId, resource.UniqueId });
								}
								else
								{
									if (activity.IsCoalesced && activity.LastRecordedTime != null)
									{
										auditData.CreationTime = activity.LastRecordedTime.Value;
									}
									else
									{
										auditData.CreationTime = activity.RecordedTime;
									}
									if (!properties.ContainsKey("ActivityId"))
									{
										properties.Add("ActivityId", new KeyValuePair<bool, string>(false, activity.ActivityId));
									}
									if (!properties.ContainsKey("IsActivityCoalesced"))
									{
										properties.Add("IsActivityCoalesced", new KeyValuePair<bool, string>(false, activity.IsCoalesced.ToString()));
									}
									if (!properties.ContainsKey("Activity"))
									{
										string text = string.Empty;
										try
										{
											text = SPActivityPipeline.ActivityEntityJson(activity, resource);
										}
										catch (Exception ex)
										{
											ULS.SendTraceTag(34373706U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Message=Error getting ItemActivity in AuditActivityHelper.AugmentactivityInfo({0});Operation{1};Exception={2}", new object[] { auditData, auditData.Operation, ex });
										}
										properties.Add("Activity", new KeyValuePair<bool, string>(true, text));
									}
									if (!properties.ContainsKey("ActivityType"))
									{
										properties.Add("ActivityType", new KeyValuePair<bool, string>(false, spactivityType.ToString()));
									}
									SPRequestUsageMonitoredScope.Local.RecordActivityMergedToAudit();
								}
							}
							else
							{
								ULS.SendTraceTag(25003735U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unified audit was called for a {0} event, but the DB reported these events instead: {1}. Activity event will not be written to this event due to the mismatch.", new object[]
								{
									auditData.Operation,
									string.Join<SPActivityType>(",", activity.ActivityTypes)
								});
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(25003736U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Message=Error in AuditActivityHelper.AugmentactivityInfo({0});Operation{1};Exception={2}", new object[] { auditData, auditData.Operation, ex2 });
			}
		}

		// Token: 0x040015D9 RID: 5593
		private static HashSet<string> editOps = new HashSet<string>
		{
			SharePointAuditOperation.FileModified.FastToString(),
			SharePointAuditOperation.FileSyncUploadedFull.FastToString(),
			SharePointAuditOperation.FileSyncUploadedPartial.FastToString(),
			SharePointAuditOperation.FileModifiedExtended.FastToString(),
			SharePointAuditOperation.FileUploaded.FastToString()
		};

		// Token: 0x040015DA RID: 5594
		private static HashSet<string> addOps = new HashSet<string>
		{
			SharePointAuditOperation.FileUploaded.FastToString(),
			SharePointAuditOperation.FileSyncUploadedFull.FastToString(),
			SharePointAuditOperation.FileSyncUploadedPartial.FastToString()
		};

		// Token: 0x040015DB RID: 5595
		private static HashSet<string> activityMergedOperations = new HashSet<string>(AuditActivityHelper.editOps.Union<string>(AuditActivityHelper.addOps));

		// Token: 0x040015DC RID: 5596
		private static Dictionary<SPActivityType, HashSet<string>> matchedActivities = new Dictionary<SPActivityType, HashSet<string>>
		{
			{
				SPActivityType.Edit,
				AuditActivityHelper.editOps
			},
			{
				SPActivityType.Add,
				AuditActivityHelper.addOps
			}
		};
	}
}
