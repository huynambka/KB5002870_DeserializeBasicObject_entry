using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint
{
	// Token: 0x0200029B RID: 667
	[DataContract]
	public class SharePointAuditRecord : SharePointBaseAuditRecord
	{
		// Token: 0x06002111 RID: 8465 RVA: 0x001D8B24 File Offset: 0x001D6D24
		internal static void WriteTenantItem(SharePointAuditOperation operation, SPAuditContext context = null)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			ULS.SendTraceTag(18112675U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SharePointAuditRecord.WriteTenantItem: Begin. Operation: '{0}'.", new object[] { operation.FastToString() });
			string empty = string.Empty;
			SharePointAuditRecord.WriteItem(operation, Microsoft.Office.Audit.Schema.SharePoint.ItemType.Tenant, empty, context, default(Guid), default(Guid), default(Guid), default(Guid), default(Guid), null, false);
		}

		// Token: 0x06002112 RID: 8466 RVA: 0x001D8BA4 File Offset: 0x001D6DA4
		internal static void WriteSiteItem(SharePointAuditOperation operation, SPSite site, SPAuditContext context = null, bool ignoreSystemAccount = false)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			if (site == null)
			{
				ULS.SendTraceTag(17647760U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPAuditData.WriteSiteItem: SPSite is null. Operation: '{0}'.", new object[] { operation });
				return;
			}
			try
			{
				ULS.SendTraceTag(18112704U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SharePointAuditRecord.WriteSiteItem: Begin. Operation: '{0}'. Url: '<name>{1}</name>'.", new object[]
				{
					operation.FastToString(),
					site.Url
				});
				string url = site.Url;
				Guid guid = Guid.Empty;
				ItemType itemType = Microsoft.Office.Audit.Schema.SharePoint.ItemType.Site;
				if (context != null && !string.IsNullOrEmpty(context.CurrentUserName))
				{
					ULS.SendTraceTag(17672277U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SPAuditData.WriteSiteItem: Current username was explicitly specified: '<name>{0}</name>'", new object[] { context.CurrentUserName });
				}
				else
				{
					if (context == null)
					{
						context = new SPAuditContext();
					}
					context.SetCurrentUserFromWeb(site.RootWeb, ignoreSystemAccount);
				}
				if (site.SiteSubscription != null && null != site.SiteSubscription.Id)
				{
					guid = site.SiteSubscription.Id.Id;
				}
				Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
				if (site.ID != Guid.Empty)
				{
					dictionary.Add(SPAuditLog.FileOperationPropertyKeys[1], new KeyValuePair<bool, string>(false, site.ID.ToString()));
					dictionary.Add(SPAuditLog.FileOperationPropertyKeys[2], new KeyValuePair<bool, string>(false, Convert.ToString((int)site.RootWebTemplateId)));
				}
				dictionary.Add(SPAuditLog.FileOperationPropertyKeys[6], new KeyValuePair<bool, string>(false, site.ContentDatabaseId.ToString()));
				SharePointAuditRecord.WriteItem(operation, itemType, url, context, site.ID, guid, default(Guid), default(Guid), default(Guid), dictionary, false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17647761U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPAuditData.WriteSiteItem: Operation: '{0}'. Exception encountered: '{1}'.", new object[]
				{
					operation,
					ex.ToString()
				});
			}
		}

		// Token: 0x06002113 RID: 8467 RVA: 0x001D8DB8 File Offset: 0x001D6FB8
		internal static void WriteItem(SharePointAuditOperation operation, SPSecurableObject target, SPAuditContext context = null, bool ignoreSystemAccount = false, string customObjectId = null, ItemType customItemType = Microsoft.Office.Audit.Schema.SharePoint.ItemType.Invalid, Guid customDocumentId = default(Guid), bool isDocumentIdSynthetic = false)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			if (target == null)
			{
				ULS.SendTraceTag(17672278U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "WriteItem: target is null. OperationType: '{0}'.", new object[] { operation });
				return;
			}
			SPListItem splistItem = null;
			SPList splist = null;
			SPWeb spweb = null;
			string text = string.Empty;
			string empty = string.Empty;
			ItemType itemType;
			if (!target.TryParseForLogging(out spweb, out splist, out splistItem, out text, out empty, out itemType) || spweb == null)
			{
				ULS.SendTraceTag(17672279U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "WriteItem: Failed to parse SPSecurableObject. Type: '{0}'.", new object[] { target.GetType() });
				return;
			}
			ULS.SendTraceTag(18112705U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SharePointAuditRecord.WriteItem: Begin. Operation: '{0}'. ItemType: '{1}'. Url: '<name>{2}</name>'.", new object[]
			{
				operation.FastToString(),
				itemType,
				text
			});
			if (!string.IsNullOrEmpty(customObjectId))
			{
				text = customObjectId;
			}
			if (customItemType != Microsoft.Office.Audit.Schema.SharePoint.ItemType.Invalid)
			{
				itemType = customItemType;
			}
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
				if (itemType == Microsoft.Office.Audit.Schema.SharePoint.ItemType.File || (itemType == Microsoft.Office.Audit.Schema.SharePoint.ItemType.Folder && splistItem != null))
				{
					guid4 = splistItem.UniqueId;
				}
				if (spweb.Site.SiteSubscription != null && null != spweb.Site.SiteSubscription.Id)
				{
					guid3 = spweb.Site.SiteSubscription.Id.Id;
				}
			}
			if (itemType == Microsoft.Office.Audit.Schema.SharePoint.ItemType.Page && customDocumentId != Guid.Empty)
			{
				guid4 = customDocumentId;
			}
			if (splist != null)
			{
				guid6 = splist.ID;
			}
			if (context != null && !string.IsNullOrEmpty(context.CurrentUserName))
			{
				ULS.SendTraceTag(17672280U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SPAuditData.WriteItem: Current username was explicitly specified: '<name>{0}</name>'", new object[] { context.CurrentUserName });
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
			SharePointAuditRecord.WriteItem(operation, itemType, text, context, guid, guid3, guid2, guid4, guid6, dictionary, isDocumentIdSynthetic);
		}

		// Token: 0x06002114 RID: 8468 RVA: 0x001D9128 File Offset: 0x001D7328
		public static void WriteItem(SharePointAuditOperation operation, ItemType affectedResourceType, string affectedResourceUrl, SPAuditContext context = null, Guid siteId = default(Guid), Guid siteSubscriptionId = default(Guid), Guid webId = default(Guid), Guid listItemUniqueId = default(Guid), Guid listId = default(Guid), Dictionary<string, KeyValuePair<bool, string>> additionalProperties = null, bool isDocumentIdSynthetic = false)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			try
			{
				ULS.SendTraceTag(18112706U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SharePointAuditRecord.WriteItem: Begin. Operation: '{0}'. ItemType: '{1}'. Url: '<name>{2}</name>'", new object[]
				{
					operation.FastToString(),
					affectedResourceType,
					affectedResourceUrl
				});
				SharePointAuditRecord sharePointAuditRecord = new SharePointAuditRecord
				{
					Operation = operation.FastToString(),
					ItemType = affectedResourceType.ToString(),
					ObjectId = affectedResourceUrl
				};
				if (Guid.Empty != siteId)
				{
					sharePointAuditRecord.Site = new Guid?(siteId);
				}
				if (Guid.Empty != webId)
				{
					sharePointAuditRecord.WebId = new Guid?(webId);
				}
				if (Guid.Empty != listItemUniqueId)
				{
					sharePointAuditRecord.ListItemUniqueId = new Guid?(listItemUniqueId);
					sharePointAuditRecord.CustomUniqueId = new bool?(isDocumentIdSynthetic);
				}
				if (Guid.Empty != listId)
				{
					sharePointAuditRecord.ListId = new Guid?(listId);
				}
				if (Guid.Empty != siteSubscriptionId)
				{
					sharePointAuditRecord.SetOrganizationId(siteSubscriptionId);
				}
				if (context != null)
				{
					context.SetData(sharePointAuditRecord, additionalProperties);
				}
				SPAuditLog.WriteAudit(sharePointAuditRecord, additionalProperties);
				if (Guid.Empty == sharePointAuditRecord.OrganizationId || string.IsNullOrEmpty(sharePointAuditRecord.UserId) || string.IsNullOrEmpty(sharePointAuditRecord.UserKey))
				{
					ULS.SendTraceTag(17647762U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "SPOAudit WriteItem : Had some invalid parameters: Operation='{0}', Login='{1}', UserKey='{2}', OrgId='{3}'.", new object[] { operation, sharePointAuditRecord.UserId, sharePointAuditRecord.UserKey, sharePointAuditRecord.OrganizationId });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17647763U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPOAudit WriteItem failed with exception: '{0}', Operation: '{1}'.", new object[]
				{
					ex.ToString(),
					operation
				});
			}
		}

		// Token: 0x06002115 RID: 8469 RVA: 0x001D9310 File Offset: 0x001D7510
		internal static void AuditRestrictedDomainEnabledUpdate(bool oldRestrictedDomainEnabled, bool newRestrictedDomainEnabled, SPSite site)
		{
			SharePointAuditRecord.AuditAuthZenPolicyUpdate(oldRestrictedDomainEnabled, newRestrictedDomainEnabled, SPAuditPolicy.SharingDomainRestrictionMode.ToString(), SharePointAuditOperation.SharingPolicyChanged, site);
		}

		// Token: 0x06002116 RID: 8470 RVA: 0x001D9328 File Offset: 0x001D7528
		internal static void AuditAuthZenPolicyUpdate(bool oldValue, bool newValue, string auditPolicy, SharePointAuditOperation operation, SPSite site)
		{
			if (!SPAuditLog.Enabled)
			{
				ULS.SendTraceTag(25048834U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "AuditAuthZenPolicyUpdate: Auditing is not enabled.");
				return;
			}
			if (oldValue == newValue)
			{
				ULS.SendTraceTag(25048835U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "AuditAuthZenPolicyUpdate: Skip auditing due to no change on site. AuditPolicy: '{0}', OldValue: '{1}', NewValue: '{2}', OperationType: '{3}'.", new object[] { auditPolicy, oldValue, newValue, operation });
				return;
			}
			ULS.SendTraceTag(25048836U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "AuditAuthZenPolicyUpdate: Auditing change on site. AuditPolicy: '{0}', OldValue: '{1}', NewValue: '{2}', OperationType: '{3}'.", new object[] { auditPolicy, oldValue, newValue, operation });
			SPAuditContext spauditContext = new SPAuditContext();
			spauditContext.ModifiedProperties.Add(auditPolicy, oldValue, newValue, SharePointAuditRecord.BoolPolicyDecorator);
			spauditContext.SetCurrentUserAsOriginatingUser();
			SharePointAuditRecord.WriteSiteItem(operation, site, spauditContext, false);
		}

		// Token: 0x06002117 RID: 8471 RVA: 0x001D93FB File Offset: 0x001D75FB
		public SharePointAuditRecord()
		{
			base.RecordType = AuditLogRecordType.SharePoint;
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06002118 RID: 8472 RVA: 0x001D940A File Offset: 0x001D760A
		// (set) Token: 0x06002119 RID: 8473 RVA: 0x001D9412 File Offset: 0x001D7612
		[DataMember(EmitDefaultValue = false)]
		public string CustomEvent { get; set; }

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x0600211A RID: 8474 RVA: 0x001D941B File Offset: 0x001D761B
		// (set) Token: 0x0600211B RID: 8475 RVA: 0x001D9423 File Offset: 0x001D7623
		[DataMember(EmitDefaultValue = false, Name = "<EventData>")]
		public string EventData { get; set; }

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x0600211C RID: 8476 RVA: 0x001D942C File Offset: 0x001D762C
		// (set) Token: 0x0600211D RID: 8477 RVA: 0x001D9434 File Offset: 0x001D7634
		[DataMember(EmitDefaultValue = false)]
		public List<ModifiedProperty> ModifiedProperties { get; set; }

		// Token: 0x0600211E RID: 8478 RVA: 0x001D943D File Offset: 0x001D763D
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x0600211F RID: 8479 RVA: 0x001D9445 File Offset: 0x001D7645
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002120 RID: 8480 RVA: 0x001D944D File Offset: 0x001D764D
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}

		// Token: 0x040016A0 RID: 5792
		private static Func<string, string> BoolPolicyDecorator = delegate(string value)
		{
			string text = string.Empty;
			bool flag;
			if (bool.TryParse(value, out flag))
			{
				if (flag)
				{
					text = "Enabled";
				}
				else
				{
					text = "Disabled";
				}
				return text;
			}
			ULS.SendTraceTag(25048837U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "BoolPolicyDecorator: Unexpected string value. Can only be true or false. Throwing. String value: '{0}'.", new object[] { value });
			throw new FormatException("BoolPolicyDecorator: Unexpected string value. Can only be true or false.");
		};
	}
}
