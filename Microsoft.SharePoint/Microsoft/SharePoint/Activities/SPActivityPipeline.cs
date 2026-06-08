using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000263 RID: 611
	internal static class SPActivityPipeline
	{
		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06001F4A RID: 8010 RVA: 0x001D2EB9 File Offset: 0x001D10B9
		public static bool Enabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06001F4B RID: 8011 RVA: 0x001D2EBC File Offset: 0x001D10BC
		public static bool EnabledForInterop
		{
			get
			{
				return SPActivityPipeline.Enabled && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ActivityPipelineInterop);
			}
		}

		// Token: 0x06001F4C RID: 8012 RVA: 0x001D2ED4 File Offset: 0x001D10D4
		internal static void WriteActivityFromInterop(ISPActivity activity, ActivityResource resource, bool supressAudit, SharePointFileOperationAuditRecord auditData, Dictionary<string, KeyValuePair<bool, string>> properties)
		{
			DateTime recordedTime = activity.RecordedTime;
			if (resource == null)
			{
				resource = new SPActivityResourceNative(auditData);
			}
			string text = SPActivityPipeline.ActivityEntityJson(activity, resource);
			if (!supressAudit)
			{
				SPAuditLog.WriteAudit(auditData, properties, activity, resource);
				return;
			}
			SPRequestUsageMonitoredScope local = SPRequestUsageMonitoredScope.Local;
			if (local == null)
			{
				ULS.SendTraceTag(25003728U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "There is no Local Request Usage Monitored Scope to store activity info inside of and auditing is suppressed. Calling WriteActivityNoAudit.");
				SPActivityPipeline.WriteActivityNoAudit(text);
				return;
			}
			local.SetActivityInfo(activity as SPActivityNative, resource);
			ULS.SendTraceTag(25003729U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "Native activity info was stored for later use.");
		}

		// Token: 0x06001F4D RID: 8013 RVA: 0x001D2F54 File Offset: 0x001D1154
		internal static bool WriteActivity(ISPActivity activity, ActivityResource resource)
		{
			try
			{
				DateTime recordedTime = activity.RecordedTime;
				string text = SPActivityPipeline.ActivityEntityJson(activity, resource);
				ULS.SendTraceTag(24991169U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Activity JSON for Pipeline {0}", new object[] { text });
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ActivitiesPipelineAsAudit))
				{
					SPActivityPipeline.WriteActivityAudit(activity, resource, recordedTime, text);
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(24991170U, ULSCat.msoulscat_WSS_UnifiedAudit, ex, "SPActivityPipeline.WriteActivity exception", new object[0]);
				return false;
			}
			return true;
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x001D2FE0 File Offset: 0x001D11E0
		internal static string ActivityEntityJson(ISPActivity activity, ActivityResource resource)
		{
			IActivitySerializer serializer = SPActivityPipeline.GetSerializer();
			return serializer.Serialize(activity, resource);
		}

		// Token: 0x06001F4F RID: 8015 RVA: 0x001D2FFC File Offset: 0x001D11FC
		private static void WriteActivityAudit(ISPActivity activity, ActivityResource resource, DateTime time, string activityJson)
		{
			string empty = string.Empty;
			SharePointBaseAuditRecord sharePointBaseAuditRecord = SPActivityPipeline.ActivityAuditTypes.AuditRecordForActivity(activity);
			if (sharePointBaseAuditRecord == null)
			{
				ULS.SendTraceTag(24962432U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Activity does not have an audit record to send through pipeline");
				return;
			}
			SharePointAuditOperation? sharePointAuditOperation = SPActivityPipeline.ActivityAuditTypes.OperationFromActivity(activity);
			if (sharePointAuditOperation == null)
			{
				ULS.SendTraceTag(24962433U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Activity does not have an audit Operation to send through pipeline");
				return;
			}
			sharePointBaseAuditRecord.Operation = sharePointAuditOperation.Value.FastToString();
			if (!SPActivityPipeline.SetUserOnAuditActivity(sharePointBaseAuditRecord, activity))
			{
				ULS.SendTraceTag(24962434U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Activity does not have an auditable user identity to send through pipeline");
				return;
			}
			sharePointBaseAuditRecord.CreationTime = time;
			sharePointBaseAuditRecord.ObjectId = resource.FullPath.DecodedUrl;
			sharePointBaseAuditRecord.Site = new Guid?(resource.SiteId);
			sharePointBaseAuditRecord.WebId = new Guid?(resource.WebId);
			sharePointBaseAuditRecord.ListId = new Guid?(resource.ListId);
			sharePointBaseAuditRecord.ListItemUniqueId = new Guid?(resource.UniqueId);
			sharePointBaseAuditRecord.ItemType = (resource.IsFolder ? SPFileSystemObjectType.Folder.ToString() : SPFileSystemObjectType.File.ToString());
			SharePointFileOperationAuditRecord sharePointFileOperationAuditRecord = sharePointBaseAuditRecord as SharePointFileOperationAuditRecord;
			if (sharePointFileOperationAuditRecord != null)
			{
				sharePointFileOperationAuditRecord.SiteUrl = resource.SiteCollectionUrl;
				string decodedUrl = resource.ServerRelativePath.DecodedUrl;
				if (!string.IsNullOrEmpty(decodedUrl))
				{
					sharePointFileOperationAuditRecord.SourceRelativeUrl = SPUtility.GetUrlDirectory(decodedUrl);
					sharePointFileOperationAuditRecord.SourceFileName = resource.Name;
					sharePointFileOperationAuditRecord.SourceFileExtension = SPUtility.GetUrlLeafExtension(decodedUrl);
					string sourceFileExtension = sharePointFileOperationAuditRecord.SourceFileExtension;
				}
			}
			foreach (SPActivityType spactivityType in activity.ActivityTypes)
			{
				SPActivityPipeline.WriteActivityAuditData(activity, spactivityType, sharePointBaseAuditRecord, new Dictionary<string, KeyValuePair<bool, string>>
				{
					{
						"Activity",
						new KeyValuePair<bool, string>(true, activityJson)
					},
					{
						"ActivityId",
						new KeyValuePair<bool, string>(false, activity.ActivityId)
					},
					{
						"ActivityType",
						new KeyValuePair<bool, string>(false, spactivityType.ToString())
					}
				});
			}
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x001D31FC File Offset: 0x001D13FC
		private static void WriteActivityAuditData(ISPActivity activity, SPActivityType activityType, SharePointBaseAuditRecord auditData, Dictionary<string, KeyValuePair<bool, string>> properties)
		{
			SharePointFileOperationAuditRecord sharePointFileOperationAuditRecord = auditData as SharePointFileOperationAuditRecord;
			string text = ((sharePointFileOperationAuditRecord != null) ? sharePointFileOperationAuditRecord.SourceFileExtension : string.Empty);
			if (activityType == SPActivityType.AddAtMention)
			{
				OutputProperties outputProperties = activity.GetOutputProperties(SPActivityType.AddAtMention);
				if (outputProperties != null)
				{
					IEnumerable<SPUser> enumerable = outputProperties("MentionSPUserMentionees") as IEnumerable<SPUser>;
					if (enumerable != null && enumerable.Count<SPUser>() > 0 && activity is SPActivityObject)
					{
						using (IEnumerator<SPUser> enumerator = enumerable.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								SPUser spuser = enumerator.Current;
								properties.Add("ActivityRecipient", new KeyValuePair<bool, string>(false, spuser.EmailWithFallback));
								ULS.SendTraceTag(36771398U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Sending Activity through Audit pipeline operation {0} object {1} folder source rel url {2} ", new object[]
								{
									auditData.Operation.ToString(),
									auditData.ObjectId,
									text
								});
								SPAuditLog.WriteAudit(auditData, properties);
							}
							return;
						}
					}
					ULS.SendTraceTag(36771399U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "WriteActivityAuditData: mentionee is empty, skip writing audit");
					return;
				}
				ULS.SendTraceTag(36771400U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "WriteActivityAuditData: AddAtMention: cannot get activityOutputProperties for AddAtMention, skip writing audit");
				return;
			}
			else
			{
				ULS.SendTraceTag(36771401U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Sending Activity through Audit pipeline operation {0} object {1} folder source rel url {2} ", new object[]
				{
					auditData.Operation.ToString(),
					auditData.ObjectId,
					text
				});
				SPAuditLog.WriteAudit(auditData, properties);
			}
		}

		// Token: 0x06001F51 RID: 8017 RVA: 0x001D3374 File Offset: 0x001D1574
		internal static void WriteActivityNoAudit(string activityJson)
		{
			ULS.SendTraceTag(23627678U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "Sending Activity through pure Activity pipeline which does not exist yet. Activity {0}", new object[] { activityJson });
		}

		// Token: 0x06001F52 RID: 8018 RVA: 0x001D33A3 File Offset: 0x001D15A3
		private static IActivitySerializer GetSerializer()
		{
			return new PipelineActivitySerializer();
		}

		// Token: 0x06001F53 RID: 8019 RVA: 0x001D33AC File Offset: 0x001D15AC
		private static bool SetUserOnAuditActivity(SharePointBaseAuditRecord auditData, ISPActivity activity)
		{
			ISPActivityUser actorUser = activity.ActorUser;
			if (actorUser is SPUserActivityUser)
			{
				SPUserActivityUser spuserActivityUser = actorUser as SPUserActivityUser;
				auditData.SetUserProperties(spuserActivityUser.LoginName, spuserActivityUser.SystemUserKey);
				return true;
			}
			SPSecurity.IdentityLoggingInfo currentIdentityLoggingInfo = SPSecurity.GetCurrentIdentityLoggingInfo(true);
			if (currentIdentityLoggingInfo != null && !string.IsNullOrEmpty(currentIdentityLoggingInfo.Name) && currentIdentityLoggingInfo.Name.Equals(actorUser.LoginName))
			{
				auditData.SetUserProperties(currentIdentityLoggingInfo.Name, currentIdentityLoggingInfo.UserKey);
				return true;
			}
			return false;
		}

		// Token: 0x0400157D RID: 5501
		private const string ActivityProperty = "Activity";

		// Token: 0x0400157E RID: 5502
		private const string ActivityIdProperty = "ActivityId";

		// Token: 0x0400157F RID: 5503
		private const string ActivityRecipientProperty = "ActivityRecipient";

		// Token: 0x04001580 RID: 5504
		private const string ActivityTypeProperty = "ActivityType";

		// Token: 0x02000264 RID: 612
		private class ActivityAuditTypes
		{
			// Token: 0x06001F54 RID: 8020 RVA: 0x001D3424 File Offset: 0x001D1624
			private static SPActivityPipeline.ActivityAuditTypes AuditTypesFromActivity(ISPActivity activity)
			{
				SPActivityPipeline.ActivityAuditTypes activityAuditTypes = null;
				bool flag = false;
				foreach (SPActivityType spactivityType in activity.ActivityTypes)
				{
					if (SPActivityPipeline.ActivityAuditTypes.dict.ContainsKey(spactivityType))
					{
						if (flag)
						{
							if (SPActivityPipeline.ActivityAuditTypes.dict[spactivityType].Operation != activityAuditTypes.Operation)
							{
								ULS.SendTraceTag(24962435U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "Activity has multiple types with different operations. Previous operation {0}, current type {1}, current operation {2}", new object[]
								{
									activityAuditTypes.Operation.ToString(),
									spactivityType.ToString(),
									SPActivityPipeline.ActivityAuditTypes.dict[spactivityType].Operation.ToString()
								});
							}
						}
						else
						{
							activityAuditTypes = SPActivityPipeline.ActivityAuditTypes.dict[spactivityType];
							flag = true;
						}
					}
				}
				return activityAuditTypes;
			}

			// Token: 0x06001F55 RID: 8021 RVA: 0x001D3514 File Offset: 0x001D1714
			public static SharePointAuditOperation? OperationFromActivity(ISPActivity activity)
			{
				SPActivityPipeline.ActivityAuditTypes activityAuditTypes = SPActivityPipeline.ActivityAuditTypes.AuditTypesFromActivity(activity);
				if (activityAuditTypes != null)
				{
					return new SharePointAuditOperation?(activityAuditTypes.Operation);
				}
				return null;
			}

			// Token: 0x06001F56 RID: 8022 RVA: 0x001D3540 File Offset: 0x001D1740
			public static SharePointBaseAuditRecord AuditRecordForActivity(ISPActivity activity)
			{
				SPActivityPipeline.ActivityAuditTypes activityAuditTypes = SPActivityPipeline.ActivityAuditTypes.AuditTypesFromActivity(activity);
				if (activityAuditTypes != null)
				{
					return (SharePointBaseAuditRecord)Activator.CreateInstance(activityAuditTypes.Type);
				}
				return null;
			}

			// Token: 0x04001581 RID: 5505
			public SharePointAuditOperation Operation;

			// Token: 0x04001582 RID: 5506
			public Type Type;

			// Token: 0x04001583 RID: 5507
			private static readonly Dictionary<SPActivityType, SPActivityPipeline.ActivityAuditTypes> dict = new Dictionary<SPActivityType, SPActivityPipeline.ActivityAuditTypes>
			{
				{
					SPActivityType.AddComment,
					new SPActivityPipeline.ActivityAuditTypes
					{
						Operation = SharePointAuditOperation.CommentAdded,
						Type = typeof(SharePointFileOperationAuditRecord)
					}
				},
				{
					SPActivityType.AddAtMention,
					new SPActivityPipeline.ActivityAuditTypes
					{
						Operation = SharePointAuditOperation.UserAtMentioned,
						Type = typeof(SharePointFileOperationAuditRecord)
					}
				},
				{
					SPActivityType.Share,
					new SPActivityPipeline.ActivityAuditTypes
					{
						Operation = SharePointAuditOperation.ActivitySignaled,
						Type = typeof(SharePointFileOperationAuditRecord)
					}
				}
			};
		}
	}
}
