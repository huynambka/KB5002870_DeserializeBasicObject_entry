using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web;
using Cil.Events.Internal.Activity;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Instrumentation.DataContract;
using Microsoft.SharePoint.Instrumentation.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint;

public static class SPAuditLog
{
	internal class CachedOperationMetaData
	{
		public SharePointAuditOperation Operation;

		public bool ShouldLogEvent;

		public bool ShouldUpdateCache;

		public CacheFileOperationTime cacheFileOperationTime;
	}

	[Serializable]
	internal class CacheFileOperationTime
	{
		public DateTime BoundingWindowTimeStart { get; set; }

		public DateTime MostRecentLoggedTime { get; set; }
	}

	internal sealed class SuppressActivityLoggingScope : IDisposable
	{
		private bool m_previousValue;

		private string m_previousObjectId;

		private SPAuditSuppressionFlags m_previousFlags;

		private bool m_disposed;

		internal static SuppressActivityLoggingScope CreateGlobalSuppression()
		{
			if (SPFarm.CheckFlag((ServerDebugFlags)25039))
			{
				return null;
			}
			if (ShouldSuppressActivityLogging)
			{
				return null;
			}
			return new SuppressActivityLoggingScope();
		}

		internal static SuppressActivityLoggingScope CreateTargetedSuppression(string objectId)
		{
			if (SPFarm.CheckFlag((ServerDebugFlags)25039))
			{
				return null;
			}
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CoalesceAuditRecord))
			{
				return null;
			}
			if (string.IsNullOrEmpty(objectId))
			{
				throw new ArgumentOutOfRangeException("objectId");
			}
			if (ShouldSuppressActivityLogging || !string.IsNullOrEmpty(SuppressActivityLoggingObjectId))
			{
				ULS.SendTraceTag(17647766u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "CreateTargetedSuppression: There is already a supression scope set on the thread. Global: '{0}'. ObjectId: '{1}'. Flags: '{2}'.", s_suppressActivityLogging, s_suppressActivityLoggingObjectId, s_suppressActivityLoggingFlags);
				return null;
			}
			return new SuppressActivityLoggingScope(objectId);
		}

		internal static SuppressActivityLoggingScope CreateTargetedSuppression(SPAuditSuppressionFlags flags, ExpFeatureId? globalflightToCheck = null)
		{
			if (SPFarm.CheckFlag((ServerDebugFlags)25039))
			{
				return null;
			}
			if (globalflightToCheck.HasValue && !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(globalflightToCheck.Value))
			{
				return null;
			}
			if (flags == SPAuditSuppressionFlags.None)
			{
				return null;
			}
			if (ShouldSuppressActivityLogging)
			{
				ULS.SendTraceTag(17647767u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "CreateTargetedSuppression: Global suppression scope is enabled, will not create a new scope. Global: '{0}'. ObjectId: '{1}'. Flags: '{2}'.", s_suppressActivityLogging, s_suppressActivityLoggingObjectId, s_suppressActivityLoggingFlags);
				return null;
			}
			if (SuppressActivityLoggingFlags != SPAuditSuppressionFlags.None)
			{
				flags |= SuppressActivityLoggingFlags;
			}
			return new SuppressActivityLoggingScope(flags);
		}

		private SuppressActivityLoggingScope()
		{
			SavePreviousState();
			s_suppressActivityLogging = true;
		}

		private SuppressActivityLoggingScope(string objectId)
		{
			if (string.IsNullOrEmpty(objectId))
			{
				ULS.SendTraceTag(17647768u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SuppressActivityLoggingScope: ObjectId is null/empty.");
				throw new ArgumentNullException("objectId");
			}
			SavePreviousState();
			s_suppressActivityLoggingObjectId = objectId;
		}

		private SuppressActivityLoggingScope(SPAuditSuppressionFlags flags)
		{
			if (flags == SPAuditSuppressionFlags.None)
			{
				ULS.SendTraceTag(17647769u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SuppressActivityLoggingScope: Invalid flags.");
				throw new ArgumentNullException("flags");
			}
			SavePreviousState();
			s_suppressActivityLoggingFlags = flags;
		}

		private void SavePreviousState()
		{
			m_previousValue = ShouldSuppressActivityLogging;
			m_previousObjectId = SuppressActivityLoggingObjectId;
			m_previousFlags = SuppressActivityLoggingFlags;
		}

		private void RestorePreviousState()
		{
			s_suppressActivityLogging = m_previousValue;
			s_suppressActivityLoggingObjectId = m_previousObjectId;
			s_suppressActivityLoggingFlags = m_previousFlags;
		}

		public void Dispose()
		{
			if (!m_disposed)
			{
				RestorePreviousState();
				m_disposed = true;
				GC.SuppressFinalize(this);
			}
		}
	}

	internal sealed class AuditOverwriteUserScope : IDisposable
	{
		private bool m_disposed;

		internal static AuditOverwriteUserScope CreateAuditOverwriteUserScope(string overwriteUserName, string overwriteUserSId, UserType userType, string overwriteSubscriptionId)
		{
			if (!string.IsNullOrEmpty(AuditOverwriteUserScopeUserSid))
			{
				ULS.SendTraceTag(19280736u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "CreateAuditOverwriteUserScope: There is already a policy audit scope set on the thread.  AuditOverwriteUserScopeUserSid: '{0}'.", s_AuditOverwriteUserScopeUserSid);
				return null;
			}
			_ = Guid.Empty;
			if (string.IsNullOrEmpty(overwriteUserSId) || string.IsNullOrEmpty(overwriteUserName))
			{
				ULS.SendTraceTag(19280737u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "CreateAuditOverwriteUserScope: Invalide or empty overwriteUserSId or overwriteUserName");
				return null;
			}
			return new AuditOverwriteUserScope(overwriteUserName, overwriteUserSId, userType, overwriteSubscriptionId);
		}

		private AuditOverwriteUserScope(string overwriteUserName, string overwriteUserSId, UserType userType, string overwriteSubscriptionId)
		{
			s_AuditOverwriteUserScopeUserSid = overwriteUserSId;
			s_auditOverwriteUserScopeUserName = overwriteUserName;
			s_auditOverwriteUserScopeUserType = userType;
			s_auditOverwriteUserScopeSubscriptionId = overwriteSubscriptionId;
		}

		public void Dispose()
		{
			if (!m_disposed)
			{
				s_AuditOverwriteUserScopeUserSid = null;
				s_auditOverwriteUserScopeUserName = null;
				s_auditOverwriteUserScopeUserType = UserType.Regular;
				s_auditOverwriteUserScopeSubscriptionId = null;
				m_disposed = true;
				GC.SuppressFinalize(this);
			}
		}
	}

	internal const string FileOpAVDetailsKey = "AVDetails";

	private const uint BoundingWindowTime = 180u;

	private const uint RollingWindowTime = 5u;

	private static readonly Guid zeroOrgId = Guid.Empty;

	private static readonly string SharePointDomainLikeLoginPrefix = "SHAREPOINT\\";

	private static readonly Guid SPSequenceNumberAgentRefactorKillswitch = new Guid("ad324ff0-25a9-4360-aaa7-32e23e1a6632");

	private static readonly Guid CoalesceAuditLogKillSwitchV2 = new Guid("0EACF4F2-1E15-4620-86CE-9FF523A84A04");

	internal static readonly Guid WebUrlInAuditRecordKillSwitch = new Guid("6405F149-9BE2-4129-B6E2-A60C42831FFF");

	private static readonly Guid killSwitchInteropForNativeActivityPipeline = new Guid("473DBF27-6ACE-40BE-AB7E-2A1D6991A1AF");

	private static readonly Guid DontSuppressDeleteEventsFromSystem = new Guid("dccd8869-a6a9-488a-a729-9a5fae78065d");

	internal static readonly Guid CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch = new Guid("6F7C1E03-944D-46E3-BBB5-7DEB4B4DCFE1");

	internal static readonly Guid AlternateEventIdKillSwitch = new Guid("D017D9DA-938E-4082-9939-A41285F1EF35");

	private static readonly string MediaTAServiceAppPrincipalId = "944f0bd1-117b-4b1c-af26-804ed95e767e";

	private static HashSet<string> cacheEnabledOperations = new HashSet<string>
	{
		SharePointAuditOperation.FileAccessed.FastToString(),
		SharePointAuditOperation.PageViewed.FastToString(),
		SharePointAuditOperation.FileModified.FastToString(),
		SharePointAuditOperation.NewsPageViewSignaled.FastToString(),
		SharePointAuditOperation.ClientViewSignaled.FastToString()
	};

	private static HashSet<string> SystemProcessAllowedAuditTypes = new HashSet<string>
	{
		SharePointAuditOperation.FileDeleted.FastToString(),
		SharePointAuditOperation.FolderDeleted.FastToString(),
		SharePointAuditOperation.SiteDeleted.FastToString(),
		SharePointAuditOperation.FileVersionDeleted.FastToString(),
		SharePointAuditOperation.FileVersionsAllDeleted.FastToString()
	};

	private static HashSet<string> noisyFolderSuppressedExt = new HashSet<string>
	{
		"css", "js", "xsl", "png", "jpg", "jpeg", "themedcss", "themedpng", "themedjpg", "themedgif",
		"gif", "spcolor", "sptheme", "spfont", "woff", "ico", "bmp", "svg", "master", "webpart",
		"tif", "preview"
	};

	private static readonly string ReferrerURLKeyInProperties = "ReferrerURL";

	public static readonly string[] FileOperationPropertyKeys = new string[9] { "DocumentId", "SiteId", "WebTemplateId", "ParentFolderName", "Type", "WebId", "ContentDbId", "WebUrl", "InferredUserType" };

	internal static readonly HashSet<string> nonAuditOperations = new HashSet<string>
	{
		SharePointAuditOperation.CommentAdded.FastToString(),
		SharePointAuditOperation.NewsPageViewSignaled.FastToString(),
		SharePointAuditOperation.ClientViewSignaled.FastToString(),
		SharePointAuditOperation.ActivitySignaledFromClient.FastToString(),
		SharePointAuditOperation.ActivitySignaled.FastToString(),
		SharePointAuditOperation.ItemSocialActivityAdded.FastToString(),
		SharePointAuditOperation.UserAtMentioned.FastToString()
	};

	internal static readonly Dictionary<string, string> mapClientActionToOperation = new Dictionary<string, string>
	{
		{ "preview", "FilePreviewed" },
		{ "view", "FileAccessed" },
		{ "download", "FileDownloaded" }
	};

	internal static readonly Regex previewSvcUserAgentsRegex = new Regex("^((onedrivempc|onedrivemeta|odmta).*|OfficePPTCA$|OfficePPTWRS$|OfficeWordWRS$)", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

	private static readonly string Extended = "ext";

	[ThreadStatic]
	private static bool s_suppressActivityLogging;

	[ThreadStatic]
	private static string s_suppressActivityLoggingObjectId;

	[ThreadStatic]
	private static SPAuditSuppressionFlags s_suppressActivityLoggingFlags;

	[ThreadStatic]
	private static UserType s_auditOverwriteUserScopeUserType = UserType.Regular;

	[ThreadStatic]
	private static string s_AuditOverwriteUserScopeUserSid;

	[ThreadStatic]
	private static string s_auditOverwriteUserScopeUserName;

	[ThreadStatic]
	private static string s_auditOverwriteUserScopeSubscriptionId;

	private static string[] noisyFolders = new string[5] { "Style library", "siteassets", "site assets", "_catalogs/masterpage", "_catalogs/theme" };

	public static bool Enabled
	{
		get
		{
			if (SPFarm.Local != null)
			{
				SPUsageDefinition sPUsageDefinition = (SPUsageDefinition)SPFarm.Local.GetObject(typeof(SPUnifiedAuditEntry).Name, SPFarm.Local.Id, typeof(SPSimpleUsageEventLog));
				if (sPUsageDefinition != null)
				{
					if (!sPUsageDefinition.Enabled)
					{
						ULS.SendTraceTag(18112708u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SPAuditLog.Enabled is false.");
					}
					return sPUsageDefinition.Enabled;
				}
				ULS.SendTraceTag(17052579u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPFarm.Local's SPUnifiedAuditEntry SLAPI provider is null. Auditing disabled.");
				return false;
			}
			ULS.SendTraceTag(7967041u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "SPFarm.Local is null. Auditing disabled");
			return false;
		}
	}

	internal static bool ShouldSuppressActivityLogging => s_suppressActivityLogging;

	internal static string SuppressActivityLoggingObjectId => s_suppressActivityLoggingObjectId;

	internal static SPAuditSuppressionFlags SuppressActivityLoggingFlags => s_suppressActivityLoggingFlags;

	internal static string AuditOverwriteUserScopeUserName => s_auditOverwriteUserScopeUserName;

	internal static string AuditOverwriteUserScopeUserSid => s_AuditOverwriteUserScopeUserSid;

	internal static UserType AuditOverwriteUserScopeUserType => s_auditOverwriteUserScopeUserType;

	internal static string AuditOverwriteUserScopesSubscriptionId => s_auditOverwriteUserScopeSubscriptionId;

	internal static bool ShouldSuppressActivityLoggingForObject(string objectId, SharePointAuditOperation operation)
	{
		return ShouldSuppressActivityLoggingForObject(objectId, operation.FastToString());
	}

	private static bool ShouldSuppressActivityLoggingForObject(string objectId, string operation)
	{
		if (ShouldSuppressActivityLogging || (!string.IsNullOrEmpty(SuppressActivityLoggingObjectId) && string.Equals(SuppressActivityLoggingObjectId, objectId)) || ShouldSuppressAuditOperation(operation))
		{
			ULS.SendTraceTag(22595297u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "auditRecord for Operation[{0}] on Object [{1}] suppressed", operation, FormatForPIIScrub(objectId));
			return true;
		}
		return false;
	}

	internal static bool ShouldSuppressAuditOperation(SharePointAuditOperation operation)
	{
		return ShouldSuppressAuditOperation(operation.FastToString());
	}

	internal static bool ShouldSuppressAuditOperation(string operation)
	{
		bool result = false;
		if (operation == null)
		{
			return result;
		}
		SPAuditSuppressionFlags suppressActivityLoggingFlags = SuppressActivityLoggingFlags;
		if (suppressActivityLoggingFlags == SPAuditSuppressionFlags.None || SPAuditConstants.SuppressionDictionary == null)
		{
			return result;
		}
		foreach (SPAuditSuppressionFlags key in SPAuditConstants.SuppressionDictionary.Keys)
		{
			if (suppressActivityLoggingFlags.HasFlag(key) && SPAuditConstants.SuppressionDictionary[key].Contains(operation))
			{
				result = true;
				ULS.SendTraceTag(17647770u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "ShouldSuppressAuditOperation: true. Operation: '{0}'.", operation);
				break;
			}
		}
		return result;
	}

	internal static bool ShouldUseAuditUserOverwrite()
	{
		bool result = false;
		if (!string.IsNullOrEmpty(AuditOverwriteUserScopeUserName) && !string.IsNullOrEmpty(AuditOverwriteUserScopeUserSid))
		{
			result = true;
		}
		return result;
	}

	public static void WriteAudit(SharePointBaseAuditRecord auditData)
	{
		WriteAudit(auditData, null);
	}

	public static void WriteAudit(SharePointBaseAuditRecord auditData, Dictionary<string, KeyValuePair<bool, string>> properties)
	{
		WriteAudit(auditData, properties, null, null);
	}

	internal static void WriteAudit(SharePointBaseAuditRecord auditData, Dictionary<string, KeyValuePair<bool, string>> properties, ISPActivity activity, ActivityResource resource)
	{
		if (!Enabled)
		{
			return;
		}
		try
		{
			if (auditData == null)
			{
				return;
			}
			if (ShouldSuppressActivityLoggingForObject(auditData.ObjectId, auditData.Operation))
			{
				ULS.SendTraceTag(17647771u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "auditRecord for Operation[{0}] on Object [{1}] suppressed. Flags: [{2}].", auditData.Operation, FormatForPIIScrub(auditData.ObjectId), SuppressActivityLoggingFlags);
				return;
			}
			if (string.IsNullOrEmpty(auditData.UserId))
			{
				auditData.SetCurrentUserFromCurrentThread();
			}
			bool flag = SPKillSwitch.IsActivated(DontSuppressDeleteEventsFromSystem, "11/28/2017", "SNAPContentStore_DontSuppressDeleteEventsFromSystem");
			if (SPGlobal.IsSPO)
			{
				if (IsSearchCrawler(auditData))
				{
					return;
				}
				if (SPSecurity.CurrentProcessIsSharepointSystemProcess() && (SPSecurity.IsSystemAccountName(auditData.UserId) || UserIdIsSPOServiceAccount(auditData.UserId)))
				{
					if (ShouldUseAuditUserOverwrite())
					{
						auditData.OverwriteUserProperties(AuditOverwriteUserScopeUserName, AuditOverwriteUserScopeUserSid, AuditOverwriteUserScopeUserType, AuditOverwriteUserScopesSubscriptionId);
					}
					else
					{
						if (flag)
						{
							ULS.SendTraceTag(17445985u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "auditRecord for Operation[{0}] on Object[{1}] skipped for system account [{2}]", auditData.Operation, FormatForPIIScrub(auditData.ObjectId), auditData.UserId);
							return;
						}
						if (!SystemProcessAllowedAuditTypes.Contains(auditData.Operation))
						{
							ULS.SendTraceTag(25817795u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "auditRecord for Operation[{0}] on Object[{1}] skipped for system account [{2}]", auditData.Operation, FormatForPIIScrub(auditData.ObjectId), auditData.UserId);
							return;
						}
					}
				}
				auditData.Scope = ScopeType.Online;
				SuppressMicrosoftIdentityInfoIfPresent(auditData, ref properties);
			}
			else
			{
				if (SPSecurity.CurrentProcessIsSharepointSystemProcess() && SPSecurity.IsSystemAccountName(auditData.UserId))
				{
					if (flag)
					{
						ULS.SendTraceTag(17597596u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "auditRecord for Operation[{0}] on Object[{1}] skipped for system account", auditData.Operation, FormatForPIIScrub(auditData.ObjectId));
						return;
					}
					if (!SystemProcessAllowedAuditTypes.Contains(auditData.Operation))
					{
						ULS.SendTraceTag(25817796u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "auditRecord for Operation[{0}] on Object[{1}] skipped for system account", auditData.Operation, FormatForPIIScrub(auditData.ObjectId));
						return;
					}
				}
				auditData.Scope = ScopeType.OnPrem;
			}
			if (properties == null)
			{
				properties = new Dictionary<string, KeyValuePair<bool, string>>();
			}
			AlterAuditingBasedOnHeaders(auditData, properties, out var shouldSkipAuditing);
			if (shouldSkipAuditing)
			{
				ULS.SendTraceTag(24699734u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPAuditLog::WriteAudit - Intention: SystemAnalysis, auditing skipped. Operation: {0}", auditData.Operation);
				return;
			}
			if (properties.ContainsKey(FileOperationPropertyKeys[2]))
			{
				string value = properties[FileOperationPropertyKeys[2]].Value;
				if (!string.IsNullOrEmpty(value) && value == SPWebTemplate.WebTemplate.MySitePersonalWebTemplate.ToString("d"))
				{
					auditData.Workload = WorkloadType.OneDrive.ToString();
				}
			}
			if (!properties.ContainsKey("FarmLabel"))
			{
				string value2 = null;
				if (SPFarm.Local != null)
				{
					SPFarm.Local.InitializationSettings.TryGetValue("GridFarmLabel", out value2);
				}
				if (SPGlobal.IsSPO)
				{
					properties.Add("FarmLabel", new KeyValuePair<bool, string>(key: false, value2 ?? string.Empty));
				}
			}
			bool flag2 = cacheEnabledOperations.Contains(auditData.Operation);
			if (SPActivityPipeline.EnabledForInterop && !SPKillSwitch.IsActivated(killSwitchInteropForNativeActivityPipeline, "6/9/2017", "Use InteropForNativeActivityPipeline"))
			{
				AuditActivityHelper.AugmentActivityInfo(auditData, properties, activity, resource);
			}
			if (!flag2)
			{
				WriteBaseAuditRecord(auditData, properties);
				return;
			}
			string text = null;
			if (flag2 && !SPKillSwitch.IsActivated(CoalesceAuditLogKillSwitchV2, "06/22/2017", "MISIX_CoalesceAuditLogKillSwitch"))
			{
				text = auditData.ObjectId + auditData.UserKey + auditData.Operation + Extended;
				CachedOperationMetaData cachedOperationMetadata = GetCachedOperationMetadata(text, auditData.Operation);
				if (cachedOperationMetadata.ShouldLogEvent)
				{
					auditData.Operation = cachedOperationMetadata.Operation.FastToString();
					WriteBaseAuditRecord(auditData, properties);
				}
				else
				{
					ULS.SendTraceTag(23634208u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Suppression Logic: Skipping audit event since it logged within rolling window; userkey: {0}, operation: {1}", auditData.UserKey, auditData.Operation);
				}
				if (cachedOperationMetadata.ShouldUpdateCache)
				{
					if (cachedOperationMetadata.cacheFileOperationTime == null)
					{
						SetRollingWindowCurrent(ref cachedOperationMetadata.cacheFileOperationTime);
					}
					SPUnifiedAuditDistributedCache.TryPut(text, cachedOperationMetadata.cacheFileOperationTime);
				}
				SPPageViewedAuditEntryTracker.SuppressPageViewed();
			}
			else if (flag2 && SPKillSwitch.IsActivated(CoalesceAuditLogKillSwitchV2, "06/22/2017", "MISIX_CoalesceAuditLogKillSwitch"))
			{
				text = auditData.ObjectId + auditData.UserKey + auditData.Operation;
				if (SPUnifiedAuditDistributedCache.TryIsInCache(text))
				{
					ULS.SendTraceTag(19968289u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Auditing event suppressed since it was logged within TTL; userkey: {0}, operation: {1}", auditData.UserKey, auditData.Operation);
					SPPageViewedAuditEntryTracker.SuppressPageViewed();
				}
				else
				{
					WriteBaseAuditRecord(auditData, properties);
					SPUnifiedAuditDistributedCache.TryPut(text);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8766027u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Message=Error in SPAuditLog.WriteAudit({0});Operation{1};Exception={2}", auditData, auditData.Operation, ex);
		}
	}

	private static bool UserIdContainsDomainUser(string userId)
	{
		if (string.IsNullOrEmpty(userId) || userId.IndexOf("\\", StringComparison.OrdinalIgnoreCase) == -1)
		{
			return false;
		}
		if (userId.IndexOf('@') >= 0)
		{
			ULS.SendTraceTag(8766028u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "UserId found with both \\ and @.");
			return false;
		}
		if (userId.StartsWith(SharePointDomainLikeLoginPrefix, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return true;
	}

	private static bool UserIdIsSPOServiceAccount(string userId)
	{
		if (string.IsNullOrEmpty(userId))
		{
			return false;
		}
		int num = userId.IndexOf('\\') + 1;
		if (num < 1 || userId.Length <= num)
		{
			return false;
		}
		return userId[num] == '_';
	}

	private static bool IsSearchCrawler(SharePointBaseAuditRecord auditData)
	{
		if (!string.IsNullOrEmpty(auditData.UserAgent) && auditData.UserAgent.IndexOf("Mozilla/4.0 (compatible; MSIE 4.01; Windows NT; MS Search 6.0 Robot)", StringComparison.OrdinalIgnoreCase) >= 0 && !string.IsNullOrEmpty(auditData.UserId))
		{
			if (UserIdIsSPOServiceAccount(auditData.UserId) || auditData.UserId.Equals("SHAREPOINT\\system", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(8766029u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "Search crawler detected; auditing suppressed. Operation: {0} IP: {1}.", auditData.Operation, auditData.ClientIP);
				return true;
			}
			ULS.SendTraceTag(8766030u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "Search crawler detected, but for non service account; auditing NOT suppressed. Operation: {0} IP: {1}.", auditData.Operation, auditData.ClientIP);
		}
		return false;
	}

	private static void SuppressMicrosoftIdentityInfoIfPresent(SharePointBaseAuditRecord auditData, ref Dictionary<string, KeyValuePair<bool, string>> properties)
	{
		if (UserIdContainsDomainUser(auditData.UserId))
		{
			if (properties == null)
			{
				properties = new Dictionary<string, KeyValuePair<bool, string>>();
			}
			if (!properties.ContainsKey("OperatorUserId"))
			{
				properties.Add("OperatorUserId", new KeyValuePair<bool, string>(key: true, auditData.UserId));
			}
			if (!properties.ContainsKey("OperatorUserKey"))
			{
				properties.Add("OperatorUserKey", new KeyValuePair<bool, string>(key: true, auditData.UserKey));
			}
			if (UserIdIsSPOServiceAccount(auditData.UserId))
			{
				auditData.SetUserProperties("Microsoft\\ServiceAccount", "S-1-0-0");
			}
			else
			{
				auditData.SetUserProperties("Microsoft\\ServiceOperator", "S-1-0-0");
			}
		}
	}

	public static void WriteBaseAuditRecord(AuditRecord auditData)
	{
		WriteBaseAuditRecord(auditData, null);
	}

	public static void WriteBaseAuditRecord(AuditRecord auditData, Dictionary<string, KeyValuePair<bool, string>> properties)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		if (!Enabled)
		{
			return;
		}
		if (ShouldSkipRecord(auditData, properties))
		{
			ULS.SendTraceTag(20742623u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "AuditRecord is being skipped. Operation: {0} IP: {1}.", auditData.Operation, auditData.ClientIP);
			return;
		}
		try
		{
			ULS.SendTraceTag(18112709u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SPAuditLog.WriteBaseAuditRecord: Begin. Operation: '{0}'. UserKey: '{1}'. OrgId: '{2}'.", auditData.Operation, auditData.UserKey, auditData.OrganizationId);
			if (IsUsingAuditPipeline(auditData))
			{
				StampAuditRecordWithSequenceIdentificationInformation(auditData, ref properties);
			}
			else
			{
				StampAuditRecordWithSequenceIdentificationInformation(auditData, ref properties, isUsingAuditPipeline: false);
			}
			if (!SPKillSwitch.IsActivated(CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch, "2017/12/21", "CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch"))
			{
				if (SPGlobal.IsSPO)
				{
					InferredUserType inferredUserTypeByUserKey = ActivityEventHelper.GetInferredUserTypeByUserKey(auditData.UserKey);
					properties.Add(FileOperationPropertyKeys[8], new KeyValuePair<bool, string>(key: false, ((object)inferredUserTypeByUserKey).ToString()));
				}
				if (auditData is SharePointBaseAuditRecord sharePointBaseAuditRecord)
				{
					Guid guid = ((SPMonitoredScope.Current != null) ? SPMonitoredScope.Current.Id : ULS.CorrelationGet());
					if (sharePointBaseAuditRecord.CorrelationId.HasValue && sharePointBaseAuditRecord.CorrelationId != Guid.Empty)
					{
						ULS.SendTraceTag(34710613u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "CorrelationId in audit record has already been set. Previous CorrelationId: '{0}'. New CorrelationId: '{1}'", sharePointBaseAuditRecord.CorrelationId, guid);
					}
					sharePointBaseAuditRecord.CorrelationId = guid;
				}
				else
				{
					ULS.SendTraceTag(34710614u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Unable to convert AuditRecord to SharePointBaseAuditRecord.");
				}
			}
			if (SPGlobal.IsSPO)
			{
				AddAlternateEventId(ref properties);
				SPAuditingMigrateSignalsS2OToMicroservice.AddMigrationEventProperties(auditData, ref properties);
				SPAuditingMigrateSignalsToSiphonIPConnector.AddMigrationEventProperties(auditData, ref properties);
			}
			PiiDictionary additionalProperties = ConvertCustomPropertiesToPiiDictionary(properties);
			InstrumentationManager.LogAuditRecordToStream(auditData, additionalProperties);
			ULS.SendTraceTag(18112710u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SPAuditLog.WriteBaseAuditRecord: Success. Operation: '{0}'. UserKey: '{1}'. OrgId: '{2}'.", auditData.Operation, auditData.UserKey, auditData.OrganizationId);
			SPPageViewedAuditEntryTracker.SuppressPageViewed();
		}
		catch (InvalidAuditOperationException ex)
		{
			ULS.SendTraceTag(19985928u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Message=Invalid Audit Operation Exception;RecordType={0};Value={1};Operation={2}", ex.RecordType, ex.Value, auditData.Operation);
		}
		catch (ExpectedValueException ex2)
		{
			ULS.SendTraceTag(19985929u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Message=Error in Auditing Schema Validation;Property={0};Operation={1}", ex2.PropertyName, auditData.Operation);
		}
		catch (InvalidEnumValueException ex3)
		{
			ULS.SendTraceTag(19985930u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Message=Invalid UserType Exception;Property={0};Value={1};Operations={2}", ex3.PropertyName, ex3.Value, auditData.Operation);
		}
		catch (EnumStringValidationException ex4)
		{
			ULS.SendTraceTag(19985931u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Message=Enum String Validation Exception;RecordType={0};Property={1};Value={2}", ex4.RecordType, ex4.Name, ex4.Value);
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(19985932u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Message=Error in SPAuditLog.WriteBaseAuditRecord({0});Operation{1};Exception={2}", auditData, auditData.Operation, ex5);
		}
	}

	private static SPResourcePath GetReferrerURL(Dictionary<string, KeyValuePair<bool, string>> properties)
	{
		SPResourcePath result = null;
		Uri uri = null;
		KeyValuePair<bool, string> value = default(KeyValuePair<bool, string>);
		try
		{
			if (properties != null && properties.TryGetValue(ReferrerURLKeyInProperties, out value))
			{
				uri = new Uri(value.Value);
			}
			else
			{
				System.Web.HttpContext current = System.Web.HttpContext.Current;
				if (current != null && current.Request != null && current.Request.UrlReferrer != null)
				{
					uri = current.Request.UrlReferrer;
				}
			}
			if (uri != null)
			{
				result = SPResourcePath.FromNonCanonicalUrl(uri.GetLeftPart(UriPartial.Path));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22397962u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "SPAuditLog::GetReferrerURL - Exception details: {0}", ex.ToString());
		}
		return result;
	}

	private static bool ShouldSkipRecord(AuditRecord auditData, Dictionary<string, KeyValuePair<bool, string>> properties)
	{
		if (SPGlobal.IsSPO && AuditRecordOrgIdIsNullOrEmpty(auditData))
		{
			ULS.SendTraceTag(6882463u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "AuditRecord with empty OrganizationId should be skipped. Operation: {0} IP: {1}.", auditData.Operation, auditData.ClientIP);
			return true;
		}
		if (string.IsNullOrWhiteSpace(auditData.UserKey))
		{
			ULS.SendTraceTag(20742624u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "AuditRecord with missing UserKey should be skipped. Operation: {0} IP: {1}.", auditData.Operation, auditData.ClientIP);
			return true;
		}
		if (auditData.RecordType == AuditLogRecordType.SharePointFileOperation && auditData is SharePointFileOperationAuditRecord sharePointFileOperationAuditRecord && string.IsNullOrWhiteSpace(sharePointFileOperationAuditRecord.SourceFileName))
		{
			ULS.SendTraceTag(20742625u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "AuditRecord with missing SourceFileName should be skipped. Operation: {0} IP: {1}.", auditData.Operation, auditData.ClientIP);
			return true;
		}
		if (auditData is SharePointFileOperationAuditRecord sharePointFileOperationAuditRecord2)
		{
			string objectId = auditData.ObjectId;
			string sourceFileExtension = sharePointFileOperationAuditRecord2.SourceFileExtension;
			string siteUrl = sharePointFileOperationAuditRecord2.SiteUrl;
			if (siteUrl != null && objectId.StartsWith(siteUrl, StringComparison.OrdinalIgnoreCase))
			{
				if (auditData.Operation == SharePointAuditOperation.FileAccessed.FastToString() && !string.IsNullOrEmpty(siteUrl) && !string.IsNullOrEmpty(objectId) && !string.IsNullOrEmpty(sourceFileExtension) && noisyFolderSuppressedExt.Contains(sourceFileExtension.ToLowerInvariant()))
				{
					string text = objectId.Substring(siteUrl.Length);
					string[] array = noisyFolders;
					foreach (string value in array)
					{
						if (text.StartsWith(value, StringComparison.OrdinalIgnoreCase))
						{
							SPResourcePath referrerURL = GetReferrerURL(properties);
							if (referrerURL != null)
							{
								string cacheEntryKey = SPResourcePath.GetDecodedUrlOrDefault(referrerURL) + auditData.UserKey + "PageViewed" + Extended;
								if (SPUnifiedAuditDistributedCache.TryIsInCache(cacheEntryKey))
								{
									SPPageViewedAuditEntryTracker.SuppressPageViewed();
									ULS.SendTraceTag(22397963u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPAuditLog.ShouldSkipRecord - Auditing of system files in noisy folders are skipped");
									return true;
								}
								ULS.SendTraceTag(22616134u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPAuditLog.ShouldSkipRecord - TryIsInCache check failed");
								break;
							}
							ULS.SendTraceTag(22616135u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPAuditLog.ShouldSkipRecord - referrelURL not found");
							break;
						}
					}
				}
			}
			else
			{
				ULS.SendTraceTag(22397964u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "SPAuditLog.ShouldSkipRecord - SiteUrl is not a prefix of objectId, should not be the case.");
			}
		}
		if (properties != null && properties.ContainsKey(ReferrerURLKeyInProperties))
		{
			properties.Remove(ReferrerURLKeyInProperties);
		}
		return false;
	}

	private static bool AuditRecordOrgIdIsNullOrEmpty(AuditRecord auditData)
	{
		_ = auditData.OrganizationId;
		return auditData.OrganizationId == zeroOrgId;
	}

	internal static string FormatForPIIScrub(string piiValue)
	{
		return string.Format(CultureInfo.InvariantCulture, "<name>{0}</name>", new object[1] { piiValue });
	}

	private static void StampAuditRecordWithSequenceIdentificationInformation(AuditRecord auditData, ref Dictionary<string, KeyValuePair<bool, string>> properties, bool isUsingAuditPipeline = true)
	{
		if (properties == null)
		{
			properties = new Dictionary<string, KeyValuePair<bool, string>>();
		}
		bool key = !SPGlobal.IsSPO;
		int num = (isUsingAuditPipeline ? SPAuditSequenceNumberAgent.LocalAgent.GetNextSequenceNumber(auditData.CreationTime) : SPNonAuditSequenceNumberAgent.LocalAgent.GetNextSequenceNumber(auditData.CreationTime));
		properties["Sequence Number"] = new KeyValuePair<bool, string>(key: false, num.ToString(CultureInfo.InvariantCulture));
		properties["Process Auditing Identity"] = (isUsingAuditPipeline ? new KeyValuePair<bool, string>(key: false, SPSecurity.ProcessSequenceNumberPoolIdentifier) : new KeyValuePair<bool, string>(key: false, SPSecurity.ProcessSequenceNumberPoolIdentifier + "_NonAudit"));
		properties["Machine Name"] = new KeyValuePair<bool, string>(key, Environment.MachineName);
	}

	private static PiiDictionary ConvertCustomPropertiesToPiiDictionary(Dictionary<string, KeyValuePair<bool, string>> properties)
	{
		PiiDictionary piiDictionary = new PiiDictionary();
		if (properties != null)
		{
			foreach (string key in properties.Keys)
			{
				KeyValuePair<bool, string> keyValuePair = properties[key];
				if (keyValuePair.Key)
				{
					piiDictionary.Add(key, new GeneralPii(keyValuePair.Value));
				}
				else
				{
					piiDictionary.Add(key, keyValuePair.Value);
				}
			}
		}
		return piiDictionary;
	}

	private static bool IsUsingAuditPipeline(AuditRecord auditData)
	{
		return !nonAuditOperations.Contains(auditData.Operation);
	}

	private static CachedOperationMetaData GetCachedOperationMetadata(string cacheEntryKey, string operation)
	{
		Enum.TryParse<SharePointAuditOperation>(operation, out var result);
		CachedOperationMetaData cachedOperationMetaData = new CachedOperationMetaData();
		try
		{
			object cacheFileOperationTimeCacheObject = SPUnifiedAuditDistributedCache.GetCacheFileOperationTimeCacheObject(cacheEntryKey);
			switch (result)
			{
			case SharePointAuditOperation.FileModified:
				cachedOperationMetaData = GetFileModifiedCachedMetadata(cacheFileOperationTimeCacheObject, cacheEntryKey);
				return cachedOperationMetaData;
			case SharePointAuditOperation.NewsPageViewSignaled:
			case SharePointAuditOperation.ClientViewSignaled:
			{
				string pageViewedCacheKey = GetPageViewedCacheKey(cacheEntryKey, result);
				object cachedObjectPageViewed = null;
				if (string.IsNullOrEmpty(pageViewedCacheKey))
				{
					cachedOperationMetaData = GetViewSignaledCachedMetadata(cacheFileOperationTimeCacheObject, cacheEntryKey, result, cachedObjectPageViewed);
					return cachedOperationMetaData;
				}
				cachedObjectPageViewed = SPUnifiedAuditDistributedCache.GetCacheFileOperationTimeCacheObject(pageViewedCacheKey);
				cachedOperationMetaData = GetViewSignaledCachedMetadata(cacheFileOperationTimeCacheObject, cacheEntryKey, result, cachedObjectPageViewed);
				return cachedOperationMetaData;
			}
			case SharePointAuditOperation.FileAccessed:
			case SharePointAuditOperation.PageViewed:
				cachedOperationMetaData = GetAccessedOperationCachedMetadata(cacheFileOperationTimeCacheObject, cacheEntryKey, result);
				return cachedOperationMetaData;
			default:
				ULS.SendTraceTag(23634209u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "GetCachedOperationMetadata Default: Operation {0} hit default cache scenario with no caching.", result.FastToString());
				SetCachedOperationMetaData(ref cachedOperationMetaData, result, bShouldLog: true, bShaouldUpdateCache: false);
				cachedOperationMetaData.cacheFileOperationTime = new CacheFileOperationTime();
				return cachedOperationMetaData;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23634210u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "GetCachedOperationMetadata exception: {0}", ex.ToString());
			SetRollingWindowCurrent(ref cachedOperationMetaData.cacheFileOperationTime);
			SetCachedOperationMetaData(ref cachedOperationMetaData, result, bShouldLog: true, bShaouldUpdateCache: true);
			return cachedOperationMetaData;
		}
	}

	private static CachedOperationMetaData GetViewSignaledCachedMetadata(object cachedObject, string cacheEntryKey, SharePointAuditOperation operation, object cachedObjectPageViewed)
	{
		CachedOperationMetaData cachedOperationMetaData = new CachedOperationMetaData();
		if (cachedObjectPageViewed != null || cachedObject != null)
		{
			SetCachedOperationMetaData(ref cachedOperationMetaData, operation, bShouldLog: false, bShaouldUpdateCache: false);
			ULS.SendTraceTag(23634211u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "GetViewSignaledCachedMetadata: Cache hit, suppressing signal {0}", operation.FastToString());
			return cachedOperationMetaData;
		}
		SetRollingWindowCurrent(ref cachedOperationMetaData.cacheFileOperationTime);
		SetCachedOperationMetaData(ref cachedOperationMetaData, operation, bShouldLog: true, bShaouldUpdateCache: true);
		ULS.SendTraceTag(23634240u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "GetViewSignaledCachedMetadata: Cache miss, update cache for Operation: {0} with MostRecentLogTime {1}, BoundingWindowTimeStart {2} ", operation.FastToString(), cachedOperationMetaData.cacheFileOperationTime.MostRecentLoggedTime.ToString(), cachedOperationMetaData.cacheFileOperationTime.BoundingWindowTimeStart.ToString());
		return cachedOperationMetaData;
	}

	private static CachedOperationMetaData GetAccessedOperationCachedMetadata(object cachedObject, string cacheEntryKey, SharePointAuditOperation operation)
	{
		CachedOperationMetaData cachedOperationMetaData = new CachedOperationMetaData();
		if (cachedObject == null)
		{
			SetCachedOperationMetaData(ref cachedOperationMetaData, operation, bShouldLog: true, bShaouldUpdateCache: true);
			SetRollingWindowCurrent(ref cachedOperationMetaData.cacheFileOperationTime);
			ULS.SendTraceTag(23634241u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "GetAccessedOperationCachedMetadata: Cache miss, update cache for Operation: {0} with MostRecentLogTime {1}, BoundingWindowTimeStart {2} ", operation.FastToString(), cachedOperationMetaData.cacheFileOperationTime.MostRecentLoggedTime.ToString(), cachedOperationMetaData.cacheFileOperationTime.BoundingWindowTimeStart.ToString());
			return cachedOperationMetaData;
		}
		CacheFileOperationTime cacheFileOperationTime = (CacheFileOperationTime)cachedObject;
		if ((long)DateTime.Now.Subtract(cacheFileOperationTime.BoundingWindowTimeStart).Minutes > 180L)
		{
			ULS.SendTraceTag(23634242u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "GetAccessedOperationCachedMetadata: Bounding window expire for Operation: {0}, BoundingWindowTimeStart: {2} ", operation.FastToString(), cacheFileOperationTime.BoundingWindowTimeStart.ToString());
			SetRollingWindowCurrent(ref cacheFileOperationTime);
			SetCachedOperationMetaData(ref cachedOperationMetaData, operation, bShouldLog: true, bShaouldUpdateCache: true);
			return cachedOperationMetaData;
		}
		if ((long)DateTime.Now.Subtract(cacheFileOperationTime.MostRecentLoggedTime).Minutes < 5L)
		{
			ULS.SendTraceTag(23634243u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "GetAccessedOperationCachedMetadata: Within Rolling window, skip logging for Operation: {0} with MostRecentLogTime {1}", operation.FastToString(), cacheFileOperationTime.MostRecentLoggedTime.ToString());
			cachedOperationMetaData.cacheFileOperationTime = cacheFileOperationTime;
			SetCachedOperationMetaData(ref cachedOperationMetaData, operation, bShouldLog: false, bShaouldUpdateCache: true);
			return cachedOperationMetaData;
		}
		cacheFileOperationTime.MostRecentLoggedTime = DateTime.Now;
		SetCachedOperationMetaData(ref cachedOperationMetaData, GetExtendedOperationName(operation), bShouldLog: true, bShaouldUpdateCache: true);
		cachedOperationMetaData.cacheFileOperationTime = cacheFileOperationTime;
		ULS.SendTraceTag(23634244u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "GetAccessedOperationCachedMetadata: Log Extended for Operation: {0} with MostRecentLogTime {1}, BoundingWindowTimeStart {2} ", operation.FastToString(), cachedOperationMetaData.cacheFileOperationTime.MostRecentLoggedTime.ToString(), cachedOperationMetaData.cacheFileOperationTime.BoundingWindowTimeStart.ToString());
		return cachedOperationMetaData;
	}

	private static CachedOperationMetaData GetFileModifiedCachedMetadata(object cachedObject, string cacheEntryKey)
	{
		SharePointAuditOperation operation = SharePointAuditOperation.FileModified;
		CachedOperationMetaData cachedOperationMetaData = new CachedOperationMetaData();
		if (cachedObject == null)
		{
			cachedOperationMetaData.cacheFileOperationTime = new CacheFileOperationTime();
			SetRollingWindowCurrent(ref cachedOperationMetaData.cacheFileOperationTime);
			SetCachedOperationMetaData(ref cachedOperationMetaData, operation, bShouldLog: true, bShaouldUpdateCache: true);
			ULS.SendTraceTag(23634245u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "GetFileModifiedCachedMetadata: Cache miss, update cache for Operation: {0} with MostRecentLogTime {1}, BoundingWindowTimeStart {2} ", operation.FastToString(), cachedOperationMetaData.cacheFileOperationTime.MostRecentLoggedTime.ToString(), cachedOperationMetaData.cacheFileOperationTime.BoundingWindowTimeStart.ToString());
			return cachedOperationMetaData;
		}
		CacheFileOperationTime cacheFileOperationTime = (CacheFileOperationTime)cachedObject;
		if ((long)DateTime.Now.Subtract(cacheFileOperationTime.BoundingWindowTimeStart).Minutes > 180L)
		{
			ULS.SendTraceTag(23634246u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "GetFileModifiedCachedMetadata: Bounding window expire for Operation: {0} BoundingWindowTimeStart {1} ", operation.FastToString(), cacheFileOperationTime.BoundingWindowTimeStart.ToString());
			SetRollingWindowCurrent(ref cacheFileOperationTime);
			SetCachedOperationMetaData(ref cachedOperationMetaData, operation, bShouldLog: true, bShaouldUpdateCache: true);
			return cachedOperationMetaData;
		}
		cacheFileOperationTime.MostRecentLoggedTime = DateTime.Now;
		SetCachedOperationMetaData(ref cachedOperationMetaData, GetExtendedOperationName(operation), bShouldLog: true, bShaouldUpdateCache: true);
		cachedOperationMetaData.cacheFileOperationTime = cacheFileOperationTime;
		ULS.SendTraceTag(23634247u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "GetFileModifiedCachedMetadata: Log Extended for Operation: {0} with MostRecentLogTime {1}, BoundingWindowTimeStart {2} ", operation.FastToString(), cachedOperationMetaData.cacheFileOperationTime.MostRecentLoggedTime.ToString(), cachedOperationMetaData.cacheFileOperationTime.BoundingWindowTimeStart.ToString());
		return cachedOperationMetaData;
	}

	private static SharePointAuditOperation GetExtendedOperationName(SharePointAuditOperation operation)
	{
		return operation switch
		{
			SharePointAuditOperation.FileAccessed => SharePointAuditOperation.FileAccessedExtended, 
			SharePointAuditOperation.FileModified => SharePointAuditOperation.FileModifiedExtended, 
			SharePointAuditOperation.PageViewed => SharePointAuditOperation.PageViewedExtended, 
			_ => operation, 
		};
	}

	private static void SetCachedOperationMetaData(ref CachedOperationMetaData cachedOperationMetaData, SharePointAuditOperation operation, bool bShouldLog, bool bShaouldUpdateCache)
	{
		if (cachedOperationMetaData == null)
		{
			cachedOperationMetaData = new CachedOperationMetaData();
		}
		cachedOperationMetaData.ShouldLogEvent = bShouldLog;
		cachedOperationMetaData.Operation = operation;
		cachedOperationMetaData.ShouldUpdateCache = bShaouldUpdateCache;
	}

	private static void SetRollingWindowCurrent(ref CacheFileOperationTime cacheFileOperationTime)
	{
		if (cacheFileOperationTime == null)
		{
			cacheFileOperationTime = new CacheFileOperationTime();
		}
		cacheFileOperationTime.MostRecentLoggedTime = DateTime.Now;
		cacheFileOperationTime.BoundingWindowTimeStart = DateTime.Now;
	}

	private static string GetPageViewedCacheKey(string cacheEntryKey, SharePointAuditOperation operation)
	{
		if (cacheEntryKey.Contains(operation.FastToString()))
		{
			return cacheEntryKey.Replace(operation.FastToString(), SharePointAuditOperation.PageViewed.FastToString());
		}
		return string.Empty;
	}

	private static void AlterAuditingBasedOnHeaders(SharePointBaseAuditRecord auditData, Dictionary<string, KeyValuePair<bool, string>> properties, out bool shouldSkipAuditing)
	{
		shouldSkipAuditing = false;
		if (auditData == null || properties == null)
		{
			return;
		}
		string text = null;
		string text2 = null;
		string text3 = null;
		System.Web.HttpContext current = System.Web.HttpContext.Current;
		if (current != null && current.Request != null)
		{
			text = current.Request.Headers["MS-FD-CLIENTIP"];
			text2 = current.Request.Headers["MS-FD-CLIENTACTION"];
			text3 = current.Request.Headers["X-RequestStats"];
		}
		if (text != null || text2 != null)
		{
			if (previewSvcUserAgentsRegex.IsMatch(auditData.UserAgent))
			{
				ULS.SendTraceTag(23900752u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPAuditLog.AlterAuditingBasedOnHeaders - MS-FD-CLIENTIP: {0}; MS-FD-CLIENTACTION: {1}; UserAgent: {2}", (text != null) ? FormatForPIIScrub(text) : string.Empty, text2 ?? string.Empty, auditData.UserAgent);
				if (!string.IsNullOrWhiteSpace(text2))
				{
					string text4 = text2.ToLowerInvariant();
					if (text4.Equals("systemanalysis", StringComparison.InvariantCultureIgnoreCase))
					{
						SPAppRequestContext sPAppRequestContext = SPAppRequestContext.PeekCurrent();
						if (sPAppRequestContext != null && !string.IsNullOrEmpty(sPAppRequestContext.ClientId) && sPAppRequestContext.ClientId.Equals(MediaTAServiceAppPrincipalId))
						{
							shouldSkipAuditing = true;
							return;
						}
						ULS.SendTraceTag(24699735u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "SPAuditLog.AlterAuditingBasedOnHeaders - {0}", (sPAppRequestContext == null) ? "SPAppRequestContext is null" : ("SystemAnalyis header value sent by unknown app: " + sPAppRequestContext.ClientId));
					}
					else if (mapClientActionToOperation.ContainsKey(text4))
					{
						auditData.Operation = mapClientActionToOperation[text4];
					}
				}
				if (!string.IsNullOrWhiteSpace(text))
				{
					auditData.ClientIP = text;
				}
			}
			else
			{
				ULS.SendTraceTag(24383584u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "SPAuditLog.AlterAuditingBasedOnHeaders - Override headers set from unknown agents. MS-FD-CLIENTIP: {0}; MS-FD-CLIENTACTION: {1}; UserAgent: {2}", (text != null) ? FormatForPIIScrub(text) : string.Empty, text2 ?? string.Empty, auditData.UserAgent);
			}
		}
		if (text3 == null && properties.ContainsKey("RequestStats"))
		{
			text3 = properties["RequestStats"].Value;
		}
		if (!string.IsNullOrWhiteSpace(text3))
		{
			if (!properties.ContainsKey("AutoCreate") && text3.ToLowerInvariant().Contains("autocreate"))
			{
				properties.Add("AutoCreate", new KeyValuePair<bool, string>(key: false, "True"));
			}
			if (!properties.ContainsKey("AutoSave") && text3.ToLowerInvariant().Contains("autosave"))
			{
				properties.Add("AutoSave", new KeyValuePair<bool, string>(key: false, "True"));
			}
		}
		properties.Remove("RequestStats");
	}

	private static void AddAlternateEventId(ref Dictionary<string, KeyValuePair<bool, string>> properties)
	{
		if (!SPKillSwitch.IsActivated(AlternateEventIdKillSwitch, "2018/03/06", "AlternateEventIdKillSwitch"))
		{
			if (properties == null)
			{
				properties = new Dictionary<string, KeyValuePair<bool, string>>();
			}
			properties["AlternateEventID"] = new KeyValuePair<bool, string>(key: false, Guid.NewGuid().ToString());
		}
	}
}
