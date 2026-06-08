using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using Cil.Events.SharepointOnline.Activity;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Instrumentation.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint
{
	// Token: 0x0200029D RID: 669
	[DataContract]
	public class SharePointSharingOperationAuditRecord : SharePointAuditRecord
	{
		// Token: 0x06002133 RID: 8499 RVA: 0x001D9840 File Offset: 0x001D7A40
		internal void SetTargetUserOrGroup(AffectedPrincipal principal)
		{
			if (principal == null)
			{
				return;
			}
			this.TargetUserOrGroupName = string.Empty;
			this.TargetUserOrGroupType = principal.Type.ToString();
			if (!string.IsNullOrEmpty(principal.LoginName))
			{
				this.TargetUserOrGroupName = principal.LoginName;
				try
				{
					if (!string.Equals("<Name not available>", principal.LoginName, StringComparison.Ordinal) && SPClaimEncodingManager.IsEncodedClaim(principal.LoginName))
					{
						this.TargetUserOrGroupName = base.ConvertSpLoginToUserId(principal.LoginName);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17326210U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SetTargetUserOrGroup: Failed to decode claim. Value: '{0}'. Exception: '{1}'.", new object[]
					{
						principal.LoginName,
						ex.ToString()
					});
				}
			}
		}

		// Token: 0x06002134 RID: 8500 RVA: 0x001D9904 File Offset: 0x001D7B04
		internal static void WriteItem(SharePointAuditOperation operation, SPSecurableObject target, SPPrincipal affectedPrincipal, SPAuditContext context = null)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			if (affectedPrincipal == null)
			{
				ULS.SendTraceTag(17326211U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "WriteItem: AffectedPrincipal is null for operation: '{0}'.", new object[] { operation });
				return;
			}
			try
			{
				IEnumerable<AffectedPrincipal> enumerable = new List<AffectedPrincipal>
				{
					new AffectedPrincipal(affectedPrincipal)
				};
				SharePointSharingOperationAuditRecord.WriteItem(operation, target, enumerable, context, true, default(Guid));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17326212U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "WriteItem: Unexpected exception encountered. Operation: '{0}'. Exception: '{1}'.", new object[]
				{
					operation,
					ex.ToString()
				});
			}
		}

		// Token: 0x06002135 RID: 8501 RVA: 0x001D99B8 File Offset: 0x001D7BB8
		internal static void WriteItem(SharePointAuditOperation operation, SPSecurableObject target, AffectedPrincipal affectedPrincipal, SPAuditContext context = null)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			if (affectedPrincipal == null)
			{
				ULS.SendTraceTag(17326213U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "WriteItem: affectedPrincipal is null for operation: '{0}'.", new object[] { operation });
				return;
			}
			try
			{
				IEnumerable<AffectedPrincipal> enumerable = new List<AffectedPrincipal> { affectedPrincipal };
				SharePointSharingOperationAuditRecord.WriteItem(operation, target, enumerable, context, true, default(Guid));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17326214U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "WriteItem: Unexpected exception encountered. Operation: '{0}'. Exception: '{1}'.", new object[]
				{
					operation,
					ex.ToString()
				});
			}
		}

		// Token: 0x06002136 RID: 8502 RVA: 0x001D9A64 File Offset: 0x001D7C64
		internal static void WriteItem(SharePointAuditOperation operation, SPSecurableObject target, IEnumerable<AffectedPrincipal> affectedPrincipals, SPAuditContext context = null, bool ignoreSystemAccount = true, Guid shareID = default(Guid))
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			if (target == null)
			{
				ULS.SendTraceTag(17326215U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "WriteItem: target is null. OperationType: '{0}'.", new object[] { operation });
				return;
			}
			SPListItem splistItem = null;
			SPList splist = null;
			SPWeb spweb = null;
			string empty = string.Empty;
			string empty2 = string.Empty;
			ItemType itemType;
			if (!target.TryParseForLogging(out spweb, out splist, out splistItem, out empty, out empty2, out itemType) || spweb == null)
			{
				ULS.SendTraceTag(17326217U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "WriteItem: Failed to parse SPSecurableObject. Type: '{0}'.", new object[] { target.GetType() });
				return;
			}
			ULS.SendTraceTag(18112707U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SharePointSharingOperationAuditRecord.WriteItem: Begin. Operation: '{0}'. ItemType: '{1}'. Url: '<name>{2}</name>'.", new object[]
			{
				operation.FastToString(),
				itemType,
				empty
			});
			Guid guid = Guid.Empty;
			Guid guid2 = Guid.Empty;
			Guid guid3 = Guid.Empty;
			Guid guid4 = Guid.Empty;
			Guid guid5 = Guid.Empty;
			Guid guid6 = Guid.Empty;
			int num = 0;
			if (spweb.Site != null)
			{
				guid = spweb.Site.ID;
				num = spweb.WebTemplateId;
				guid2 = spweb.ID;
				guid5 = spweb.Site.ContentDatabaseId;
				if ((itemType == Microsoft.Office.Audit.Schema.SharePoint.ItemType.File || itemType == Microsoft.Office.Audit.Schema.SharePoint.ItemType.Folder) && splistItem != null)
				{
					guid4 = splistItem.UniqueId;
				}
				if (spweb.Site.SiteSubscription != null && null != spweb.Site.SiteSubscription.Id)
				{
					guid3 = spweb.Site.SiteSubscription.Id.Id;
				}
			}
			if (splist != null)
			{
				guid6 = splist.ID;
			}
			if (context != null && !string.IsNullOrEmpty(context.CurrentUserName))
			{
				ULS.SendTraceTag(17672281U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SPAuditData.WriteItem: Current username was explicitly specified: '<name>{0}</name>'", new object[] { context.CurrentUserName });
			}
			else
			{
				if (context == null)
				{
					context = new SPAuditContext();
				}
				context.SetCurrentUserFromWeb(spweb, ignoreSystemAccount);
			}
			Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
			if (Guid.Empty != guid4)
			{
				dictionary.Add(SPAuditLog.FileOperationPropertyKeys[0], new KeyValuePair<bool, string>(false, guid4.ToString()));
			}
			if (Guid.Empty != guid)
			{
				dictionary.Add(SPAuditLog.FileOperationPropertyKeys[1], new KeyValuePair<bool, string>(false, guid.ToString()));
			}
			if (num != 0)
			{
				dictionary.Add(SPAuditLog.FileOperationPropertyKeys[2], new KeyValuePair<bool, string>(false, num.ToString()));
			}
			if (Guid.Empty != guid2)
			{
				dictionary.Add(SPAuditLog.FileOperationPropertyKeys[5], new KeyValuePair<bool, string>(false, guid2.ToString()));
			}
			if (Guid.Empty != guid5)
			{
				dictionary.Add(SPAuditLog.FileOperationPropertyKeys[6], new KeyValuePair<bool, string>(false, guid5.ToString()));
			}
			if (spweb != null && spweb.Url != null && !SPKillSwitch.IsActivated(SPAuditLog.WebUrlInAuditRecordKillSwitch, "2017/10/17", "WebUrlInAuditRecordKillSwitch"))
			{
				Uri uri = new Uri(spweb.Url.EndsWith("/") ? spweb.Url : (spweb.Url + "/"));
				dictionary.Add(SPAuditLog.FileOperationPropertyKeys[7], new KeyValuePair<bool, string>(true, uri.ToString()));
			}
			string text = null;
			if (splistItem != null)
			{
				text = splistItem.Url;
			}
			else if (splist != null)
			{
				text = splist.Title;
			}
			if (affectedPrincipals != null)
			{
				using (IEnumerator<AffectedPrincipal> enumerator = affectedPrincipals.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						AffectedPrincipal affectedPrincipal = enumerator.Current;
						if (affectedPrincipal == null)
						{
							ULS.SendTraceTag(17326218U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "WriteItem: Encountered a null object inside affectedPrincipals list. Operation: '{0}'.", new object[] { operation });
						}
						else
						{
							SharePointSharingOperationAuditRecord.WriteItem(operation, itemType, empty, affectedPrincipal, context, guid, guid3, guid2, guid4, guid6, shareID, spweb.Url, text, dictionary);
						}
					}
					return;
				}
			}
			SharePointSharingOperationAuditRecord.WriteItem(operation, itemType, empty, null, context, guid, guid3, guid2, guid4, guid6, shareID, spweb.Url, text, dictionary);
		}

		// Token: 0x06002137 RID: 8503 RVA: 0x001D9E5C File Offset: 0x001D805C
		internal static void FillInActivityRecord(ActivityEvent activityEvent, SharePointSharingOperationAuditRecord sharePointSharingOperationAuditRecord)
		{
			if (sharePointSharingOperationAuditRecord == null)
			{
				return;
			}
			SharingOperationActivityRecord sharingOperationActivityRecord = activityEvent.SerializedData as SharingOperationActivityRecord;
			if (sharingOperationActivityRecord == null)
			{
				return;
			}
			sharingOperationActivityRecord.CustomEvent = sharePointSharingOperationAuditRecord.CustomEvent ?? string.Empty;
			sharingOperationActivityRecord.EventData = sharePointSharingOperationAuditRecord.EventData ?? string.Empty;
			sharingOperationActivityRecord.ModifiedProperties = JsonConvert.SerializeObject(sharePointSharingOperationAuditRecord.ModifiedProperties);
			sharingOperationActivityRecord.TargetUserOrGroupName = sharePointSharingOperationAuditRecord.TargetUserOrGroupName ?? string.Empty;
			sharingOperationActivityRecord.TargetUserOrGroupType = sharePointSharingOperationAuditRecord.TargetUserOrGroupType ?? string.Empty;
			sharingOperationActivityRecord.SiteUrl = sharePointSharingOperationAuditRecord.SiteUrl ?? string.Empty;
			sharingOperationActivityRecord.SourceRelativeUrl = sharePointSharingOperationAuditRecord.SourceRelativeUrl ?? string.Empty;
			sharingOperationActivityRecord.SourceFileName = sharePointSharingOperationAuditRecord.SourceFileName ?? string.Empty;
			sharingOperationActivityRecord.SourceFileExtension = sharePointSharingOperationAuditRecord.SourceFileExtension ?? string.Empty;
			SharingOperationEvent sharingOperationEvent = activityEvent as SharingOperationEvent;
			if (sharingOperationEvent != null)
			{
				sharingOperationEvent.NormalizedFileExtension = ActivityEventHelper.GetNormalizedFileExtension(sharingOperationActivityRecord.SourceFileExtension);
			}
		}

		// Token: 0x06002138 RID: 8504 RVA: 0x001D9F5C File Offset: 0x001D815C
		private static void WriteItem(SharePointAuditOperation operation, ItemType affectedResourceType, string affectedResourceUrl, AffectedPrincipal affectedPrincipal, SPAuditContext context = null, Guid siteId = default(Guid), Guid siteSubscriptionId = default(Guid), Guid webId = default(Guid), Guid listItemUniqueId = default(Guid), Guid listId = default(Guid), Guid shareId = default(Guid), string siteUrl = null, string relativeUrl = null, Dictionary<string, KeyValuePair<bool, string>> additionalProperties = null)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			try
			{
				SharePointSharingOperationAuditRecord sharePointSharingOperationAuditRecord = new SharePointSharingOperationAuditRecord
				{
					Operation = operation.FastToString(),
					ItemType = affectedResourceType.ToString(),
					ObjectId = affectedResourceUrl
				};
				if (Guid.Empty != siteId)
				{
					sharePointSharingOperationAuditRecord.Site = new Guid?(siteId);
				}
				if (Guid.Empty != webId)
				{
					sharePointSharingOperationAuditRecord.WebId = new Guid?(webId);
				}
				if (Guid.Empty != listItemUniqueId)
				{
					sharePointSharingOperationAuditRecord.ListItemUniqueId = new Guid?(listItemUniqueId);
				}
				if (Guid.Empty != listId)
				{
					sharePointSharingOperationAuditRecord.ListId = new Guid?(listId);
				}
				if (Guid.Empty != siteSubscriptionId)
				{
					sharePointSharingOperationAuditRecord.SetOrganizationId(siteSubscriptionId);
				}
				if (affectedPrincipal != null && string.Equals("<Name not available>", affectedPrincipal.LoginName, StringComparison.Ordinal) && affectedPrincipal.PrincipalId > 0)
				{
					if (context == null)
					{
						context = new SPAuditContext();
					}
					string text = affectedPrincipal.PrincipalId.ToString(CultureInfo.InvariantCulture);
					context.EventData.Add("Target user or group id", text);
				}
				sharePointSharingOperationAuditRecord.SiteUrl = siteUrl;
				sharePointSharingOperationAuditRecord.SourceRelativeUrl = relativeUrl;
				if (affectedResourceType == Microsoft.Office.Audit.Schema.SharePoint.ItemType.File && !string.IsNullOrEmpty(relativeUrl))
				{
					string urlFileName = SPUtility.GetUrlFileName(relativeUrl);
					string urlLeafExtension = SPUtility.GetUrlLeafExtension(urlFileName);
					sharePointSharingOperationAuditRecord.SourceFileName = urlFileName;
					sharePointSharingOperationAuditRecord.SourceFileExtension = urlLeafExtension;
				}
				sharePointSharingOperationAuditRecord.UniqueSharingId = shareId.ToString();
				if (context != null)
				{
					context.SetData(sharePointSharingOperationAuditRecord);
				}
				if (affectedPrincipal != null)
				{
					sharePointSharingOperationAuditRecord.SetTargetUserOrGroup(affectedPrincipal);
				}
				SPAuditLog.WriteAudit(sharePointSharingOperationAuditRecord, additionalProperties);
				if (Guid.Empty == sharePointSharingOperationAuditRecord.OrganizationId || string.IsNullOrEmpty(sharePointSharingOperationAuditRecord.UserId) || string.IsNullOrEmpty(sharePointSharingOperationAuditRecord.UserKey))
				{
					ULS.SendTraceTag(17326219U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "SharingAudit WriteItem : Had some invalid parameters: Operation='{0}', Login='{1}', UserKey='{2}', OrgId='{3}'.", new object[] { operation, sharePointSharingOperationAuditRecord.UserId, sharePointSharingOperationAuditRecord.UserKey, sharePointSharingOperationAuditRecord.OrganizationId });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17326220U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SharingAudit WriteItem failed with exception: {0}", new object[] { ex.Message });
			}
		}

		// Token: 0x06002139 RID: 8505 RVA: 0x001DA1A8 File Offset: 0x001D83A8
		public SharePointSharingOperationAuditRecord()
		{
			base.RecordType = AuditLogRecordType.SharePointSharingOperation;
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x0600213A RID: 8506 RVA: 0x001DA1B8 File Offset: 0x001D83B8
		// (set) Token: 0x0600213B RID: 8507 RVA: 0x001DA1C0 File Offset: 0x001D83C0
		[DataMember(EmitDefaultValue = false, Name = "<TargetUserOrGroupName>")]
		public string TargetUserOrGroupName { get; set; }

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x0600213C RID: 8508 RVA: 0x001DA1C9 File Offset: 0x001D83C9
		// (set) Token: 0x0600213D RID: 8509 RVA: 0x001DA1D1 File Offset: 0x001D83D1
		[DataMember(EmitDefaultValue = false)]
		public string TargetUserOrGroupType { get; set; }

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x0600213E RID: 8510 RVA: 0x001DA1DA File Offset: 0x001D83DA
		// (set) Token: 0x0600213F RID: 8511 RVA: 0x001DA1E2 File Offset: 0x001D83E2
		[DataMember(EmitDefaultValue = false, Name = "<SiteUrl>")]
		public string SiteUrl { get; set; }

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06002140 RID: 8512 RVA: 0x001DA1EB File Offset: 0x001D83EB
		// (set) Token: 0x06002141 RID: 8513 RVA: 0x001DA1F3 File Offset: 0x001D83F3
		[DataMember(EmitDefaultValue = false, Name = "<SourceRelativeUrl>")]
		public string SourceRelativeUrl { get; set; }

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06002142 RID: 8514 RVA: 0x001DA1FC File Offset: 0x001D83FC
		// (set) Token: 0x06002143 RID: 8515 RVA: 0x001DA204 File Offset: 0x001D8404
		[DataMember(EmitDefaultValue = false, Name = "<SourceFileName>")]
		public string SourceFileName { get; set; }

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06002144 RID: 8516 RVA: 0x001DA20D File Offset: 0x001D840D
		// (set) Token: 0x06002145 RID: 8517 RVA: 0x001DA215 File Offset: 0x001D8415
		[DataMember(EmitDefaultValue = false)]
		public string SourceFileExtension { get; set; }

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06002146 RID: 8518 RVA: 0x001DA21E File Offset: 0x001D841E
		// (set) Token: 0x06002147 RID: 8519 RVA: 0x001DA226 File Offset: 0x001D8426
		[DataMember(EmitDefaultValue = false)]
		public string UniqueSharingId { get; set; }

		// Token: 0x06002148 RID: 8520 RVA: 0x001DA22F File Offset: 0x001D842F
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002149 RID: 8521 RVA: 0x001DA237 File Offset: 0x001D8437
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x0600214A RID: 8522 RVA: 0x001DA23F File Offset: 0x001D843F
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
