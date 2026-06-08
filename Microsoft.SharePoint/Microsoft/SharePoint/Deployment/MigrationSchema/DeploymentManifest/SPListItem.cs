using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest
{
	// Token: 0x0200192C RID: 6444
	[XmlType(Namespace = "urn:deployment-manifest-schema")]
	[GeneratedCode("xsd", "4.6.81.0")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class SPListItem
	{
		// Token: 0x060102BD RID: 66237 RVA: 0x00654A63 File Offset: 0x00652C63
		public SPListItem()
		{
			this.versionField = "1.0";
			this.docTypeField = ListItemDocType.File;
		}

		// Token: 0x17004F71 RID: 20337
		// (get) Token: 0x060102BE RID: 66238 RVA: 0x00654A7D File Offset: 0x00652C7D
		// (set) Token: 0x060102BF RID: 66239 RVA: 0x00654A85 File Offset: 0x00652C85
		[XmlElement("Fields", typeof(SPFieldCollection))]
		[XmlElement("Links", typeof(SPLinkCollection))]
		[XmlElement("Versions", typeof(SPListItemVersionCollection))]
		[XmlElement("Attachments", typeof(SPAttachmentCollection))]
		[XmlElement("EventReceivers", typeof(SPEventReceiverDefinitionCollection))]
		public object[] Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x17004F72 RID: 20338
		// (get) Token: 0x060102C0 RID: 66240 RVA: 0x00654A8E File Offset: 0x00652C8E
		// (set) Token: 0x060102C1 RID: 66241 RVA: 0x00654A96 File Offset: 0x00652C96
		[XmlAttribute]
		public string Name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x17004F73 RID: 20339
		// (get) Token: 0x060102C2 RID: 66242 RVA: 0x00654A9F File Offset: 0x00652C9F
		// (set) Token: 0x060102C3 RID: 66243 RVA: 0x00654AA7 File Offset: 0x00652CA7
		[XmlAttribute]
		public string DirName
		{
			get
			{
				return this.dirNameField;
			}
			set
			{
				this.dirNameField = value;
			}
		}

		// Token: 0x17004F74 RID: 20340
		// (get) Token: 0x060102C4 RID: 66244 RVA: 0x00654AB0 File Offset: 0x00652CB0
		// (set) Token: 0x060102C5 RID: 66245 RVA: 0x00654AB8 File Offset: 0x00652CB8
		[XmlAttribute]
		public string FileUrl
		{
			get
			{
				return this.fileUrlField;
			}
			set
			{
				this.fileUrlField = value;
			}
		}

		// Token: 0x17004F75 RID: 20341
		// (get) Token: 0x060102C6 RID: 66246 RVA: 0x00654AC1 File Offset: 0x00652CC1
		// (set) Token: 0x060102C7 RID: 66247 RVA: 0x00654AC9 File Offset: 0x00652CC9
		[XmlAttribute]
		[DefaultValue("1.0")]
		public string Version
		{
			get
			{
				return this.versionField;
			}
			set
			{
				this.versionField = value;
			}
		}

		// Token: 0x17004F76 RID: 20342
		// (get) Token: 0x060102C8 RID: 66248 RVA: 0x00654AD2 File Offset: 0x00652CD2
		// (set) Token: 0x060102C9 RID: 66249 RVA: 0x00654ADA File Offset: 0x00652CDA
		[XmlAttribute]
		public string Id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x17004F77 RID: 20343
		// (get) Token: 0x060102CA RID: 66250 RVA: 0x00654AE3 File Offset: 0x00652CE3
		// (set) Token: 0x060102CB RID: 66251 RVA: 0x00654AEB File Offset: 0x00652CEB
		[XmlAttribute]
		public int IntId
		{
			get
			{
				return this.intIdField;
			}
			set
			{
				this.intIdField = value;
			}
		}

		// Token: 0x17004F78 RID: 20344
		// (get) Token: 0x060102CC RID: 66252 RVA: 0x00654AF4 File Offset: 0x00652CF4
		// (set) Token: 0x060102CD RID: 66253 RVA: 0x00654AFC File Offset: 0x00652CFC
		[XmlIgnore]
		public bool IntIdSpecified
		{
			get
			{
				return this.intIdFieldSpecified;
			}
			set
			{
				this.intIdFieldSpecified = value;
			}
		}

		// Token: 0x17004F79 RID: 20345
		// (get) Token: 0x060102CE RID: 66254 RVA: 0x00654B05 File Offset: 0x00652D05
		// (set) Token: 0x060102CF RID: 66255 RVA: 0x00654B0D File Offset: 0x00652D0D
		[XmlAttribute]
		public string DocId
		{
			get
			{
				return this.docIdField;
			}
			set
			{
				this.docIdField = value;
			}
		}

		// Token: 0x17004F7A RID: 20346
		// (get) Token: 0x060102D0 RID: 66256 RVA: 0x00654B16 File Offset: 0x00652D16
		// (set) Token: 0x060102D1 RID: 66257 RVA: 0x00654B1E File Offset: 0x00652D1E
		[XmlAttribute]
		public string Author
		{
			get
			{
				return this.authorField;
			}
			set
			{
				this.authorField = value;
			}
		}

		// Token: 0x17004F7B RID: 20347
		// (get) Token: 0x060102D2 RID: 66258 RVA: 0x00654B27 File Offset: 0x00652D27
		// (set) Token: 0x060102D3 RID: 66259 RVA: 0x00654B2F File Offset: 0x00652D2F
		[XmlAttribute]
		public string ModifiedBy
		{
			get
			{
				return this.modifiedByField;
			}
			set
			{
				this.modifiedByField = value;
			}
		}

		// Token: 0x17004F7C RID: 20348
		// (get) Token: 0x060102D4 RID: 66260 RVA: 0x00654B38 File Offset: 0x00652D38
		// (set) Token: 0x060102D5 RID: 66261 RVA: 0x00654B40 File Offset: 0x00652D40
		[XmlAttribute]
		public DateTime TimeCreated
		{
			get
			{
				return this.timeCreatedField;
			}
			set
			{
				this.timeCreatedField = value;
			}
		}

		// Token: 0x17004F7D RID: 20349
		// (get) Token: 0x060102D6 RID: 66262 RVA: 0x00654B49 File Offset: 0x00652D49
		// (set) Token: 0x060102D7 RID: 66263 RVA: 0x00654B51 File Offset: 0x00652D51
		[XmlIgnore]
		public bool TimeCreatedSpecified
		{
			get
			{
				return this.timeCreatedFieldSpecified;
			}
			set
			{
				this.timeCreatedFieldSpecified = value;
			}
		}

		// Token: 0x17004F7E RID: 20350
		// (get) Token: 0x060102D8 RID: 66264 RVA: 0x00654B5A File Offset: 0x00652D5A
		// (set) Token: 0x060102D9 RID: 66265 RVA: 0x00654B62 File Offset: 0x00652D62
		[XmlAttribute]
		public DateTime TimeLastModified
		{
			get
			{
				return this.timeLastModifiedField;
			}
			set
			{
				this.timeLastModifiedField = value;
			}
		}

		// Token: 0x17004F7F RID: 20351
		// (get) Token: 0x060102DA RID: 66266 RVA: 0x00654B6B File Offset: 0x00652D6B
		// (set) Token: 0x060102DB RID: 66267 RVA: 0x00654B73 File Offset: 0x00652D73
		[XmlIgnore]
		public bool TimeLastModifiedSpecified
		{
			get
			{
				return this.timeLastModifiedFieldSpecified;
			}
			set
			{
				this.timeLastModifiedFieldSpecified = value;
			}
		}

		// Token: 0x17004F80 RID: 20352
		// (get) Token: 0x060102DC RID: 66268 RVA: 0x00654B7C File Offset: 0x00652D7C
		// (set) Token: 0x060102DD RID: 66269 RVA: 0x00654B84 File Offset: 0x00652D84
		[XmlAttribute]
		public string ParentWebId
		{
			get
			{
				return this.parentWebIdField;
			}
			set
			{
				this.parentWebIdField = value;
			}
		}

		// Token: 0x17004F81 RID: 20353
		// (get) Token: 0x060102DE RID: 66270 RVA: 0x00654B8D File Offset: 0x00652D8D
		// (set) Token: 0x060102DF RID: 66271 RVA: 0x00654B95 File Offset: 0x00652D95
		[XmlAttribute]
		public string ParentListId
		{
			get
			{
				return this.parentListIdField;
			}
			set
			{
				this.parentListIdField = value;
			}
		}

		// Token: 0x17004F82 RID: 20354
		// (get) Token: 0x060102E0 RID: 66272 RVA: 0x00654B9E File Offset: 0x00652D9E
		// (set) Token: 0x060102E1 RID: 66273 RVA: 0x00654BA6 File Offset: 0x00652DA6
		[XmlAttribute]
		public string ParentFolderId
		{
			get
			{
				return this.parentFolderIdField;
			}
			set
			{
				this.parentFolderIdField = value;
			}
		}

		// Token: 0x17004F83 RID: 20355
		// (get) Token: 0x060102E2 RID: 66274 RVA: 0x00654BAF File Offset: 0x00652DAF
		// (set) Token: 0x060102E3 RID: 66275 RVA: 0x00654BB7 File Offset: 0x00652DB7
		[XmlAttribute]
		public SPModerationStatusType ModerationStatus
		{
			get
			{
				return this.moderationStatusField;
			}
			set
			{
				this.moderationStatusField = value;
			}
		}

		// Token: 0x17004F84 RID: 20356
		// (get) Token: 0x060102E4 RID: 66276 RVA: 0x00654BC0 File Offset: 0x00652DC0
		// (set) Token: 0x060102E5 RID: 66277 RVA: 0x00654BC8 File Offset: 0x00652DC8
		[XmlIgnore]
		public bool ModerationStatusSpecified
		{
			get
			{
				return this.moderationStatusFieldSpecified;
			}
			set
			{
				this.moderationStatusFieldSpecified = value;
			}
		}

		// Token: 0x17004F85 RID: 20357
		// (get) Token: 0x060102E6 RID: 66278 RVA: 0x00654BD1 File Offset: 0x00652DD1
		// (set) Token: 0x060102E7 RID: 66279 RVA: 0x00654BD9 File Offset: 0x00652DD9
		[XmlAttribute]
		public string ModerationComment
		{
			get
			{
				return this.moderationCommentField;
			}
			set
			{
				this.moderationCommentField = value;
			}
		}

		// Token: 0x17004F86 RID: 20358
		// (get) Token: 0x060102E8 RID: 66280 RVA: 0x00654BE2 File Offset: 0x00652DE2
		// (set) Token: 0x060102E9 RID: 66281 RVA: 0x00654BEA File Offset: 0x00652DEA
		[XmlAttribute]
		public string ContentTypeId
		{
			get
			{
				return this.contentTypeIdField;
			}
			set
			{
				this.contentTypeIdField = value;
			}
		}

		// Token: 0x17004F87 RID: 20359
		// (get) Token: 0x060102EA RID: 66282 RVA: 0x00654BF3 File Offset: 0x00652DF3
		// (set) Token: 0x060102EB RID: 66283 RVA: 0x00654BFB File Offset: 0x00652DFB
		[XmlAttribute]
		public string ProgId
		{
			get
			{
				return this.progIdField;
			}
			set
			{
				this.progIdField = value;
			}
		}

		// Token: 0x17004F88 RID: 20360
		// (get) Token: 0x060102EC RID: 66284 RVA: 0x00654C04 File Offset: 0x00652E04
		// (set) Token: 0x060102ED RID: 66285 RVA: 0x00654C0C File Offset: 0x00652E0C
		[XmlAttribute]
		public float Order
		{
			get
			{
				return this.orderField;
			}
			set
			{
				this.orderField = value;
			}
		}

		// Token: 0x17004F89 RID: 20361
		// (get) Token: 0x060102EE RID: 66286 RVA: 0x00654C15 File Offset: 0x00652E15
		// (set) Token: 0x060102EF RID: 66287 RVA: 0x00654C1D File Offset: 0x00652E1D
		[XmlIgnore]
		public bool OrderSpecified
		{
			get
			{
				return this.orderFieldSpecified;
			}
			set
			{
				this.orderFieldSpecified = value;
			}
		}

		// Token: 0x17004F8A RID: 20362
		// (get) Token: 0x060102F0 RID: 66288 RVA: 0x00654C26 File Offset: 0x00652E26
		// (set) Token: 0x060102F1 RID: 66289 RVA: 0x00654C2E File Offset: 0x00652E2E
		[XmlAttribute]
		public string ThreadIndex
		{
			get
			{
				return this.threadIndexField;
			}
			set
			{
				this.threadIndexField = value;
			}
		}

		// Token: 0x17004F8B RID: 20363
		// (get) Token: 0x060102F2 RID: 66290 RVA: 0x00654C37 File Offset: 0x00652E37
		// (set) Token: 0x060102F3 RID: 66291 RVA: 0x00654C3F File Offset: 0x00652E3F
		[XmlAttribute]
		public bool UserSolutionActivated
		{
			get
			{
				return this.userSolutionActivatedField;
			}
			set
			{
				this.userSolutionActivatedField = value;
			}
		}

		// Token: 0x17004F8C RID: 20364
		// (get) Token: 0x060102F4 RID: 66292 RVA: 0x00654C48 File Offset: 0x00652E48
		// (set) Token: 0x060102F5 RID: 66293 RVA: 0x00654C50 File Offset: 0x00652E50
		[XmlIgnore]
		public bool UserSolutionActivatedSpecified
		{
			get
			{
				return this.userSolutionActivatedFieldSpecified;
			}
			set
			{
				this.userSolutionActivatedFieldSpecified = value;
			}
		}

		// Token: 0x17004F8D RID: 20365
		// (get) Token: 0x060102F6 RID: 66294 RVA: 0x00654C59 File Offset: 0x00652E59
		// (set) Token: 0x060102F7 RID: 66295 RVA: 0x00654C61 File Offset: 0x00652E61
		[DefaultValue(ListItemDocType.File)]
		[XmlAttribute]
		public ListItemDocType DocType
		{
			get
			{
				return this.docTypeField;
			}
			set
			{
				this.docTypeField = value;
			}
		}

		// Token: 0x17004F8E RID: 20366
		// (get) Token: 0x060102F8 RID: 66296 RVA: 0x00654C6A File Offset: 0x00652E6A
		// (set) Token: 0x060102F9 RID: 66297 RVA: 0x00654C72 File Offset: 0x00652E72
		[XmlAttribute]
		public string UserLoginName
		{
			get
			{
				return this.userLoginNameField;
			}
			set
			{
				this.userLoginNameField = value;
			}
		}

		// Token: 0x17004F8F RID: 20367
		// (get) Token: 0x060102FA RID: 66298 RVA: 0x00654C7B File Offset: 0x00652E7B
		// (set) Token: 0x060102FB RID: 66299 RVA: 0x00654C83 File Offset: 0x00652E83
		[XmlAttribute]
		public string GroupName
		{
			get
			{
				return this.groupNameField;
			}
			set
			{
				this.groupNameField = value;
			}
		}

		// Token: 0x17004F90 RID: 20368
		// (get) Token: 0x060102FC RID: 66300 RVA: 0x00654C8C File Offset: 0x00652E8C
		// (set) Token: 0x060102FD RID: 66301 RVA: 0x00654C94 File Offset: 0x00652E94
		[XmlAttribute]
		public string FailureMessage
		{
			get
			{
				return this.failureMessageField;
			}
			set
			{
				this.failureMessageField = value;
			}
		}

		// Token: 0x17004F91 RID: 20369
		// (get) Token: 0x060102FE RID: 66302 RVA: 0x00654C9D File Offset: 0x00652E9D
		// (set) Token: 0x060102FF RID: 66303 RVA: 0x00654CA5 File Offset: 0x00652EA5
		[XmlAnyAttribute]
		public XmlAttribute[] AnyAttr
		{
			get
			{
				return this.anyAttrField;
			}
			set
			{
				this.anyAttrField = value;
			}
		}

		// Token: 0x0400A548 RID: 42312
		private object[] itemsField;

		// Token: 0x0400A549 RID: 42313
		private string nameField;

		// Token: 0x0400A54A RID: 42314
		private string dirNameField;

		// Token: 0x0400A54B RID: 42315
		private string fileUrlField;

		// Token: 0x0400A54C RID: 42316
		private string versionField;

		// Token: 0x0400A54D RID: 42317
		private string idField;

		// Token: 0x0400A54E RID: 42318
		private int intIdField;

		// Token: 0x0400A54F RID: 42319
		private bool intIdFieldSpecified;

		// Token: 0x0400A550 RID: 42320
		private string docIdField;

		// Token: 0x0400A551 RID: 42321
		private string authorField;

		// Token: 0x0400A552 RID: 42322
		private string modifiedByField;

		// Token: 0x0400A553 RID: 42323
		private DateTime timeCreatedField;

		// Token: 0x0400A554 RID: 42324
		private bool timeCreatedFieldSpecified;

		// Token: 0x0400A555 RID: 42325
		private DateTime timeLastModifiedField;

		// Token: 0x0400A556 RID: 42326
		private bool timeLastModifiedFieldSpecified;

		// Token: 0x0400A557 RID: 42327
		private string parentWebIdField;

		// Token: 0x0400A558 RID: 42328
		private string parentListIdField;

		// Token: 0x0400A559 RID: 42329
		private string parentFolderIdField;

		// Token: 0x0400A55A RID: 42330
		private SPModerationStatusType moderationStatusField;

		// Token: 0x0400A55B RID: 42331
		private bool moderationStatusFieldSpecified;

		// Token: 0x0400A55C RID: 42332
		private string moderationCommentField;

		// Token: 0x0400A55D RID: 42333
		private string contentTypeIdField;

		// Token: 0x0400A55E RID: 42334
		private string progIdField;

		// Token: 0x0400A55F RID: 42335
		private float orderField;

		// Token: 0x0400A560 RID: 42336
		private bool orderFieldSpecified;

		// Token: 0x0400A561 RID: 42337
		private string threadIndexField;

		// Token: 0x0400A562 RID: 42338
		private bool userSolutionActivatedField;

		// Token: 0x0400A563 RID: 42339
		private bool userSolutionActivatedFieldSpecified;

		// Token: 0x0400A564 RID: 42340
		private ListItemDocType docTypeField;

		// Token: 0x0400A565 RID: 42341
		private string userLoginNameField;

		// Token: 0x0400A566 RID: 42342
		private string groupNameField;

		// Token: 0x0400A567 RID: 42343
		private string failureMessageField;

		// Token: 0x0400A568 RID: 42344
		private XmlAttribute[] anyAttrField;
	}
}
