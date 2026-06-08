using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace Microsoft.SharePoint.FileSync;

internal class SyncXmlBuilder : XmlBuilderBase<SyncQueryResults>
{
	private const string CustomIdentityElementSelector = "ModifierIdentity/CustomIdentity";

	private const string CobaltUploadStateXmlTemplate = "<InitialUploadCompleted></InitialUploadCompleted><PartialUploadInProgress></PartialUploadInProgress>";

	private const string ProgIdXmlTemplate = "<ProgId></ProgId>";

	private const string ModifierXmlTemplate = "<CustomIdentity><Name></Name><Value></Value></CustomIdentity>";

	private const string ItemXmlTemplate = "<ItemType></ItemType><ResourceID></ResourceID><ETag></ETag><DateCreated></DateCreated><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays>";

	private const string FolderItemXmlTemplate = "<ItemType></ItemType><ResourceID></ResourceID><ETag></ETag><DateCreated></DateCreated><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays><TotalSubItemSize></TotalSubItemSize>";

	private const string XmlRootFolderTemplate = "<?xml version=\"1.0\" encoding=\"utf-8\"?><Folder><ItemType></ItemType><ResourceID></ResourceID><ETag></ETag><DateCreated></DateCreated><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays><TotalSubItemSize></TotalSubItemSize></Folder>";

	private const string XmlDocumentTemplate = "<?xml version=\"1.0\" encoding=\"utf-8\"?><Document><ItemType></ItemType><ResourceID></ResourceID><ETag></ETag><DateCreated></DateCreated><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays></Document>";

	private const string ErrorMessageId = "SyncXmlBuilder: ";

	private XmlDocument XmlDoc { get; set; }

	private SyncItemType RootRecordType { get; set; }

	internal SyncXmlBuilder()
	{
		XmlDoc = new XmlDocument();
	}

	protected override XmlDocument BuildXml(SyncQueryResults queryResults)
	{
		SyncRecord rootRecord = queryResults.RootRecord;
		RootRecordType = rootRecord.ItemType;
		if (RootRecordType == SyncItemType.Folder)
		{
			SyncUtils.LoadXmlDoc(XmlDoc, "<?xml version=\"1.0\" encoding=\"utf-8\"?><Folder><ItemType></ItemType><ResourceID></ResourceID><ETag></ETag><DateCreated></DateCreated><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays><TotalSubItemSize></TotalSubItemSize></Folder>");
			SetFolderXml(queryResults, XmlDoc.DocumentElement, rootRecord);
			SetQuotaStateXml(XmlDoc.DocumentElement, queryResults.SiteQuota);
			if (queryResults.EmitFlatRecords)
			{
				XmlElement parentElem = SyncUtils.InsertChildBefore(XmlDoc, XmlDoc.DocumentElement, "RelationshipName", "Items");
				AddItems(queryResults, parentElem, queryResults);
			}
		}
		else
		{
			SyncUtils.LoadXmlDoc(XmlDoc, "<?xml version=\"1.0\" encoding=\"utf-8\"?><Document><ItemType></ItemType><ResourceID></ResourceID><ETag></ETag><DateCreated></DateCreated><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays></Document>");
			SetItemPropertyXml(queryResults, XmlDoc.DocumentElement, rootRecord);
		}
		return XmlDoc;
	}

	private void SetQuotaStateXml(XmlElement rootFolderElement, SiteQuota sq)
	{
		if (sq != null && sq.QuotaState != QuotaState.NotSet)
		{
			string quotaStateStringValue = SyncUtils.GetQuotaStateStringValue(sq.QuotaState);
			SyncUtils.AddChildElement(XmlDoc, rootFolderElement, "QuotaState", quotaStateStringValue);
			SyncUtils.AddChildElement(XmlDoc, rootFolderElement, "SpaceUsed", SyncUtils.ToString(sq.StorageUsed));
			SyncUtils.AddChildElement(XmlDoc, rootFolderElement, "SpaceGranted", SyncUtils.ToString(sq.StorageQuota));
		}
	}

	private void SetFolderXml(SyncRecordCollection queryResults, XmlElement folderElem, SyncRecord folder)
	{
		SetItemPropertyXml(queryResults, folderElem, folder);
		string childElemValue = null;
		if (folder.Permissions != Permissions.None)
		{
			childElemValue = folder.TotalSize;
		}
		SyncUtils.SetElementValue(folderElem, "TotalSubItemSize", childElemValue);
		IEnumerable<SyncRecordBase> enumerable = null;
		if (!queryResults.EmitFlatRecords && (enumerable = folder.Items) != null && enumerable.Any())
		{
			XmlElement parentElem = SyncUtils.InsertChildBefore(XmlDoc, folderElem, "RelationshipName", "Items");
			AddItems(queryResults, parentElem, enumerable);
		}
	}

	private void AddItems(SyncRecordCollection queryResults, XmlElement parentElem, IEnumerable<SyncRecordBase> items)
	{
		foreach (SyncRecord item in items)
		{
			if (!queryResults.EmitFlatRecords || item != queryResults.RootRecord)
			{
				XmlElement xmlElement = null;
				if (item.ItemType == SyncItemType.Folder)
				{
					xmlElement = SyncUtils.AddChildElement(XmlDoc, parentElem, "Folder", "<ItemType></ItemType><ResourceID></ResourceID><ETag></ETag><DateCreated></DateCreated><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays><TotalSubItemSize></TotalSubItemSize>");
					SetFolderXml(queryResults, xmlElement, item);
				}
				else
				{
					xmlElement = SyncUtils.AddChildElement(XmlDoc, parentElem, "Document", "<ItemType></ItemType><ResourceID></ResourceID><ETag></ETag><DateCreated></DateCreated><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays>");
					SetItemPropertyXml(queryResults, xmlElement, item);
				}
			}
		}
	}

	private void SetItemPropertyXml(SyncRecordCollection queryResults, XmlElement parentElem, SyncRecord item)
	{
		string childElemValue = ((item.ItemType == SyncItemType.Folder) ? "Folder" : "Document");
		SyncUtils.SetElementValue(parentElem, "ItemType", childElemValue);
		SyncUtils.SetElementValue(parentElem, "ResourceID", item.ResourceID);
		SyncUtils.SetElementValue(parentElem, "ETag", item.ETag);
		string childElemValue2 = null;
		if (item.ContainsField(SyncRecordField.DateCreated) && item.Permissions != Permissions.None)
		{
			DateTime dateTime = (DateTime)item[SyncRecordField.DateCreated];
			childElemValue2 = SyncUtils.ToString(dateTime);
		}
		SyncUtils.SetElementValue(parentElem, "DateCreated", childElemValue2);
		if (item.ContainsField(SyncRecordField.DateModified) && item.Permissions != Permissions.None)
		{
			DateTime dateTime = (DateTime)item[SyncRecordField.DateModified];
			childElemValue2 = SyncUtils.ToString(dateTime);
		}
		SyncUtils.SetElementValue(parentElem, "DateModified", childElemValue2);
		if (item.ContainsField(SyncRecordField.DateCreatedOnClient))
		{
			DateTime dateTime = (DateTime)item[SyncRecordField.DateCreated];
			childElemValue2 = SyncUtils.ToString(dateTime);
			AddElement(parentElem, "RelationshipName", "DateCreatedOnClient", childElemValue2, isAfterLocationElement: false);
		}
		if (item.ContainsField(SyncRecordField.DateModifiedOnClient))
		{
			DateTime dateTime = (DateTime)item[SyncRecordField.DateModifiedOnClient];
			childElemValue2 = SyncUtils.ToString(dateTime);
			AddElement(parentElem, "RelationshipName", "DateModifiedOnClient", childElemValue2, isAfterLocationElement: false);
		}
		SyncUtils.SetElementValue(parentElem, "RelationshipName", SPResourcePath.GetDecodedUrlOrDefault(item.RelationshipName));
		SyncUtils.SetElementValue(parentElem, "ParentResourceID", item.ParentResourceID);
		XmlBuilderCommon.SetPermissionsElement(queryResults, parentElem, item);
		XmlBuilderCommon.SetCheckedOutStateElements(queryResults, parentElem, item);
		XmlBuilderCommon.SetDocumentIrmState(XmlDoc, queryResults, parentElem, item);
		XmlBuilderCommon.AddDocumentVirusStatus(XmlDoc, parentElem, "ParentResourceID", item);
		if (item.SharingLevel != SharingLevel.None)
		{
			SyncUtils.AddChildElement(XmlDoc, parentElem, "SharingLevel", item.SharingLevel.ToString());
		}
		if (item.ModifierIdentity.HasValue)
		{
			AddModifierElements(parentElem, item);
		}
		if ((item.ItemType == SyncItemType.Document || item.ItemType == SyncItemType.Folder) && !string.IsNullOrWhiteSpace(item.ProgId))
		{
			AddProgIdElement(parentElem, item.ProgId);
		}
		if (item.ItemType == SyncItemType.Document)
		{
			if (item.CobaltInformation != null)
			{
				AddCobaltUploadStateElement(parentElem, item.CobaltInformation);
			}
			if (item.DocumentStreams.Any())
			{
				XmlBuilderCommon.AddDocumentStreamsElement(XmlDoc, parentElem, item, queryResults.EmitIrm);
			}
		}
		if (item.IsDeleted)
		{
			AddElement(parentElem, "fsshttpstate.xschema.storage.live.com", "IsDeleted", "True");
		}
		if (item.ContainsField(SyncRecordField.Path))
		{
			childElemValue2 = (string)item[SyncRecordField.Path];
			AddElement(parentElem, "RelationshipName", "Path", childElemValue2, isAfterLocationElement: false);
		}
		if (item.Hash != null)
		{
			XmlBuilderCommon.AddCobaltHashElement(parentElem, item.Hash);
		}
		if (item.VersionToken != null)
		{
			XmlBuilderCommon.AddCobaltVersionTokenElement(parentElem, item.VersionToken);
		}
		if (item.SpecialFolderType.HasValue)
		{
			XmlBuilderCommon.AddJumpLinkElement(parentElem, item.SpecialFolderType.Value);
		}
	}

	private void AddElement(XmlElement parentElem, string locationElementName, string newElementName, string newElementValue, bool isAfterLocationElement = true)
	{
		XmlNode xmlNode = parentElem.SelectSingleNode(newElementName);
		if (xmlNode == null)
		{
			if (isAfterLocationElement)
			{
				xmlNode = SyncUtils.InsertChildAfter(XmlDoc, parentElem, locationElementName, newElementName, newElementValue, isInnerXmlData: false);
			}
			else
			{
				xmlNode = SyncUtils.InsertChildBefore(XmlDoc, parentElem, locationElementName, newElementName, newElementValue, isInnerXmlData: false);
			}
		}
	}

	private void AddModifierElements(XmlElement parentElem, SyncRecord item)
	{
		KeyValuePair<string, string> value = item.ModifierIdentity.Value;
		if (!string.IsNullOrWhiteSpace(value.Key) && !string.IsNullOrWhiteSpace(value.Value))
		{
			XmlNode xmlNode = parentElem.SelectSingleNode("ModifierIdentity");
			if (xmlNode == null)
			{
				xmlNode = SyncUtils.InsertChildAfter(XmlDoc, parentElem, "ParentResourceID", "ModifierIdentity");
			}
			else
			{
				xmlNode.RemoveAll();
			}
			xmlNode.InnerXml = "<CustomIdentity><Name></Name><Value></Value></CustomIdentity>";
			XmlNode parentElem2 = xmlNode.SelectSingleNode("CustomIdentity");
			SyncUtils.SetElementValue(parentElem2, "Name", value.Key);
			SyncUtils.SetElementValue(parentElem2, "Value", value.Value);
		}
	}

	private void AddCobaltUploadStateElement(XmlElement parentElem, CobaltInformation uploadState)
	{
		XmlNode xmlNode = parentElem.SelectSingleNode("fsshttpstate.xschema.storage.live.com");
		if (xmlNode == null)
		{
			xmlNode = SyncUtils.InsertChildAfter(XmlDoc, parentElem, "ParentResourceID", "fsshttpstate.xschema.storage.live.com");
			xmlNode.InnerXml = "<InitialUploadCompleted></InitialUploadCompleted><PartialUploadInProgress></PartialUploadInProgress>";
		}
		if (!uploadState.InitialUploadCompleted)
		{
			SyncUtils.SetElementValue(xmlNode, "InitialUploadCompleted", "False");
		}
		if (uploadState.PartialUploadInProgress)
		{
			SyncUtils.SetElementValue(xmlNode, "PartialUploadInProgress", "True");
		}
	}

	private void AddProgIdElement(XmlElement parentElem, string progId)
	{
		XmlNode xmlNode = parentElem.SelectSingleNode("ProgId.XSchema.sdx.live.com");
		if (xmlNode == null)
		{
			xmlNode = SyncUtils.InsertChildAfter(XmlDoc, parentElem, "ParentResourceID", "ProgId.XSchema.sdx.live.com");
			xmlNode.InnerXml = "<ProgId></ProgId>";
		}
		SyncUtils.SetElementValue(xmlNode, "ProgId", progId);
	}
}
