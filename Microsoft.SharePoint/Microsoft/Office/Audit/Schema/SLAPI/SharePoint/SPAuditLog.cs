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

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint
{
	// Token: 0x020002A3 RID: 675
	public static class SPAuditLog
	{
		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x0600217B RID: 8571 RVA: 0x001DAA90 File Offset: 0x001D8C90
		public static bool Enabled
		{
			get
			{
				if (!(SPFarm.Local != null))
				{
					ULS.SendTraceTag(7967041U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "SPFarm.Local is null. Auditing disabled");
					return false;
				}
				SPUsageDefinition spusageDefinition = (SPUsageDefinition)SPFarm.Local.GetObject(typeof(SPUnifiedAuditEntry).Name, SPFarm.Local.Id, typeof(SPSimpleUsageEventLog));
				if (spusageDefinition != null)
				{
					if (!spusageDefinition.Enabled)
					{
						ULS.SendTraceTag(18112708U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SPAuditLog.Enabled is false.");
					}
					return spusageDefinition.Enabled;
				}
				ULS.SendTraceTag(17052579U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPFarm.Local's SPUnifiedAuditEntry SLAPI provider is null. Auditing disabled.");
				return false;
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x0600217C RID: 8572 RVA: 0x001DAB3A File Offset: 0x001D8D3A
		internal static bool ShouldSuppressActivityLogging
		{
			get
			{
				return SPAuditLog.s_suppressActivityLogging;
			}
		}

		// Token: 0x0600217D RID: 8573 RVA: 0x001DAB41 File Offset: 0x001D8D41
		internal static bool ShouldSuppressActivityLoggingForObject(string objectId, SharePointAuditOperation operation)
		{
			return SPAuditLog.ShouldSuppressActivityLoggingForObject(objectId, operation.FastToString());
		}

		// Token: 0x0600217E RID: 8574 RVA: 0x001DAB50 File Offset: 0x001D8D50
		private static bool ShouldSuppressActivityLoggingForObject(string objectId, string operation)
		{
			if (SPAuditLog.ShouldSuppressActivityLogging || (!string.IsNullOrEmpty(SPAuditLog.SuppressActivityLoggingObjectId) && string.Equals(SPAuditLog.SuppressActivityLoggingObjectId, objectId)) || SPAuditLog.ShouldSuppressAuditOperation(operation))
			{
				ULS.SendTraceTag(22595297U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "auditRecord for Operation[{0}] on Object [{1}] suppressed", new object[]
				{
					operation,
					SPAuditLog.FormatForPIIScrub(objectId)
				});
				return true;
			}
			return false;
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x0600217F RID: 8575 RVA: 0x001DABB3 File Offset: 0x001D8DB3
		internal static string SuppressActivityLoggingObjectId
		{
			get
			{
				return SPAuditLog.s_suppressActivityLoggingObjectId;
			}
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06002180 RID: 8576 RVA: 0x001DABBA File Offset: 0x001D8DBA
		internal static SPAuditSuppressionFlags SuppressActivityLoggingFlags
		{
			get
			{
				return SPAuditLog.s_suppressActivityLoggingFlags;
			}
		}

		// Token: 0x06002181 RID: 8577 RVA: 0x001DABC1 File Offset: 0x001D8DC1
		internal static bool ShouldSuppressAuditOperation(SharePointAuditOperation operation)
		{
			return SPAuditLog.ShouldSuppressAuditOperation(operation.FastToString());
		}

		// Token: 0x06002182 RID: 8578 RVA: 0x001DABD0 File Offset: 0x001D8DD0
		internal static bool ShouldSuppressAuditOperation(string operation)
		{
			bool flag = false;
			if (operation == null)
			{
				return flag;
			}
			SPAuditSuppressionFlags suppressActivityLoggingFlags = SPAuditLog.SuppressActivityLoggingFlags;
			if (suppressActivityLoggingFlags == SPAuditSuppressionFlags.None || SPAuditConstants.SuppressionDictionary == null)
			{
				return flag;
			}
			foreach (SPAuditSuppressionFlags spauditSuppressionFlags in SPAuditConstants.SuppressionDictionary.Keys)
			{
				if (suppressActivityLoggingFlags.HasFlag(spauditSuppressionFlags) && SPAuditConstants.SuppressionDictionary[spauditSuppressionFlags].Contains(operation))
				{
					flag = true;
					ULS.SendTraceTag(17647770U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "ShouldSuppressAuditOperation: true. Operation: '{0}'.", new object[] { operation });
					break;
				}
			}
			return flag;
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06002183 RID: 8579 RVA: 0x001DAC8C File Offset: 0x001D8E8C
		internal static string AuditOverwriteUserScopeUserName
		{
			get
			{
				return SPAuditLog.s_auditOverwriteUserScopeUserName;
			}
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06002184 RID: 8580 RVA: 0x001DAC93 File Offset: 0x001D8E93
		internal static string AuditOverwriteUserScopeUserSid
		{
			get
			{
				return SPAuditLog.s_AuditOverwriteUserScopeUserSid;
			}
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06002185 RID: 8581 RVA: 0x001DAC9A File Offset: 0x001D8E9A
		internal static UserType AuditOverwriteUserScopeUserType
		{
			get
			{
				return SPAuditLog.s_auditOverwriteUserScopeUserType;
			}
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x06002186 RID: 8582 RVA: 0x001DACA1 File Offset: 0x001D8EA1
		internal static string AuditOverwriteUserScopesSubscriptionId
		{
			get
			{
				return SPAuditLog.s_auditOverwriteUserScopeSubscriptionId;
			}
		}

		// Token: 0x06002187 RID: 8583 RVA: 0x001DACA8 File Offset: 0x001D8EA8
		internal static bool ShouldUseAuditUserOverwrite()
		{
			bool flag = false;
			if (!string.IsNullOrEmpty(SPAuditLog.AuditOverwriteUserScopeUserName) && !string.IsNullOrEmpty(SPAuditLog.AuditOverwriteUserScopeUserSid))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06002188 RID: 8584 RVA: 0x001DACD2 File Offset: 0x001D8ED2
		public static void WriteAudit(SharePointBaseAuditRecord auditData)
		{
			SPAuditLog.WriteAudit(auditData, null);
		}

		// Token: 0x06002189 RID: 8585 RVA: 0x001DACDB File Offset: 0x001D8EDB
		public static void WriteAudit(SharePointBaseAuditRecord auditData, Dictionary<string, KeyValuePair<bool, string>> properties)
		{
			SPAuditLog.WriteAudit(auditData, properties, null, null);
		}

		// Token: 0x0600218A RID: 8586 RVA: 0x001DACE8 File Offset: 0x001D8EE8
		internal static void WriteAudit(SharePointBaseAuditRecord auditData, Dictionary<string, KeyValuePair<bool, string>> properties, ISPActivity activity, ActivityResource resource)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			try
			{
				if (auditData != null)
				{
					if (SPAuditLog.ShouldSuppressActivityLoggingForObject(auditData.ObjectId, auditData.Operation))
					{
						ULS.SendTraceTag(17647771U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "auditRecord for Operation[{0}] on Object [{1}] suppressed. Flags: [{2}].", new object[]
						{
							auditData.Operation,
							SPAuditLog.FormatForPIIScrub(auditData.ObjectId),
							SPAuditLog.SuppressActivityLoggingFlags
						});
					}
					else
					{
						if (string.IsNullOrEmpty(auditData.UserId))
						{
							auditData.SetCurrentUserFromCurrentThread();
						}
						bool flag = SPKillSwitch.IsActivated(SPAuditLog.DontSuppressDeleteEventsFromSystem, "11/28/2017", "SNAPContentStore_DontSuppressDeleteEventsFromSystem");
						if (SPGlobal.IsSPO)
						{
							if (SPAuditLog.IsSearchCrawler(auditData))
							{
								return;
							}
							if (SPSecurity.CurrentProcessIsSharepointSystemProcess() && (SPSecurity.IsSystemAccountName(auditData.UserId) || SPAuditLog.UserIdIsSPOServiceAccount(auditData.UserId)))
							{
								if (SPAuditLog.ShouldUseAuditUserOverwrite())
								{
									auditData.OverwriteUserProperties(SPAuditLog.AuditOverwriteUserScopeUserName, SPAuditLog.AuditOverwriteUserScopeUserSid, SPAuditLog.AuditOverwriteUserScopeUserType, SPAuditLog.AuditOverwriteUserScopesSubscriptionId);
								}
								else
								{
									if (flag)
									{
										ULS.SendTraceTag(17445985U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "auditRecord for Operation[{0}] on Object[{1}] skipped for system account [{2}]", new object[]
										{
											auditData.Operation,
											SPAuditLog.FormatForPIIScrub(auditData.ObjectId),
											auditData.UserId
										});
										return;
									}
									if (!SPAuditLog.SystemProcessAllowedAuditTypes.Contains(auditData.Operation))
									{
										ULS.SendTraceTag(25817795U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "auditRecord for Operation[{0}] on Object[{1}] skipped for system account [{2}]", new object[]
										{
											auditData.Operation,
											SPAuditLog.FormatForPIIScrub(auditData.ObjectId),
											auditData.UserId
										});
										return;
									}
								}
							}
							auditData.Scope = ScopeType.Online;
							SPAuditLog.SuppressMicrosoftIdentityInfoIfPresent(auditData, ref properties);
						}
						else
						{
							if (SPSecurity.CurrentProcessIsSharepointSystemProcess() && SPSecurity.IsSystemAccountName(auditData.UserId))
							{
								if (flag)
								{
									ULS.SendTraceTag(17597596U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "auditRecord for Operation[{0}] on Object[{1}] skipped for system account", new object[]
									{
										auditData.Operation,
										SPAuditLog.FormatForPIIScrub(auditData.ObjectId)
									});
									return;
								}
								if (!SPAuditLog.SystemProcessAllowedAuditTypes.Contains(auditData.Operation))
								{
									ULS.SendTraceTag(25817796U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "auditRecord for Operation[{0}] on Object[{1}] skipped for system account", new object[]
									{
										auditData.Operation,
										SPAuditLog.FormatForPIIScrub(auditData.ObjectId)
									});
									return;
								}
							}
							auditData.Scope = ScopeType.OnPrem;
						}
						if (properties == null)
						{
							properties = new Dictionary<string, KeyValuePair<bool, string>>();
						}
						bool flag2;
						SPAuditLog.AlterAuditingBasedOnHeaders(auditData, properties, out flag2);
						if (flag2)
						{
							ULS.SendTraceTag(24699734U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPAuditLog::WriteAudit - Intention: SystemAnalysis, auditing skipped. Operation: {0}", new object[] { auditData.Operation });
						}
						else
						{
							if (properties.ContainsKey(SPAuditLog.FileOperationPropertyKeys[2]))
							{
								string value = properties[SPAuditLog.FileOperationPropertyKeys[2]].Value;
								if (!string.IsNullOrEmpty(value) && value == SPWebTemplate.WebTemplate.MySitePersonalWebTemplate.ToString("d"))
								{
									auditData.Workload = WorkloadType.OneDrive.ToString();
								}
							}
							if (!properties.ContainsKey("FarmLabel"))
							{
								string text = null;
								if (SPFarm.Local != null)
								{
									SPFarm.Local.InitializationSettings.TryGetValue("GridFarmLabel", out text);
								}
								if (SPGlobal.IsSPO)
								{
									properties.Add("FarmLabel", new KeyValuePair<bool, string>(false, text ?? string.Empty));
								}
							}
							bool flag3 = SPAuditLog.cacheEnabledOperations.Contains(auditData.Operation);
							bool flag4 = SPActivityPipeline.EnabledForInterop && !SPKillSwitch.IsActivated(SPAuditLog.killSwitchInteropForNativeActivityPipeline, "6/9/2017", "Use InteropForNativeActivityPipeline");
							if (flag4)
							{
								AuditActivityHelper.AugmentActivityInfo(auditData, properties, activity, resource);
							}
							if (!flag3)
							{
								SPAuditLog.WriteBaseAuditRecord(auditData, properties);
							}
							else if (flag3 && !SPKillSwitch.IsActivated(SPAuditLog.CoalesceAuditLogKillSwitchV2, "06/22/2017", "MISIX_CoalesceAuditLogKillSwitch"))
							{
								string text2 = auditData.ObjectId + auditData.UserKey + auditData.Operation + SPAuditLog.Extended;
								SPAuditLog.CachedOperationMetaData cachedOperationMetadata = SPAuditLog.GetCachedOperationMetadata(text2, auditData.Operation);
								if (cachedOperationMetadata.ShouldLogEvent)
								{
									auditData.Operation = cachedOperationMetadata.Operation.FastToString();
									SPAuditLog.WriteBaseAuditRecord(auditData, properties);
								}
								else
								{
									ULS.SendTraceTag(23634208U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Suppression Logic: Skipping audit event since it logged within rolling window; userkey: {0}, operation: {1}", new object[] { auditData.UserKey, auditData.Operation });
								}
								if (cachedOperationMetadata.ShouldUpdateCache)
								{
									if (cachedOperationMetadata.cacheFileOperationTime == null)
									{
										SPAuditLog.SetRollingWindowCurrent(ref cachedOperationMetadata.cacheFileOperationTime);
									}
									SPUnifiedAuditDistributedCache.TryPut(text2, cachedOperationMetadata.cacheFileOperationTime);
								}
								SPPageViewedAuditEntryTracker.SuppressPageViewed();
							}
							else if (flag3 && SPKillSwitch.IsActivated(SPAuditLog.CoalesceAuditLogKillSwitchV2, "06/22/2017", "MISIX_CoalesceAuditLogKillSwitch"))
							{
								string text2 = auditData.ObjectId + auditData.UserKey + auditData.Operation;
								if (SPUnifiedAuditDistributedCache.TryIsInCache(text2))
								{
									ULS.SendTraceTag(19968289U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Auditing event suppressed since it was logged within TTL; userkey: {0}, operation: {1}", new object[] { auditData.UserKey, auditData.Operation });
									SPPageViewedAuditEntryTracker.SuppressPageViewed();
								}
								else
								{
									SPAuditLog.WriteBaseAuditRecord(auditData, properties);
									SPUnifiedAuditDistributedCache.TryPut(text2);
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8766027U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Message=Error in SPAuditLog.WriteAudit({0});Operation{1};Exception={2}", new object[] { auditData, auditData.Operation, ex });
			}
		}

		// Token: 0x0600218B RID: 8587 RVA: 0x001DB25C File Offset: 0x001D945C
		private static bool UserIdContainsDomainUser(string userId)
		{
			if (string.IsNullOrEmpty(userId) || userId.IndexOf("\\", StringComparison.OrdinalIgnoreCase) == -1)
			{
				return false;
			}
			if (userId.IndexOf('@') >= 0)
			{
				ULS.SendTraceTag(8766028U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "UserId found with both \\ and @.");
				return false;
			}
			return !userId.StartsWith(SPAuditLog.SharePointDomainLikeLoginPrefix, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600218C RID: 8588 RVA: 0x001DB2B8 File Offset: 0x001D94B8
		private static bool UserIdIsSPOServiceAccount(string userId)
		{
			if (string.IsNullOrEmpty(userId))
			{
				return false;
			}
			int num = userId.IndexOf('\\') + 1;
			return num >= 1 && userId.Length > num && userId[num] == '_';
		}

		// Token: 0x0600218D RID: 8589 RVA: 0x001DB2F4 File Offset: 0x001D94F4
		private static bool IsSearchCrawler(SharePointBaseAuditRecord auditData)
		{
			if (!string.IsNullOrEmpty(auditData.UserAgent) && auditData.UserAgent.IndexOf("Mozilla/4.0 (compatible; MSIE 4.01; Windows NT; MS Search 6.0 Robot)", StringComparison.OrdinalIgnoreCase) >= 0 && !string.IsNullOrEmpty(auditData.UserId))
			{
				if (SPAuditLog.UserIdIsSPOServiceAccount(auditData.UserId) || auditData.UserId.Equals("SHAREPOINT\\system", StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(8766029U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "Search crawler detected; auditing suppressed. Operation: {0} IP: {1}.", new object[] { auditData.Operation, auditData.ClientIP });
					return true;
				}
				ULS.SendTraceTag(8766030U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "Search crawler detected, but for non service account; auditing NOT suppressed. Operation: {0} IP: {1}.", new object[] { auditData.Operation, auditData.ClientIP });
			}
			return false;
		}

		// Token: 0x0600218E RID: 8590 RVA: 0x001DB3BC File Offset: 0x001D95BC
		private static void SuppressMicrosoftIdentityInfoIfPresent(SharePointBaseAuditRecord auditData, ref Dictionary<string, KeyValuePair<bool, string>> properties)
		{
			if (SPAuditLog.UserIdContainsDomainUser(auditData.UserId))
			{
				if (properties == null)
				{
					properties = new Dictionary<string, KeyValuePair<bool, string>>();
				}
				if (!properties.ContainsKey("OperatorUserId"))
				{
					properties.Add("OperatorUserId", new KeyValuePair<bool, string>(true, auditData.UserId));
				}
				if (!properties.ContainsKey("OperatorUserKey"))
				{
					properties.Add("OperatorUserKey", new KeyValuePair<bool, string>(true, auditData.UserKey));
				}
				if (SPAuditLog.UserIdIsSPOServiceAccount(auditData.UserId))
				{
					auditData.SetUserProperties("Microsoft\\ServiceAccount", "S-1-0-0");
					return;
				}
				auditData.SetUserProperties("Microsoft\\ServiceOperator", "S-1-0-0");
			}
		}

		// Token: 0x0600218F RID: 8591 RVA: 0x001DB45E File Offset: 0x001D965E
		public static void WriteBaseAuditRecord(AuditRecord auditData)
		{
			SPAuditLog.WriteBaseAuditRecord(auditData, null);
		}

		// Token: 0x06002190 RID: 8592 RVA: 0x001DB468 File Offset: 0x001D9668
		public static void WriteBaseAuditRecord(AuditRecord auditData, Dictionary<string, KeyValuePair<bool, string>> properties)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			if (SPAuditLog.ShouldSkipRecord(auditData, properties))
			{
				ULS.SendTraceTag(20742623U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "AuditRecord is being skipped. Operation: {0} IP: {1}.", new object[] { auditData.Operation, auditData.ClientIP });
				return;
			}
			try
			{
				ULS.SendTraceTag(18112709U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SPAuditLog.WriteBaseAuditRecord: Begin. Operation: '{0}'. UserKey: '{1}'. OrgId: '{2}'.", new object[] { auditData.Operation, auditData.UserKey, auditData.OrganizationId });
				if (SPAuditLog.IsUsingAuditPipeline(auditData))
				{
					SPAuditLog.StampAuditRecordWithSequenceIdentificationInformation(auditData, ref properties, true);
				}
				else
				{
					SPAuditLog.StampAuditRecordWithSequenceIdentificationInformation(auditData, ref properties, false);
				}
				if (!SPKillSwitch.IsActivated(SPAuditLog.CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch, "2017/12/21", "CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch"))
				{
					if (SPGlobal.IsSPO)
					{
						InferredUserType inferredUserTypeByUserKey = ActivityEventHelper.GetInferredUserTypeByUserKey(auditData.UserKey);
						properties.Add(SPAuditLog.FileOperationPropertyKeys[8], new KeyValuePair<bool, string>(false, inferredUserTypeByUserKey.ToString()));
					}
					SharePointBaseAuditRecord sharePointBaseAuditRecord = auditData as SharePointBaseAuditRecord;
					if (sharePointBaseAuditRecord != null)
					{
						Guid guid = ((SPMonitoredScope.Current != null) ? SPMonitoredScope.Current.Id : ULS.CorrelationGet());
						if (sharePointBaseAuditRecord.CorrelationId != null && sharePointBaseAuditRecord.CorrelationId != Guid.Empty)
						{
							ULS.SendTraceTag(34710613U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "CorrelationId in audit record has already been set. Previous CorrelationId: '{0}'. New CorrelationId: '{1}'", new object[] { sharePointBaseAuditRecord.CorrelationId, guid });
						}
						sharePointBaseAuditRecord.CorrelationId = new Guid?(guid);
					}
					else
					{
						ULS.SendTraceTag(34710614U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "Unable to convert AuditRecord to SharePointBaseAuditRecord.");
					}
				}
				if (SPGlobal.IsSPO)
				{
					SPAuditLog.AddAlternateEventId(ref properties);
					SPAuditingMigrateSignalsS2OToMicroservice.AddMigrationEventProperties(auditData, ref properties);
					SPAuditingMigrateSignalsToSiphonIPConnector.AddMigrationEventProperties(auditData, ref properties);
				}
				PiiDictionary piiDictionary = SPAuditLog.ConvertCustomPropertiesToPiiDictionary(properties);
				InstrumentationManager.LogAuditRecordToStream(auditData, piiDictionary);
				ULS.SendTraceTag(18112710U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SPAuditLog.WriteBaseAuditRecord: Success. Operation: '{0}'. UserKey: '{1}'. OrgId: '{2}'.", new object[] { auditData.Operation, auditData.UserKey, auditData.OrganizationId });
				SPPageViewedAuditEntryTracker.SuppressPageViewed();
			}
			catch (InvalidAuditOperationException ex)
			{
				ULS.SendTraceTag(19985928U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Message=Invalid Audit Operation Exception;RecordType={0};Value={1};Operation={2}", new object[] { ex.RecordType, ex.Value, auditData.Operation });
			}
			catch (ExpectedValueException ex2)
			{
				ULS.SendTraceTag(19985929U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Message=Error in Auditing Schema Validation;Property={0};Operation={1}", new object[] { ex2.PropertyName, auditData.Operation });
			}
			catch (InvalidEnumValueException ex3)
			{
				ULS.SendTraceTag(19985930U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Message=Invalid UserType Exception;Property={0};Value={1};Operations={2}", new object[] { ex3.PropertyName, ex3.Value, auditData.Operation });
			}
			catch (EnumStringValidationException ex4)
			{
				ULS.SendTraceTag(19985931U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Message=Enum String Validation Exception;RecordType={0};Property={1};Value={2}", new object[] { ex4.RecordType, ex4.Name, ex4.Value });
			}
			catch (Exception ex5)
			{
				ULS.SendTraceTag(19985932U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Message=Error in SPAuditLog.WriteBaseAuditRecord({0});Operation{1};Exception={2}", new object[] { auditData, auditData.Operation, ex5 });
			}
		}

		// Token: 0x06002191 RID: 8593 RVA: 0x001DB86C File Offset: 0x001D9A6C
		private static SPResourcePath GetReferrerURL(Dictionary<string, KeyValuePair<bool, string>> properties)
		{
			SPResourcePath spresourcePath = null;
			Uri uri = null;
			KeyValuePair<bool, string> keyValuePair = default(KeyValuePair<bool, string>);
			try
			{
				if (properties != null && properties.TryGetValue(SPAuditLog.ReferrerURLKeyInProperties, out keyValuePair))
				{
					uri = new Uri(keyValuePair.Value);
				}
				else
				{
					global::System.Web.HttpContext httpContext = global::System.Web.HttpContext.Current;
					if (httpContext != null && httpContext.Request != null && httpContext.Request.UrlReferrer != null)
					{
						uri = httpContext.Request.UrlReferrer;
					}
				}
				if (uri != null)
				{
					spresourcePath = SPResourcePath.FromNonCanonicalUrl(uri.GetLeftPart(UriPartial.Path));
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22397962U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "SPAuditLog::GetReferrerURL - Exception details: {0}", new object[] { ex.ToString() });
			}
			return spresourcePath;
		}

		// Token: 0x06002192 RID: 8594 RVA: 0x001DB930 File Offset: 0x001D9B30
		private static bool ShouldSkipRecord(AuditRecord auditData, Dictionary<string, KeyValuePair<bool, string>> properties)
		{
			if (SPGlobal.IsSPO && SPAuditLog.AuditRecordOrgIdIsNullOrEmpty(auditData))
			{
				ULS.SendTraceTag(6882463U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "AuditRecord with empty OrganizationId should be skipped. Operation: {0} IP: {1}.", new object[] { auditData.Operation, auditData.ClientIP });
				return true;
			}
			if (string.IsNullOrWhiteSpace(auditData.UserKey))
			{
				ULS.SendTraceTag(20742624U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "AuditRecord with missing UserKey should be skipped. Operation: {0} IP: {1}.", new object[] { auditData.Operation, auditData.ClientIP });
				return true;
			}
			if (auditData.RecordType == AuditLogRecordType.SharePointFileOperation)
			{
				SharePointFileOperationAuditRecord sharePointFileOperationAuditRecord = auditData as SharePointFileOperationAuditRecord;
				if (sharePointFileOperationAuditRecord != null && string.IsNullOrWhiteSpace(sharePointFileOperationAuditRecord.SourceFileName))
				{
					ULS.SendTraceTag(20742625U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "AuditRecord with missing SourceFileName should be skipped. Operation: {0} IP: {1}.", new object[] { auditData.Operation, auditData.ClientIP });
					return true;
				}
			}
			SharePointFileOperationAuditRecord sharePointFileOperationAuditRecord2 = auditData as SharePointFileOperationAuditRecord;
			if (sharePointFileOperationAuditRecord2 != null)
			{
				string objectId = auditData.ObjectId;
				string sourceFileExtension = sharePointFileOperationAuditRecord2.SourceFileExtension;
				string siteUrl = sharePointFileOperationAuditRecord2.SiteUrl;
				if (siteUrl != null && objectId.StartsWith(siteUrl, StringComparison.OrdinalIgnoreCase))
				{
					if (auditData.Operation == SharePointAuditOperation.FileAccessed.FastToString() && !string.IsNullOrEmpty(siteUrl) && !string.IsNullOrEmpty(objectId) && !string.IsNullOrEmpty(sourceFileExtension) && SPAuditLog.noisyFolderSuppressedExt.Contains(sourceFileExtension.ToLowerInvariant()))
					{
						string text = objectId.Substring(siteUrl.Length);
						string[] array = SPAuditLog.noisyFolders;
						int i = 0;
						while (i < array.Length)
						{
							string text2 = array[i];
							if (text.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
							{
								SPResourcePath referrerURL = SPAuditLog.GetReferrerURL(properties);
								if (!(referrerURL != null))
								{
									ULS.SendTraceTag(22616135U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPAuditLog.ShouldSkipRecord - referrelURL not found");
									break;
								}
								string text3 = SPResourcePath.GetDecodedUrlOrDefault(referrerURL) + auditData.UserKey + "PageViewed" + SPAuditLog.Extended;
								if (SPUnifiedAuditDistributedCache.TryIsInCache(text3))
								{
									SPPageViewedAuditEntryTracker.SuppressPageViewed();
									ULS.SendTraceTag(22397963U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPAuditLog.ShouldSkipRecord - Auditing of system files in noisy folders are skipped");
									return true;
								}
								ULS.SendTraceTag(22616134U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPAuditLog.ShouldSkipRecord - TryIsInCache check failed");
								break;
							}
							else
							{
								i++;
							}
						}
					}
				}
				else
				{
					ULS.SendTraceTag(22397964U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "SPAuditLog.ShouldSkipRecord - SiteUrl is not a prefix of objectId, should not be the case.");
				}
			}
			if (properties != null && properties.ContainsKey(SPAuditLog.ReferrerURLKeyInProperties))
			{
				properties.Remove(SPAuditLog.ReferrerURLKeyInProperties);
			}
			return false;
		}

		// Token: 0x06002193 RID: 8595 RVA: 0x001DBBA7 File Offset: 0x001D9DA7
		private static bool AuditRecordOrgIdIsNullOrEmpty(AuditRecord auditData)
		{
			Guid organizationId = auditData.OrganizationId;
			return auditData.OrganizationId == SPAuditLog.zeroOrgId;
		}

		// Token: 0x06002194 RID: 8596 RVA: 0x001DBBC0 File Offset: 0x001D9DC0
		internal static string FormatForPIIScrub(string piiValue)
		{
			return string.Format(CultureInfo.InvariantCulture, "<name>{0}</name>", new object[] { piiValue });
		}

		// Token: 0x06002195 RID: 8597 RVA: 0x001DBBE8 File Offset: 0x001D9DE8
		private static void StampAuditRecordWithSequenceIdentificationInformation(AuditRecord auditData, ref Dictionary<string, KeyValuePair<bool, string>> properties, bool isUsingAuditPipeline = true)
		{
			if (properties == null)
			{
				properties = new Dictionary<string, KeyValuePair<bool, string>>();
			}
			bool flag = !SPGlobal.IsSPO;
			int num = (isUsingAuditPipeline ? SPAuditSequenceNumberAgent.LocalAgent.GetNextSequenceNumber(auditData.CreationTime) : SPNonAuditSequenceNumberAgent.LocalAgent.GetNextSequenceNumber(auditData.CreationTime));
			properties["Sequence Number"] = new KeyValuePair<bool, string>(false, num.ToString(CultureInfo.InvariantCulture));
			properties["Process Auditing Identity"] = (isUsingAuditPipeline ? new KeyValuePair<bool, string>(false, SPSecurity.ProcessSequenceNumberPoolIdentifier) : new KeyValuePair<bool, string>(false, SPSecurity.ProcessSequenceNumberPoolIdentifier + "_NonAudit"));
			properties["Machine Name"] = new KeyValuePair<bool, string>(flag, Environment.MachineName);
		}

		// Token: 0x06002196 RID: 8598 RVA: 0x001DBC98 File Offset: 0x001D9E98
		private static PiiDictionary ConvertCustomPropertiesToPiiDictionary(Dictionary<string, KeyValuePair<bool, string>> properties)
		{
			PiiDictionary piiDictionary = new PiiDictionary();
			if (properties != null)
			{
				foreach (string text in properties.Keys)
				{
					KeyValuePair<bool, string> keyValuePair = properties[text];
					if (keyValuePair.Key)
					{
						piiDictionary.Add(text, new GeneralPii(keyValuePair.Value));
					}
					else
					{
						piiDictionary.Add(text, keyValuePair.Value);
					}
				}
			}
			return piiDictionary;
		}

		// Token: 0x06002197 RID: 8599 RVA: 0x001DBD24 File Offset: 0x001D9F24
		private static bool IsUsingAuditPipeline(AuditRecord auditData)
		{
			return !SPAuditLog.nonAuditOperations.Contains(auditData.Operation);
		}

		// Token: 0x06002198 RID: 8600 RVA: 0x001DBD3C File Offset: 0x001D9F3C
		private static SPAuditLog.CachedOperationMetaData GetCachedOperationMetadata(string cacheEntryKey, string operation)
		{
			SharePointAuditOperation sharePointAuditOperation;
			Enum.TryParse<SharePointAuditOperation>(operation, out sharePointAuditOperation);
			SPAuditLog.CachedOperationMetaData cachedOperationMetaData = new SPAuditLog.CachedOperationMetaData();
			SPAuditLog.CachedOperationMetaData cachedOperationMetaData2;
			try
			{
				object cacheFileOperationTimeCacheObject = SPUnifiedAuditDistributedCache.GetCacheFileOperationTimeCacheObject(cacheEntryKey);
				SharePointAuditOperation sharePointAuditOperation2 = sharePointAuditOperation;
				if (sharePointAuditOperation2 <= SharePointAuditOperation.FileAccessed)
				{
					if (sharePointAuditOperation2 == SharePointAuditOperation.FileModified)
					{
						cachedOperationMetaData = SPAuditLog.GetFileModifiedCachedMetadata(cacheFileOperationTimeCacheObject, cacheEntryKey);
						return cachedOperationMetaData;
					}
					if (sharePointAuditOperation2 != SharePointAuditOperation.FileAccessed)
					{
						goto IL_00AC;
					}
				}
				else if (sharePointAuditOperation2 != SharePointAuditOperation.PageViewed)
				{
					if (sharePointAuditOperation2 != SharePointAuditOperation.NewsPageViewSignaled && sharePointAuditOperation2 != SharePointAuditOperation.ClientViewSignaled)
					{
						goto IL_00AC;
					}
					string pageViewedCacheKey = SPAuditLog.GetPageViewedCacheKey(cacheEntryKey, sharePointAuditOperation);
					object obj = null;
					if (string.IsNullOrEmpty(pageViewedCacheKey))
					{
						cachedOperationMetaData = SPAuditLog.GetViewSignaledCachedMetadata(cacheFileOperationTimeCacheObject, cacheEntryKey, sharePointAuditOperation, obj);
						return cachedOperationMetaData;
					}
					obj = SPUnifiedAuditDistributedCache.GetCacheFileOperationTimeCacheObject(pageViewedCacheKey);
					cachedOperationMetaData = SPAuditLog.GetViewSignaledCachedMetadata(cacheFileOperationTimeCacheObject, cacheEntryKey, sharePointAuditOperation, obj);
					return cachedOperationMetaData;
				}
				cachedOperationMetaData = SPAuditLog.GetAccessedOperationCachedMetadata(cacheFileOperationTimeCacheObject, cacheEntryKey, sharePointAuditOperation);
				return cachedOperationMetaData;
				IL_00AC:
				ULS.SendTraceTag(23634209U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "GetCachedOperationMetadata Default: Operation {0} hit default cache scenario with no caching.", new object[] { sharePointAuditOperation.FastToString() });
				SPAuditLog.SetCachedOperationMetaData(ref cachedOperationMetaData, sharePointAuditOperation, true, false);
				cachedOperationMetaData.cacheFileOperationTime = new SPAuditLog.CacheFileOperationTime();
				cachedOperationMetaData2 = cachedOperationMetaData;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23634210U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "GetCachedOperationMetadata exception: {0}", new object[] { ex.ToString() });
				SPAuditLog.SetRollingWindowCurrent(ref cachedOperationMetaData.cacheFileOperationTime);
				SPAuditLog.SetCachedOperationMetaData(ref cachedOperationMetaData, sharePointAuditOperation, true, true);
				cachedOperationMetaData2 = cachedOperationMetaData;
			}
			return cachedOperationMetaData2;
		}

		// Token: 0x06002199 RID: 8601 RVA: 0x001DBE94 File Offset: 0x001DA094
		private static SPAuditLog.CachedOperationMetaData GetViewSignaledCachedMetadata(object cachedObject, string cacheEntryKey, SharePointAuditOperation operation, object cachedObjectPageViewed)
		{
			SPAuditLog.CachedOperationMetaData cachedOperationMetaData = new SPAuditLog.CachedOperationMetaData();
			if (cachedObjectPageViewed != null || cachedObject != null)
			{
				SPAuditLog.SetCachedOperationMetaData(ref cachedOperationMetaData, operation, false, false);
				ULS.SendTraceTag(23634211U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "GetViewSignaledCachedMetadata: Cache hit, suppressing signal {0}", new object[] { operation.FastToString() });
				return cachedOperationMetaData;
			}
			SPAuditLog.SetRollingWindowCurrent(ref cachedOperationMetaData.cacheFileOperationTime);
			SPAuditLog.SetCachedOperationMetaData(ref cachedOperationMetaData, operation, true, true);
			ULS.SendTraceTag(23634240U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "GetViewSignaledCachedMetadata: Cache miss, update cache for Operation: {0} with MostRecentLogTime {1}, BoundingWindowTimeStart {2} ", new object[]
			{
				operation.FastToString(),
				cachedOperationMetaData.cacheFileOperationTime.MostRecentLoggedTime.ToString(),
				cachedOperationMetaData.cacheFileOperationTime.BoundingWindowTimeStart.ToString()
			});
			return cachedOperationMetaData;
		}

		// Token: 0x0600219A RID: 8602 RVA: 0x001DBF58 File Offset: 0x001DA158
		private static SPAuditLog.CachedOperationMetaData GetAccessedOperationCachedMetadata(object cachedObject, string cacheEntryKey, SharePointAuditOperation operation)
		{
			SPAuditLog.CachedOperationMetaData cachedOperationMetaData = new SPAuditLog.CachedOperationMetaData();
			if (cachedObject == null)
			{
				SPAuditLog.SetCachedOperationMetaData(ref cachedOperationMetaData, operation, true, true);
				SPAuditLog.SetRollingWindowCurrent(ref cachedOperationMetaData.cacheFileOperationTime);
				ULS.SendTraceTag(23634241U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "GetAccessedOperationCachedMetadata: Cache miss, update cache for Operation: {0} with MostRecentLogTime {1}, BoundingWindowTimeStart {2} ", new object[]
				{
					operation.FastToString(),
					cachedOperationMetaData.cacheFileOperationTime.MostRecentLoggedTime.ToString(),
					cachedOperationMetaData.cacheFileOperationTime.BoundingWindowTimeStart.ToString()
				});
				return cachedOperationMetaData;
			}
			SPAuditLog.CacheFileOperationTime cacheFileOperationTime = (SPAuditLog.CacheFileOperationTime)cachedObject;
			if ((long)DateTime.Now.Subtract(cacheFileOperationTime.BoundingWindowTimeStart).Minutes > 180L)
			{
				ULS.SendTraceTag(23634242U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "GetAccessedOperationCachedMetadata: Bounding window expire for Operation: {0}, BoundingWindowTimeStart: {2} ", new object[]
				{
					operation.FastToString(),
					cacheFileOperationTime.BoundingWindowTimeStart.ToString()
				});
				SPAuditLog.SetRollingWindowCurrent(ref cacheFileOperationTime);
				SPAuditLog.SetCachedOperationMetaData(ref cachedOperationMetaData, operation, true, true);
				return cachedOperationMetaData;
			}
			if ((long)DateTime.Now.Subtract(cacheFileOperationTime.MostRecentLoggedTime).Minutes < 5L)
			{
				ULS.SendTraceTag(23634243U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "GetAccessedOperationCachedMetadata: Within Rolling window, skip logging for Operation: {0} with MostRecentLogTime {1}", new object[]
				{
					operation.FastToString(),
					cacheFileOperationTime.MostRecentLoggedTime.ToString()
				});
				cachedOperationMetaData.cacheFileOperationTime = cacheFileOperationTime;
				SPAuditLog.SetCachedOperationMetaData(ref cachedOperationMetaData, operation, false, true);
				return cachedOperationMetaData;
			}
			cacheFileOperationTime.MostRecentLoggedTime = DateTime.Now;
			SPAuditLog.SetCachedOperationMetaData(ref cachedOperationMetaData, SPAuditLog.GetExtendedOperationName(operation), true, true);
			cachedOperationMetaData.cacheFileOperationTime = cacheFileOperationTime;
			ULS.SendTraceTag(23634244U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "GetAccessedOperationCachedMetadata: Log Extended for Operation: {0} with MostRecentLogTime {1}, BoundingWindowTimeStart {2} ", new object[]
			{
				operation.FastToString(),
				cachedOperationMetaData.cacheFileOperationTime.MostRecentLoggedTime.ToString(),
				cachedOperationMetaData.cacheFileOperationTime.BoundingWindowTimeStart.ToString()
			});
			return cachedOperationMetaData;
		}

		// Token: 0x0600219B RID: 8603 RVA: 0x001DC168 File Offset: 0x001DA368
		private static SPAuditLog.CachedOperationMetaData GetFileModifiedCachedMetadata(object cachedObject, string cacheEntryKey)
		{
			SharePointAuditOperation sharePointAuditOperation = SharePointAuditOperation.FileModified;
			SPAuditLog.CachedOperationMetaData cachedOperationMetaData = new SPAuditLog.CachedOperationMetaData();
			if (cachedObject == null)
			{
				cachedOperationMetaData.cacheFileOperationTime = new SPAuditLog.CacheFileOperationTime();
				SPAuditLog.SetRollingWindowCurrent(ref cachedOperationMetaData.cacheFileOperationTime);
				SPAuditLog.SetCachedOperationMetaData(ref cachedOperationMetaData, sharePointAuditOperation, true, true);
				ULS.SendTraceTag(23634245U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "GetFileModifiedCachedMetadata: Cache miss, update cache for Operation: {0} with MostRecentLogTime {1}, BoundingWindowTimeStart {2} ", new object[]
				{
					sharePointAuditOperation.FastToString(),
					cachedOperationMetaData.cacheFileOperationTime.MostRecentLoggedTime.ToString(),
					cachedOperationMetaData.cacheFileOperationTime.BoundingWindowTimeStart.ToString()
				});
				return cachedOperationMetaData;
			}
			SPAuditLog.CacheFileOperationTime cacheFileOperationTime = (SPAuditLog.CacheFileOperationTime)cachedObject;
			if ((long)DateTime.Now.Subtract(cacheFileOperationTime.BoundingWindowTimeStart).Minutes > 180L)
			{
				ULS.SendTraceTag(23634246U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "GetFileModifiedCachedMetadata: Bounding window expire for Operation: {0} BoundingWindowTimeStart {1} ", new object[]
				{
					sharePointAuditOperation.FastToString(),
					cacheFileOperationTime.BoundingWindowTimeStart.ToString()
				});
				SPAuditLog.SetRollingWindowCurrent(ref cacheFileOperationTime);
				SPAuditLog.SetCachedOperationMetaData(ref cachedOperationMetaData, sharePointAuditOperation, true, true);
				return cachedOperationMetaData;
			}
			cacheFileOperationTime.MostRecentLoggedTime = DateTime.Now;
			SPAuditLog.SetCachedOperationMetaData(ref cachedOperationMetaData, SPAuditLog.GetExtendedOperationName(sharePointAuditOperation), true, true);
			cachedOperationMetaData.cacheFileOperationTime = cacheFileOperationTime;
			ULS.SendTraceTag(23634247U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "GetFileModifiedCachedMetadata: Log Extended for Operation: {0} with MostRecentLogTime {1}, BoundingWindowTimeStart {2} ", new object[]
			{
				sharePointAuditOperation.FastToString(),
				cachedOperationMetaData.cacheFileOperationTime.MostRecentLoggedTime.ToString(),
				cachedOperationMetaData.cacheFileOperationTime.BoundingWindowTimeStart.ToString()
			});
			return cachedOperationMetaData;
		}

		// Token: 0x0600219C RID: 8604 RVA: 0x001DC314 File Offset: 0x001DA514
		private static SharePointAuditOperation GetExtendedOperationName(SharePointAuditOperation operation)
		{
			if (operation == SharePointAuditOperation.FileModified)
			{
				return SharePointAuditOperation.FileModifiedExtended;
			}
			if (operation == SharePointAuditOperation.FileAccessed)
			{
				return SharePointAuditOperation.FileAccessedExtended;
			}
			if (operation != SharePointAuditOperation.PageViewed)
			{
				return operation;
			}
			return SharePointAuditOperation.PageViewedExtended;
		}

		// Token: 0x0600219D RID: 8605 RVA: 0x001DC34A File Offset: 0x001DA54A
		private static void SetCachedOperationMetaData(ref SPAuditLog.CachedOperationMetaData cachedOperationMetaData, SharePointAuditOperation operation, bool bShouldLog, bool bShaouldUpdateCache)
		{
			if (cachedOperationMetaData == null)
			{
				cachedOperationMetaData = new SPAuditLog.CachedOperationMetaData();
			}
			cachedOperationMetaData.ShouldLogEvent = bShouldLog;
			cachedOperationMetaData.Operation = operation;
			cachedOperationMetaData.ShouldUpdateCache = bShaouldUpdateCache;
		}

		// Token: 0x0600219E RID: 8606 RVA: 0x001DC36F File Offset: 0x001DA56F
		private static void SetRollingWindowCurrent(ref SPAuditLog.CacheFileOperationTime cacheFileOperationTime)
		{
			if (cacheFileOperationTime == null)
			{
				cacheFileOperationTime = new SPAuditLog.CacheFileOperationTime();
			}
			cacheFileOperationTime.MostRecentLoggedTime = DateTime.Now;
			cacheFileOperationTime.BoundingWindowTimeStart = DateTime.Now;
		}

		// Token: 0x0600219F RID: 8607 RVA: 0x001DC394 File Offset: 0x001DA594
		private static string GetPageViewedCacheKey(string cacheEntryKey, SharePointAuditOperation operation)
		{
			if (cacheEntryKey.Contains(operation.FastToString()))
			{
				return cacheEntryKey.Replace(operation.FastToString(), SharePointAuditOperation.PageViewed.FastToString());
			}
			return string.Empty;
		}

		// Token: 0x060021A0 RID: 8608 RVA: 0x001DC3C0 File Offset: 0x001DA5C0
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
			global::System.Web.HttpContext httpContext = global::System.Web.HttpContext.Current;
			if (httpContext != null && httpContext.Request != null)
			{
				text = httpContext.Request.Headers["MS-FD-CLIENTIP"];
				text2 = httpContext.Request.Headers["MS-FD-CLIENTACTION"];
				text3 = httpContext.Request.Headers["X-RequestStats"];
			}
			if (text != null || text2 != null)
			{
				if (SPAuditLog.previewSvcUserAgentsRegex.IsMatch(auditData.UserAgent))
				{
					ULS.SendTraceTag(23900752U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPAuditLog.AlterAuditingBasedOnHeaders - MS-FD-CLIENTIP: {0}; MS-FD-CLIENTACTION: {1}; UserAgent: {2}", new object[]
					{
						(text != null) ? SPAuditLog.FormatForPIIScrub(text) : string.Empty,
						text2 ?? string.Empty,
						auditData.UserAgent
					});
					if (!string.IsNullOrWhiteSpace(text2))
					{
						string text4 = text2.ToLowerInvariant();
						if (text4.Equals("systemanalysis", StringComparison.InvariantCultureIgnoreCase))
						{
							SPAppRequestContext spappRequestContext = SPAppRequestContext.PeekCurrent();
							if (spappRequestContext != null && !string.IsNullOrEmpty(spappRequestContext.ClientId) && spappRequestContext.ClientId.Equals(SPAuditLog.MediaTAServiceAppPrincipalId))
							{
								shouldSkipAuditing = true;
								return;
							}
							ULS.SendTraceTag(24699735U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "SPAuditLog.AlterAuditingBasedOnHeaders - {0}", new object[] { (spappRequestContext == null) ? "SPAppRequestContext is null" : ("SystemAnalyis header value sent by unknown app: " + spappRequestContext.ClientId) });
						}
						else if (SPAuditLog.mapClientActionToOperation.ContainsKey(text4))
						{
							auditData.Operation = SPAuditLog.mapClientActionToOperation[text4];
						}
					}
					if (!string.IsNullOrWhiteSpace(text))
					{
						auditData.ClientIP = text;
					}
				}
				else
				{
					ULS.SendTraceTag(24383584U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "SPAuditLog.AlterAuditingBasedOnHeaders - Override headers set from unknown agents. MS-FD-CLIENTIP: {0}; MS-FD-CLIENTACTION: {1}; UserAgent: {2}", new object[]
					{
						(text != null) ? SPAuditLog.FormatForPIIScrub(text) : string.Empty,
						text2 ?? string.Empty,
						auditData.UserAgent
					});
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
					properties.Add("AutoCreate", new KeyValuePair<bool, string>(false, "True"));
				}
				if (!properties.ContainsKey("AutoSave") && text3.ToLowerInvariant().Contains("autosave"))
				{
					properties.Add("AutoSave", new KeyValuePair<bool, string>(false, "True"));
				}
			}
			properties.Remove("RequestStats");
		}

		// Token: 0x060021A1 RID: 8609 RVA: 0x001DC650 File Offset: 0x001DA850
		private static void AddAlternateEventId(ref Dictionary<string, KeyValuePair<bool, string>> properties)
		{
			if (!SPKillSwitch.IsActivated(SPAuditLog.AlternateEventIdKillSwitch, "2018/03/06", "AlternateEventIdKillSwitch"))
			{
				if (properties == null)
				{
					properties = new Dictionary<string, KeyValuePair<bool, string>>();
				}
				properties["AlternateEventID"] = new KeyValuePair<bool, string>(false, Guid.NewGuid().ToString());
			}
		}

		// Token: 0x040016C1 RID: 5825
		internal const string FileOpAVDetailsKey = "AVDetails";

		// Token: 0x040016C2 RID: 5826
		private const uint BoundingWindowTime = 180U;

		// Token: 0x040016C3 RID: 5827
		private const uint RollingWindowTime = 5U;

		// Token: 0x040016C4 RID: 5828
		private static readonly Guid zeroOrgId = Guid.Empty;

		// Token: 0x040016C5 RID: 5829
		private static readonly string SharePointDomainLikeLoginPrefix = "SHAREPOINT\\";

		// Token: 0x040016C6 RID: 5830
		private static readonly Guid SPSequenceNumberAgentRefactorKillswitch = new Guid("ad324ff0-25a9-4360-aaa7-32e23e1a6632");

		// Token: 0x040016C7 RID: 5831
		private static readonly Guid CoalesceAuditLogKillSwitchV2 = new Guid("0EACF4F2-1E15-4620-86CE-9FF523A84A04");

		// Token: 0x040016C8 RID: 5832
		internal static readonly Guid WebUrlInAuditRecordKillSwitch = new Guid("6405F149-9BE2-4129-B6E2-A60C42831FFF");

		// Token: 0x040016C9 RID: 5833
		private static readonly Guid killSwitchInteropForNativeActivityPipeline = new Guid("473DBF27-6ACE-40BE-AB7E-2A1D6991A1AF");

		// Token: 0x040016CA RID: 5834
		private static readonly Guid DontSuppressDeleteEventsFromSystem = new Guid("dccd8869-a6a9-488a-a729-9a5fae78065d");

		// Token: 0x040016CB RID: 5835
		internal static readonly Guid CorrelationIdAndInferredUserTypeInAuditRecordKillSwitch = new Guid("6F7C1E03-944D-46E3-BBB5-7DEB4B4DCFE1");

		// Token: 0x040016CC RID: 5836
		internal static readonly Guid AlternateEventIdKillSwitch = new Guid("D017D9DA-938E-4082-9939-A41285F1EF35");

		// Token: 0x040016CD RID: 5837
		private static readonly string MediaTAServiceAppPrincipalId = "944f0bd1-117b-4b1c-af26-804ed95e767e";

		// Token: 0x040016CE RID: 5838
		private static HashSet<string> cacheEnabledOperations = new HashSet<string>
		{
			SharePointAuditOperation.FileAccessed.FastToString(),
			SharePointAuditOperation.PageViewed.FastToString(),
			SharePointAuditOperation.FileModified.FastToString(),
			SharePointAuditOperation.NewsPageViewSignaled.FastToString(),
			SharePointAuditOperation.ClientViewSignaled.FastToString()
		};

		// Token: 0x040016CF RID: 5839
		private static HashSet<string> SystemProcessAllowedAuditTypes = new HashSet<string>
		{
			SharePointAuditOperation.FileDeleted.FastToString(),
			SharePointAuditOperation.FolderDeleted.FastToString(),
			SharePointAuditOperation.SiteDeleted.FastToString(),
			SharePointAuditOperation.FileVersionDeleted.FastToString(),
			SharePointAuditOperation.FileVersionsAllDeleted.FastToString()
		};

		// Token: 0x040016D0 RID: 5840
		private static HashSet<string> noisyFolderSuppressedExt = new HashSet<string>
		{
			"css", "js", "xsl", "png", "jpg", "jpeg", "themedcss", "themedpng", "themedjpg", "themedgif",
			"gif", "spcolor", "sptheme", "spfont", "woff", "ico", "bmp", "svg", "master", "webpart",
			"tif", "preview"
		};

		// Token: 0x040016D1 RID: 5841
		private static readonly string ReferrerURLKeyInProperties = "ReferrerURL";

		// Token: 0x040016D2 RID: 5842
		public static readonly string[] FileOperationPropertyKeys = new string[] { "DocumentId", "SiteId", "WebTemplateId", "ParentFolderName", "Type", "WebId", "ContentDbId", "WebUrl", "InferredUserType" };

		// Token: 0x040016D3 RID: 5843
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

		// Token: 0x040016D4 RID: 5844
		internal static readonly Dictionary<string, string> mapClientActionToOperation = new Dictionary<string, string>
		{
			{ "preview", "FilePreviewed" },
			{ "view", "FileAccessed" },
			{ "download", "FileDownloaded" }
		};

		// Token: 0x040016D5 RID: 5845
		internal static readonly Regex previewSvcUserAgentsRegex = new Regex("^((onedrivempc|onedrivemeta|odmta).*|OfficePPTCA$|OfficePPTWRS$|OfficeWordWRS$)", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

		// Token: 0x040016D6 RID: 5846
		private static readonly string Extended = "ext";

		// Token: 0x040016D7 RID: 5847
		[ThreadStatic]
		private static bool s_suppressActivityLogging;

		// Token: 0x040016D8 RID: 5848
		[ThreadStatic]
		private static string s_suppressActivityLoggingObjectId;

		// Token: 0x040016D9 RID: 5849
		[ThreadStatic]
		private static SPAuditSuppressionFlags s_suppressActivityLoggingFlags;

		// Token: 0x040016DA RID: 5850
		[ThreadStatic]
		private static UserType s_auditOverwriteUserScopeUserType = UserType.Regular;

		// Token: 0x040016DB RID: 5851
		[ThreadStatic]
		private static string s_AuditOverwriteUserScopeUserSid;

		// Token: 0x040016DC RID: 5852
		[ThreadStatic]
		private static string s_auditOverwriteUserScopeUserName;

		// Token: 0x040016DD RID: 5853
		[ThreadStatic]
		private static string s_auditOverwriteUserScopeSubscriptionId;

		// Token: 0x040016DE RID: 5854
		private static string[] noisyFolders = new string[] { "Style library", "siteassets", "site assets", "_catalogs/masterpage", "_catalogs/theme" };

		// Token: 0x020002A4 RID: 676
		internal class CachedOperationMetaData
		{
			// Token: 0x040016DF RID: 5855
			public SharePointAuditOperation Operation;

			// Token: 0x040016E0 RID: 5856
			public bool ShouldLogEvent;

			// Token: 0x040016E1 RID: 5857
			public bool ShouldUpdateCache;

			// Token: 0x040016E2 RID: 5858
			public SPAuditLog.CacheFileOperationTime cacheFileOperationTime;
		}

		// Token: 0x020002A5 RID: 677
		[Serializable]
		internal class CacheFileOperationTime
		{
			// Token: 0x17000854 RID: 2132
			// (get) Token: 0x060021A4 RID: 8612 RVA: 0x001DCA93 File Offset: 0x001DAC93
			// (set) Token: 0x060021A5 RID: 8613 RVA: 0x001DCA9B File Offset: 0x001DAC9B
			public DateTime BoundingWindowTimeStart { get; set; }

			// Token: 0x17000855 RID: 2133
			// (get) Token: 0x060021A6 RID: 8614 RVA: 0x001DCAA4 File Offset: 0x001DACA4
			// (set) Token: 0x060021A7 RID: 8615 RVA: 0x001DCAAC File Offset: 0x001DACAC
			public DateTime MostRecentLoggedTime { get; set; }
		}

		// Token: 0x020002A6 RID: 678
		internal sealed class SuppressActivityLoggingScope : IDisposable
		{
			// Token: 0x060021A9 RID: 8617 RVA: 0x001DCABD File Offset: 0x001DACBD
			internal static SPAuditLog.SuppressActivityLoggingScope CreateGlobalSuppression()
			{
				if (SPFarm.CheckFlag(ServerDebugFlags.DisableSuppressActivityLogging))
				{
					return null;
				}
				if (SPAuditLog.ShouldSuppressActivityLogging)
				{
					return null;
				}
				return new SPAuditLog.SuppressActivityLoggingScope();
			}

			// Token: 0x060021AA RID: 8618 RVA: 0x001DCADC File Offset: 0x001DACDC
			internal static SPAuditLog.SuppressActivityLoggingScope CreateTargetedSuppression(string objectId)
			{
				if (SPFarm.CheckFlag(ServerDebugFlags.DisableSuppressActivityLogging))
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
				if (SPAuditLog.ShouldSuppressActivityLogging || !string.IsNullOrEmpty(SPAuditLog.SuppressActivityLoggingObjectId))
				{
					ULS.SendTraceTag(17647766U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "CreateTargetedSuppression: There is already a supression scope set on the thread. Global: '{0}'. ObjectId: '{1}'. Flags: '{2}'.", new object[]
					{
						SPAuditLog.s_suppressActivityLogging,
						SPAuditLog.s_suppressActivityLoggingObjectId,
						SPAuditLog.s_suppressActivityLoggingFlags
					});
					return null;
				}
				return new SPAuditLog.SuppressActivityLoggingScope(objectId);
			}

			// Token: 0x060021AB RID: 8619 RVA: 0x001DCB74 File Offset: 0x001DAD74
			internal static SPAuditLog.SuppressActivityLoggingScope CreateTargetedSuppression(SPAuditSuppressionFlags flags, ExpFeatureId? globalflightToCheck = null)
			{
				if (SPFarm.CheckFlag(ServerDebugFlags.DisableSuppressActivityLogging))
				{
					return null;
				}
				if (globalflightToCheck != null && !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(globalflightToCheck.Value))
				{
					return null;
				}
				if (flags == SPAuditSuppressionFlags.None)
				{
					return null;
				}
				if (SPAuditLog.ShouldSuppressActivityLogging)
				{
					ULS.SendTraceTag(17647767U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "CreateTargetedSuppression: Global suppression scope is enabled, will not create a new scope. Global: '{0}'. ObjectId: '{1}'. Flags: '{2}'.", new object[]
					{
						SPAuditLog.s_suppressActivityLogging,
						SPAuditLog.s_suppressActivityLoggingObjectId,
						SPAuditLog.s_suppressActivityLoggingFlags
					});
					return null;
				}
				if (SPAuditLog.SuppressActivityLoggingFlags != SPAuditSuppressionFlags.None)
				{
					flags |= SPAuditLog.SuppressActivityLoggingFlags;
				}
				return new SPAuditLog.SuppressActivityLoggingScope(flags);
			}

			// Token: 0x060021AC RID: 8620 RVA: 0x001DCC0C File Offset: 0x001DAE0C
			private SuppressActivityLoggingScope()
			{
				this.SavePreviousState();
				SPAuditLog.s_suppressActivityLogging = true;
			}

			// Token: 0x060021AD RID: 8621 RVA: 0x001DCC20 File Offset: 0x001DAE20
			private SuppressActivityLoggingScope(string objectId)
			{
				if (string.IsNullOrEmpty(objectId))
				{
					ULS.SendTraceTag(17647768U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SuppressActivityLoggingScope: ObjectId is null/empty.");
					throw new ArgumentNullException("objectId");
				}
				this.SavePreviousState();
				SPAuditLog.s_suppressActivityLoggingObjectId = objectId;
			}

			// Token: 0x060021AE RID: 8622 RVA: 0x001DCC5D File Offset: 0x001DAE5D
			private SuppressActivityLoggingScope(SPAuditSuppressionFlags flags)
			{
				if (flags == SPAuditSuppressionFlags.None)
				{
					ULS.SendTraceTag(17647769U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SuppressActivityLoggingScope: Invalid flags.");
					throw new ArgumentNullException("flags");
				}
				this.SavePreviousState();
				SPAuditLog.s_suppressActivityLoggingFlags = flags;
			}

			// Token: 0x060021AF RID: 8623 RVA: 0x001DCC95 File Offset: 0x001DAE95
			private void SavePreviousState()
			{
				this.m_previousValue = SPAuditLog.ShouldSuppressActivityLogging;
				this.m_previousObjectId = SPAuditLog.SuppressActivityLoggingObjectId;
				this.m_previousFlags = SPAuditLog.SuppressActivityLoggingFlags;
			}

			// Token: 0x060021B0 RID: 8624 RVA: 0x001DCCB8 File Offset: 0x001DAEB8
			private void RestorePreviousState()
			{
				SPAuditLog.s_suppressActivityLogging = this.m_previousValue;
				SPAuditLog.s_suppressActivityLoggingObjectId = this.m_previousObjectId;
				SPAuditLog.s_suppressActivityLoggingFlags = this.m_previousFlags;
			}

			// Token: 0x060021B1 RID: 8625 RVA: 0x001DCCDB File Offset: 0x001DAEDB
			public void Dispose()
			{
				if (this.m_disposed)
				{
					return;
				}
				this.RestorePreviousState();
				this.m_disposed = true;
				GC.SuppressFinalize(this);
			}

			// Token: 0x040016E5 RID: 5861
			private bool m_previousValue;

			// Token: 0x040016E6 RID: 5862
			private string m_previousObjectId;

			// Token: 0x040016E7 RID: 5863
			private SPAuditSuppressionFlags m_previousFlags;

			// Token: 0x040016E8 RID: 5864
			private bool m_disposed;
		}

		// Token: 0x020002A7 RID: 679
		internal sealed class AuditOverwriteUserScope : IDisposable
		{
			// Token: 0x060021B2 RID: 8626 RVA: 0x001DCCFC File Offset: 0x001DAEFC
			internal static SPAuditLog.AuditOverwriteUserScope CreateAuditOverwriteUserScope(string overwriteUserName, string overwriteUserSId, UserType userType, string overwriteSubscriptionId)
			{
				if (!string.IsNullOrEmpty(SPAuditLog.AuditOverwriteUserScopeUserSid))
				{
					ULS.SendTraceTag(19280736U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "CreateAuditOverwriteUserScope: There is already a policy audit scope set on the thread.  AuditOverwriteUserScopeUserSid: '{0}'.", new object[] { SPAuditLog.s_AuditOverwriteUserScopeUserSid });
					return null;
				}
				Guid empty = Guid.Empty;
				if (string.IsNullOrEmpty(overwriteUserSId) || string.IsNullOrEmpty(overwriteUserName))
				{
					ULS.SendTraceTag(19280737U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "CreateAuditOverwriteUserScope: Invalide or empty overwriteUserSId or overwriteUserName");
					return null;
				}
				return new SPAuditLog.AuditOverwriteUserScope(overwriteUserName, overwriteUserSId, userType, overwriteSubscriptionId);
			}

			// Token: 0x060021B3 RID: 8627 RVA: 0x001DCD74 File Offset: 0x001DAF74
			private AuditOverwriteUserScope(string overwriteUserName, string overwriteUserSId, UserType userType, string overwriteSubscriptionId)
			{
				SPAuditLog.s_AuditOverwriteUserScopeUserSid = overwriteUserSId;
				SPAuditLog.s_auditOverwriteUserScopeUserName = overwriteUserName;
				SPAuditLog.s_auditOverwriteUserScopeUserType = userType;
				SPAuditLog.s_auditOverwriteUserScopeSubscriptionId = overwriteSubscriptionId;
			}

			// Token: 0x060021B4 RID: 8628 RVA: 0x001DCD95 File Offset: 0x001DAF95
			public void Dispose()
			{
				if (this.m_disposed)
				{
					return;
				}
				SPAuditLog.s_AuditOverwriteUserScopeUserSid = null;
				SPAuditLog.s_auditOverwriteUserScopeUserName = null;
				SPAuditLog.s_auditOverwriteUserScopeUserType = UserType.Regular;
				SPAuditLog.s_auditOverwriteUserScopeSubscriptionId = null;
				this.m_disposed = true;
				GC.SuppressFinalize(this);
			}

			// Token: 0x040016E9 RID: 5865
			private bool m_disposed;
		}
	}
}
