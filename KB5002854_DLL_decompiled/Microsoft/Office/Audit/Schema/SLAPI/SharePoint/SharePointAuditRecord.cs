using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint;

[DataContract]
public class SharePointAuditRecord : SharePointBaseAuditRecord
{
	private static Func<string, string> BoolPolicyDecorator = delegate(string value)
	{
		string empty = string.Empty;
		if (!bool.TryParse(value, out var result))
		{
			ULS.SendTraceTag(25048837u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "BoolPolicyDecorator: Unexpected string value. Can only be true or false. Throwing. String value: '{0}'.", value);
			throw new FormatException("BoolPolicyDecorator: Unexpected string value. Can only be true or false.");
		}
		return result ? "Enabled" : "Disabled";
	};

	[DataMember(EmitDefaultValue = false)]
	public string CustomEvent { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<EventData>")]
	public string EventData { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<ModifiedProperty> ModifiedProperties { get; set; }

	internal static void WriteTenantItem(SharePointAuditOperation operation, SPAuditContext context = null)
	{
		if (SPAuditLog.Enabled)
		{
			ULS.SendTraceTag(18112675u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SharePointAuditRecord.WriteTenantItem: Begin. Operation: '{0}'.", operation.FastToString());
			string empty = string.Empty;
			WriteItem(operation, Microsoft.Office.Audit.Schema.SharePoint.ItemType.Tenant, empty, context);
		}
	}

	internal static void WriteSiteItem(SharePointAuditOperation operation, SPSite site, SPAuditContext context = null, bool ignoreSystemAccount = false)
	{
		if (!SPAuditLog.Enabled)
		{
			return;
		}
		if (site == null)
		{
			ULS.SendTraceTag(17647760u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPAuditData.WriteSiteItem: SPSite is null. Operation: '{0}'.", operation);
			return;
		}
		try
		{
			ULS.SendTraceTag(18112704u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SharePointAuditRecord.WriteSiteItem: Begin. Operation: '{0}'. Url: '<name>{1}</name>'.", operation.FastToString(), site.Url);
			string url = site.Url;
			Guid siteSubscriptionId = Guid.Empty;
			Microsoft.Office.Audit.Schema.SharePoint.ItemType affectedResourceType = Microsoft.Office.Audit.Schema.SharePoint.ItemType.Site;
			if (context != null && !string.IsNullOrEmpty(context.CurrentUserName))
			{
				ULS.SendTraceTag(17672277u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SPAuditData.WriteSiteItem: Current username was explicitly specified: '<name>{0}</name>'", context.CurrentUserName);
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
				siteSubscriptionId = site.SiteSubscription.Id.Id;
			}
			Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
			if (site.ID != Guid.Empty)
			{
				dictionary.Add(SPAuditLog.FileOperationPropertyKeys[1], new KeyValuePair<bool, string>(key: false, site.ID.ToString()));
				dictionary.Add(SPAuditLog.FileOperationPropertyKeys[2], new KeyValuePair<bool, string>(key: false, Convert.ToString((int)site.RootWebTemplateId)));
			}
			dictionary.Add(SPAuditLog.FileOperationPropertyKeys[6], new KeyValuePair<bool, string>(key: false, site.ContentDatabaseId.ToString()));
			WriteItem(operation, affectedResourceType, url, context, site.ID, siteSubscriptionId, default(Guid), default(Guid), default(Guid), dictionary);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17647761u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPAuditData.WriteSiteItem: Operation: '{0}'. Exception encountered: '{1}'.", operation, ex.ToString());
		}
	}

	internal static void WriteItem(SharePointAuditOperation operation, SPSecurableObject target, SPAuditContext context = null, bool ignoreSystemAccount = false, string customObjectId = null, Microsoft.Office.Audit.Schema.SharePoint.ItemType customItemType = Microsoft.Office.Audit.Schema.SharePoint.ItemType.Invalid, Guid customDocumentId = default(Guid), bool isDocumentIdSynthetic = false)
	{
		if (!SPAuditLog.Enabled)
		{
			return;
		}
		if (target == null)
		{
			ULS.SendTraceTag(17672278u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "WriteItem: target is null. OperationType: '{0}'.", operation);
			return;
		}
		SPListItem listItem = null;
		SPList list = null;
		SPWeb web = null;
		string resourceUrl = string.Empty;
		string resourceName = string.Empty;
		if (!target.TryParseForLogging(out web, out list, out listItem, out resourceUrl, out resourceName, out var itemType) || web == null)
		{
			ULS.SendTraceTag(17672279u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "WriteItem: Failed to parse SPSecurableObject. Type: '{0}'.", target.GetType());
			return;
		}
		ULS.SendTraceTag(18112705u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SharePointAuditRecord.WriteItem: Begin. Operation: '{0}'. ItemType: '{1}'. Url: '<name>{2}</name>'.", operation.FastToString(), itemType, resourceUrl);
		if (!string.IsNullOrEmpty(customObjectId))
		{
			resourceUrl = customObjectId;
		}
		if (customItemType != Microsoft.Office.Audit.Schema.SharePoint.ItemType.Invalid)
		{
			itemType = customItemType;
		}
		Guid guid = Guid.Empty;
		Guid guid2 = Guid.Empty;
		Guid siteSubscriptionId = Guid.Empty;
		Guid guid3 = Guid.Empty;
		Guid guid4 = Guid.Empty;
		Guid listId = Guid.Empty;
		int num = 0;
		if (web.Site != null)
		{
			guid = web.Site.ID;
			num = web.WebTemplateId;
			guid2 = web.ID;
			guid4 = web.Site.ContentDatabaseId;
			if (itemType == Microsoft.Office.Audit.Schema.SharePoint.ItemType.File || (itemType == Microsoft.Office.Audit.Schema.SharePoint.ItemType.Folder && listItem != null))
			{
				guid3 = listItem.UniqueId;
			}
			if (web.Site.SiteSubscription != null && null != web.Site.SiteSubscription.Id)
			{
				siteSubscriptionId = web.Site.SiteSubscription.Id.Id;
			}
		}
		if (itemType == Microsoft.Office.Audit.Schema.SharePoint.ItemType.Page && customDocumentId != Guid.Empty)
		{
			guid3 = customDocumentId;
		}
		if (list != null)
		{
			listId = list.ID;
		}
		if (context != null && !string.IsNullOrEmpty(context.CurrentUserName))
		{
			ULS.SendTraceTag(17672280u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SPAuditData.WriteItem: Current username was explicitly specified: '<name>{0}</name>'", context.CurrentUserName);
		}
		else
		{
			if (context == null)
			{
				context = new SPAuditContext();
			}
			context.SetCurrentUserFromWeb(web, ignoreSystemAccount);
		}
		Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
		if (Guid.Empty != guid3)
		{
			dictionary.Add(SPAuditLog.FileOperationPropertyKeys[0], new KeyValuePair<bool, string>(key: false, guid3.ToString()));
		}
		if (Guid.Empty != guid)
		{
			dictionary.Add(SPAuditLog.FileOperationPropertyKeys[1], new KeyValuePair<bool, string>(key: false, guid.ToString()));
		}
		if (num != 0)
		{
			dictionary.Add(SPAuditLog.FileOperationPropertyKeys[2], new KeyValuePair<bool, string>(key: false, num.ToString()));
		}
		if (Guid.Empty != guid2)
		{
			dictionary.Add(SPAuditLog.FileOperationPropertyKeys[5], new KeyValuePair<bool, string>(key: false, guid2.ToString()));
		}
		if (Guid.Empty != guid4)
		{
			dictionary.Add(SPAuditLog.FileOperationPropertyKeys[6], new KeyValuePair<bool, string>(key: false, guid4.ToString()));
		}
		if (web != null && web.Url != null && !SPKillSwitch.IsActivated(SPAuditLog.WebUrlInAuditRecordKillSwitch, "2017/10/17", "WebUrlInAuditRecordKillSwitch"))
		{
			Uri uri = new Uri(web.Url.EndsWith("/") ? web.Url : (web.Url + "/"));
			dictionary.Add(SPAuditLog.FileOperationPropertyKeys[7], new KeyValuePair<bool, string>(key: true, uri.ToString()));
		}
		WriteItem(operation, itemType, resourceUrl, context, guid, siteSubscriptionId, guid2, guid3, listId, dictionary, isDocumentIdSynthetic);
	}

	public static void WriteItem(SharePointAuditOperation operation, Microsoft.Office.Audit.Schema.SharePoint.ItemType affectedResourceType, string affectedResourceUrl, SPAuditContext context = null, Guid siteId = default(Guid), Guid siteSubscriptionId = default(Guid), Guid webId = default(Guid), Guid listItemUniqueId = default(Guid), Guid listId = default(Guid), Dictionary<string, KeyValuePair<bool, string>> additionalProperties = null, bool isDocumentIdSynthetic = false)
	{
		if (!SPAuditLog.Enabled)
		{
			return;
		}
		try
		{
			ULS.SendTraceTag(18112706u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SharePointAuditRecord.WriteItem: Begin. Operation: '{0}'. ItemType: '{1}'. Url: '<name>{2}</name>'", operation.FastToString(), affectedResourceType, affectedResourceUrl);
			SharePointAuditRecord sharePointAuditRecord = new SharePointAuditRecord();
			sharePointAuditRecord.Operation = operation.FastToString();
			sharePointAuditRecord.ItemType = affectedResourceType.ToString();
			sharePointAuditRecord.ObjectId = affectedResourceUrl;
			SharePointAuditRecord sharePointAuditRecord2 = sharePointAuditRecord;
			if (Guid.Empty != siteId)
			{
				sharePointAuditRecord2.Site = siteId;
			}
			if (Guid.Empty != webId)
			{
				sharePointAuditRecord2.WebId = webId;
			}
			if (Guid.Empty != listItemUniqueId)
			{
				sharePointAuditRecord2.ListItemUniqueId = listItemUniqueId;
				sharePointAuditRecord2.CustomUniqueId = isDocumentIdSynthetic;
			}
			if (Guid.Empty != listId)
			{
				sharePointAuditRecord2.ListId = listId;
			}
			if (Guid.Empty != siteSubscriptionId)
			{
				sharePointAuditRecord2.SetOrganizationId(siteSubscriptionId);
			}
			context?.SetData(sharePointAuditRecord2, additionalProperties);
			SPAuditLog.WriteAudit(sharePointAuditRecord2, additionalProperties);
			if (Guid.Empty == sharePointAuditRecord2.OrganizationId || string.IsNullOrEmpty(sharePointAuditRecord2.UserId) || string.IsNullOrEmpty(sharePointAuditRecord2.UserKey))
			{
				ULS.SendTraceTag(17647762u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "SPOAudit WriteItem : Had some invalid parameters: Operation='{0}', Login='{1}', UserKey='{2}', OrgId='{3}'.", operation, sharePointAuditRecord2.UserId, sharePointAuditRecord2.UserKey, sharePointAuditRecord2.OrganizationId);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17647763u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPOAudit WriteItem failed with exception: '{0}', Operation: '{1}'.", ex.ToString(), operation);
		}
	}

	internal static void AuditRestrictedDomainEnabledUpdate(bool oldRestrictedDomainEnabled, bool newRestrictedDomainEnabled, SPSite site)
	{
		AuditAuthZenPolicyUpdate(oldRestrictedDomainEnabled, newRestrictedDomainEnabled, SPAuditPolicy.SharingDomainRestrictionMode.ToString(), SharePointAuditOperation.SharingPolicyChanged, site);
	}

	internal static void AuditAuthZenPolicyUpdate(bool oldValue, bool newValue, string auditPolicy, SharePointAuditOperation operation, SPSite site)
	{
		if (!SPAuditLog.Enabled)
		{
			ULS.SendTraceTag(25048834u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "AuditAuthZenPolicyUpdate: Auditing is not enabled.");
		}
		else if (oldValue == newValue)
		{
			ULS.SendTraceTag(25048835u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "AuditAuthZenPolicyUpdate: Skip auditing due to no change on site. AuditPolicy: '{0}', OldValue: '{1}', NewValue: '{2}', OperationType: '{3}'.", auditPolicy, oldValue, newValue, operation);
		}
		else
		{
			ULS.SendTraceTag(25048836u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "AuditAuthZenPolicyUpdate: Auditing change on site. AuditPolicy: '{0}', OldValue: '{1}', NewValue: '{2}', OperationType: '{3}'.", auditPolicy, oldValue, newValue, operation);
			SPAuditContext sPAuditContext = new SPAuditContext();
			sPAuditContext.ModifiedProperties.Add(auditPolicy, oldValue, newValue, BoolPolicyDecorator);
			sPAuditContext.SetCurrentUserAsOriginatingUser();
			WriteSiteItem(operation, site, sPAuditContext);
		}
	}

	public SharePointAuditRecord()
	{
		base.RecordType = AuditLogRecordType.SharePoint;
	}

	public override void Initialize()
	{
		base.Initialize();
	}

	public override void Validate()
	{
		base.Validate();
	}

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		Initialize();
	}
}
