using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using Cil;
using Cil.Events.Internal.Activity;
using Cil.Events.SharepointOnline.Activity;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Instrumentation.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint;

[DataContract]
public class SharePointSharingOperationAuditRecord : SharePointAuditRecord
{
	[DataMember(EmitDefaultValue = false, Name = "<TargetUserOrGroupName>")]
	public string TargetUserOrGroupName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string TargetUserOrGroupType { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<SiteUrl>")]
	public string SiteUrl { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<SourceRelativeUrl>")]
	public string SourceRelativeUrl { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<SourceFileName>")]
	public string SourceFileName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SourceFileExtension { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string UniqueSharingId { get; set; }

	internal void SetTargetUserOrGroup(AffectedPrincipal principal)
	{
		if (principal == null)
		{
			return;
		}
		TargetUserOrGroupName = string.Empty;
		TargetUserOrGroupType = principal.Type.ToString();
		if (string.IsNullOrEmpty(principal.LoginName))
		{
			return;
		}
		TargetUserOrGroupName = principal.LoginName;
		try
		{
			if (!string.Equals("<Name not available>", principal.LoginName, StringComparison.Ordinal) && SPClaimEncodingManager.IsEncodedClaim(principal.LoginName))
			{
				TargetUserOrGroupName = ConvertSpLoginToUserId(principal.LoginName);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17326210u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SetTargetUserOrGroup: Failed to decode claim. Value: '{0}'. Exception: '{1}'.", principal.LoginName, ex.ToString());
		}
	}

	internal static void WriteItem(SharePointAuditOperation operation, SPSecurableObject target, SPPrincipal affectedPrincipal, SPAuditContext context = null)
	{
		if (!SPAuditLog.Enabled)
		{
			return;
		}
		if (affectedPrincipal == null)
		{
			ULS.SendTraceTag(17326211u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "WriteItem: AffectedPrincipal is null for operation: '{0}'.", operation);
			return;
		}
		try
		{
			List<AffectedPrincipal> list = new List<AffectedPrincipal>();
			list.Add(new AffectedPrincipal(affectedPrincipal));
			IEnumerable<AffectedPrincipal> affectedPrincipals = list;
			WriteItem(operation, target, affectedPrincipals, context);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17326212u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "WriteItem: Unexpected exception encountered. Operation: '{0}'. Exception: '{1}'.", operation, ex.ToString());
		}
	}

	internal static void WriteItem(SharePointAuditOperation operation, SPSecurableObject target, AffectedPrincipal affectedPrincipal, SPAuditContext context = null)
	{
		if (!SPAuditLog.Enabled)
		{
			return;
		}
		if (affectedPrincipal == null)
		{
			ULS.SendTraceTag(17326213u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "WriteItem: affectedPrincipal is null for operation: '{0}'.", operation);
			return;
		}
		try
		{
			List<AffectedPrincipal> list = new List<AffectedPrincipal>();
			list.Add(affectedPrincipal);
			IEnumerable<AffectedPrincipal> affectedPrincipals = list;
			WriteItem(operation, target, affectedPrincipals, context);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17326214u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "WriteItem: Unexpected exception encountered. Operation: '{0}'. Exception: '{1}'.", operation, ex.ToString());
		}
	}

	internal static void WriteItem(SharePointAuditOperation operation, SPSecurableObject target, IEnumerable<AffectedPrincipal> affectedPrincipals, SPAuditContext context = null, bool ignoreSystemAccount = true, Guid shareID = default(Guid))
	{
		if (!SPAuditLog.Enabled)
		{
			return;
		}
		if (target == null)
		{
			ULS.SendTraceTag(17326215u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "WriteItem: target is null. OperationType: '{0}'.", operation);
			return;
		}
		SPListItem listItem = null;
		SPList list = null;
		SPWeb web = null;
		string resourceUrl = string.Empty;
		string resourceName = string.Empty;
		if (!target.TryParseForLogging(out web, out list, out listItem, out resourceUrl, out resourceName, out var itemType) || web == null)
		{
			ULS.SendTraceTag(17326217u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "WriteItem: Failed to parse SPSecurableObject. Type: '{0}'.", target.GetType());
			return;
		}
		ULS.SendTraceTag(18112707u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SharePointSharingOperationAuditRecord.WriteItem: Begin. Operation: '{0}'. ItemType: '{1}'. Url: '<name>{2}</name>'.", operation.FastToString(), itemType, resourceUrl);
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
			if ((itemType == Microsoft.Office.Audit.Schema.SharePoint.ItemType.File || itemType == Microsoft.Office.Audit.Schema.SharePoint.ItemType.Folder) && listItem != null)
			{
				guid3 = listItem.UniqueId;
			}
			if (web.Site.SiteSubscription != null && null != web.Site.SiteSubscription.Id)
			{
				siteSubscriptionId = web.Site.SiteSubscription.Id.Id;
			}
		}
		if (list != null)
		{
			listId = list.ID;
		}
		if (context != null && !string.IsNullOrEmpty(context.CurrentUserName))
		{
			ULS.SendTraceTag(17672281u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SPAuditData.WriteItem: Current username was explicitly specified: '<name>{0}</name>'", context.CurrentUserName);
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
		string relativeUrl = null;
		if (listItem != null)
		{
			relativeUrl = listItem.Url;
		}
		else if (list != null)
		{
			relativeUrl = list.Title;
		}
		if (affectedPrincipals != null)
		{
			foreach (AffectedPrincipal affectedPrincipal in affectedPrincipals)
			{
				if (affectedPrincipal == null)
				{
					ULS.SendTraceTag(17326218u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "WriteItem: Encountered a null object inside affectedPrincipals list. Operation: '{0}'.", operation);
				}
				else
				{
					WriteItem(operation, itemType, resourceUrl, affectedPrincipal, context, guid, siteSubscriptionId, guid2, guid3, listId, shareID, web.Url, relativeUrl, dictionary);
				}
			}
			return;
		}
		WriteItem(operation, itemType, resourceUrl, null, context, guid, siteSubscriptionId, guid2, guid3, listId, shareID, web.Url, relativeUrl, dictionary);
	}

	internal static void FillInActivityRecord(ActivityEvent activityEvent, SharePointSharingOperationAuditRecord sharePointSharingOperationAuditRecord)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		if (sharePointSharingOperationAuditRecord == null)
		{
			return;
		}
		BasicActivityRecord serializedData = ((ActivityEvent)activityEvent).SerializedData;
		SharingOperationActivityRecord val = (SharingOperationActivityRecord)(object)((serializedData is SharingOperationActivityRecord) ? serializedData : null);
		if (val != null)
		{
			((ActivityRecord)val).CustomEvent = sharePointSharingOperationAuditRecord.CustomEvent ?? string.Empty;
			((ActivityRecord)val).EventData = sharePointSharingOperationAuditRecord.EventData ?? string.Empty;
			((ActivityRecord)val).ModifiedProperties = JsonConvert.SerializeObject((object)sharePointSharingOperationAuditRecord.ModifiedProperties);
			val.TargetUserOrGroupName = sharePointSharingOperationAuditRecord.TargetUserOrGroupName ?? string.Empty;
			val.TargetUserOrGroupType = sharePointSharingOperationAuditRecord.TargetUserOrGroupType ?? string.Empty;
			val.SiteUrl = sharePointSharingOperationAuditRecord.SiteUrl ?? string.Empty;
			val.SourceRelativeUrl = sharePointSharingOperationAuditRecord.SourceRelativeUrl ?? string.Empty;
			val.SourceFileName = sharePointSharingOperationAuditRecord.SourceFileName ?? string.Empty;
			val.SourceFileExtension = sharePointSharingOperationAuditRecord.SourceFileExtension ?? string.Empty;
			SharingOperationEvent val2 = (SharingOperationEvent)(object)((activityEvent is SharingOperationEvent) ? activityEvent : null);
			if (val2 != null)
			{
				val2.NormalizedFileExtension = NullableEnum.op_Implicit((Enum)(object)ActivityEventHelper.GetNormalizedFileExtension(val.SourceFileExtension));
			}
		}
	}

	private static void WriteItem(SharePointAuditOperation operation, Microsoft.Office.Audit.Schema.SharePoint.ItemType affectedResourceType, string affectedResourceUrl, AffectedPrincipal affectedPrincipal, SPAuditContext context = null, Guid siteId = default(Guid), Guid siteSubscriptionId = default(Guid), Guid webId = default(Guid), Guid listItemUniqueId = default(Guid), Guid listId = default(Guid), Guid shareId = default(Guid), string siteUrl = null, string relativeUrl = null, Dictionary<string, KeyValuePair<bool, string>> additionalProperties = null)
	{
		if (!SPAuditLog.Enabled)
		{
			return;
		}
		try
		{
			SharePointSharingOperationAuditRecord sharePointSharingOperationAuditRecord = new SharePointSharingOperationAuditRecord();
			sharePointSharingOperationAuditRecord.Operation = operation.FastToString();
			sharePointSharingOperationAuditRecord.ItemType = affectedResourceType.ToString();
			sharePointSharingOperationAuditRecord.ObjectId = affectedResourceUrl;
			SharePointSharingOperationAuditRecord sharePointSharingOperationAuditRecord2 = sharePointSharingOperationAuditRecord;
			if (Guid.Empty != siteId)
			{
				sharePointSharingOperationAuditRecord2.Site = siteId;
			}
			if (Guid.Empty != webId)
			{
				sharePointSharingOperationAuditRecord2.WebId = webId;
			}
			if (Guid.Empty != listItemUniqueId)
			{
				sharePointSharingOperationAuditRecord2.ListItemUniqueId = listItemUniqueId;
			}
			if (Guid.Empty != listId)
			{
				sharePointSharingOperationAuditRecord2.ListId = listId;
			}
			if (Guid.Empty != siteSubscriptionId)
			{
				sharePointSharingOperationAuditRecord2.SetOrganizationId(siteSubscriptionId);
			}
			if (affectedPrincipal != null && string.Equals("<Name not available>", affectedPrincipal.LoginName, StringComparison.Ordinal) && affectedPrincipal.PrincipalId > 0)
			{
				if (context == null)
				{
					context = new SPAuditContext();
				}
				string valueName = affectedPrincipal.PrincipalId.ToString(CultureInfo.InvariantCulture);
				context.EventData.Add("Target user or group id", valueName);
			}
			sharePointSharingOperationAuditRecord2.SiteUrl = siteUrl;
			sharePointSharingOperationAuditRecord2.SourceRelativeUrl = relativeUrl;
			if (affectedResourceType == Microsoft.Office.Audit.Schema.SharePoint.ItemType.File && !string.IsNullOrEmpty(relativeUrl))
			{
				string urlFileName = SPUtility.GetUrlFileName(relativeUrl);
				string urlLeafExtension = SPUtility.GetUrlLeafExtension(urlFileName);
				sharePointSharingOperationAuditRecord2.SourceFileName = urlFileName;
				sharePointSharingOperationAuditRecord2.SourceFileExtension = urlLeafExtension;
			}
			sharePointSharingOperationAuditRecord2.UniqueSharingId = shareId.ToString();
			context?.SetData(sharePointSharingOperationAuditRecord2);
			if (affectedPrincipal != null)
			{
				sharePointSharingOperationAuditRecord2.SetTargetUserOrGroup(affectedPrincipal);
			}
			SPAuditLog.WriteAudit(sharePointSharingOperationAuditRecord2, additionalProperties);
			if (Guid.Empty == sharePointSharingOperationAuditRecord2.OrganizationId || string.IsNullOrEmpty(sharePointSharingOperationAuditRecord2.UserId) || string.IsNullOrEmpty(sharePointSharingOperationAuditRecord2.UserKey))
			{
				ULS.SendTraceTag(17326219u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "SharingAudit WriteItem : Had some invalid parameters: Operation='{0}', Login='{1}', UserKey='{2}', OrgId='{3}'.", operation, sharePointSharingOperationAuditRecord2.UserId, sharePointSharingOperationAuditRecord2.UserKey, sharePointSharingOperationAuditRecord2.OrganizationId);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17326220u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SharingAudit WriteItem failed with exception: {0}", ex.Message);
		}
	}

	public SharePointSharingOperationAuditRecord()
	{
		base.RecordType = AuditLogRecordType.SharePointSharingOperation;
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
