using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200342D RID: 13357
	internal class SyncXmlBuilder : XmlBuilderBase<SyncQueryResults>
	{
		// Token: 0x1700A099 RID: 41113
		// (get) Token: 0x0601F29D RID: 127645 RVA: 0x00AB7868 File Offset: 0x00AB5A68
		// (set) Token: 0x0601F29E RID: 127646 RVA: 0x00AB7870 File Offset: 0x00AB5A70
		private XmlDocument XmlDoc { get; set; }

		// Token: 0x1700A09A RID: 41114
		// (get) Token: 0x0601F29F RID: 127647 RVA: 0x00AB7879 File Offset: 0x00AB5A79
		// (set) Token: 0x0601F2A0 RID: 127648 RVA: 0x00AB7881 File Offset: 0x00AB5A81
		private SyncItemType RootRecordType { get; set; }

		// Token: 0x0601F2A1 RID: 127649 RVA: 0x00AB788A File Offset: 0x00AB5A8A
		internal SyncXmlBuilder()
		{
			this.XmlDoc = new XmlDocument();
		}

		// Token: 0x0601F2A2 RID: 127650 RVA: 0x00AB78A0 File Offset: 0x00AB5AA0
		protected override XmlDocument BuildXml(SyncQueryResults queryResults)
		{
			SyncRecord rootRecord = queryResults.RootRecord;
			this.RootRecordType = rootRecord.ItemType;
			if (this.RootRecordType == SyncItemType.Folder)
			{
				SyncUtils.LoadXmlDoc(this.XmlDoc, "<?xml version=\"1.0\" encoding=\"utf-8\"?><Folder><ItemType></ItemType><ResourceID></ResourceID><ETag></ETag><DateCreated></DateCreated><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays><TotalSubItemSize></TotalSubItemSize></Folder>");
				this.SetFolderXml(queryResults, this.XmlDoc.DocumentElement, rootRecord);
				this.SetQuotaStateXml(this.XmlDoc.DocumentElement, queryResults.SiteQuota);
				if (queryResults.EmitFlatRecords)
				{
					XmlElement xmlElement = SyncUtils.InsertChildBefore(this.XmlDoc, this.XmlDoc.DocumentElement, "RelationshipName", "Items", null, true);
					this.AddItems(queryResults, xmlElement, queryResults);
				}
			}
			else
			{
				SyncUtils.LoadXmlDoc(this.XmlDoc, "<?xml version=\"1.0\" encoding=\"utf-8\"?><Document><ItemType></ItemType><ResourceID></ResourceID><ETag></ETag><DateCreated></DateCreated><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays></Document>");
				this.SetItemPropertyXml(queryResults, this.XmlDoc.DocumentElement, rootRecord);
			}
			return this.XmlDoc;
		}

		// Token: 0x0601F2A3 RID: 127651 RVA: 0x00AB7964 File Offset: 0x00AB5B64
		private void SetQuotaStateXml(XmlElement rootFolderElement, SiteQuota sq)
		{
			if (sq == null || sq.QuotaState == QuotaState.NotSet)
			{
				return;
			}
			string quotaStateStringValue = SyncUtils.GetQuotaStateStringValue(sq.QuotaState);
			SyncUtils.AddChildElement(this.XmlDoc, rootFolderElement, "QuotaState", quotaStateStringValue, true);
			SyncUtils.AddChildElement(this.XmlDoc, rootFolderElement, "SpaceUsed", SyncUtils.ToString(sq.StorageUsed, "D"), true);
			SyncUtils.AddChildElement(this.XmlDoc, rootFolderElement, "SpaceGranted", SyncUtils.ToString(sq.StorageQuota, "D"), true);
		}

		// Token: 0x0601F2A4 RID: 127652 RVA: 0x00AB79E4 File Offset: 0x00AB5BE4
		private void SetFolderXml(SyncRecordCollection queryResults, XmlElement folderElem, SyncRecord folder)
		{
			this.SetItemPropertyXml(queryResults, folderElem, folder);
			string text = null;
			if (folder.Permissions != Permissions.None)
			{
				text = folder.TotalSize;
			}
			SyncUtils.SetElementValue(folderElem, "TotalSubItemSize", text, true);
			IEnumerable<SyncRecordBase> items;
			if (!queryResults.EmitFlatRecords && (items = folder.Items) != null && items.Any<SyncRecordBase>())
			{
				XmlElement xmlElement = SyncUtils.InsertChildBefore(this.XmlDoc, folderElem, "RelationshipName", "Items", null, true);
				this.AddItems(queryResults, xmlElement, items);
			}
		}

		// Token: 0x0601F2A5 RID: 127653 RVA: 0x00AB7A58 File Offset: 0x00AB5C58
		private void AddItems(SyncRecordCollection queryResults, XmlElement parentElem, IEnumerable<SyncRecordBase> items)
		{
			foreach (SyncRecordBase syncRecordBase in items)
			{
				SyncRecord syncRecord = (SyncRecord)syncRecordBase;
				if (!queryResults.EmitFlatRecords || syncRecord != queryResults.RootRecord)
				{
					if (syncRecord.ItemType == SyncItemType.Folder)
					{
						XmlElement xmlElement = SyncUtils.AddChildElement(this.XmlDoc, parentElem, "Folder", "<ItemType></ItemType><ResourceID></ResourceID><ETag></ETag><DateCreated></DateCreated><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays><TotalSubItemSize></TotalSubItemSize>", true);
						this.SetFolderXml(queryResults, xmlElement, syncRecord);
					}
					else
					{
						XmlElement xmlElement = SyncUtils.AddChildElement(this.XmlDoc, parentElem, "Document", "<ItemType></ItemType><ResourceID></ResourceID><ETag></ETag><DateCreated></DateCreated><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays>", true);
						this.SetItemPropertyXml(queryResults, xmlElement, syncRecord);
					}
				}
			}
		}

		// Token: 0x0601F2A6 RID: 127654 RVA: 0x00AB7B00 File Offset: 0x00AB5D00
		private void SetItemPropertyXml(SyncRecordCollection queryResults, XmlElement parentElem, SyncRecord item)
		{
			string text = ((item.ItemType == SyncItemType.Folder) ? "Folder" : "Document");
			SyncUtils.SetElementValue(parentElem, "ItemType", text, true);
			SyncUtils.SetElementValue(parentElem, "ResourceID", item.ResourceID, true);
			SyncUtils.SetElementValue(parentElem, "ETag", item.ETag, true);
			string text2 = null;
			if (item.ContainsField(SyncRecordField.DateCreated) && item.Permissions != Permissions.None)
			{
				DateTime dateTime = (DateTime)item[SyncRecordField.DateCreated];
				text2 = SyncUtils.ToString(dateTime, "O");
			}
			SyncUtils.SetElementValue(parentElem, "DateCreated", text2, true);
			if (item.ContainsField(SyncRecordField.DateModified) && item.Permissions != Permissions.None)
			{
				DateTime dateTime = (DateTime)item[SyncRecordField.DateModified];
				text2 = SyncUtils.ToString(dateTime, "O");
			}
			SyncUtils.SetElementValue(parentElem, "DateModified", text2, true);
			if (item.ContainsField(SyncRecordField.DateCreatedOnClient))
			{
				DateTime dateTime = (DateTime)item[SyncRecordField.DateCreated];
				text2 = SyncUtils.ToString(dateTime, "O");
				this.AddElement(parentElem, "RelationshipName", "DateCreatedOnClient", text2, false);
			}
			if (item.ContainsField(SyncRecordField.DateModifiedOnClient))
			{
				DateTime dateTime = (DateTime)item[SyncRecordField.DateModifiedOnClient];
				text2 = SyncUtils.ToString(dateTime, "O");
				this.AddElement(parentElem, "RelationshipName", "DateModifiedOnClient", text2, false);
			}
			SyncUtils.SetElementValue(parentElem, "RelationshipName", SPResourcePath.GetDecodedUrlOrDefault(item.RelationshipName), true);
			SyncUtils.SetElementValue(parentElem, "ParentResourceID", item.ParentResourceID, true);
			XmlBuilderCommon.SetPermissionsElement(queryResults, parentElem, item);
			XmlBuilderCommon.SetCheckedOutStateElements(queryResults, parentElem, item);
			XmlBuilderCommon.SetDocumentIrmState(this.XmlDoc, queryResults, parentElem, item);
			XmlBuilderCommon.AddDocumentVirusStatus(this.XmlDoc, parentElem, "ParentResourceID", item);
			if (item.SharingLevel != SharingLevel.None)
			{
				SyncUtils.AddChildElement(this.XmlDoc, parentElem, "SharingLevel", item.SharingLevel.ToString(), true);
			}
			if (item.ModifierIdentity != null)
			{
				this.AddModifierElements(parentElem, item);
			}
			if ((item.ItemType == SyncItemType.Document || item.ItemType == SyncItemType.Folder) && !string.IsNullOrWhiteSpace(item.ProgId))
			{
				this.AddProgIdElement(parentElem, item.ProgId);
			}
			if (item.ItemType == SyncItemType.Document)
			{
				if (item.CobaltInformation != null)
				{
					this.AddCobaltUploadStateElement(parentElem, item.CobaltInformation);
				}
				if (item.DocumentStreams.Any<DocumentStream>())
				{
					XmlBuilderCommon.AddDocumentStreamsElement(this.XmlDoc, parentElem, item, queryResults.EmitIrm);
				}
			}
			if (item.IsDeleted)
			{
				this.AddElement(parentElem, "fsshttpstate.xschema.storage.live.com", "IsDeleted", "True", true);
			}
			if (item.ContainsField(SyncRecordField.Path))
			{
				text2 = (string)item[SyncRecordField.Path];
				this.AddElement(parentElem, "RelationshipName", "Path", text2, false);
			}
			if (item.Hash != null)
			{
				XmlBuilderCommon.AddCobaltHashElement(parentElem, item.Hash);
			}
			if (item.VersionToken != null)
			{
				XmlBuilderCommon.AddCobaltVersionTokenElement(parentElem, item.VersionToken);
			}
			if (item.SpecialFolderType != null)
			{
				XmlBuilderCommon.AddJumpLinkElement(parentElem, item.SpecialFolderType.Value);
			}
		}

		// Token: 0x0601F2A7 RID: 127655 RVA: 0x00AB7DD4 File Offset: 0x00AB5FD4
		private void AddElement(XmlElement parentElem, string locationElementName, string newElementName, string newElementValue, bool isAfterLocationElement = true)
		{
			if (parentElem.SelectSingleNode(newElementName) == null)
			{
				XmlNode xmlNode;
				if (isAfterLocationElement)
				{
					xmlNode = SyncUtils.InsertChildAfter(this.XmlDoc, parentElem, locationElementName, newElementName, newElementValue, false);
					return;
				}
				xmlNode = SyncUtils.InsertChildBefore(this.XmlDoc, parentElem, locationElementName, newElementName, newElementValue, false);
			}
		}

		// Token: 0x0601F2A8 RID: 127656 RVA: 0x00AB7E18 File Offset: 0x00AB6018
		private void AddModifierElements(XmlElement parentElem, SyncRecord item)
		{
			KeyValuePair<string, string> value = item.ModifierIdentity.Value;
			if (string.IsNullOrWhiteSpace(value.Key) || string.IsNullOrWhiteSpace(value.Value))
			{
				return;
			}
			XmlNode xmlNode = parentElem.SelectSingleNode("ModifierIdentity");
			if (xmlNode == null)
			{
				xmlNode = SyncUtils.InsertChildAfter(this.XmlDoc, parentElem, "ParentResourceID", "ModifierIdentity", null, true);
			}
			else
			{
				xmlNode.RemoveAll();
			}
			xmlNode.InnerXml = "<CustomIdentity><Name></Name><Value></Value></CustomIdentity>";
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("CustomIdentity");
			SyncUtils.SetElementValue(xmlNode2, "Name", value.Key, true);
			SyncUtils.SetElementValue(xmlNode2, "Value", value.Value, true);
		}

		// Token: 0x0601F2A9 RID: 127657 RVA: 0x00AB7EC0 File Offset: 0x00AB60C0
		private void AddCobaltUploadStateElement(XmlElement parentElem, CobaltInformation uploadState)
		{
			XmlNode xmlNode = parentElem.SelectSingleNode("fsshttpstate.xschema.storage.live.com");
			if (xmlNode == null)
			{
				xmlNode = SyncUtils.InsertChildAfter(this.XmlDoc, parentElem, "ParentResourceID", "fsshttpstate.xschema.storage.live.com", null, true);
				xmlNode.InnerXml = "<InitialUploadCompleted></InitialUploadCompleted><PartialUploadInProgress></PartialUploadInProgress>";
			}
			if (!uploadState.InitialUploadCompleted)
			{
				SyncUtils.SetElementValue(xmlNode, "InitialUploadCompleted", "False", true);
			}
			if (uploadState.PartialUploadInProgress)
			{
				SyncUtils.SetElementValue(xmlNode, "PartialUploadInProgress", "True", true);
			}
		}

		// Token: 0x0601F2AA RID: 127658 RVA: 0x00AB7F34 File Offset: 0x00AB6134
		private void AddProgIdElement(XmlElement parentElem, string progId)
		{
			XmlNode xmlNode = parentElem.SelectSingleNode("ProgId.XSchema.sdx.live.com");
			if (xmlNode == null)
			{
				xmlNode = SyncUtils.InsertChildAfter(this.XmlDoc, parentElem, "ParentResourceID", "ProgId.XSchema.sdx.live.com", null, true);
				xmlNode.InnerXml = "<ProgId></ProgId>";
			}
			SyncUtils.SetElementValue(xmlNode, "ProgId", progId, true);
		}

		// Token: 0x04019A5E RID: 105054
		private const string CustomIdentityElementSelector = "ModifierIdentity/CustomIdentity";

		// Token: 0x04019A5F RID: 105055
		private const string CobaltUploadStateXmlTemplate = "<InitialUploadCompleted></InitialUploadCompleted><PartialUploadInProgress></PartialUploadInProgress>";

		// Token: 0x04019A60 RID: 105056
		private const string ProgIdXmlTemplate = "<ProgId></ProgId>";

		// Token: 0x04019A61 RID: 105057
		private const string ModifierXmlTemplate = "<CustomIdentity><Name></Name><Value></Value></CustomIdentity>";

		// Token: 0x04019A62 RID: 105058
		private const string ItemXmlTemplate = "<ItemType></ItemType><ResourceID></ResourceID><ETag></ETag><DateCreated></DateCreated><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays>";

		// Token: 0x04019A63 RID: 105059
		private const string FolderItemXmlTemplate = "<ItemType></ItemType><ResourceID></ResourceID><ETag></ETag><DateCreated></DateCreated><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays><TotalSubItemSize></TotalSubItemSize>";

		// Token: 0x04019A64 RID: 105060
		private const string XmlRootFolderTemplate = "<?xml version=\"1.0\" encoding=\"utf-8\"?><Folder><ItemType></ItemType><ResourceID></ResourceID><ETag></ETag><DateCreated></DateCreated><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays><TotalSubItemSize></TotalSubItemSize></Folder>";

		// Token: 0x04019A65 RID: 105061
		private const string XmlDocumentTemplate = "<?xml version=\"1.0\" encoding=\"utf-8\"?><Document><ItemType></ItemType><ResourceID></ResourceID><ETag></ETag><DateCreated></DateCreated><DateModified></DateModified><RelationshipName></RelationshipName><ParentResourceID></ParentResourceID><Permissions></Permissions><CheckedOutState></CheckedOutState><CheckedOutByUser></CheckedOutByUser><IrmEnabled></IrmEnabled><IrmDocumentAccessExpireDays></IrmDocumentAccessExpireDays></Document>";

		// Token: 0x04019A66 RID: 105062
		private const string ErrorMessageId = "SyncXmlBuilder: ";
	}
}
